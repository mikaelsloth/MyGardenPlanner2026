namespace MyGardenPlanner2026.Core.Entities.Account;

/// <summary>
/// Log over afsendte engangskoder, kun til throttling (R10.9a). Transient og fysisk ryddet (se
/// <see cref="BackupEmailChallenge"/>). Mål-e-mailen gemmes kun som hash (RestoreEmailHasher).
/// </summary>
public class BackupEmailChallengeSend
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public string UserId { get; set; } = string.Empty;
    public string TargetEmailHash { get; set; } = string.Empty;
    public DateTimeOffset SentAtUtc { get; set; }
}