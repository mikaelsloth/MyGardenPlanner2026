namespace MyGardenPlanner2026.Tests.E2E;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyGardenPlanner2026.Core.Entities;
using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Core.Entities.Gardens;
using MyGardenPlanner2026.Core.Entities.Layer1;
using MyGardenPlanner2026.Infrastructure.Data;
using System.Security.Cryptography;
using System.Text;

/// <summary>Ét medlem i en seedet have. Brug <see cref="Owner"/> og <see cref="Member"/>.</summary>
public sealed record GardenMemberSeed(
    string Email, bool IsOwner, GardenAccessLevel Layer, AccessCategory Category, bool WithEntitlement)
{
    /// <summary>Ejer: Administrator med entitlement (som en betalt have).</summary>
    public static GardenMemberSeed Owner(string email, GardenAccessLevel layer = GardenAccessLevel.HaveArkitekt) =>
        new(email, IsOwner: true, layer, AccessCategory.Administrator, WithEntitlement: true);

    public static GardenMemberSeed Member(
        string email,
        AccessCategory category = AccessCategory.Editor,
        GardenAccessLevel layer = GardenAccessLevel.HaveArkitekt,
        bool withEntitlement = false) =>
        new(email, IsOwner: false, layer, category, withEntitlement);
}

public sealed record GardenSeed(string Name, IReadOnlyList<GardenMemberSeed> Members);

public sealed record SeededGarden(Guid Id, string Name);

public sealed record GardenSnapshot(
    Guid Id, string Name, bool IsDeleted, DateTimeOffset? DeletedAtUtc, string? DeletedByUserId, string? DeletedByEmail);

public sealed record MembershipSnapshot(
    string UserId, bool IsOwner, GardenAccessLevel Layer, AccessCategory Category, bool IsDeleted);

public sealed record EntitlementSnapshot(
    string UserId, GardenAccessLevel Layer, AccessCategory Category, BillingCycle BillingCycle, bool IsTrial, bool IsDeleted);

public sealed record PendingRestoreSnapshot(
    string OwnerEmailHash, string FormerUserId, DateTimeOffset DeletedAtUtc, DateTimeOffset ExpiresUtc);

public sealed record PendingRestoreSeed(
    string Name, string OwnerEmail, GardenAccessLevel Layer, AccessCategory Category, DateTimeOffset ExpiresUtc);

/// <summary>
/// Seeder og læser af haver i engangsdatabasen (R10.6). Haver oprettes direkte i dbo via app-forbindelsen,
/// uden om appens interceptors og UI. Brugerne skal findes (se <c>PlaywrightAppFixture.SeedExtraUserAsync</c>).
/// Læsere bruger IgnoreQueryFilters, så soft-slettede rækker kan verificeres. Brug en ny have og nye brugere
/// pr. test: databasen deles på tværs af tests.
/// </summary>
public static class GardenTestData
{
    public static async Task<SeededGarden> SeedAsync(string connectionString, GardenSeed seed)
    {
        Validate(seed);

        await using var provider = SmokeTestDataSeeder.BuildServiceProvider(connectionString);
        using var scope = provider.CreateScope();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = scope.ServiceProvider.GetRequiredService<PlannerDbContext>();

        var garden = new Garden { Name = seed.Name };

        foreach (var member in seed.Members)
        {
            var user = await userManager.FindByEmailAsync(member.Email)
                ?? throw new InvalidOperationException($"Bruger '{member.Email}' findes ikke.");

            garden.Members.Add(new GardenMembership
            {
                UserId = user.Id,
                IsOwner = member.IsOwner,
                Layer = member.Layer,
                Category = member.Category,
            });

            if (member.WithEntitlement)
            {
                context.UserEntitlements.Add(new UserEntitlement
                {
                    UserId = user.Id,
                    GardenId = garden.Id,
                    Layer = member.Layer,
                    Category = member.Category,
                    BillingCycle = BillingCycle.Annual,
                    ValidToUtc = DateTimeOffset.UtcNow.AddYears(1),
                    IsTrial = false,
                });
            }
        }

        context.Gardens.Add(garden);
        await context.SaveChangesAsync();

        return new SeededGarden(garden.Id, garden.Name);
    }

    /// <summary>Null, hvis haven ikke findes (heller ikke soft-slettet).</summary>
    public static Task<GardenSnapshot?> FindGardenAsync(string connectionString, Guid gardenId) =>
        ReadAsync(connectionString, context => context.Gardens
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(g => g.Id == gardenId)
            .Select(g => new GardenSnapshot(g.Id, g.Name, g.IsDeleted, g.DeletedAtUtc, g.DeletedByUserId, g.DeletedByEmail))
            .SingleOrDefaultAsync());

    public static Task<List<MembershipSnapshot>> GetMembershipsAsync(string connectionString, Guid gardenId) =>
        ReadAsync(connectionString, context => context.GardenMemberships
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(m => m.GardenId == gardenId)
            .OrderBy(m => m.UserId)
            .Select(m => new MembershipSnapshot(m.UserId, m.IsOwner, m.Layer, m.Category, m.IsDeleted))
            .ToListAsync());

    public static Task<List<EntitlementSnapshot>> GetEntitlementsAsync(string connectionString, Guid gardenId) =>
        ReadAsync(connectionString, context => context.UserEntitlements
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => e.GardenId == gardenId)
            .OrderBy(e => e.UserId)
            .Select(e => new EntitlementSnapshot(e.UserId, e.Layer, e.Category, e.BillingCycle, e.IsTrial, e.IsDeleted))
            .ToListAsync());

    /// <summary>Null, hvis haven ikke har en gendannelsesbillet.</summary>
    public static Task<PendingRestoreSnapshot?> FindPendingRestoreAsync(string connectionString, Guid gardenId) =>
        ReadAsync(connectionString, context => context.PendingGardenRestores
            .AsNoTracking()
            .Where(p => p.GardenId == gardenId)
            .Select(p => new PendingRestoreSnapshot(p.OwnerEmailHash, p.FormerUserId, p.DeletedAtUtc, p.ExpiresUtc))
            .SingleOrDefaultAsync());

    /// <summary>
    /// Sletter en have fysisk (cascade fjerner medlemskaber, entitlements, invitationer og gendannelsesbillet), så
    /// Id'et er ledigt. Bruges til backup-import, hvor haven ellers ville findes som slettet eller tilhøre en anden.
    /// </summary>
    public static async Task DeleteGardenAsync(string connectionString, Guid gardenId) =>
        _ = await ReadAsync(connectionString, context => context.Gardens
            .IgnoreQueryFilters()
            .Where(g => g.Id == gardenId)
            .ExecuteDeleteAsync());

    /// <summary>
    /// Uafhængig implementering af specifikationen for PendingGardenRestore.OwnerEmailHash: trim + lowercase,
    /// SHA-256, 64 lowercase hex-tegn. Kalder bevidst ikke produktionskoden (RestoreEmailHasher).
    /// </summary>
    public static string ExpectedOwnerEmailHash(string email) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(email.Trim().ToLowerInvariant())));

    /// <summary>
    /// Seeder en soft-slettet have med ejerens soft-slettede medlemskab og entitlement og en gendannelsesbillet
    /// til OwnerEmail, som om en tidligere bruger var slettet (formerUserId findes ikke). ExpiresUtc i fortiden
    /// giver en udløben billet.
    /// </summary>
    public static async Task<SeededGarden> SeedPendingRestoreAsync(string connectionString, PendingRestoreSeed seed)
    {
        ArgumentNullException.ThrowIfNull(seed);
        ArgumentException.ThrowIfNullOrWhiteSpace(seed.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(seed.OwnerEmail);

        await using var provider = SmokeTestDataSeeder.BuildServiceProvider(connectionString);
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PlannerDbContext>();

        var formerUserId = Guid.NewGuid().ToString();
        var deletedAt = seed.ExpiresUtc.AddDays(-30);

        var garden = new Garden
        {
            Name = seed.Name,
            IsDeleted = true,
            DeletedAtUtc = deletedAt,
            DeletedByUserId = formerUserId,
        };
        garden.Members.Add(new GardenMembership
        {
            UserId = formerUserId,
            IsOwner = true,
            Layer = seed.Layer,
            Category = seed.Category,
            IsDeleted = true,
            DeletedAtUtc = deletedAt,
            DeletedByUserId = formerUserId,
        });

        context.UserEntitlements.Add(new UserEntitlement
        {
            UserId = formerUserId,
            GardenId = garden.Id,
            Layer = seed.Layer,
            Category = seed.Category,
            BillingCycle = BillingCycle.Annual,
            ValidToUtc = deletedAt.AddYears(1),
            IsTrial = false,
            IsDeleted = true,
            DeletedAtUtc = deletedAt,
            DeletedByUserId = formerUserId,
        });

        context.PendingGardenRestores.Add(new PendingGardenRestore
        {
            GardenId = garden.Id,
            OwnerEmailHash = ExpectedOwnerEmailHash(seed.OwnerEmail),
            FormerUserId = formerUserId,
            DeletedAtUtc = deletedAt,
            ExpiresUtc = seed.ExpiresUtc,
        });

        context.Gardens.Add(garden);
        await context.SaveChangesAsync();

        return new SeededGarden(garden.Id, garden.Name);
    }

    private static async Task<T> ReadAsync<T>(string connectionString, Func<PlannerDbContext, Task<T>> read)
    {
        await using var provider = SmokeTestDataSeeder.BuildServiceProvider(connectionString);
        using var scope = provider.CreateScope();

        return await read(scope.ServiceProvider.GetRequiredService<PlannerDbContext>());
    }

    private static void Validate(GardenSeed seed)
    {
        ArgumentNullException.ThrowIfNull(seed);

        if (string.IsNullOrWhiteSpace(seed.Name))
        {
            throw new ArgumentException("Havens navn må ikke være tomt.", nameof(seed));
        }

        if (seed.Members.Count == 0)
        {
            throw new ArgumentException("En have skal have mindst ét medlem.", nameof(seed));
        }

        if (!seed.Members.Any(m => m.IsOwner))
        {
            throw new ArgumentException("Mindst ét medlem skal være ejer.", nameof(seed));
        }

        if (seed.Members.Select(m => m.Email).Distinct(StringComparer.OrdinalIgnoreCase).Count() != seed.Members.Count)
        {
            throw new ArgumentException("Et medlem må kun optræde én gang i en have.", nameof(seed));
        }
    }
}