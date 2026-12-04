namespace MyGardenPlanner2026.Infrastructure.Services.Account;

using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Contracts.Email;
using MyGardenPlanner2026.Core.Entities.Account;
using MyGardenPlanner2026.Infrastructure.Data;
using MyGardenPlanner2026.Infrastructure.Services.Email;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Standardimplementering af IBackupEmailChallengeService (R10.9a). Koden gemmes som Data Protection-token
/// (nøgleringen er persisteret og certifikatkrypteret, R10.13), ikke som hash: en 40-bit kode kunne ellers
/// brydes offline ved en databaselæk. Forkerte forsøg reserveres atomisk FØR koden kontrolleres, så grænsen
/// holder ved samtidige kald. DateTimeOffset-sammenligninger udføres i hukommelsen (SQLite-kompatibilitet).
/// E-mailadresser logges aldrig.
/// </summary>
public sealed partial class BackupEmailChallengeService(
    IDbContextFactory<PlannerDbContext> contextFactory,
    IAccountBackupService backupService,
    IUserEmailSender emailSender,
    IDataProtectionProvider dataProtectionProvider,
    IOptionsMonitor<BackupEmailChallengeOptions> optionsMonitor,
    TimeProvider timeProvider,
    ILogger<BackupEmailChallengeService> logger) : IBackupEmailChallengeService
{
    private const string ProtectorPurpose = "MyGardenPlanner.BackupEmailChallenge.v1";
    private const string PersonalDataEmailKey = "Email";

    private static readonly TimeSpan UserWindow = TimeSpan.FromHours(1);
    private static readonly TimeSpan TargetWindow = TimeSpan.FromDays(1);

    private readonly IDataProtector protector = dataProtectionProvider.CreateProtector(ProtectorPurpose);

    [LoggerMessage(EventId = 1181, Level = LogLevel.Information, Message = "Engangskode {ChallengeId} til backup blev sendt for bruger '{UserId}'.")]
    static partial void CodeSent(ILogger logger, Guid ChallengeId, string UserId);

    [LoggerMessage(EventId = 1182, Level = LogLevel.Warning, Message = "Engangskode {ChallengeId} til backup blev IKKE sendt for bruger '{UserId}': mailafsendelsen fejlede.")]
    static partial void CodeNotSent(ILogger logger, Guid ChallengeId, string UserId);

    [LoggerMessage(EventId = 1183, Level = LogLevel.Warning, Message = "Anmodning om engangskode afvist for bruger '{UserId}': for mange koder ({Scope}).")]
    static partial void CodeRequestThrottled(ILogger logger, string UserId, string Scope);

    [LoggerMessage(EventId = 1184, Level = LogLevel.Warning, Message = "Forkert engangskode for bruger '{UserId}': {FailedAttempts} forkerte forsøg i alt.")]
    static partial void WrongCodeEntered(ILogger logger, string UserId, int FailedAttempts);

    [LoggerMessage(EventId = 1185, Level = LogLevel.Information, Message = "Engangskode bekræftet for bruger '{UserId}'.")]
    static partial void CodeVerified(ILogger logger, string UserId);

    public async Task<BackupChallengeRequestResult> RequestCodeAsync(
        string userId,
        string currentEmail,
        byte[] backupFile,
        BackupChallengeDelivery delivery,
        string? typedOriginalEmail,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(currentEmail);
        ArgumentNullException.ThrowIfNull(backupFile);

        var integrity = backupService.VerifyIntegrity(backupFile);
        if (!integrity.IsValid)
        {
            return Requested(BackupChallengeRequestStatus.InvalidFile);
        }

        var (targetEmail, rejection) = ResolveTarget(integrity, backupFile, delivery, currentEmail, typedOriginalEmail);
        if (targetEmail is null)
        {
            return Requested(rejection);
        }

        var settings = optionsMonitor.CurrentValue;
        var now = timeProvider.GetUtcNow();
        var fingerprint = integrity.Fingerprint!;
        var targetHash = RestoreEmailHasher.Hash(targetEmail);

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var challenge = await context.BackupEmailChallenges.FirstOrDefaultAsync(
            c => c.RequestedByUserId == userId && c.BackupFingerprint == fingerprint, cancellationToken);

        if (challenge is not null && challenge.ExpiresUtc < now)
        {
            // Udløbet: rækken genbruges (nulstilles) i stedet for slettes, så det unikke indeks ikke rammes.
            challenge.CreatedAtUtc = now;
            challenge.FailedAttempts = 0;
            challenge.VerifiedAtUtc = null;
        }

        if (challenge is not null && challenge.FailedAttempts >= settings.MaxFailedAttempts)
        {
            return Requested(BackupChallengeRequestStatus.Locked);
        }

        var userSends = await context.BackupEmailChallengeSends.AsNoTracking()
            .Where(s => s.UserId == userId)
            .ToListAsync(cancellationToken);
        if (userSends.Count(s => s.SentAtUtc > now - UserWindow) >= settings.MaxCodesPerUserPerHour)
        {
            CodeRequestThrottled(logger, userId, "bruger");
            return Requested(BackupChallengeRequestStatus.UserThrottled);
        }

        var targetSends = await context.BackupEmailChallengeSends.AsNoTracking()
            .Where(s => s.TargetEmailHash == targetHash)
            .ToListAsync(cancellationToken);
        if (targetSends.Count(s => s.SentAtUtc > now - TargetWindow) >= settings.MaxCodesPerTargetPerDay)
        {
            CodeRequestThrottled(logger, userId, "mål-e-mail");
            return Requested(BackupChallengeRequestStatus.TargetThrottled);
        }

        var code = BackupEmailCode.Generate();
        var normalized = code.Replace("-", string.Empty);

        if (challenge is null)
        {
            challenge = new BackupEmailChallenge
            {
                RequestedByUserId = userId,
                BackupFingerprint = fingerprint,
                CreatedAtUtc = now
            };
            context.BackupEmailChallenges.Add(challenge);
        }

        challenge.CodeProtected = protector.Protect(normalized);
        challenge.LastIssuedAtUtc = now;
        challenge.ExpiresUtc = now.AddDays(settings.CodeLifetimeDays);
        challenge.VerifiedAtUtc = null;

        context.BackupEmailChallengeSends.Add(new BackupEmailChallengeSend
        {
            UserId = userId,
            TargetEmailHash = targetHash,
            SentAtUtc = now
        });

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // To samtidige første anmodninger for samme bruger og fil: den anden rammer det unikke indeks.
            CodeRequestThrottled(logger, userId, "samtidig anmodning");
            return Requested(BackupChallengeRequestStatus.UserThrottled);
        }

        var sent = await emailSender.SendAsync(
            targetEmail,
            EmailTemplates.BackupEmailCode(code, settings.CodeLifetimeDays, settings.MaxFailedAttempts),
            cancellationToken);

        if (!sent)
        {
            CodeNotSent(logger, challenge.Id, userId);
            return Requested(BackupChallengeRequestStatus.SendFailed);
        }

        CodeSent(logger, challenge.Id, userId);
        return Requested(BackupChallengeRequestStatus.Sent);
    }

    public async Task<BackupChallengeVerifyResult> VerifyCodeAsync(
        string userId, byte[] backupFile, string code, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentNullException.ThrowIfNull(backupFile);
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        var integrity = backupService.VerifyIntegrity(backupFile);
        if (!integrity.IsValid)
        {
            return Verified(BackupChallengeVerifyStatus.InvalidFile, 0);
        }

        var settings = optionsMonitor.CurrentValue;
        var now = timeProvider.GetUtcNow();
        var fingerprint = integrity.Fingerprint!;

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var challenge = await context.BackupEmailChallenges.AsNoTracking().FirstOrDefaultAsync(
            c => c.RequestedByUserId == userId && c.BackupFingerprint == fingerprint, cancellationToken);
        if (challenge is null || challenge.ExpiresUtc < now)
        {
            return Verified(BackupChallengeVerifyStatus.NoActiveCode, 0);
        }

        // Reservér et forsøg atomisk, før koden kontrolleres (samlet for bruger og fil, også ved samtidige kald).
        var reserved = await context.BackupEmailChallenges
            .Where(c => c.Id == challenge.Id && c.FailedAttempts < settings.MaxFailedAttempts)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.FailedAttempts, c => c.FailedAttempts + 1), cancellationToken);
        if (reserved == 0)
        {
            return Verified(BackupChallengeVerifyStatus.Locked, 0);
        }

        if (CodeMatches(challenge.CodeProtected, code))
        {
            // Et rigtigt svar skal ikke koste et forsøg.
            await context.BackupEmailChallenges
                .Where(c => c.Id == challenge.Id)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(c => c.FailedAttempts, c => c.FailedAttempts - 1)
                          .SetProperty(c => c.VerifiedAtUtc, (DateTimeOffset?)now),
                    cancellationToken);

            CodeVerified(logger, userId);
            return Verified(BackupChallengeVerifyStatus.Verified, await RemainingAsync(context, challenge.Id, settings, cancellationToken));
        }

        var remaining = await RemainingAsync(context, challenge.Id, settings, cancellationToken);
        WrongCodeEntered(logger, userId, settings.MaxFailedAttempts - remaining);
        return Verified(BackupChallengeVerifyStatus.InvalidCode, remaining);
    }

    public async Task<bool> ConsumeVerifiedAsync(
        string userId, byte[] backupFile, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentNullException.ThrowIfNull(backupFile);

        var integrity = backupService.VerifyIntegrity(backupFile);
        if (!integrity.IsValid)
        {
            return false;
        }

        var settings = optionsMonitor.CurrentValue;
        var now = timeProvider.GetUtcNow();
        var fingerprint = integrity.Fingerprint!;

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var challenge = await context.BackupEmailChallenges.AsNoTracking().FirstOrDefaultAsync(
            c => c.RequestedByUserId == userId && c.BackupFingerprint == fingerprint, cancellationToken);

        if (!IsStillVerified(challenge, now, settings))
        {
            return false;
        }

        // Atomisk engangsbrug: kun ét kald når at slette rækken.
        var deleted = await context.BackupEmailChallenges
            .Where(c => c.Id == challenge!.Id && c.VerifiedAtUtc != null)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 1;
    }

    public async Task<bool> IsVerifiedAsync(
    string userId, byte[] backupFile, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentNullException.ThrowIfNull(backupFile);

        var integrity = backupService.VerifyIntegrity(backupFile);
        if (!integrity.IsValid)
        {
            return false;
        }

        var fingerprint = integrity.Fingerprint!;

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var challenge = await context.BackupEmailChallenges.AsNoTracking().FirstOrDefaultAsync(
            c => c.RequestedByUserId == userId && c.BackupFingerprint == fingerprint, cancellationToken);

        return IsStillVerified(challenge, timeProvider.GetUtcNow(), optionsMonitor.CurrentValue);
    }

    private static bool IsStillVerified(
        BackupEmailChallenge? challenge, DateTimeOffset now, BackupEmailChallengeOptions settings) =>
        challenge?.VerifiedAtUtc is { } verifiedAt
        && challenge.ExpiresUtc >= now
        && verifiedAt.AddHours(settings.VerifiedWindowHours) >= now;

    private static BackupChallengeRequestResult Requested(BackupChallengeRequestStatus status) => new(status);

    private static BackupChallengeVerifyResult Verified(BackupChallengeVerifyStatus status, int remaining) =>
        new(status, remaining);

    private static async Task<int> RemainingAsync(
        PlannerDbContext context, Guid challengeId, BackupEmailChallengeOptions settings, CancellationToken cancellationToken)
    {
        var attempts = await context.BackupEmailChallenges
            .Where(c => c.Id == challengeId)
            .Select(c => c.FailedAttempts)
            .SingleAsync(cancellationToken);

        return Math.Max(0, settings.MaxFailedAttempts - attempts);
    }

    private (string? Email, BackupChallengeRequestStatus Rejection) ResolveTarget(
        AccountBackupVerification integrity,
        byte[] backupFile,
        BackupChallengeDelivery delivery,
        string currentEmail,
        string? typedOriginalEmail) => delivery switch
        {
            BackupChallengeDelivery.OriginalEmail => integrity.Payload!.PersonalData.TryGetValue(PersonalDataEmailKey, out var original)
                                && !string.IsNullOrWhiteSpace(original)
                                ? (original, BackupChallengeRequestStatus.Sent)
                                : (null, BackupChallengeRequestStatus.OriginalEmailMissing),
            BackupChallengeDelivery.CurrentEmailAfterTypingOriginal => !string.IsNullOrWhiteSpace(typedOriginalEmail)
                                && backupService.Verify(backupFile, typedOriginalEmail).IsValid
                                ? (currentEmail, BackupChallengeRequestStatus.Sent)
                                : (null, BackupChallengeRequestStatus.OriginalEmailMismatch),
            _ => throw new ArgumentOutOfRangeException(nameof(delivery), delivery, "Ukendt leveringsvalg."),
        };

    private bool CodeMatches(string protectedCode, string typedCode)
    {
        // En ugyldig kodeformat tæller som et forkert forsøg (kaldet har allerede reserveret forsøget).
        if (!BackupEmailCode.TryNormalize(typedCode, out var typed))
        {
            return false;
        }

        try
        {
            var expected = protector.Unprotect(protectedCode);
            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(typed));
        }
        catch (CryptographicException)
        {
            return false;
        }
    }
}