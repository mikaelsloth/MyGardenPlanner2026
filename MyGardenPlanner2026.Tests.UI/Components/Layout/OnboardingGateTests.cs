namespace MyGardenPlanner2026.Tests.UI.Components.Layout;

using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Components.Layout;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using NSubstitute;
using Xunit;

public sealed class OnboardingGateTests : BunitContext
{
    private readonly IGardenAccessQueryService queryService = Substitute.For<IGardenAccessQueryService>();
    private readonly ListLogger logger = new();

    public OnboardingGateTests()
    {
        Services.AddSingleton(queryService);
        Services.AddSingleton<ILogger<OnboardingGate>>(logger);
    }

    [Fact]
    public void Authenticated_HasAccess_RendersChildContent()
    {
        this.AuthorizeAs("user-1");
        queryService.HasAnyGardenAccessAsync("user-1", Arg.Any<CancellationToken>()).Returns(true);

        var cut = Render<OnboardingGate>(p => p.AddChildContent("<p class=\"gated-content\">Indhold</p>"));

        cut.Find(".gated-content").Should().NotBeNull();
        logger.Entries.Should().BeEmpty();
    }

    [Fact]
    public void Authenticated_NoAccess_DoesNotRenderChildContent_AndNavigatesToOnboardingWelcome()
    {
        this.AuthorizeAs("user-1");
        queryService.HasAnyGardenAccessAsync("user-1", Arg.Any<CancellationToken>()).Returns(false);

        var cut = Render<OnboardingGate>(p => p.AddChildContent("<p class=\"gated-content\">Indhold</p>"));

        cut.FindAll(".gated-content").Should().BeEmpty();
        this.ShouldHaveNavigatedTo("/onboarding/welcome");
        logger.Entries.Should().ContainSingle()
            .Which.Should().Be((LogLevel.Information, 1242));
    }

    [Fact]
    public async Task NotAuthenticated_DoesNotRenderChildContent_AndDoesNotNavigate()
    {
        AddAuthorization().SetNotAuthorized();
        var originalUri = this.CurrentUri();

        var cut = Render<OnboardingGate>(p => p.AddChildContent("<p class=\"gated-content\">Indhold</p>"));

        cut.FindAll(".gated-content").Should().BeEmpty();
        this.CurrentUri().Should().Be(originalUri);
        await queryService.DidNotReceive().HasAnyGardenAccessAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        logger.Entries.Should().ContainSingle()
            .Which.Should().Be((LogLevel.Warning, 1243));
    }

    [Fact]
    public void Authenticated_WhileChecking_ShowsSkeleton_ThenChildContent()
    {
        this.AuthorizeAs("user-1");
        var access = new TaskCompletionSource<bool>();
        queryService.HasAnyGardenAccessAsync("user-1", Arg.Any<CancellationToken>()).Returns(access.Task);

        var cut = Render<OnboardingGate>(p => p.AddChildContent("<p class=\"gated-content\">Indhold</p>"));

        cut.FindAll(".skeleton-card").Should().ContainSingle();
        cut.FindAll(".gated-content").Should().BeEmpty();

        access.SetResult(true);

        cut.WaitForAssertion(() => cut.FindAll(".gated-content").Should().ContainSingle());
        cut.FindAll(".skeleton-card").Should().BeEmpty();
    }

    private sealed class ListLogger : ILogger<OnboardingGate>
    {
        public List<(LogLevel Level, int EventId)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, eventId.Id));
    }
}