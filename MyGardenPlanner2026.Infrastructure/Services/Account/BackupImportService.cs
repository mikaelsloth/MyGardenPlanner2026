namespace MyGardenPlanner2026.Infrastructure.Services.Account;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Contracts.Common;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Core.Entities.Gardens;
using MyGardenPlanner2026.Infrastructure.Data;
using MyGardenPlanner2026.Infrastructure.Services.Onboarding;

/// <summary>
/// Standardimplementering af IBackupImportService (R10.12). Filen verificeres via IAccountBackupService, og
/// beviset er filens e-mail, gendannelseskoden eller en bekræftet engangskode. Gendannelsen foregår i én
/// transaktion; en soft-slettet haves DB-kopi erstattes kun, hvis brugeren har en gyldig gendannelsesbillet
/// (samme e-mail-hash som ved gendannelse fra databasen). ExecuteDelete går uden om interceptors, så ændringen
/// dokumenteres eksplicit i AuditLogs (R10.4, se GardenLifecycleAudit); værdierne indeholder kun id'er og udfald.
/// Entitlement oprettes som ved et almindeligt køb (OnboardingService.ComputeValidTo/ApplyAddOnQuantitiesAsync).
/// </summary>
public sealed partial class BackupImportService(
    IDbContextFactory<PlannerDbContext> contextFactory,
    IAccountBackupService backupService,
    IBackupEmailChallengeService challengeService,
    TimeProvider timeProvider,
    ILogger<BackupImportService> logger,
    ICurrentUserAccessor? currentUser = null) : IBackupImportService
{
    [LoggerMessage(EventId = 1186, Level = LogLevel.Information, Message = "Have '{GardenId}' importeret fra backup for bruger '{UserId}' (Layer={Layer}, Category={Category}, ErstattetDbKopi={ReplacedDatabaseCopy}).")]
    static partial void GardenImportedFromBackup(ILogger logger, Guid GardenId, string UserId, GardenAccessLevel Layer, AccessCategory Category, bool ReplacedDatabaseCopy);

    [LoggerMessage(EventId = 1187, Level = LogLevel.Information, Message = "Have '{GardenId}' overskrevet fra backup for bruger '{UserId}'.")]
    static partial void GardenOverwrittenFromBackup(ILogger logger, Guid GardenId, string UserId);

    [LoggerMessage(EventId = 1188, Level = LogLevel.Information, Message = "Import af have '{GardenId}' afvist for bruger '{UserId}': {Reason}.")]
    static partial void ImportRejected(ILogger logger, Guid GardenId, string UserId, string Reason);

    [LoggerMessage(EventId = 1189, Level = LogLevel.Warning, Message = "Import afvist for bruger '{UserId}': backup-filens bevis (e-mail, gendannelseskode eller engangskode) blev afvist.")]
    static partial void ImportProofRejected(ILogger logger, string UserId);

    public async Task<BackupImportPreview> PreviewAsync(
        string userId, string email, byte[] backupFile, BackupImportProof proof,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentNullException.ThrowIfNull(backupFile);
        ArgumentNullException.ThrowIfNull(proof);

        var (payload, failure) = await VerifyProofAsync(userId, email, backupFile, proof, cancellationToken);
        if (payload is null)
        {
            return new BackupImportPreview(failure, []);
        }

        var gardenIds = payload.Gardens.Select(g => g.GardenId).ToList();
        if (gardenIds.Count == 0)
        {
            return new BackupImportPreview(BackupImportPreviewStatus.Ready, []);
        }

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var now = timeProvider.GetUtcNow();
        var emailHash = RestoreEmailHasher.Hash(email);

        var existing = (await context.Gardens.IgnoreQueryFilters().AsNoTracking()
            .Where(g => gardenIds.Contains(g.Id))
            .ToListAsync(cancellationToken))
            .ToDictionary(g => g.Id);

        // Query-filteret udelader soft-slettede medlemskaber: kun brugerens aktive ejerskaber tæller.
        var ownedGardenIds = (await context.GardenMemberships.AsNoTracking()
            .Where(m => m.UserId == userId && m.IsOwner && gardenIds.Contains(m.GardenId))
            .Select(m => m.GardenId)
            .ToListAsync(cancellationToken))
            .ToHashSet();

        // Tidsvindue-filtrering i hukommelsen (DateTimeOffset-sammenligning kan ikke oversættes på SQLite).
        var tickets = (await context.PendingGardenRestores.AsNoTracking()
            .Where(p => p.OwnerEmailHash == emailHash && gardenIds.Contains(p.GardenId))
            .ToListAsync(cancellationToken))
            .Where(p => p.ExpiresUtc >= now)
            .ToDictionary(p => p.GardenId);

        var items = payload.Gardens
            .Select(file =>
            {
                existing.TryGetValue(file.GardenId, out var garden);
                tickets.TryGetValue(file.GardenId, out var ticket);
                var status = Classify(file, garden, ownedGardenIds.Contains(file.GardenId), ticket is not null);

                return new BackupImportGardenItem(
                    file.GardenId, file.Name, file.Description, file.Archived, file.CreatedAtUtc,
                    file.Layer, file.Category, status,
                    status == BackupGardenImportStatus.RestorableFromDatabase ? ticket?.Id : null);
            })
            .OrderBy(i => i.Name, StringComparer.CurrentCulture)
            .ToList();

        return new BackupImportPreview(BackupImportPreviewStatus.Ready, items);
    }

    public async Task<PaidGardenProvisionResultDto> ImportGardenAsync(
        BackupGardenImportRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.UserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Email);
        ArgumentNullException.ThrowIfNull(request.BackupFile);
        ArgumentNullException.ThrowIfNull(request.Proof);

        var item = await RequireOwnedGardenInBackupAsync(
            request.UserId, request.Email, request.BackupFile, request.Proof, request.GardenId, cancellationToken);

        if (!GardenRestoreCoverage.Covers(request.Layer, request.Category, item.Layer, item.Category))
        {
            ImportRejected(logger, request.GardenId, request.UserId, "det valgte niveau dækker ikke havens tidligere niveau");
            throw new InvalidOperationException(
                $"Den valgte adgang dækker ikke haven. Vælg mindst {item.Layer.ToDisplayName()} / {item.Category.ToDisplayName()}.");
        }

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        var now = timeProvider.GetUtcNow();

        var replacedDatabaseCopy = await ReplaceDatabaseCopyIfAnyAsync(context, request, now, cancellationToken);

        var garden = new Garden
        {
            Id = item.GardenId,
            Name = item.Name,
            Description = item.Description,
            Archived = item.Archived,
            CreatedAtUtc = item.CreatedAtUtc
        };
        var membership = new GardenMembership
        {
            GardenId = garden.Id,
            UserId = request.UserId,
            IsOwner = true,
            Layer = request.Layer,
            Category = request.Category,
            JoinedAtUtc = item.JoinedAtUtc
        };
        var entitlement = new UserEntitlement
        {
            UserId = request.UserId,
            GardenId = garden.Id,
            Layer = request.Layer,
            Category = request.Category,
            BillingCycle = request.BillingCycle,
            IsTrial = false,
            ValidToUtc = OnboardingService.ComputeValidTo(request.BillingCycle, now)
        };

        await OnboardingService.ApplyAddOnQuantitiesAsync(context, entitlement, request.AddOnQuantities, cancellationToken);

        await context.Gardens.AddAsync(garden, CancellationToken.None);
        await context.GardenMemberships.AddAsync(membership, CancellationToken.None);
        await context.UserEntitlements.AddAsync(entitlement, CancellationToken.None);

        if (request.CheckoutDraftId is { } draftId)
        {
            // Samme transaktion som gendannelsen: afvises købet, bevares kladden.
            await context.CheckoutDrafts.Where(d => d.Id == draftId).ExecuteDeleteAsync(cancellationToken);
        }

        var current = currentUser?.GetCurrent();
        var actor = current is { UserId: not null }
            ? current
            : new CurrentUserInfo(request.UserId, request.Email, current?.IpAddress);

        context.AuditLogs.Add(GardenLifecycleAudit.Entry(
            actor, now, AuditAction.Update, GardenLifecycleAudit.GardenEntity, garden.Id.ToString(),
            replacedDatabaseCopy ? new { IsDeleted = true } : null,
            new
            {
                ImportedFromBackup = true,
                ReplacedDatabaseCopy = replacedDatabaseCopy,
                ImportedByUserId = request.UserId,
                request.Layer,
                request.Category
            }));

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        GardenImportedFromBackup(logger, garden.Id, request.UserId, request.Layer, request.Category, replacedDatabaseCopy);

        return new PaidGardenProvisionResultDto(garden.Id, membership.Id, entitlement.Id);
    }

    public async Task OverwriteGardenAsync(
        BackupGardenOverwriteRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.UserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Email);
        ArgumentNullException.ThrowIfNull(request.BackupFile);
        ArgumentNullException.ThrowIfNull(request.Proof);

        var item = await RequireOwnedGardenInBackupAsync(
            request.UserId, request.Email, request.BackupFile, request.Proof, request.GardenId, cancellationToken);

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        // Query-filteret udelader soft-slettede haver.
        var garden = await context.Gardens.SingleOrDefaultAsync(g => g.Id == request.GardenId, cancellationToken);
        var isOwner = garden is not null && await context.GardenMemberships.AnyAsync(
            m => m.GardenId == request.GardenId && m.UserId == request.UserId && m.IsOwner, cancellationToken);

        if (garden is null || !isOwner)
        {
            ImportRejected(logger, request.GardenId, request.UserId, "haven er ikke aktiv eller ejes ikke af brugeren");
            throw new InvalidOperationException("Haven kan ikke overskrives.");
        }

        garden.Name = item.Name;
        garden.Description = item.Description;
        garden.Archived = item.Archived;
        garden.UpdatedAtUtc = timeProvider.GetUtcNow();

        await context.SaveChangesAsync(cancellationToken);

        GardenOverwrittenFromBackup(logger, garden.Id, request.UserId);
    }

    private static BackupGardenImportStatus Classify(
        AccountBackupGarden file, Garden? existing, bool isCurrentOwner, bool hasValidTicket) => !file.IsOwner
            ? BackupGardenImportStatus.NotOwnedInBackup
            : existing is null
            ? BackupGardenImportStatus.Importable
            : existing.IsDeleted
            ? hasValidTicket ? BackupGardenImportStatus.RestorableFromDatabase : BackupGardenImportStatus.Unavailable
            : isCurrentOwner ? BackupGardenImportStatus.ExistsOverwritable : BackupGardenImportStatus.Unavailable;

    /// <summary>
    /// Er haven soft-slettet og har brugeren en gyldig gendannelsesbillet, slettes DB-kopien fysisk (cascade fjerner
    /// medlemskaber, entitlements, invitationer og billetten), så haven kan oprettes igen med filens data. Eksisterer
    /// haven på anden måde, afvises importen uden at afsløre, hvem der ejer den.
    /// </summary>
    private async Task<bool> ReplaceDatabaseCopyIfAnyAsync(
        PlannerDbContext context, BackupGardenImportRequestDto request, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var existing = await context.Gardens.IgnoreQueryFilters().AsNoTracking()
            .SingleOrDefaultAsync(g => g.Id == request.GardenId, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        if (!existing.IsDeleted)
        {
            var isMember = await context.GardenMemberships.AnyAsync(
                m => m.GardenId == request.GardenId && m.UserId == request.UserId && m.IsOwner, cancellationToken);

            ImportRejected(logger, request.GardenId, request.UserId, "haven findes allerede");
            throw new InvalidOperationException(isMember
                ? "Haven findes allerede på din konto. Brug overskrivning for at erstatte dens oplysninger."
                : "Haven kan ikke gendannes fra denne backup.");
        }

        var emailHash = RestoreEmailHasher.Hash(request.Email);
        var ticket = await context.PendingGardenRestores.AsNoTracking()
            .SingleOrDefaultAsync(p => p.GardenId == request.GardenId && p.OwnerEmailHash == emailHash, cancellationToken);

        if (ticket is null || ticket.ExpiresUtc < now)
        {
            ImportRejected(logger, request.GardenId, request.UserId, "id'et er optaget af en slettet have uden gyldig gendannelse");
            throw new InvalidOperationException("Haven kan ikke gendannes fra denne backup.");
        }

        await context.Gardens.IgnoreQueryFilters()
            .Where(g => g.Id == request.GardenId && g.IsDeleted)
            .ExecuteDeleteAsync(cancellationToken);

        return true;
    }

    private async Task<AccountBackupGarden> RequireOwnedGardenInBackupAsync(
        string userId, string email, byte[] backupFile, BackupImportProof proof, Guid gardenId,
        CancellationToken cancellationToken)
    {
        var (payload, failure) = await VerifyProofAsync(userId, email, backupFile, proof, cancellationToken);
        if (payload is null)
        {
            if (failure == BackupImportPreviewStatus.InvalidFile)
            {
                ImportRejected(logger, gardenId, userId, "backup-filen er ugyldig");
                throw new InvalidOperationException("Backup-filen er ugyldig eller er blevet ændret.");
            }

            ImportProofRejected(logger, userId);
            throw new InvalidOperationException(
                "Backup-filen kunne ikke bekræftes. Kontrollér e-mail, gendannelseskode eller engangskode.");
        }

        var item = payload.Gardens.FirstOrDefault(g => g.GardenId == gardenId);
        if (item is null)
        {
            ImportRejected(logger, gardenId, userId, "haven findes ikke i backup-filen");
            throw new InvalidOperationException("Haven findes ikke i backup-filen.");
        }

        if (!item.IsOwner)
        {
            ImportRejected(logger, gardenId, userId, "brugeren var ikke ejer i backuppen");
            throw new InvalidOperationException("Kun haver, hvor du var ejer, kan gendannes fra en backup.");
        }

        return item;
    }

    private async Task<(AccountBackupPayload? Payload, BackupImportPreviewStatus Failure)> VerifyProofAsync(
        string userId, string email, byte[] backupFile, BackupImportProof proof, CancellationToken cancellationToken)
    {
        switch (proof.Kind)
        {
            case BackupImportProofKind.ConfirmedEmail:
                return Map(backupService.Verify(backupFile, email));

            case BackupImportProofKind.RecoveryCode:
                return string.IsNullOrWhiteSpace(proof.RecoveryCode)
                    ? (null, BackupImportPreviewStatus.ProofRejected)
                    : Map(backupService.VerifyWithRecoveryCode(backupFile, proof.RecoveryCode));

            case BackupImportProofKind.EmailChallenge:
                var integrity = backupService.VerifyIntegrity(backupFile);
                if (!integrity.IsValid)
                {
                    return (null, BackupImportPreviewStatus.InvalidFile);
                }

                return await challengeService.IsVerifiedAsync(userId, backupFile, cancellationToken)
                    ? (integrity.Payload, BackupImportPreviewStatus.Ready)
                    : (null, BackupImportPreviewStatus.ProofRejected);

            default:
                throw new ArgumentOutOfRangeException(nameof(proof), proof.Kind, "Ukendt bevistype.");
        }
    }

    private static (AccountBackupPayload? Payload, BackupImportPreviewStatus Failure) Map(AccountBackupVerification result) =>
        result.Status switch
        {
            AccountBackupStatus.Valid => (result.Payload, BackupImportPreviewStatus.Ready),
            AccountBackupStatus.EmailMismatch or AccountBackupStatus.RecoveryCodeMismatch =>
                (null, BackupImportPreviewStatus.ProofRejected),
            _ => (null, BackupImportPreviewStatus.InvalidFile)
        };
}