namespace MyGardenPlanner2026.Infrastructure.Services.Account;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGardenPlanner2026.Infrastructure.Data;

/// <summary>
/// Periodisk oprydning (R10.9a): sletter udløbne engangskode-udfordringer (ExpiresUtc &lt; nu) og afsendelseslog
/// ældre end throttling-vinduet (ét døgn). Mønster som GardenRestoreExpirySweepService: DateTimeOffset
/// sammenlignes i hukommelsen (SQLite), og ExecuteDelete bruges (rækkerne er transiente og ikke ISoftDelete).
/// </summary>
public sealed partial class BackupEmailChallengeSweepService(
    IDbContextFactory<PlannerDbContext> contextFactory,
    IOptionsMonitor<BackupEmailChallengeOptions> optionsMonitor,
    TimeProvider timeProvider,
    ILogger<BackupEmailChallengeSweepService> logger) : BackgroundService
{
    private static readonly TimeSpan SendRetention = TimeSpan.FromDays(1);

    [LoggerMessage(EventId = 1179, Level = LogLevel.Information, Message = "Slettede {Challenges} udløbne engangskode-udfordring(er) og {Sends} gammel(t) afsendelseslog(ger).")]
    static partial void ExpiredRowsPurged(ILogger logger, int Challenges, int Sends);

    [LoggerMessage(EventId = 1180, Level = LogLevel.Error, Message = "Fejl under oprydning af udløbne engangskode-udfordringer.")]
    static partial void SweepFailed(ILogger logger, Exception ex);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SweepOnceAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                SweepFailed(logger, ex);
            }

            var interval = TimeSpan.FromMinutes(Math.Max(1, optionsMonitor.CurrentValue.SweepIntervalMinutes));

            try
            {
                await Task.Delay(interval, timeProvider, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
        }
    }

    public async Task<(int Challenges, int Sends)> SweepOnceAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var now = timeProvider.GetUtcNow();

        var challenges = await context.BackupEmailChallenges.AsNoTracking()
            .Select(c => new { c.Id, c.ExpiresUtc })
            .ToListAsync(cancellationToken);
        var expiredChallengeIds = challenges.Where(c => c.ExpiresUtc < now).Select(c => c.Id).ToList();

        var sends = await context.BackupEmailChallengeSends.AsNoTracking()
            .Select(s => new { s.Id, s.SentAtUtc })
            .ToListAsync(cancellationToken);
        var oldSendIds = sends.Where(s => s.SentAtUtc < now - SendRetention).Select(s => s.Id).ToList();

        var deletedChallenges = expiredChallengeIds.Count == 0
            ? 0
            : await context.BackupEmailChallenges
                .Where(c => expiredChallengeIds.Contains(c.Id))
                .ExecuteDeleteAsync(cancellationToken);

        var deletedSends = oldSendIds.Count == 0
            ? 0
            : await context.BackupEmailChallengeSends
                .Where(s => oldSendIds.Contains(s.Id))
                .ExecuteDeleteAsync(cancellationToken);

        if (deletedChallenges > 0 || deletedSends > 0)
        {
            ExpiredRowsPurged(logger, deletedChallenges, deletedSends);
        }

        return (deletedChallenges, deletedSends);
    }
}