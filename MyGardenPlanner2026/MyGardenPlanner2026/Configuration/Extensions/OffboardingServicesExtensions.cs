namespace MyGardenPlanner2026.Configuration.Extensions;

using Microsoft.Extensions.DependencyInjection.Extensions;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Infrastructure.Services.Account;

public static class OffboardingServicesExtensions
{
    public static IServiceCollection AddUserDeletionServices(this IServiceCollection services)
    {
        services.AddOptions<GardenRestoreOptions>()
            .BindConfiguration(GardenRestoreOptions.SectionName)
            .Validate(
                o => o.RetentionDays is >= 1 and <= 365,
                "GardenRestore:RetentionDays skal være mellem 1 og 365.")
            .Validate(
                o => o.SweepIntervalMinutes is >= 1 and <= 1440,
                "GardenRestore:SweepIntervalMinutes skal være mellem 1 og 1440.")
            .ValidateOnStart();

        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<IAccountDeletionService, AccountDeletionService>();
        services.AddSingleton<IOwnershipTransferNotifier, OwnershipTransferNotifier>();
        services.AddScoped<IAdminSoftDeleteActorScrubber, AdminSoftDeleteActorScrubber>();
        services.AddScoped<IGardenRestoreService, GardenRestoreService>();
        services.AddScoped<IAccountBackupService, AccountBackupService>();
        services.AddOptions<BackupEmailChallengeOptions>()
            .BindConfiguration(BackupEmailChallengeOptions.SectionName)
            .Validate(o => o.CodeLifetimeDays is >= 1 and <= 720, "BackupEmailChallenge:CodeLifetimeDays skal være mellem 1 og 720.")
            .Validate(o => o.MaxFailedAttempts is >= 1 and <= 20, "BackupEmailChallenge:MaxFailedAttempts skal være mellem 1 og 20.")
            .Validate(o => o.VerifiedWindowHours is >= 1 and <= 168, "BackupEmailChallenge:VerifiedWindowHours skal være mellem 1 og 168.")
            .Validate(o => o.MaxCodesPerUserPerHour is >= 1 and <= 100, "BackupEmailChallenge:MaxCodesPerUserPerHour skal være mellem 1 og 100.")
            .Validate(o => o.MaxCodesPerTargetPerDay is >= 1 and <= 1000, "BackupEmailChallenge:MaxCodesPerTargetPerDay skal være mellem 1 og 1000.")
            .Validate(o => o.SweepIntervalMinutes is >= 1 and <= 1440, "BackupEmailChallenge:SweepIntervalMinutes skal være mellem 1 og 1440.")
            .ValidateOnStart();
        services.AddScoped<IBackupEmailChallengeService, BackupEmailChallengeService>();
        services.AddScoped<IBackupImportService, BackupImportService>();
        services.AddHostedService<BackupEmailChallengeSweepService>();
        services.AddHostedService<GardenRestoreExpirySweepService>();
        return services;
    }
}