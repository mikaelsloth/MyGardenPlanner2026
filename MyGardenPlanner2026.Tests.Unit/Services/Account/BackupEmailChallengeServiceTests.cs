namespace MyGardenPlanner2026.Tests.Unit.Services.Account;

using FluentAssertions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Contracts.Email;
using MyGardenPlanner2026.Infrastructure.Data;
using MyGardenPlanner2026.Infrastructure.Services.Account;
using NSubstitute;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

public sealed partial class BackupEmailChallengeServiceTests : IDisposable
{
    private const string UserId = "user-1";
    private const string CurrentEmail = "ny@example.dk";
    private const string OriginalEmail = "gammel@example.dk";
    private const string WrongCode = "AAAA-AAAA";
    private const string MailSubject = "Din engangskode til MyGardenPlanner-backup";

    private static readonly DateTimeOffset Start = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly DbContextOptions<PlannerDbContext> _dbOptions;
    private readonly EphemeralDataProtectionProvider _protection = new();
    private readonly MutableTimeProvider _time = new(Start);
    private readonly BackupEmailChallengeOptions _settings = new();
    private readonly List<(string To, EmailContent Content)> _sent = [];
    private readonly AccountBackupService _backup;
    private readonly BackupEmailChallengeService _sut;
    private bool _sendSucceeds = true;

    public BackupEmailChallengeServiceTests()
    {
        _connection.Open();
        _dbOptions = new DbContextOptionsBuilder<PlannerDbContext>().UseSqlite(_connection).Options;

        using (var context = new PlannerDbContext(_dbOptions))
        {
            context.Database.EnsureCreated();
        }

        var emailSender = Substitute.For<IUserEmailSender>();
        emailSender.SendAsync(Arg.Any<string>(), Arg.Any<EmailContent>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                _sent.Add((call.ArgAt<string>(0), call.ArgAt<EmailContent>(1)));
                return Task.FromResult(_sendSucceeds);
            });

        var factory = new PlannerContextFactory(_dbOptions);
        _backup = new AccountBackupService(factory, _protection, _time);

        var monitor = Substitute.For<IOptionsMonitor<BackupEmailChallengeOptions>>();
        monitor.CurrentValue.Returns(_settings);

        _sut = new BackupEmailChallengeService(
            factory, _backup, emailSender, _protection, monitor, _time,
            NullLogger<BackupEmailChallengeService>.Instance);
    }

    public void Dispose() => _connection.Dispose();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string HashOf(string value) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    private Task<byte[]> CreateFileAsync(string? originalEmail = OriginalEmail)
    {
        var personalData = originalEmail is null
            ? new Dictionary<string, string> { ["PhoneNumber"] = "12345678" }
            : new Dictionary<string, string> { ["Email"] = originalEmail };

        return _backup.CreateAsync(
            "original-user", originalEmail ?? "uden@example.dk", personalData, "K7QD-4M2X-WH3P-2RTA-5NBE", Ct);
    }

    private Task<BackupChallengeRequestResult> RequestAsync(
        byte[] file,
        BackupChallengeDelivery delivery = BackupChallengeDelivery.OriginalEmail,
        string? typedOriginalEmail = null,
        string userId = UserId) =>
        _sut.RequestCodeAsync(userId, CurrentEmail, file, delivery, typedOriginalEmail, Ct);

    private Task<BackupChallengeVerifyResult> VerifyAsync(byte[] file, string code, string userId = UserId) =>
        _sut.VerifyCodeAsync(userId, file, code, Ct);

    private string LastCode() =>
        MyRegex.Match(_sent[^1].Content.HtmlBody).Value;

    private async Task<string> IssueCodeAsync(byte[] file, string userId = UserId)
    {
        (await RequestAsync(file, userId: userId)).Status.Should().Be(BackupChallengeRequestStatus.Sent);
        return LastCode();
    }

    // ---------- RequestCodeAsync ----------

    [Fact]
    public async Task RequestCode_OriginalEmail_SendsCodeToTheEmailInTheFile()
    {
        var file = await CreateFileAsync();

        var result = await RequestAsync(file);

        result.Status.Should().Be(BackupChallengeRequestStatus.Sent);
        _sent.Should().ContainSingle();
        _sent[0].To.Should().Be(OriginalEmail);
        _sent[0].Content.Subject.Should().Be(MailSubject);
        LastCode().Should().MatchRegex("^[A-Z2-7]{4}-[A-Z2-7]{4}$");
    }

    [Theory]
    [InlineData("gammel@example.dk")]
    [InlineData("  Gammel@Example.DK ")]
    public async Task RequestCode_TypedOriginalEmail_SendsCodeToTheCurrentEmail(string typed)
    {
        var file = await CreateFileAsync();

        var result = await RequestAsync(file, BackupChallengeDelivery.CurrentEmailAfterTypingOriginal, typed);

        result.Status.Should().Be(BackupChallengeRequestStatus.Sent);
        _sent.Should().ContainSingle().Which.To.Should().Be(CurrentEmail);
    }

    [Theory]
    [InlineData("andet@example.dk")]
    [InlineData("")]
    [InlineData(null)]
    public async Task RequestCode_TypedOriginalEmail_WrongOrBlank_ReturnsMismatchAndSendsNothing(string? typed)
    {
        var file = await CreateFileAsync();

        var result = await RequestAsync(file, BackupChallengeDelivery.CurrentEmailAfterTypingOriginal, typed);

        result.Status.Should().Be(BackupChallengeRequestStatus.OriginalEmailMismatch);
        _sent.Should().BeEmpty();
    }

    [Fact]
    public async Task RequestCode_OriginalEmail_FileWithoutEmail_ReturnsOriginalEmailMissing()
    {
        var file = await CreateFileAsync(originalEmail: null);

        var result = await RequestAsync(file);

        result.Status.Should().Be(BackupChallengeRequestStatus.OriginalEmailMissing);
        _sent.Should().BeEmpty();
    }

    [Fact]
    public async Task RequestCode_InvalidOrTamperedFile_ReturnsInvalidFile()
    {
        var file = await CreateFileAsync();
        var tampered = Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(file).Replace(OriginalEmail, "andet@example.dk"));

        (await RequestAsync([1, 2, 3])).Status.Should().Be(BackupChallengeRequestStatus.InvalidFile);
        (await RequestAsync(tampered)).Status.Should().Be(BackupChallengeRequestStatus.InvalidFile);
        _sent.Should().BeEmpty();
    }

    [Fact]
    public async Task RequestCode_UserThrottle_AllowsThreePerHour()
    {
        var file = await CreateFileAsync();

        for (var i = 0; i < 3; i++)
        {
            (await RequestAsync(file)).Status.Should().Be(BackupChallengeRequestStatus.Sent);
        }

        (await RequestAsync(file)).Status.Should().Be(BackupChallengeRequestStatus.UserThrottled);
        _sent.Should().HaveCount(3);

        _time.Advance(TimeSpan.FromMinutes(61));

        (await RequestAsync(file)).Status.Should().Be(BackupChallengeRequestStatus.Sent);
    }

    [Fact]
    public async Task RequestCode_TargetThrottle_AllowsTenPerDayAcrossUsers()
    {
        var file = await CreateFileAsync();

        for (var i = 0; i < 10; i++)
        {
            (await RequestAsync(file, userId: $"user-{i}")).Status.Should().Be(BackupChallengeRequestStatus.Sent);
        }

        (await RequestAsync(file, userId: "user-extra")).Status.Should().Be(BackupChallengeRequestStatus.TargetThrottled);

        _time.Advance(TimeSpan.FromHours(25));

        (await RequestAsync(file, userId: "user-extra")).Status.Should().Be(BackupChallengeRequestStatus.Sent);
    }

    [Fact]
    public async Task RequestCode_NewCode_ReplacesThePreviousOne()
    {
        var file = await CreateFileAsync();
        var first = await IssueCodeAsync(file);
        var second = await IssueCodeAsync(file);

        first.Should().NotBe(second);
        (await VerifyAsync(file, first)).Status.Should().Be(BackupChallengeVerifyStatus.InvalidCode);
        (await VerifyAsync(file, second)).Status.Should().Be(BackupChallengeVerifyStatus.Verified);
    }

    [Fact]
    public async Task RequestCode_AfterFiveWrongAttempts_ReturnsLocked()
    {
        var file = await CreateFileAsync();
        await IssueCodeAsync(file);
        for (var i = 0; i < 5; i++)
        {
            await VerifyAsync(file, WrongCode);
        }

        (await RequestAsync(file)).Status.Should().Be(BackupChallengeRequestStatus.Locked);
    }

    [Fact]
    public async Task RequestCode_WhenTheMailCannotBeSent_ReturnsSendFailed()
    {
        var file = await CreateFileAsync();
        _sendSucceeds = false;

        (await RequestAsync(file)).Status.Should().Be(BackupChallengeRequestStatus.SendFailed);
    }

    [Fact]
    public async Task RequestCode_AfterTheChallengeExpired_StartsOverWithClearedAttempts()
    {
        var file = await CreateFileAsync();
        await IssueCodeAsync(file);
        for (var i = 0; i < 5; i++)
        {
            await VerifyAsync(file, WrongCode);
        }

        _time.Advance(TimeSpan.FromDays(361));

        var code = await IssueCodeAsync(file);
        var result = await VerifyAsync(file, code);
        result.Status.Should().Be(BackupChallengeVerifyStatus.Verified);
        result.RemainingAttempts.Should().Be(5);
    }

    [Fact]
    public async Task RequestCode_StoresOnlyProtectedCodeAndHashedTarget()
    {
        var file = await CreateFileAsync();
        var code = await IssueCodeAsync(file);

        await using var context = new PlannerDbContext(_dbOptions);
        var challenge = await context.BackupEmailChallenges.SingleAsync(Ct);
        challenge.RequestedByUserId.Should().Be(UserId);
        challenge.BackupFingerprint.Should().MatchRegex("^[0-9a-f]{64}$");
        challenge.CodeProtected.Should().NotContain(code).And.NotContain(code.Replace("-", string.Empty));
        challenge.ExpiresUtc.Should().Be(Start.AddDays(360));

        var send = await context.BackupEmailChallengeSends.SingleAsync(Ct);
        send.TargetEmailHash.Should().Be(HashOf(OriginalEmail));
    }

    // ---------- VerifyCodeAsync ----------

    [Fact]
    public async Task VerifyCode_CorrectCode_IsVerifiedWithAllAttemptsLeft()
    {
        var file = await CreateFileAsync();
        var code = await IssueCodeAsync(file);

        var result = await VerifyAsync(file, code);

        result.Status.Should().Be(BackupChallengeVerifyStatus.Verified);
        result.RemainingAttempts.Should().Be(5);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task VerifyCode_CodeFormattingIsIrrelevant(bool lowerCaseWithoutDash)
    {
        var file = await CreateFileAsync();
        var code = await IssueCodeAsync(file);
        var typed = lowerCaseWithoutDash ? code.Replace("-", string.Empty).ToLowerInvariant() : $" {code} ";

        (await VerifyAsync(file, typed)).Status.Should().Be(BackupChallengeVerifyStatus.Verified);
    }

    [Fact]
    public async Task VerifyCode_WrongCodes_CountDownAndLockAfterFive()
    {
        var file = await CreateFileAsync();
        var code = await IssueCodeAsync(file);

        for (var remaining = 4; remaining >= 0; remaining--)
        {
            var wrong = await VerifyAsync(file, WrongCode);
            wrong.Status.Should().Be(BackupChallengeVerifyStatus.InvalidCode);
            wrong.RemainingAttempts.Should().Be(remaining);
        }

        var locked = await VerifyAsync(file, code);
        locked.Status.Should().Be(BackupChallengeVerifyStatus.Locked);
        locked.RemainingAttempts.Should().Be(0);
    }

    [Fact]
    public async Task VerifyCode_AttemptsAreCumulativeAcrossNewCodes()
    {
        var file = await CreateFileAsync();
        await IssueCodeAsync(file);
        await VerifyAsync(file, WrongCode);
        await VerifyAsync(file, WrongCode);

        var newCode = await IssueCodeAsync(file);
        for (var i = 0; i < 3; i++)
        {
            await VerifyAsync(file, WrongCode);
        }

        (await VerifyAsync(file, newCode)).Status.Should().Be(BackupChallengeVerifyStatus.Locked);
    }

    [Fact]
    public async Task VerifyCode_SuccessDoesNotCostAnAttemptOrClearEarlierFailures()
    {
        var file = await CreateFileAsync();
        var code = await IssueCodeAsync(file);
        await VerifyAsync(file, WrongCode);

        var result = await VerifyAsync(file, code);

        result.Status.Should().Be(BackupChallengeVerifyStatus.Verified);
        result.RemainingAttempts.Should().Be(4);
    }

    [Fact]
    public async Task VerifyCode_MalformedCode_CountsAsAFailedAttempt()
    {
        var file = await CreateFileAsync();
        await IssueCodeAsync(file);

        var result = await VerifyAsync(file, "forkert");

        result.Status.Should().Be(BackupChallengeVerifyStatus.InvalidCode);
        result.RemainingAttempts.Should().Be(4);
    }

    [Fact]
    public async Task VerifyCode_WithoutIssuedCodeOrAfterExpiry_ReturnsNoActiveCode()
    {
        var file = await CreateFileAsync();

        (await VerifyAsync(file, WrongCode)).Status.Should().Be(BackupChallengeVerifyStatus.NoActiveCode);

        var code = await IssueCodeAsync(file);
        _time.Advance(TimeSpan.FromDays(361));

        (await VerifyAsync(file, code)).Status.Should().Be(BackupChallengeVerifyStatus.NoActiveCode);
    }

    [Fact]
    public async Task VerifyCode_IsBoundToTheUserWhoRequestedIt()
    {
        var file = await CreateFileAsync();
        var code = await IssueCodeAsync(file);

        (await VerifyAsync(file, code, userId: "user-2")).Status.Should().Be(BackupChallengeVerifyStatus.NoActiveCode);
    }

    [Fact]
    public async Task VerifyCode_IsBoundToTheFile()
    {
        var file = await CreateFileAsync();
        var otherFile = await CreateFileAsync("anden@example.dk");
        var code = await IssueCodeAsync(file);

        (await VerifyAsync(otherFile, code)).Status.Should().Be(BackupChallengeVerifyStatus.NoActiveCode);
    }

    [Fact]
    public async Task VerifyCode_InvalidFile_ReturnsInvalidFile() =>
        (await VerifyAsync([1, 2, 3], "ABCD-EFGH")).Status.Should().Be(BackupChallengeVerifyStatus.InvalidFile);

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public async Task VerifyCode_BlankCode_Throws(string code)
    {
        var file = await CreateFileAsync();

        var act = () => VerifyAsync(file, code);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    // ---------- ConsumeVerifiedAsync ----------

    [Fact]
    public async Task ConsumeVerified_AfterVerification_SucceedsOnlyOnce()
    {
        var file = await CreateFileAsync();
        await VerifyAsync(file, await IssueCodeAsync(file));

        (await _sut.ConsumeVerifiedAsync(UserId, file, Ct)).Should().BeTrue();
        (await _sut.ConsumeVerifiedAsync(UserId, file, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task ConsumeVerified_WithoutVerification_ReturnsFalse()
    {
        var file = await CreateFileAsync();
        await IssueCodeAsync(file);

        (await _sut.ConsumeVerifiedAsync(UserId, file, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task ConsumeVerified_WithinTheWindowEvenInANewSession_ButNotAfter()
    {
        var file = await CreateFileAsync();
        await VerifyAsync(file, await IssueCodeAsync(file));

        _time.Advance(TimeSpan.FromHours(23));
        var stillValid = await _sut.ConsumeVerifiedAsync(UserId, file, Ct);

        stillValid.Should().BeTrue();

        await VerifyAsync(file, await IssueCodeAsync(file));
        _time.Advance(TimeSpan.FromHours(25));

        (await _sut.ConsumeVerifiedAsync(UserId, file, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task ConsumeVerified_NewCodeClearsEarlierVerification()
    {
        var file = await CreateFileAsync();
        await VerifyAsync(file, await IssueCodeAsync(file));
        await IssueCodeAsync(file);

        (await _sut.ConsumeVerifiedAsync(UserId, file, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task ConsumeVerified_ForOtherUserOrInvalidFile_ReturnsFalse()
    {
        var file = await CreateFileAsync();
        await VerifyAsync(file, await IssueCodeAsync(file));

        (await _sut.ConsumeVerifiedAsync("user-2", file, Ct)).Should().BeFalse();
        (await _sut.ConsumeVerifiedAsync(UserId, [1, 2, 3], Ct)).Should().BeFalse();
    }

    // ---------- IsVerifiedAsync ----------

    [Fact]
    public async Task IsVerified_AfterVerification_IsTrueRepeatedlyWithinTheWindowAndDoesNotConsume()
    {
        var file = await CreateFileAsync();
        await VerifyAsync(file, await IssueCodeAsync(file));

        (await _sut.IsVerifiedAsync(UserId, file, Ct)).Should().BeTrue();
        _time.Advance(TimeSpan.FromHours(23));
        (await _sut.IsVerifiedAsync(UserId, file, Ct)).Should().BeTrue();
        (await _sut.ConsumeVerifiedAsync(UserId, file, Ct)).Should().BeTrue();
    }

    [Fact]
    public async Task IsVerified_AfterTheWindow_IsFalse()
    {
        var file = await CreateFileAsync();
        await VerifyAsync(file, await IssueCodeAsync(file));

        _time.Advance(TimeSpan.FromHours(25));

        (await _sut.IsVerifiedAsync(UserId, file, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task IsVerified_WithoutVerificationOrForOtherUserOrInvalidFile_IsFalse()
    {
        var file = await CreateFileAsync();
        await IssueCodeAsync(file);

        (await _sut.IsVerifiedAsync(UserId, file, Ct)).Should().BeFalse();

        await VerifyAsync(file, LastCode());
        (await _sut.IsVerifiedAsync("user-2", file, Ct)).Should().BeFalse();
        (await _sut.IsVerifiedAsync(UserId, [1, 2, 3], Ct)).Should().BeFalse();
    }

    [GeneratedRegex("[A-Z2-7]{4}-[A-Z2-7]{4}")]
    private static partial Regex MyRegex { get; }
}