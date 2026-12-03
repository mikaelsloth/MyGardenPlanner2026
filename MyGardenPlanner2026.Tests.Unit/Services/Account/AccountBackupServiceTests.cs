namespace MyGardenPlanner2026.Tests.Unit.Services.Account;

using FluentAssertions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Core.Entities.Gardens;
using MyGardenPlanner2026.Core.Entities.Layer1;
using MyGardenPlanner2026.Infrastructure.Data;
using MyGardenPlanner2026.Infrastructure.Services.Account;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Xunit;

public sealed class AccountBackupServiceTests : IDisposable
{
    private const string UserId = "user-1";
    private const string OtherUserId = "user-2";
    private const string UserEmail = "bruger@example.dk";
    private const string RecoveryCode = "K7QD-4M2X-WH3P-2RTA-5NBE";
    private const string OtherRecoveryCode = "AAAA-BBBB-CCCC-DDDD-EEEE";

    private static readonly DateTimeOffset Now = new(2026, 11, 20, 12, 0, 0, TimeSpan.Zero);

    private static readonly Dictionary<string, string> PersonalData = new()
    {
        ["Email"] = UserEmail,
        ["PhoneNumber"] = "12345678"
    };

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly DbContextOptions<PlannerDbContext> _options;
    private readonly EphemeralDataProtectionProvider _protection = new();
    private readonly AccountBackupService _sut;

    public AccountBackupServiceTests()
    {
        _connection.Open();
        _options = new DbContextOptionsBuilder<PlannerDbContext>().UseSqlite(_connection).Options;

        using (var context = new PlannerDbContext(_options))
        {
            context.Database.EnsureCreated();
        }

        _sut = CreateService(_protection);
    }

    public void Dispose() => _connection.Dispose();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private AccountBackupService CreateService(IDataProtectionProvider protection) =>
        new(new TestFactory(_options), protection, new FixedTimeProvider(Now));

    private Task<byte[]> CreateFileAsync(string recoveryCode = RecoveryCode) =>
        _sut.CreateAsync(UserId, UserEmail, PersonalData, recoveryCode, Ct);

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private sealed class TestFactory(DbContextOptions<PlannerDbContext> options) : IDbContextFactory<PlannerDbContext>
    {
        public PlannerDbContext CreateDbContext() => new(options);
    }

    // Uafhængig udregning af forventet kode-hash (normaliseret kode, SHA-256, lowercase hex).
    private static string HashOf(string normalizedCode) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(normalizedCode)));

    // ---------- Seed ----------

    private async Task<Garden> SeedGardenAsync(
        string name,
        string? description = null,
        bool archived = false,
        bool deleted = false,
        params (string UserId, bool IsOwner, GardenAccessLevel Layer, AccessCategory Category)[] members)
    {
        await using var context = new PlannerDbContext(_options);
        var garden = new Garden
        {
            Name = name,
            Description = description,
            Archived = archived,
            IsDeleted = deleted,
            CreatedAtUtc = Now.AddDays(-10)
        };
        context.Gardens.Add(garden);

        foreach (var (userId, isOwner, layer, category) in members)
        {
            context.GardenMemberships.Add(new GardenMembership
            {
                GardenId = garden.Id,
                UserId = userId,
                IsOwner = isOwner,
                Layer = layer,
                Category = category,
                JoinedAtUtc = Now.AddDays(-9)
            });
        }

        await context.SaveChangesAsync(Ct);
        return garden;
    }

    private async Task SeedEntitlementAsync(Guid gardenId, string userId)
    {
        await using var context = new PlannerDbContext(_options);
        context.UserEntitlements.Add(new UserEntitlement
        {
            GardenId = gardenId,
            UserId = userId,
            Layer = GardenAccessLevel.Planlaegger,
            Category = AccessCategory.Administrator,
            BillingCycle = BillingCycle.Annual,
            ValidToUtc = Now.AddYears(1),
            IsTrial = false,
            ExtraBedProposalsCount = 2,
            ExtraPlannedBedsCount = 3,
            ExtraCategoryAArtifactsCount = 4,
            ExtraCategoryBArtifactsCount = 5
        });
        await context.SaveChangesAsync(Ct);
    }

    private static (string UserId, bool IsOwner, GardenAccessLevel Layer, AccessCategory Category) Owner(string userId = UserId) =>
        (userId, true, GardenAccessLevel.Planlaegger, AccessCategory.Administrator);

    private static (string UserId, bool IsOwner, GardenAccessLevel Layer, AccessCategory Category) Member(string userId) =>
        (userId, false, GardenAccessLevel.BedDesigner, AccessCategory.Editor);

    private static byte[] Tamper(byte[] file, Action<JsonNode> change)
    {
        var node = JsonNode.Parse(file)!;
        change(node);
        return Encoding.UTF8.GetBytes(node.ToJsonString());
    }

    // ---------- CreateAsync ----------

    [Fact]
    public async Task CreateAsync_WritesReadableEnvelopeWithFormatVersionTimeEmailHashRecoveryCodeHashAndSignature()
    {
        var file = await CreateFileAsync();

        var node = JsonNode.Parse(file)!;
        ((string?)node["format"]).Should().Be("MyGardenPlanner.AccountBackup");
        ((int?)node["version"]).Should().Be(2);
        DateTimeOffset.Parse((string)node["createdUtc"]!).Should().Be(Now);
        ((string?)node["emailHash"]).Should().Be(RestoreEmailHasher.Hash(UserEmail));
        ((string?)node["recoveryCodeHash"]).Should().Be(HashOf("K7QD4M2XWH3P2RTA5NBE"));
        ((string?)node["signature"]).Should().NotBeNullOrWhiteSpace();
        ((string?)node["payload"]!["personalData"]!["Email"]).Should().Be(UserEmail);
    }

    [Fact]
    public async Task CreateAsync_NeverWritesTheRecoveryCodeInTheFile()
    {
        var file = await CreateFileAsync();

        var text = Encoding.UTF8.GetString(file);
        text.Should().NotContain(RecoveryCode).And.NotContain("K7QD4M2XWH3P2RTA5NBE");
    }

    [Fact]
    public async Task CreateAsync_RecoveryCodeFormattingDoesNotChangeTheHash()
    {
        var formatted = JsonNode.Parse(await CreateFileAsync("K7QD-4M2X-WH3P-2RTA-5NBE"))!;
        var compact = JsonNode.Parse(await CreateFileAsync("k7qd4m2xwh3p2rta5nbe"))!;

        ((string?)compact["recoveryCodeHash"]).Should().Be((string?)formatted["recoveryCodeHash"]);
    }

    [Fact]
    public async Task CreateAsync_IncludesOwnGardensWithMembershipAndEntitlement()
    {
        var garden = await SeedGardenAsync("Min have", "Beskrivelse", archived: true, members: Owner());
        await SeedEntitlementAsync(garden.Id, UserId);

        var file = await CreateFileAsync();

        var payload = _sut.Verify(file, UserEmail).Payload!;
        var backedUp = payload.Gardens.Should().ContainSingle().Subject;
        backedUp.GardenId.Should().Be(garden.Id);
        backedUp.Name.Should().Be("Min have");
        backedUp.Description.Should().Be("Beskrivelse");
        backedUp.Archived.Should().BeTrue();
        backedUp.CreatedAtUtc.Should().Be(Now.AddDays(-10));
        backedUp.IsOwner.Should().BeTrue();
        backedUp.Layer.Should().Be(GardenAccessLevel.Planlaegger);
        backedUp.Category.Should().Be(AccessCategory.Administrator);
        backedUp.JoinedAtUtc.Should().Be(Now.AddDays(-9));

        var entitlement = backedUp.Entitlement!;
        entitlement.Layer.Should().Be(GardenAccessLevel.Planlaegger);
        entitlement.Category.Should().Be(AccessCategory.Administrator);
        entitlement.BillingCycle.Should().Be(BillingCycle.Annual);
        entitlement.ValidToUtc.Should().Be(Now.AddYears(1));
        entitlement.IsTrial.Should().BeFalse();
        entitlement.ExtraBedProposalsCount.Should().Be(2);
        entitlement.ExtraPlannedBedsCount.Should().Be(3);
        entitlement.ExtraCategoryAArtifactsCount.Should().Be(4);
        entitlement.ExtraCategoryBArtifactsCount.Should().Be(5);
    }

    [Fact]
    public async Task CreateAsync_GardenWithoutEntitlement_HasNullEntitlement()
    {
        await SeedGardenAsync("Uden entitlement", members: Owner());

        var file = await CreateFileAsync();

        _sut.Verify(file, UserEmail).Payload!.Gardens.Should().ContainSingle().Which.Entitlement.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ExcludesOtherUsersGardensSoftDeletedGardensAndOtherMembers()
    {
        await SeedGardenAsync("Fælles have", members: [Owner(), Member(OtherUserId)]);
        await SeedGardenAsync("Slettet have", deleted: true, members: Owner());
        await SeedGardenAsync("Andens have", members: Owner(OtherUserId));

        var file = await CreateFileAsync();

        var payload = _sut.Verify(file, UserEmail).Payload!;
        payload.Gardens.Select(g => g.Name).Should().Equal("Fælles have");
        Encoding.UTF8.GetString(file).Should().NotContain(OtherUserId).And.NotContain("Slettet have").And.NotContain("Andens have");
    }

    [Fact]
    public async Task CreateAsync_MultipleGardens_AreOrderedByGardenId()
    {
        await SeedGardenAsync("A", members: Owner());
        await SeedGardenAsync("B", members: Owner());
        await SeedGardenAsync("C", members: Owner());

        var file = await CreateFileAsync();

        _sut.Verify(file, UserEmail).Payload!.Gardens.Select(g => g.GardenId).Should().BeInAscendingOrder();
    }

    [Fact]
    public async Task CreateAsync_NoGardens_ProducesValidFileWithEmptyGardens()
    {
        var file = await CreateFileAsync();

        var result = _sut.Verify(file, UserEmail);

        result.IsValid.Should().BeTrue();
        result.Payload!.Gardens.Should().BeEmpty();
        result.Payload.PersonalData.Should().BeEquivalentTo(PersonalData);
    }

    [Theory]
    [InlineData("", UserEmail)]
    [InlineData("  ", UserEmail)]
    [InlineData(UserId, "")]
    [InlineData(UserId, "  ")]
    public async Task CreateAsync_BlankUserOrEmail_Throws(string userId, string email)
    {
        var act = () => _sut.CreateAsync(userId, email, PersonalData, RecoveryCode, Ct);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task CreateAsync_NullPersonalData_Throws()
    {
        var act = () => _sut.CreateAsync(UserId, UserEmail, null!, RecoveryCode, Ct);

        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("forkert")]
    [InlineData("AAAA-BBBB-CCCC-DDDD-EEE1")]
    public async Task CreateAsync_BlankOrInvalidRecoveryCode_Throws(string recoveryCode)
    {
        var act = () => _sut.CreateAsync(UserId, UserEmail, PersonalData, recoveryCode, Ct);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    // ---------- Verify ----------

    [Fact]
    public async Task Verify_UntouchedFile_IsValidAndReturnsPayload()
    {
        var garden = await SeedGardenAsync("Min have", members: Owner());
        var file = await CreateFileAsync();

        var result = _sut.Verify(file, UserEmail);

        result.Status.Should().Be(AccountBackupStatus.Valid);
        result.IsValid.Should().BeTrue();
        result.Payload!.PersonalData.Should().BeEquivalentTo(PersonalData);
        result.Payload.Gardens.Should().ContainSingle().Which.GardenId.Should().Be(garden.Id);
    }

    [Theory]
    [InlineData(" Bruger@Example.DK ")]
    [InlineData("BRUGER@EXAMPLE.DK")]
    public async Task Verify_EmailIsCaseAndWhitespaceInsensitive(string email)
    {
        var file = await CreateFileAsync();

        _sut.Verify(file, email).Status.Should().Be(AccountBackupStatus.Valid);
    }

    [Fact]
    public async Task Verify_OtherEmail_ReturnsEmailMismatchWithoutPayload()
    {
        var file = await CreateFileAsync();

        var result = _sut.Verify(file, "anden@example.dk");

        result.Status.Should().Be(AccountBackupStatus.EmailMismatch);
        result.Payload.Should().BeNull();
    }

    [Fact]
    public async Task Verify_ReformattedFile_IsStillValid()
    {
        await SeedGardenAsync("Min have", "Beskrivelse", members: Owner());
        var file = await CreateFileAsync();
        var compact = Tamper(file, _ => { });

        compact.Length.Should().BeLessThan(file.Length);
        _sut.Verify(compact, UserEmail).Status.Should().Be(AccountBackupStatus.Valid);
    }

    [Fact]
    public async Task Verify_TamperedGardenName_ReturnsInvalidSignature()
    {
        await SeedGardenAsync("Min have", members: Owner());
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["payload"]!["gardens"]![0]!["name"] = "Andet navn");

        _sut.Verify(tampered, UserEmail).Status.Should().Be(AccountBackupStatus.InvalidSignature);
    }

    [Fact]
    public async Task Verify_TamperedEntitlement_ReturnsInvalidSignature()
    {
        var garden = await SeedGardenAsync("Min have", members: Owner());
        await SeedEntitlementAsync(garden.Id, UserId);
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["payload"]!["gardens"]![0]!["entitlement"]!["extraBedProposalsCount"] = 999);

        _sut.Verify(tampered, UserEmail).Status.Should().Be(AccountBackupStatus.InvalidSignature);
    }

    [Fact]
    public async Task Verify_TamperedPersonalData_ReturnsInvalidSignature()
    {
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["payload"]!["personalData"]!["PhoneNumber"] = "00000000");

        _sut.Verify(tampered, UserEmail).Status.Should().Be(AccountBackupStatus.InvalidSignature);
    }

    [Fact]
    public async Task Verify_TamperedCreatedUtc_ReturnsInvalidSignature()
    {
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["createdUtc"] = Now.AddDays(1).ToString("O"));

        _sut.Verify(tampered, UserEmail).Status.Should().Be(AccountBackupStatus.InvalidSignature);
    }

    [Fact]
    public async Task Verify_EmailHashReplacedWithOtherEmailsHash_ReturnsInvalidSignatureEvenForThatEmail()
    {
        // Sikkerhedsegenskab: filen kan ikke "omadresseres" til en anden e-mail.
        var file = await CreateFileAsync();
        var retargeted = Tamper(file, n => n["emailHash"] = RestoreEmailHasher.Hash("anden@example.dk"));

        _sut.Verify(retargeted, "anden@example.dk").Status.Should().Be(AccountBackupStatus.InvalidSignature);
    }

    [Fact]
    public async Task Verify_RecoveryCodeHashReplaced_ReturnsInvalidSignature()
    {
        // Sikkerhedsegenskab: kode-hashen er signeret og kan ikke udskiftes med et hash af en kendt kode.
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["recoveryCodeHash"] = HashOf("AAAABBBBCCCCDDDDEEEE"));

        _sut.Verify(tampered, UserEmail).Status.Should().Be(AccountBackupStatus.InvalidSignature);
    }

    [Fact]
    public async Task Verify_FileSignedWithOtherKeyRing_ReturnsInvalidSignature()
    {
        var otherInstallation = CreateService(new EphemeralDataProtectionProvider());
        var file = await otherInstallation.CreateAsync(UserId, UserEmail, PersonalData, RecoveryCode, Ct);

        _sut.Verify(file, UserEmail).Status.Should().Be(AccountBackupStatus.InvalidSignature);
    }

    [Fact]
    public async Task Verify_SignatureGarbage_ReturnsInvalidSignature()
    {
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["signature"] = "ikke-en-gyldig-signatur");

        _sut.Verify(tampered, UserEmail).Status.Should().Be(AccountBackupStatus.InvalidSignature);
    }

    [Fact]
    public async Task Verify_WrongFormat_ReturnsInvalidFormat()
    {
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["format"] = "NoetAndet");

        _sut.Verify(tampered, UserEmail).Status.Should().Be(AccountBackupStatus.InvalidFormat);
    }

    [Fact]
    public async Task Verify_UnsupportedVersion_ReturnsUnsupportedVersion()
    {
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["version"] = 3);

        _sut.Verify(tampered, UserEmail).Status.Should().Be(AccountBackupStatus.UnsupportedVersion);
    }

    [Fact]
    public async Task Verify_VersionOneFileWithoutRecoveryCodeHash_ReturnsUnsupportedVersion()
    {
        var file = await CreateFileAsync();
        var versionOne = Tamper(file, n =>
        {
            n["version"] = 1;
            ((JsonObject)n).Remove("recoveryCodeHash");
        });

        _sut.Verify(versionOne, UserEmail).Status.Should().Be(AccountBackupStatus.UnsupportedVersion);
    }

    [Fact]
    public async Task Verify_MissingSignature_ReturnsInvalidFormat()
    {
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => ((JsonObject)n).Remove("signature"));

        _sut.Verify(tampered, UserEmail).Status.Should().Be(AccountBackupStatus.InvalidFormat);
    }

    [Fact]
    public async Task Verify_MissingRecoveryCodeHashInVersionTwoFile_ReturnsInvalidFormat()
    {
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => ((JsonObject)n).Remove("recoveryCodeHash"));

        _sut.Verify(tampered, UserEmail).Status.Should().Be(AccountBackupStatus.InvalidFormat);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ikke json")]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("null")]
    [InlineData("123")]
    public void Verify_NotABackupFile_ReturnsInvalidFormat(string content) => _sut.Verify(Encoding.UTF8.GetBytes(content), UserEmail).Status.Should().Be(AccountBackupStatus.InvalidFormat);

    [Fact]
    public void Verify_NullFile_Throws()
    {
        var act = () => _sut.Verify(null!, UserEmail);

        act.Should().Throw<ArgumentNullException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Verify_BlankEmail_Throws(string email)
    {
        var act = () => _sut.Verify([1, 2, 3], email);

        act.Should().Throw<ArgumentException>();
    }

    // ---------- VerifyWithRecoveryCode ----------

    [Fact]
    public async Task VerifyWithRecoveryCode_CorrectCode_IsValidAndReturnsPayload()
    {
        var garden = await SeedGardenAsync("Min have", members: Owner());
        var file = await CreateFileAsync();

        var result = _sut.VerifyWithRecoveryCode(file, RecoveryCode);

        result.Status.Should().Be(AccountBackupStatus.Valid);
        result.Payload!.PersonalData.Should().BeEquivalentTo(PersonalData);
        result.Payload.Gardens.Should().ContainSingle().Which.GardenId.Should().Be(garden.Id);
    }

    [Theory]
    [InlineData("k7qd-4m2x-wh3p-2rta-5nbe")]
    [InlineData("K7QD4M2XWH3P2RTA5NBE")]
    [InlineData("  K7QD 4M2X WH3P 2RTA 5NBE  ")]
    public async Task VerifyWithRecoveryCode_CodeFormattingIsIrrelevant(string code)
    {
        var file = await CreateFileAsync();

        _sut.VerifyWithRecoveryCode(file, code).Status.Should().Be(AccountBackupStatus.Valid);
    }

    [Fact]
    public async Task VerifyWithRecoveryCode_CanBeUsedRepeatedly()
    {
        var file = await CreateFileAsync();

        _sut.VerifyWithRecoveryCode(file, RecoveryCode).IsValid.Should().BeTrue();
        _sut.VerifyWithRecoveryCode(file, RecoveryCode).IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task VerifyWithRecoveryCode_FileBoundToOtherEmail_IsValidWithTheCode()
    {
        var file = await CreateFileAsync();

        _sut.Verify(file, "anden@example.dk").Status.Should().Be(AccountBackupStatus.EmailMismatch);
        _sut.VerifyWithRecoveryCode(file, RecoveryCode).Status.Should().Be(AccountBackupStatus.Valid);
    }

    [Fact]
    public async Task VerifyWithRecoveryCode_OtherBackupsCode_ReturnsRecoveryCodeMismatchWithoutPayload()
    {
        var file = await CreateFileAsync();

        var result = _sut.VerifyWithRecoveryCode(file, OtherRecoveryCode);

        result.Status.Should().Be(AccountBackupStatus.RecoveryCodeMismatch);
        result.Payload.Should().BeNull();
    }

    [Theory]
    [InlineData("forkert")]
    [InlineData("K7QD-4M2X-WH3P-2RTA-5NB1")]
    [InlineData("K7QD-4M2X-WH3P-2RTA")]
    public async Task VerifyWithRecoveryCode_MalformedCode_ReturnsRecoveryCodeMismatch(string code)
    {
        var file = await CreateFileAsync();

        _sut.VerifyWithRecoveryCode(file, code).Status.Should().Be(AccountBackupStatus.RecoveryCodeMismatch);
    }

    [Fact]
    public async Task VerifyWithRecoveryCode_TamperedFile_ReturnsInvalidSignatureEvenWithTheRightCode()
    {
        await SeedGardenAsync("Min have", members: Owner());
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["payload"]!["gardens"]![0]!["name"] = "Andet navn");

        _sut.VerifyWithRecoveryCode(tampered, RecoveryCode).Status.Should().Be(AccountBackupStatus.InvalidSignature);
    }

    [Fact]
    public async Task VerifyWithRecoveryCode_RecoveryCodeHashReplacedWithKnownCodesHash_ReturnsInvalidSignature()
    {
        // Sikkerhedsegenskab: en kendt kode kan ikke "plantes" i en andens fil.
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["recoveryCodeHash"] = HashOf("AAAABBBBCCCCDDDDEEEE"));

        _sut.VerifyWithRecoveryCode(tampered, OtherRecoveryCode).Status.Should().Be(AccountBackupStatus.InvalidSignature);
    }

    [Fact]
    public async Task VerifyWithRecoveryCode_FileSignedWithOtherKeyRing_ReturnsInvalidSignature()
    {
        var otherInstallation = CreateService(new EphemeralDataProtectionProvider());
        var file = await otherInstallation.CreateAsync(UserId, UserEmail, PersonalData, RecoveryCode, Ct);

        _sut.VerifyWithRecoveryCode(file, RecoveryCode).Status.Should().Be(AccountBackupStatus.InvalidSignature);
    }

    [Fact]
    public async Task VerifyWithRecoveryCode_WrongFormat_ReturnsInvalidFormat()
    {
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["format"] = "NoetAndet");

        _sut.VerifyWithRecoveryCode(tampered, RecoveryCode).Status.Should().Be(AccountBackupStatus.InvalidFormat);
    }

    [Fact]
    public async Task VerifyWithRecoveryCode_UnsupportedVersion_ReturnsUnsupportedVersion()
    {
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["version"] = 3);

        _sut.VerifyWithRecoveryCode(tampered, RecoveryCode).Status.Should().Be(AccountBackupStatus.UnsupportedVersion);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ikke json")]
    [InlineData("{}")]
    public void VerifyWithRecoveryCode_NotABackupFile_ReturnsInvalidFormat(string content) =>
        _sut.VerifyWithRecoveryCode(Encoding.UTF8.GetBytes(content), RecoveryCode).Status.Should().Be(AccountBackupStatus.InvalidFormat);

    [Fact]
    public void VerifyWithRecoveryCode_NullFile_Throws()
    {
        var act = () => _sut.VerifyWithRecoveryCode(null!, RecoveryCode);

        act.Should().Throw<ArgumentNullException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void VerifyWithRecoveryCode_BlankCode_Throws(string code)
    {
        var act = () => _sut.VerifyWithRecoveryCode([1, 2, 3], code);

        act.Should().Throw<ArgumentException>();
    }

    // ---------- VerifyIntegrity ----------

    [Fact]
    public async Task VerifyIntegrity_UntouchedFile_IsValidWithPayloadAndFingerprint()
    {
        var file = await CreateFileAsync();

        var result = _sut.VerifyIntegrity(file);

        result.Status.Should().Be(AccountBackupStatus.Valid);
        result.Payload!.PersonalData.Should().BeEquivalentTo(PersonalData);
        result.Fingerprint.Should().MatchRegex("^[0-9a-f]{64}$");
    }

    [Fact]
    public async Task VerifyIntegrity_ReformattedFile_HasTheSameFingerprint()
    {
        var file = await CreateFileAsync();
        var compact = Tamper(file, _ => { });

        _sut.VerifyIntegrity(compact).Fingerprint.Should().Be(_sut.VerifyIntegrity(file).Fingerprint);
    }

    [Fact]
    public async Task VerifyIntegrity_TwoBackups_HaveDifferentFingerprints()
    {
        var first = await CreateFileAsync();
        var second = await CreateFileAsync();

        _sut.VerifyIntegrity(first).Fingerprint.Should().NotBe(_sut.VerifyIntegrity(second).Fingerprint);
    }

    [Fact]
    public async Task VerifyIntegrity_TamperedFile_ReturnsInvalidSignatureWithoutPayloadOrFingerprint()
    {
        var file = await CreateFileAsync();
        var tampered = Tamper(file, n => n["payload"]!["personalData"]!["PhoneNumber"] = "00000000");

        var result = _sut.VerifyIntegrity(tampered);

        result.Status.Should().Be(AccountBackupStatus.InvalidSignature);
        result.Payload.Should().BeNull();
        result.Fingerprint.Should().BeNull();
    }

    [Fact]
    public void VerifyIntegrity_NullFile_Throws()
    {
        var act = () => _sut.VerifyIntegrity(null!);

        act.Should().Throw<ArgumentNullException>();
    }
}