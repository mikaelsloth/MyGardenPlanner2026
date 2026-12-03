namespace MyGardenPlanner2026.Tests.Unit.Services.Account;

using FluentAssertions;
using MyGardenPlanner2026.Core.Contracts.Account;
using Xunit;

public sealed class BackupEmailCodeTests
{
    [Fact]
    public void Generate_ReturnsTwoGroupsOfFourBase32Characters() =>
        BackupEmailCode.Generate().Should().MatchRegex("^[A-Z2-7]{4}-[A-Z2-7]{4}$");

    [Fact]
    public void Generate_ReturnsDifferentCodesEachTime() =>
        Enumerable.Range(0, 50).Select(_ => BackupEmailCode.Generate()).Distinct().Should().HaveCount(50);

    [Theory]
    [InlineData("K7QD-4M2X")]
    [InlineData("k7qd-4m2x")]
    [InlineData("K7QD4M2X")]
    [InlineData("  K7QD 4M2X  ")]
    public void TryNormalize_AcceptsFormattingVariants(string input)
    {
        BackupEmailCode.TryNormalize(input, out var normalized).Should().BeTrue();
        normalized.Should().Be("K7QD4M2X");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("K7QD-4M2")]
    [InlineData("K7QD-4M2X-WH3P")]
    [InlineData("K7QD-4M21")]
    [InlineData("K7QD-4M2!")]
    public void TryNormalize_RejectsInvalidInput(string? input) =>
        BackupEmailCode.TryNormalize(input, out _).Should().BeFalse();
}