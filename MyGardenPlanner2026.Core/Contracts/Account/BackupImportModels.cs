namespace MyGardenPlanner2026.Core.Contracts.Account;

using MyGardenPlanner2026.Core.Entities.Common;

/// <summary>Hvordan brugeren dokumenterer, at han må bruge backup-filen.</summary>
public enum BackupImportProofKind
{
    /// <summary>Filens e-mail matcher brugerens BEKRÆFTEDE e-mail.</summary>
    ConfirmedEmail = 0,

    /// <summary>Gendannelseskoden (BackupRecoveryCode). E-mailbindingen ignoreres.</summary>
    RecoveryCode = 1,

    /// <summary>En bekræftet engangskode (IBackupEmailChallengeService).</summary>
    EmailChallenge = 2
}

public sealed record BackupImportProof(BackupImportProofKind Kind, string? RecoveryCode = null)
{
    public static BackupImportProof UsingConfirmedEmail() => new(BackupImportProofKind.ConfirmedEmail);

    public static BackupImportProof UsingRecoveryCode(string code) => new(BackupImportProofKind.RecoveryCode, code);

    public static BackupImportProof UsingEmailChallenge() => new(BackupImportProofKind.EmailChallenge);
}

public enum BackupImportPreviewStatus
{
    Ready = 0,

    /// <summary>Filen er ikke en gyldig, uændret backup-fil.</summary>
    InvalidFile = 1,

    /// <summary>Beviset blev afvist (forkert e-mail, kode eller ubekræftet engangskode).</summary>
    ProofRejected = 2
}

public enum BackupGardenImportStatus
{
    /// <summary>Haven findes ikke: kan gendannes i et køb (ImportGardenAsync).</summary>
    Importable = 0,

    /// <summary>
    /// Haven er soft-slettet, og brugeren har en gyldig gendannelsesbillet (PendingRestoreId). Brugeren kan vælge
    /// DB-gendannelsen eller at importere fra backup (som erstatter DB-kopien).
    /// </summary>
    RestorableFromDatabase = 1,

    /// <summary>Haven findes og brugeren er ejer: kan overskrives med filens oplysninger (OverwriteGardenAsync).</summary>
    ExistsOverwritable = 2,

    /// <summary>Brugeren var ikke ejer i backuppen.</summary>
    NotOwnedInBackup = 3,

    /// <summary>Id'et er optaget, og brugeren må ikke bruge det (tilhører andre, eller billetten mangler/er udløbet).</summary>
    Unavailable = 4
}

/// <summary>
/// En have i backup-filen med det niveau, et køb skal dække (RequiredLayer/RequiredCategory, jf.
/// GardenRestoreCoverage), og hvad brugeren kan gøre med den.
/// </summary>
public sealed record BackupImportGardenItem(
    Guid GardenId,
    string Name,
    string? Description,
    bool Archived,
    DateTimeOffset CreatedAtUtc,
    GardenAccessLevel RequiredLayer,
    AccessCategory RequiredCategory,
    BackupGardenImportStatus Status,
    Guid? PendingRestoreId);

public sealed record BackupImportPreview(BackupImportPreviewStatus Status, IReadOnlyList<BackupImportGardenItem> Gardens)
{
    public bool IsReady => Status == BackupImportPreviewStatus.Ready;
}