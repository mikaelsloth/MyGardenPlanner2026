namespace MyGardenPlanner2026.Core.Contracts.Account;

/// <summary>Hvortil engangskoden sendes.</summary>
public enum BackupChallengeDelivery
{
    /// <summary>(a) Til den oprindelige e-mail i filen.</summary>
    OriginalEmail = 0,

    /// <summary>(b) Brugeren indtaster den oprindelige e-mail (skal passe til filen); koden sendes til den nuværende e-mail.</summary>
    CurrentEmailAfterTypingOriginal = 1
}

public enum BackupChallengeRequestStatus
{
    Sent = 0,

    /// <summary>Filen er ikke en gyldig, uændret backup-fil (format, version eller signatur).</summary>
    InvalidFile = 1,

    /// <summary>(a) Filen indeholder ingen oprindelig e-mail.</summary>
    OriginalEmailMissing = 2,

    /// <summary>(b) Den indtastede e-mail passer ikke til filen.</summary>
    OriginalEmailMismatch = 3,

    /// <summary>For mange forkerte forsøg i alt for bruger og fil.</summary>
    Locked = 4,

    /// <summary>For mange koder anmodet af brugeren i den seneste time.</summary>
    UserThrottled = 5,

    /// <summary>For mange koder sendt til mål-e-mailen i det seneste døgn.</summary>
    TargetThrottled = 6,

    /// <summary>Koden er oprettet, men mailen kunne ikke sendes.</summary>
    SendFailed = 7
}

public sealed record BackupChallengeRequestResult(BackupChallengeRequestStatus Status)
{
    public bool IsSent => Status == BackupChallengeRequestStatus.Sent;
}

public enum BackupChallengeVerifyStatus
{
    Verified = 0,
    InvalidFile = 1,

    /// <summary>Ingen udstedt kode for bruger og fil, eller koden er udløbet.</summary>
    NoActiveCode = 2,

    InvalidCode = 3,
    Locked = 4
}

public sealed record BackupChallengeVerifyResult(BackupChallengeVerifyStatus Status, int RemainingAttempts)
{
    public bool IsVerified => Status == BackupChallengeVerifyStatus.Verified;
}