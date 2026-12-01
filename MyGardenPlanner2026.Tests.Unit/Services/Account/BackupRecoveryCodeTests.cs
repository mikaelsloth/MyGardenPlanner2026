namespace MyGardenPlanner2026.Tests.Unit.Services.Account;

using FluentAssertions;
using MyGardenPlanner2026.Core.Contracts.Account;
using System.Security.Cryptography;
using System.Text;
using Xunit;

public sealed class BackupRecoveryCodeTests
{
    private const string Normalized = "K7QD4M2XWH3P2RTA5NBE";

    [Fact]
    public void Generate_ReturnsFiveGroupsOfFourBase32Characters() =>
        BackupRecoveryCode.Generate().Should().MatchRegex("^[A-Z2-7]{4}(-[A-Z2-7]{4}){4}$");

    [Fact]
    public void Generate_ReturnsDifferentCodesEachTime() =>
        Enumerable.Range(0, 50).Select(_ => BackupRecoveryCode.Generate()).Distinct().Should().HaveCount(50);

    [Fact]
    public void Generate_ProducesCodesThatNormalizeAndHash()
    {
        var code = BackupRecoveryCode.Generate();

        BackupRecoveryCode.TryNormalize(code, out var normalized).Should().BeTrue();
        normalized.Should().Be(code.Replace("-", string.Empty));
    }

    [Theory]
    [InlineData("K7QD-4M2X-WH3P-2RTA-5NBE")]
    [InlineData("k7qd-4m2x-wh3p-2rta-5nbe")]
    [InlineData("K7QD4M2XWH3P2RTA5NBE")]
    [InlineData("  K7QD 4M2X WH3P 2RTA 5NBE  ")]
    public void TryNormalize_AcceptsFormattingVariants(string input)
    {
        BackupRecoveryCode.TryNormalize(input, out var normalized).Should().BeTrue();
        normalized.Should().Be(Normalized);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("K7QD-4M2X-WH3P-2RTA")]
    [InlineData("K7QD-4M2X-WH3P-2RTA-5NBE-AAAA")]
    [InlineData("K7QD-4M2X-WH3P-2RTA-5NB1")]
    [InlineData("K7QD-4M2X-WH3P-2RTA-5NB0")]
    [InlineData("K7QD-4M2X-WH3P-2RTA-5NB8")]
    [InlineData("K7QD-4M2X-WH3P-2RTA-5NB!")]
    [InlineData("K7QD-4M2X-WH3P-2RTA-5NBÆ")]
    public void TryNormalize_RejectsInvalidInput(string? input)
    {
        BackupRecoveryCode.TryNormalize(input, out var normalized).Should().BeFalse();
        normalized.Should().BeNull();
    }

    [Fact]
    public void Hash_IsSha256OfTheNormalizedCodeAsLowercaseHex()
    {
        var expected = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(Normalized)));

        BackupRecoveryCode.Hash("K7QD-4M2X-WH3P-2RTA-5NBE").Should().Be(expected).And.MatchRegex("^[0-9a-f]{64}$");
    }

    [Theory]
    [InlineData("k7qd-4m2x-wh3p-2rta-5nbe")]
    [InlineData("K7QD4M2XWH3P2RTA5NBE")]
    public void Hash_IsIndependentOfFormatting(string input) =>
        BackupRecoveryCode.Hash(input).Should().Be(BackupRecoveryCode.Hash("K7QD-4M2X-WH3P-2RTA-5NBE"));

    [Fact]
    public void Hash_DifferentCodes_GiveDifferentHashes() =>
        BackupRecoveryCode.Hash("K7QD-4M2X-WH3P-2RTA-5NBE").Should().NotBe(BackupRecoveryCode.Hash("AAAA-BBBB-CCCC-DDDD-EEEE"));

    [Theory]
    [InlineData("")]
    [InlineData("forkert")]
    [InlineData("K7QD-4M2X-WH3P-2RTA-5NB1")]
    public void Hash_InvalidCode_Throws(string code)
    {
        var act = () => BackupRecoveryCode.Hash(code);

        act.Should().Throw<ArgumentException>();
    }
}