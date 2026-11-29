namespace MyGardenPlanner2026.Infrastructure.Services.Account;

using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Contracts.Email;
using MyGardenPlanner2026.Infrastructure.Services.Email;

/// <summary>
/// Standardimplementering af IOwnershipTransferNotifier via IUserEmailSender (R10.7). Mailens
/// modtagere og indhold bestemmes af kalderen; e-mailadresser logges aldrig.
/// </summary>
public sealed partial class OwnershipTransferNotifier(
    IUserEmailSender emailSender, ILogger<OwnershipTransferNotifier> logger) : IOwnershipTransferNotifier
{
    [LoggerMessage(EventId = 1177, Level = LogLevel.Information, Message = "Ownership notification for garden '{GardenId}' sent to user '{UserId}'.")]
    static partial void NotificationSent(ILogger logger, Guid GardenId, string UserId);

    [LoggerMessage(EventId = 1178, Level = LogLevel.Warning, Message = "Ownership notification for garden '{GardenId}' was NOT sent to user '{UserId}'.")]
    static partial void NotificationNotSent(ILogger logger, Guid GardenId, string UserId);

    public async Task NotifyAsync(
        IReadOnlyList<OwnershipTransferNotice> notices, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(notices);

        foreach (var notice in notices)
        {
            var content = EmailTemplates.OwnershipTransferred(notice.GardenName, notice.FormerOwnerEmail);

            if (await emailSender.SendAsync(notice.RecipientEmail, content, cancellationToken))
            {
                NotificationSent(logger, notice.GardenId, notice.RecipientUserId);
            }
            else
            {
                NotificationNotSent(logger, notice.GardenId, notice.RecipientUserId);
            }
        }
    }
}