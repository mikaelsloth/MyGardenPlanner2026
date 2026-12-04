namespace MyGardenPlanner2026.Core.Contracts.Account;

/// <summary>
/// Engangskode i mail, som skal bekræftes, før en backup-fil med en anden e-mail end brugerens må importeres
/// (R10.9a). Koden er bundet til den bruger, der bad om den, og til filen (fingeraftryk af signaturen).
/// Forkerte forsøg tælles samlet for bruger og fil. Brugeren må kun være indlogget med en BEKRÆFTET e-mail.
/// </summary>
public interface IBackupEmailChallengeService
{
    /// <summary>
    /// Udsteder og sender en kode. <paramref name="currentEmail"/> er brugerens bekræftede e-mail.
    /// <paramref name="typedOriginalEmail"/> bruges kun ved <see cref="BackupChallengeDelivery.CurrentEmailAfterTypingOriginal"/>.
    /// En ny kode erstatter den forrige for samme bruger og fil, men nulstiller ikke antallet af forkerte forsøg.
    /// </summary>
    Task<BackupChallengeRequestResult> RequestCodeAsync(
        string userId,
        string currentEmail,
        byte[] backupFile,
        BackupChallengeDelivery delivery,
        string? typedOriginalEmail,
        CancellationToken cancellationToken = default);

    /// <summary>Kontrollerer en indtastet kode. Ved succes gælder bekræftelsen i VerifiedWindowHours.</summary>
    Task<BackupChallengeVerifyResult> VerifyCodeAsync(
        string userId, byte[] backupFile, string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// Forbruger en bekræftet kode (engangsbrug). Returnerer true, hvis en gyldig, bekræftet udfordring blev
    /// forbrugt. Kaldes af importen.
    /// </summary>
    Task<bool> ConsumeVerifiedAsync(string userId, byte[] backupFile, CancellationToken cancellationToken = default);

    /// <summary>
    /// Er der en bekræftet (men endnu ikke udløbet) kode for brugeren og filen? Forbruger ikke koden, så preview og
    /// flere gendannelser kan bruge samme bekræftelse inden for VerifiedWindowHours.
    /// </summary>
    Task<bool> IsVerifiedAsync(string userId, byte[] backupFile, CancellationToken cancellationToken = default);
}