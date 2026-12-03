namespace MyGardenPlanner2026.Tests.Unit.Services.Account;

using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MyGardenPlanner2026.Core.Entities.Account;
using MyGardenPlanner2026.Infrastructure.Data;
using MyGardenPlanner2026.Infrastructure.Services.Account;
using NSubstitute;
using Xunit;

public sealed class BackupEmailChallengeSweepServiceTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly DbContextOptions<PlannerDbContext> _dbOptions;
    private readonly BackupEmailChallengeSweepService _sut;

    public BackupEmailChallengeSweepServiceTests()
    {
        _connection.Open();
        _dbOptions = new DbContextOptionsBuilder<PlannerDbContext>().UseSqlite(_connection).Options;

        using (var context = new PlannerDbContext(_dbOptions))
        {
            context.Database.EnsureCreated();
        }

        var monitor = Substitute.For<IOptionsMonitor<BackupEmailChallengeOptions>>();
        monitor.CurrentValue.Returns(new BackupEmailChallengeOptions());

        _sut = new BackupEmailChallengeSweepService(
            new PlannerContextFactory(_dbOptions), monitor, new MutableTimeProvider(Now),
            NullLogger<BackupEmailChallengeSweepService>.Instance);
    }

    public void Dispose() => _connection.Dispose();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static BackupEmailChallenge Challenge(string userId, DateTimeOffset expires) => new()
    {
        RequestedByUserId = userId,
        BackupFingerprint = new string('a', 64),
        CodeProtected = "token",
        CreatedAtUtc = Now.AddDays(-5),
        LastIssuedAtUtc = Now.AddDays(-5),
        ExpiresUtc = expires
    };

    private static BackupEmailChallengeSend Send(DateTimeOffset sentAt) => new()
    {
        UserId = "user-1",
        TargetEmailHash = new string('b', 64),
        SentAtUtc = sentAt
    };

    [Fact]
    public async Task SweepOnce_DeletesExpiredChallengesAndOldSends_AndKeepsFreshRows()
    {
        await using (var seed = new PlannerDbContext(_dbOptions))
        {
            seed.BackupEmailChallenges.AddRange(Challenge("expired", Now.AddMinutes(-1)), Challenge("fresh", Now.AddDays(10)));
            seed.BackupEmailChallengeSends.AddRange(Send(Now.AddHours(-25)), Send(Now.AddHours(-1)));
            await seed.SaveChangesAsync(Ct);
        }

        var (challenges, sends) = await _sut.SweepOnceAsync(Ct);

        challenges.Should().Be(1);
        sends.Should().Be(1);

        await using var context = new PlannerDbContext(_dbOptions);
        (await context.BackupEmailChallenges.Select(c => c.RequestedByUserId).ToListAsync(Ct)).Should().Equal("fresh");
        (await context.BackupEmailChallengeSends.CountAsync(Ct)).Should().Be(1);
    }

    [Fact]
    public async Task SweepOnce_WithNothingToDelete_ReturnsZero()
    {
        var (challenges, sends) = await _sut.SweepOnceAsync(Ct);

        challenges.Should().Be(0);
        sends.Should().Be(0);
    }
}