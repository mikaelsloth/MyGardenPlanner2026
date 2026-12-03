namespace MyGardenPlanner2026.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using MyGardenPlanner2026.Core.Entities.Account;

public partial class PlannerDbContext
{
    public DbSet<BackupEmailChallenge> BackupEmailChallenges => Set<BackupEmailChallenge>();
    public DbSet<BackupEmailChallengeSend> BackupEmailChallengeSends => Set<BackupEmailChallengeSend>();

    private static void ConfigureBackupEmailChallenges(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BackupEmailChallenge>(entity =>
        {
            entity.ToTable("BackupEmailChallenges");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RequestedByUserId).IsRequired().HasMaxLength(450);
            entity.Property(e => e.BackupFingerprint).IsRequired().HasMaxLength(64);
            entity.Property(e => e.CodeProtected).IsRequired().HasMaxLength(1000);
            entity.HasIndex(e => new { e.RequestedByUserId, e.BackupFingerprint }).IsUnique();
            entity.HasIndex(e => e.ExpiresUtc);
        });

        modelBuilder.Entity<BackupEmailChallengeSend>(entity =>
        {
            entity.ToTable("BackupEmailChallengeSends");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.UserId).IsRequired().HasMaxLength(450);
            entity.Property(e => e.TargetEmailHash).IsRequired().HasMaxLength(64);
            entity.HasIndex(e => new { e.UserId, e.SentAtUtc });
            entity.HasIndex(e => new { e.TargetEmailHash, e.SentAtUtc });
        });
    }
}