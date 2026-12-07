namespace MyGardenPlanner2026.Tests.Unit.Services.Account;

using FluentAssertions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Core.Entities.Gardens;
using MyGardenPlanner2026.Core.Entities.Layer1;
using MyGardenPlanner2026.Infrastructure.Data;
using MyGardenPlanner2026.Infrastructure.Services.Account;
using NSubstitute;
using System.Text.Json;
using Xunit;

public sealed class BackupImportServiceTests : IDisposable
{
    private const string OldUserId = "old-user";
    private const string NewUserId = "new-user";
    private const string Email = "bruger@example.dk";
    private const string RecoveryCode = "K7QD-4M2X-WH3P-2RTA-5NBE";

    private static readonly DateTimeOffset Start = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly DbContextOptions<PlannerDbContext> _dbOptions;
    private readonly EphemeralDataProtectionProvider _protection = new();
    private readonly MutableTimeProvider _time = new(Start);
    private readonly IBackupEmailChallengeService _challenge = Substitute.For<IBackupEmailChallengeService>();
    private readonly AccountBackupService _backup;
    private readonly BackupImportService _sut;

    public BackupImportServiceTests()
    {
        _connection.Open();
        _dbOptions = new DbContextOptionsBuilder<PlannerDbContext>().UseSqlite(_connection).Options;

        using (var context = new PlannerDbContext(_dbOptions))
        {
            context.Database.EnsureCreated();
        }

        var factory = new PlannerContextFactory(_dbOptions);
        _backup = new AccountBackupService(factory, _protection, _time);
        _sut = new BackupImportService(factory, _backup, _challenge, _time, NullLogger<BackupImportService>.Instance);
    }

    public void Dispose() => _connection.Dispose();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    // ---------- Seed og hjælpere ----------

    /// <summary>Ejerne har BedDesigner/Administrator: det niveau et køb skal dække.</summary>
    private async Task<Garden> SeedGardenAsync(
        string name, string? description, bool archived, params (string UserId, bool IsOwner)[] members)
    {
        await using var context = new PlannerDbContext(_dbOptions);
        var garden = new Garden
        {
            Name = name,
            Description = description,
            Archived = archived,
            CreatedAtUtc = Start.AddDays(-100)
        };
        context.Gardens.Add(garden);

        foreach (var (userId, isOwner) in members)
        {
            context.GardenMemberships.Add(new GardenMembership
            {
                GardenId = garden.Id,
                UserId = userId,
                IsOwner = isOwner,
                Layer = GardenAccessLevel.BedDesigner,
                Category = AccessCategory.Administrator,
                JoinedAtUtc = Start.AddDays(-99)
            });
        }

        await context.SaveChangesAsync(Ct);
        return garden;
    }

    private async Task SeedEntitlementAsync(Guid gardenId, string userId)
    {
        await using var context = new PlannerDbContext(_dbOptions);
        context.UserEntitlements.Add(new UserEntitlement { GardenId = gardenId, UserId = userId });
        await context.SaveChangesAsync(Ct);
    }

    private Task<byte[]> CreateFileAsync() => _backup.CreateAsync(
        OldUserId, Email, new Dictionary<string, string> { ["Email"] = Email }, RecoveryCode, Ct);

    /// <summary>Simulerer en ny konto: alle haver fra den gamle konto er væk.</summary>
    private async Task ForgetOldAccountAsync()
    {
        await using var context = new PlannerDbContext(_dbOptions);
        await context.Gardens.IgnoreQueryFilters().ExecuteDeleteAsync(Ct);
    }

    private async Task ReassignMembershipAsync(Guid gardenId, string toUserId, bool isOwner = true)
    {
        await using var context = new PlannerDbContext(_dbOptions);
        await context.GardenMemberships
            .Where(m => m.GardenId == gardenId && m.UserId == OldUserId)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.UserId, toUserId).SetProperty(m => m.IsOwner, isOwner), Ct);
    }

    private async Task ChangeGardenAsync(Guid gardenId, string name)
    {
        await using var context = new PlannerDbContext(_dbOptions);
        await context.Gardens.Where(g => g.Id == gardenId)
            .ExecuteUpdateAsync(
                s => s.SetProperty(g => g.Name, name).SetProperty(g => g.Description, (string?)null).SetProperty(g => g.Archived, false),
                Ct);
    }

    private async Task<PendingGardenRestore> SoftDeleteWithTicketAsync(
        Guid gardenId, string ticketEmail = Email, DateTimeOffset? expires = null)
    {
        await using var context = new PlannerDbContext(_dbOptions);
        await context.Gardens.Where(g => g.Id == gardenId).ExecuteUpdateAsync(s => s.SetProperty(g => g.IsDeleted, true), Ct);
        await context.GardenMemberships.Where(m => m.GardenId == gardenId).ExecuteUpdateAsync(s => s.SetProperty(m => m.IsDeleted, true), Ct);
        await context.UserEntitlements.Where(e => e.GardenId == gardenId).ExecuteUpdateAsync(s => s.SetProperty(e => e.IsDeleted, true), Ct);

        var ticket = new PendingGardenRestore
        {
            GardenId = gardenId,
            OwnerEmailHash = RestoreEmailHasher.Hash(ticketEmail),
            FormerUserId = OldUserId,
            DeletedAtUtc = Start,
            ExpiresUtc = expires ?? Start.AddDays(30)
        };
        context.PendingGardenRestores.Add(ticket);
        await context.SaveChangesAsync(Ct);
        return ticket;
    }

    private Task<BackupImportPreview> PreviewAsync(byte[] file, BackupImportProof? proof = null, string email = Email) =>
        _sut.PreviewAsync(NewUserId, email, file, proof ?? BackupImportProof.UsingConfirmedEmail(), Ct);

    private Task<PaidGardenProvisionResultDto> ImportAsync(
        byte[] file,
        Guid gardenId,
        BackupImportProof? proof = null,
        GardenAccessLevel layer = GardenAccessLevel.HaveArkitekt,
        AccessCategory category = AccessCategory.Administrator,
        IReadOnlyDictionary<Guid, int>? addOns = null,
        string email = Email,
        Guid? draftId = null) =>
        _sut.ImportGardenAsync(
            new BackupGardenImportRequestDto(
                NewUserId, email, file, proof ?? BackupImportProof.UsingConfirmedEmail(), gardenId,
                layer, category, BillingCycle.Annual, addOns ?? new Dictionary<Guid, int>(), draftId),
            Ct);

    private async Task<Guid> SeedDraftAsync()
    {
        await using var context = new PlannerDbContext(_dbOptions);
        var draft = new CheckoutDraft { UserId = NewUserId, GardenName = "Kladde", ExpiresUtc = Start.AddMinutes(30) };
        context.CheckoutDrafts.Add(draft);
        await context.SaveChangesAsync(Ct);
        return draft.Id;
    }

    private async Task<int> CountDraftsAsync()
    {
        await using var context = new PlannerDbContext(_dbOptions);
        return await context.CheckoutDrafts.CountAsync(Ct);
    }

    private Task OverwriteAsync(byte[] file, Guid gardenId, BackupImportProof? proof = null, string email = Email) =>
        _sut.OverwriteGardenAsync(
            new BackupGardenOverwriteRequestDto(
                NewUserId, email, file, proof ?? BackupImportProof.UsingConfirmedEmail(), gardenId),
            Ct);

    private static string Prop(string? json, string name) => JsonElement.Parse(json!).GetProperty(name).ToString();

    // ---------- PreviewAsync ----------

    [Fact]
    public async Task Preview_NewAccount_ListsGardensAsImportableWithFileValuesAndRequiredLevel()
    {
        var rose = await SeedGardenAsync("Rosenhaven", "Beskrivelse", false, (OldUserId, true));
        await SeedGardenAsync("Køkkenhave", null, true, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();

        var preview = await PreviewAsync(file);

        preview.Status.Should().Be(BackupImportPreviewStatus.Ready);
        preview.Gardens.Select(g => g.Name).Should().Equal("Køkkenhave", "Rosenhaven");
        var item = preview.Gardens.Single(g => g.GardenId == rose.Id);
        item.Status.Should().Be(BackupGardenImportStatus.Importable);
        item.Description.Should().Be("Beskrivelse");
        item.Archived.Should().BeFalse();
        item.CreatedAtUtc.Should().Be(Start.AddDays(-100));
        item.RequiredLayer.Should().Be(GardenAccessLevel.BedDesigner);
        item.RequiredCategory.Should().Be(AccessCategory.Administrator);
        item.PendingRestoreId.Should().BeNull();
        preview.Gardens.Single(g => g.Name == "Køkkenhave").Archived.Should().BeTrue();
    }

    [Fact]
    public async Task Preview_GardenWhereUserWasOnlyMember_IsNotOwnedInBackup()
    {
        await SeedGardenAsync("Fælles", null, false, ("andens-bruger", true), (OldUserId, false));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();

        var preview = await PreviewAsync(file);

        preview.Gardens.Should().ContainSingle().Which.Status.Should().Be(BackupGardenImportStatus.NotOwnedInBackup);
    }

    [Fact]
    public async Task Preview_ActiveGardenOwnedByTheUser_IsOverwritable()
    {
        var garden = await SeedGardenAsync("Min have", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ReassignMembershipAsync(garden.Id, NewUserId);

        var preview = await PreviewAsync(file);

        preview.Gardens.Should().ContainSingle().Which.Status.Should().Be(BackupGardenImportStatus.ExistsOverwritable);
    }

    [Theory]
    [InlineData("andens-bruger", true)]
    [InlineData(NewUserId, false)]
    public async Task Preview_ActiveGardenOwnedByOthersOrUserIsOnlyMember_IsUnavailable(string toUserId, bool isOwner)
    {
        var garden = await SeedGardenAsync("Min have", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ReassignMembershipAsync(garden.Id, toUserId, isOwner);

        var preview = await PreviewAsync(file);

        preview.Gardens.Should().ContainSingle().Which.Status.Should().Be(BackupGardenImportStatus.Unavailable);
    }

    [Fact]
    public async Task Preview_SoftDeletedGardenWithValidTicket_IsRestorableFromDatabaseWithTheTicketId()
    {
        var garden = await SeedGardenAsync("Min have", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        var ticket = await SoftDeleteWithTicketAsync(garden.Id);

        var preview = await PreviewAsync(file);

        var item = preview.Gardens.Should().ContainSingle().Subject;
        item.Status.Should().Be(BackupGardenImportStatus.RestorableFromDatabase);
        item.PendingRestoreId.Should().Be(ticket.Id);
    }

    [Theory]
    [InlineData("anden@example.dk", 30)]
    [InlineData(Email, -1)]
    public async Task Preview_SoftDeletedGardenWithoutValidTicketForTheUser_IsUnavailable(string ticketEmail, int expiresInDays)
    {
        var garden = await SeedGardenAsync("Min have", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await SoftDeleteWithTicketAsync(garden.Id, ticketEmail, Start.AddDays(expiresInDays));

        var preview = await PreviewAsync(file);

        var item = preview.Gardens.Should().ContainSingle().Subject;
        item.Status.Should().Be(BackupGardenImportStatus.Unavailable);
        item.PendingRestoreId.Should().BeNull();
    }

    [Fact]
    public async Task Preview_EmailNotMatchingTheFile_IsProofRejected()
    {
        var file = await CreateFileAsync();

        var preview = await PreviewAsync(file, email: "anden@example.dk");

        preview.Status.Should().Be(BackupImportPreviewStatus.ProofRejected);
        preview.Gardens.Should().BeEmpty();
    }

    [Fact]
    public async Task Preview_RecoveryCode_WorksForAnyEmailAndWrongCodeIsRejected()
    {
        await SeedGardenAsync("Min have", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();

        var ok = await PreviewAsync(file, BackupImportProof.UsingRecoveryCode(RecoveryCode), "anden@example.dk");
        var wrong = await PreviewAsync(file, BackupImportProof.UsingRecoveryCode("AAAA-BBBB-CCCC-DDDD-EEEE"));
        var blank = await PreviewAsync(file, BackupImportProof.UsingRecoveryCode(" "));

        ok.Status.Should().Be(BackupImportPreviewStatus.Ready);
        ok.Gardens.Should().ContainSingle();
        wrong.Status.Should().Be(BackupImportPreviewStatus.ProofRejected);
        blank.Status.Should().Be(BackupImportPreviewStatus.ProofRejected);
    }

    [Theory]
    [InlineData(true, BackupImportPreviewStatus.Ready)]
    [InlineData(false, BackupImportPreviewStatus.ProofRejected)]
    public async Task Preview_EmailChallenge_RequiresAVerifiedChallengeAndNeverConsumesIt(
        bool verified, BackupImportPreviewStatus expected)
    {
        var file = await CreateFileAsync();
        _challenge.IsVerifiedAsync(Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(verified));

        var preview = await PreviewAsync(file, BackupImportProof.UsingEmailChallenge(), "anden@example.dk");

        preview.Status.Should().Be(expected);
        await _challenge.DidNotReceive().ConsumeVerifiedAsync(
            Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Preview_InvalidOrTamperedFile_IsInvalidFile()
    {
        var file = await CreateFileAsync();
        var tampered = System.Text.Encoding.UTF8.GetBytes(
            System.Text.Encoding.UTF8.GetString(file).Replace(Email, "andet@example.dk"));

        (await PreviewAsync([1, 2, 3])).Status.Should().Be(BackupImportPreviewStatus.InvalidFile);
        (await PreviewAsync(tampered, BackupImportProof.UsingRecoveryCode(RecoveryCode))).Status
            .Should().Be(BackupImportPreviewStatus.InvalidFile);
    }

    // ---------- ImportGardenAsync ----------

    [Fact]
    public async Task Import_NewGarden_CreatesGardenWithOriginalIdFileValuesAndPurchasedAccess()
    {
        var garden = await SeedGardenAsync("Rosenhaven", "Beskrivelse", true, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();

        var result = await ImportAsync(file, garden.Id);

        result.GardenId.Should().Be(garden.Id);
        await using var context = new PlannerDbContext(_dbOptions);

        var imported = await context.Gardens.SingleAsync(g => g.Id == garden.Id, Ct);
        imported.Name.Should().Be("Rosenhaven");
        imported.Description.Should().Be("Beskrivelse");
        imported.Archived.Should().BeTrue();
        imported.CreatedAtUtc.Should().Be(Start.AddDays(-100));

        var membership = await context.GardenMemberships.SingleAsync(m => m.GardenId == garden.Id, Ct);
        membership.Id.Should().Be(result.MembershipId);
        membership.UserId.Should().Be(NewUserId);
        membership.IsOwner.Should().BeTrue();
        membership.Layer.Should().Be(GardenAccessLevel.HaveArkitekt);
        membership.Category.Should().Be(AccessCategory.Administrator);
        membership.JoinedAtUtc.Should().Be(Start.AddDays(-99));

        var entitlement = await context.UserEntitlements.SingleAsync(e => e.GardenId == garden.Id, Ct);
        entitlement.Id.Should().Be(result.EntitlementId);
        entitlement.UserId.Should().Be(NewUserId);
        entitlement.Layer.Should().Be(GardenAccessLevel.HaveArkitekt);
        entitlement.Category.Should().Be(AccessCategory.Administrator);
        entitlement.BillingCycle.Should().Be(BillingCycle.Annual);
        entitlement.IsTrial.Should().BeFalse();
        entitlement.ValidToUtc.Should().Be(Start.AddYears(1));
    }

    [Fact]
    public async Task Import_NeverCopiesTheEntitlementFromTheFile()
    {
        var garden = await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        await using (var seed = new PlannerDbContext(_dbOptions))
        {
            seed.UserEntitlements.Add(new UserEntitlement
            {
                GardenId = garden.Id,
                UserId = OldUserId,
                Layer = GardenAccessLevel.Planlaegger,
                Category = AccessCategory.Administrator,
                BillingCycle = BillingCycle.Perpetual,
                ExtraBedProposalsCount = 99
            });
            await seed.SaveChangesAsync(Ct);
        }

        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();

        await ImportAsync(file, garden.Id, layer: GardenAccessLevel.BedDesigner);

        await using var context = new PlannerDbContext(_dbOptions);
        var entitlement = await context.UserEntitlements.SingleAsync(e => e.GardenId == garden.Id, Ct);
        entitlement.BillingCycle.Should().Be(BillingCycle.Annual);
        entitlement.Layer.Should().Be(GardenAccessLevel.BedDesigner);
        entitlement.ExtraBedProposalsCount.Should().Be(0);
    }

    [Fact]
    public async Task Import_WritesAnAuditRowWithIdsAndOutcomeOnly()
    {
        var garden = await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();

        await ImportAsync(file, garden.Id);

        await using var context = new PlannerDbContext(_dbOptions);
        var row = await context.AuditLogs.SingleAsync(a => a.EntityName == "Garden", Ct);
        row.EntityId.Should().Be(garden.Id.ToString());
        row.UserId.Should().Be(NewUserId);
        row.OldValues.Should().BeNull();
        Prop(row.NewValues, "ImportedFromBackup").Should().Be("True");
        Prop(row.NewValues, "ReplacedDatabaseCopy").Should().Be("False");
        Prop(row.NewValues, "ImportedByUserId").Should().Be(NewUserId);
        row.NewValues.Should().NotContain(Email).And.NotContain("Rosenhaven");
    }

    [Theory]
    [InlineData(GardenAccessLevel.Planlaegger, AccessCategory.Administrator)]
    [InlineData(GardenAccessLevel.BedDesigner, AccessCategory.Editor)]
    public async Task Import_PurchaseThatDoesNotCoverTheGarden_IsRejectedAndChangesNothing(
        GardenAccessLevel layer, AccessCategory category)
    {
        var garden = await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();

        var act = () => ImportAsync(file, garden.Id, layer: layer, category: category);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*dækker*Bed Designer / Administrator*");
        await using var context = new PlannerDbContext(_dbOptions);
        (await context.Gardens.IgnoreQueryFilters().CountAsync(Ct)).Should().Be(0);
    }

    [Theory]
    [InlineData(GardenAccessLevel.BedDesigner, AccessCategory.Administrator)]
    [InlineData(GardenAccessLevel.HaveArkitekt, AccessCategory.Administrator)]
    public async Task Import_PurchaseThatCoversTheGarden_IsAccepted(GardenAccessLevel layer, AccessCategory category)
    {
        var garden = await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();

        var act = () => ImportAsync(file, garden.Id, layer: layer, category: category);

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task Import_GardenWhereUserWasOnlyMember_IsRejected()
    {
        var garden = await SeedGardenAsync("Fælles", null, false, ("andens-bruger", true), (OldUserId, false));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();

        var act = () => ImportAsync(file, garden.Id);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*var ejer*");
    }

    [Fact]
    public async Task Import_GardenNotInTheFile_IsRejected()
    {
        await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        var file = await CreateFileAsync();

        var act = () => ImportAsync(file, Guid.NewGuid());

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*findes ikke i backup-filen*");
    }

    [Fact]
    public async Task Import_ActiveGardenOwnedByTheUser_PointsToOverwrite()
    {
        var garden = await SeedGardenAsync("Min have", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ReassignMembershipAsync(garden.Id, NewUserId);

        var act = () => ImportAsync(file, garden.Id);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*overskrivning*");
    }

    [Fact]
    public async Task Import_ActiveGardenOwnedByOthers_IsRejectedWithANeutralMessage()
    {
        var garden = await SeedGardenAsync("Min have", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ReassignMembershipAsync(garden.Id, "andens-bruger");

        var act = () => ImportAsync(file, garden.Id);

        var exception = (await act.Should().ThrowAsync<InvalidOperationException>()).Which;
        exception.Message.Should().Be("Haven kan ikke gendannes fra denne backup.");
    }

    [Fact]
    public async Task Import_Twice_SecondAttemptIsRejected()
    {
        var garden = await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();
        await ImportAsync(file, garden.Id);

        var act = () => ImportAsync(file, garden.Id);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Import_SoftDeletedGardenWithValidTicket_ReplacesTheDatabaseCopyWithTheFilesValues()
    {
        var garden = await SeedGardenAsync("Backup-navn", "Backup-beskrivelse", false, (OldUserId, true));
        await SeedEntitlementAsync(garden.Id, OldUserId);
        var file = await CreateFileAsync();
        await ChangeGardenAsync(garden.Id, "DB-navn");
        await SoftDeleteWithTicketAsync(garden.Id);

        var result = await ImportAsync(file, garden.Id);

        result.GardenId.Should().Be(garden.Id);
        await using var context = new PlannerDbContext(_dbOptions);
        var imported = await context.Gardens.SingleAsync(g => g.Id == garden.Id, Ct);
        imported.IsDeleted.Should().BeFalse();
        imported.Name.Should().Be("Backup-navn");
        imported.Description.Should().Be("Backup-beskrivelse");
        (await context.PendingGardenRestores.CountAsync(Ct)).Should().Be(0);

        var memberships = await context.GardenMemberships.IgnoreQueryFilters().Where(m => m.GardenId == garden.Id).ToListAsync(Ct);
        memberships.Should().ContainSingle().Which.UserId.Should().Be(NewUserId);
        var entitlements = await context.UserEntitlements.IgnoreQueryFilters().Where(e => e.GardenId == garden.Id).ToListAsync(Ct);
        entitlements.Should().ContainSingle().Which.UserId.Should().Be(NewUserId);

        var row = await context.AuditLogs.SingleAsync(a => a.EntityName == "Garden", Ct);
        Prop(row.OldValues, "IsDeleted").Should().Be("True");
        Prop(row.NewValues, "ReplacedDatabaseCopy").Should().Be("True");
    }

    [Theory]
    [InlineData("anden@example.dk", 30)]
    [InlineData(Email, -1)]
    public async Task Import_SoftDeletedGardenWithoutValidTicket_IsRejectedAndLeavesTheCopyUntouched(
        string ticketEmail, int expiresInDays)
    {
        var garden = await SeedGardenAsync("Min have", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await SoftDeleteWithTicketAsync(garden.Id, ticketEmail, Start.AddDays(expiresInDays));

        var act = () => ImportAsync(file, garden.Id);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*kan ikke gendannes*");
        await using var context = new PlannerDbContext(_dbOptions);
        (await context.Gardens.IgnoreQueryFilters().SingleAsync(g => g.Id == garden.Id, Ct)).IsDeleted.Should().BeTrue();
        (await context.PendingGardenRestores.CountAsync(Ct)).Should().Be(1);
    }

    [Fact]
    public async Task Import_WhenThePurchaseFails_RollsBackTheReplacementOfTheDatabaseCopy()
    {
        var garden = await SeedGardenAsync("Backup-navn", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await SoftDeleteWithTicketAsync(garden.Id);

        var act = () => ImportAsync(file, garden.Id, addOns: new Dictionary<Guid, int> { [Guid.NewGuid()] = 1 });

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Tilkøb*findes ikke*");
        await using var context = new PlannerDbContext(_dbOptions);
        (await context.Gardens.IgnoreQueryFilters().SingleAsync(g => g.Id == garden.Id, Ct)).IsDeleted.Should().BeTrue();
        (await context.PendingGardenRestores.CountAsync(Ct)).Should().Be(1);
    }

    [Fact]
    public async Task Import_ProofRejected_IsRejectedAndCreatesNothing()
    {
        var garden = await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();

        var act = () => ImportAsync(file, garden.Id, email: "anden@example.dk");

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*kunne ikke bekræftes*");
        await using var context = new PlannerDbContext(_dbOptions);
        (await context.Gardens.IgnoreQueryFilters().CountAsync(Ct)).Should().Be(0);
    }

    [Fact]
    public async Task Import_TamperedFile_IsRejected()
    {
        var garden = await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();
        var tampered = System.Text.Encoding.UTF8.GetBytes(
            System.Text.Encoding.UTF8.GetString(file).Replace("Rosenhaven", "Andet navn"));

        var act = () => ImportAsync(tampered, garden.Id);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*ugyldig eller er blevet ændret*");
    }

    [Fact]
    public async Task Import_WithRecoveryCode_WorksEvenWhenTheEmailDiffers()
    {
        var garden = await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();

        var act = () => ImportAsync(
            file, garden.Id, BackupImportProof.UsingRecoveryCode(RecoveryCode), email: "anden@example.dk");

        await act.Should().NotThrowAsync();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Import_WithEmailChallenge_RequiresAVerifiedChallenge(bool verified)
    {
        var garden = await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();
        _challenge.IsVerifiedAsync(Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(verified));

        var act = () => ImportAsync(file, garden.Id, BackupImportProof.UsingEmailChallenge(), email: "anden@example.dk");

        if (verified)
        {
            await act.Should().NotThrowAsync();
        }
        else
        {
            await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*kunne ikke bekræftes*");
        }
    }

    [Fact]
    public async Task Import_WithCheckoutDraft_DeletesTheDraftTogetherWithTheImport()
    {
        var garden = await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();
        var draftId = await SeedDraftAsync();

        await ImportAsync(file, garden.Id, draftId: draftId);

        (await CountDraftsAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Import_WhenRejected_KeepsTheCheckoutDraft()
    {
        var garden = await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();
        var draftId = await SeedDraftAsync();

        var act = () => ImportAsync(
            file, garden.Id, layer: GardenAccessLevel.Planlaegger, draftId: draftId);

        await act.Should().ThrowAsync<InvalidOperationException>();
        (await CountDraftsAsync()).Should().Be(1);
    }

    [Fact]
    public async Task Import_WhenThePurchaseFailsAfterTheDraftIsDeleted_RollsTheDraftBack()
    {
        var garden = await SeedGardenAsync("Rosenhaven", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();
        var draftId = await SeedDraftAsync();

        var act = () => ImportAsync(
            file, garden.Id, addOns: new Dictionary<Guid, int> { [Guid.NewGuid()] = 1 }, draftId: draftId);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Tilkøb*findes ikke*");
        (await CountDraftsAsync()).Should().Be(1);
    }

    [Fact]
    public async Task Import_BlankUserOrEmail_Throws()
    {
        var file = await CreateFileAsync();

        var blankUser = () => _sut.ImportGardenAsync(
            new BackupGardenImportRequestDto(" ", Email, file, BackupImportProof.UsingConfirmedEmail(), Guid.NewGuid(),
                GardenAccessLevel.HaveArkitekt, AccessCategory.Administrator, BillingCycle.Annual, new Dictionary<Guid, int>()),
            Ct);
        var blankEmail = () => _sut.ImportGardenAsync(
            new BackupGardenImportRequestDto(NewUserId, " ", file, BackupImportProof.UsingConfirmedEmail(), Guid.NewGuid(),
                GardenAccessLevel.HaveArkitekt, AccessCategory.Administrator, BillingCycle.Annual, new Dictionary<Guid, int>()),
            Ct);

        await blankUser.Should().ThrowAsync<ArgumentException>();
        await blankEmail.Should().ThrowAsync<ArgumentException>();
    }

    // ---------- OverwriteGardenAsync ----------

    [Fact]
    public async Task Overwrite_OwnedActiveGarden_ReplacesNameDescriptionAndArchivedFromTheFile()
    {
        var garden = await SeedGardenAsync("Backup-navn", "Backup-beskrivelse", true, (OldUserId, true));
        var file = await CreateFileAsync();
        await ReassignMembershipAsync(garden.Id, NewUserId);
        await ChangeGardenAsync(garden.Id, "Nyt navn");

        await OverwriteAsync(file, garden.Id);

        await using var context = new PlannerDbContext(_dbOptions);
        var updated = await context.Gardens.SingleAsync(g => g.Id == garden.Id, Ct);
        updated.Name.Should().Be("Backup-navn");
        updated.Description.Should().Be("Backup-beskrivelse");
        updated.Archived.Should().BeTrue();
        updated.UpdatedAtUtc.Should().Be(Start);
    }

    [Fact]
    public async Task Overwrite_WithRecoveryCode_WorksEvenWhenTheEmailDiffers()
    {
        var garden = await SeedGardenAsync("Backup-navn", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ReassignMembershipAsync(garden.Id, NewUserId);
        await ChangeGardenAsync(garden.Id, "Nyt navn");

        await OverwriteAsync(file, garden.Id, BackupImportProof.UsingRecoveryCode(RecoveryCode), "anden@example.dk");

        await using var context = new PlannerDbContext(_dbOptions);
        (await context.Gardens.SingleAsync(g => g.Id == garden.Id, Ct)).Name.Should().Be("Backup-navn");
    }

    [Theory]
    [InlineData("andens-bruger", true)]
    [InlineData(NewUserId, false)]
    public async Task Overwrite_GardenNotOwnedByTheUser_IsRejectedAndChangesNothing(string toUserId, bool isOwner)
    {
        var garden = await SeedGardenAsync("Backup-navn", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ReassignMembershipAsync(garden.Id, toUserId, isOwner);
        await ChangeGardenAsync(garden.Id, "Nyt navn");

        var act = () => OverwriteAsync(file, garden.Id);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*kan ikke overskrives*");
        await using var context = new PlannerDbContext(_dbOptions);
        (await context.Gardens.SingleAsync(g => g.Id == garden.Id, Ct)).Name.Should().Be("Nyt navn");
    }

    [Fact]
    public async Task Overwrite_SoftDeletedOrMissingGarden_IsRejected()
    {
        var garden = await SeedGardenAsync("Backup-navn", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ReassignMembershipAsync(garden.Id, NewUserId);
        await SoftDeleteWithTicketAsync(garden.Id);

        var softDeleted = () => OverwriteAsync(file, garden.Id);
        var missing = () => OverwriteAsync(file, Guid.NewGuid());

        await softDeleted.Should().ThrowAsync<InvalidOperationException>();
        await missing.Should().ThrowAsync<InvalidOperationException>().WithMessage("*findes ikke i backup-filen*");
    }

    [Fact]
    public async Task Overwrite_ProofRejected_ChangesNothing()
    {
        var garden = await SeedGardenAsync("Backup-navn", null, false, (OldUserId, true));
        var file = await CreateFileAsync();
        await ReassignMembershipAsync(garden.Id, NewUserId);
        await ChangeGardenAsync(garden.Id, "Nyt navn");

        var act = () => OverwriteAsync(file, garden.Id, email: "anden@example.dk");

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*kunne ikke bekræftes*");
        await using var context = new PlannerDbContext(_dbOptions);
        (await context.Gardens.SingleAsync(g => g.Id == garden.Id, Ct)).Name.Should().Be("Nyt navn");
    }

    [Fact]
    public async Task Overwrite_GardenWhereUserWasOnlyMemberInTheBackup_IsRejected()
    {
        var garden = await SeedGardenAsync("Fælles", null, false, ("andens-bruger", true), (OldUserId, false));
        var file = await CreateFileAsync();
        await ForgetOldAccountAsync();
        await SeedGardenAsync("Anden have", null, false, (NewUserId, true));

        var act = () => OverwriteAsync(file, garden.Id);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*var ejer*");
    }
}