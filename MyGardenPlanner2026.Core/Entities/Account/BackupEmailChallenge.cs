namespace MyGardenPlanner2026.Core.Entities.Account;

/// <summary>
/// En udstedt engangskode for en bruger og en backup-fil (R10.9a). Én række pr. (RequestedByUserId, BackupFingerprint).
/// Implementerer BEVIDST ikke ISoftDelete: ligesom ReAuthFailureAttempt er det en transient tællemekanisme, som
/// fysisk ryddes (ved forbrug, af BackupEmailChallengeSweepService og ved kontosletning).
/// </summary>
public class BackupEmailChallenge
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public string RequestedByUserId { get; set; } = string.Empty;

    /// <summary>SHA-256 (hex) af filens signatur: binder koden til én bestemt fil.</summary>
    public string BackupFingerprint { get; set; } = string.Empty;

    /// <summary>Koden som Data Protection-token. Aldrig klartekst.</summary>
    public string CodeProtected { get; set; } = string.Empty;

    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset LastIssuedAtUtc { get; set; }
    public DateTimeOffset ExpiresUtc { get; set; }

    /// <summary>Forkerte forsøg i alt for bruger og fil, uanset hvor mange koder der er udstedt.</summary>
    public int FailedAttempts { get; set; }

    public DateTimeOffset? VerifiedAtUtc { get; set; }
}