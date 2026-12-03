namespace MyGardenPlanner2026.Core.Contracts.Account;

public enum AccountBackupStatus
{
    /// <summary>Filen er ægte, uændret og hører til den angivne e-mail.</summary>
    Valid = 0,

    /// <summary>Ikke en backup-fil (ugyldig JSON, forkert format eller mangler felter).</summary>
    InvalidFormat = 1,

    /// <summary>Filens version understøttes ikke.</summary>
    UnsupportedVersion = 2,

    /// <summary>Signaturen er ugyldig: filen er ændret, eller den er ikke lavet af denne installation.</summary>
    InvalidSignature = 3,

    /// <summary>Filen er ægte, men tilhører en anden e-mail.</summary>
    EmailMismatch = 4,

    /// <summary>Filen er ægte, men gendannelseskoden er forkert eller har et ugyldigt format.</summary>
    RecoveryCodeMismatch = 5
}

/// <summary>
/// Resultat af verifikation. <see cref="Payload"/> og <see cref="Fingerprint"/> (SHA-256 hex af filens signatur)
/// er kun sat, når status er Valid.
/// </summary>
public sealed record AccountBackupVerification(
    AccountBackupStatus Status, AccountBackupPayload? Payload, string? Fingerprint = null)
{
    public bool IsValid => Status == AccountBackupStatus.Valid;
}