namespace MyGardenPlanner2026.Infrastructure.Services.Account;

/// <summary>Grænser for engangskode ved backup-import (R10.9a), bundet fra sektionen "BackupEmailChallenge".</summary>
public sealed class BackupEmailChallengeOptions
{
    public const string SectionName = "BackupEmailChallenge";

    /// <summary>Hvor længe en udstedt kode gælder (regnet fra sidste udstedelse).</summary>
    public int CodeLifetimeDays { get; set; } = 360;

    /// <summary>Forkerte forsøg i alt for bruger og fil.</summary>
    public int MaxFailedAttempts { get; set; } = 5;

    /// <summary>Hvor længe en bekræftet kode kan forbruges af importen.</summary>
    public int VerifiedWindowHours { get; set; } = 24;

    public int MaxCodesPerUserPerHour { get; set; } = 3;
    public int MaxCodesPerTargetPerDay { get; set; } = 10;

    public int SweepIntervalMinutes { get; set; } = 60;
}