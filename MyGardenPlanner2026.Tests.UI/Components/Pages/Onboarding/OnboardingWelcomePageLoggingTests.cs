namespace MyGardenPlanner2026.Tests.UI.Components.Pages.Onboarding;

using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Components.Pages;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System.Security.Claims;

public sealed class OnboardingWelcomePageLoggingTests : BunitContext
{
    private readonly IOnboardingService onboardingService = Substitute.For<IOnboardingService>();
    private readonly IGardenRestoreService restoreService = Substitute.For<IGardenRestoreService>();
    private readonly ListLogger logger = new();

    public OnboardingWelcomePageLoggingTests()
    {
        Services.AddSingleton(onboardingService);
        Services.AddSingleton(restoreService);
        Services.AddSingleton<ILogger<OnboardingWelcomePage>>(logger);
    }

    [Fact]
    public void OnInitialized_NaarOpslagFejler_LoggerWarningOgViserFejlUdenBanner()
    {
        var exception = new InvalidOperationException("db nede");
        restoreService.GetRestorableGardensAsync("a@test.dk", Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        var cut = RenderPage(userId: "u1", email: "a@test.dk");

        var entry = logger.Entries.Should().ContainSingle().Subject;
        entry.EventId.Id.Should().Be(1235);
        entry.Level.Should().Be(LogLevel.Warning);
        entry.Exception.Should().BeSameAs(exception);
        cut.Find(".status-danger").TextContent.Should().Contain("Dine gemte haver kunne ikke indlæses");
        cut.FindAll(".status-banner").Should().BeEmpty();
        cut.FindAll("button").Should().HaveCount(2);
    }

    [Fact]
    public void OnInitialized_UdenEmail_KalderIkkeServiceOgLoggerIkke()
    {
        var cut = RenderPage(userId: "u1", email: null);

        logger.Entries.Should().BeEmpty();
        cut.FindAll(".status-danger").Should().BeEmpty();
        _ = restoreService.DidNotReceiveWithAnyArgs().GetRestorableGardensAsync(default!, Xunit.TestContext.Current.CancellationToken);
    }

    [Fact]
    public void CreateSandbox_NaarBrugerIkkeKanBestemmes_LoggerWarningOgNavigererIkke()
    {
        var cut = RenderPage(userId: null, email: null);

        ClickSandboxButton(cut);

        cut.WaitForAssertion(() =>
            cut.Find(".status-danger").TextContent.Should().Contain("Kunne ikke bestemme den aktuelle bruger"));
        var entry = logger.Entries.Should().ContainSingle().Subject;
        entry.EventId.Id.Should().Be(1237);
        entry.Level.Should().Be(LogLevel.Warning);
        _ = onboardingService.DidNotReceiveWithAnyArgs().CreateSandboxGardenAsync(default!, Xunit.TestContext.Current.CancellationToken);
        Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>().Uri
            .Should().NotContain("/demo-dashboard");
    }

    [Fact]
    public void CreateSandbox_NaarOprettelseFejler_LoggerErrorViserFejlOgNavigererIkke()
    {
        var exception = new InvalidOperationException("db nede");
        onboardingService.CreateSandboxGardenAsync("u1", Arg.Any<CancellationToken>()).ThrowsAsync(exception);
        var cut = RenderPage(userId: "u1", email: null);

        ClickSandboxButton(cut);

        cut.WaitForAssertion(() =>
            cut.Find(".status-danger").TextContent.Should().Contain("Sandkasse-haven kunne ikke oprettes"));
        var entry = logger.Entries.Should().ContainSingle().Subject;
        entry.EventId.Id.Should().Be(1236);
        entry.Level.Should().Be(LogLevel.Error);
        entry.Exception.Should().BeSameAs(exception);
        entry.Message.Should().Contain("u1");
        SandboxButton(cut).GetAttribute("aria-busy").Should().Be("false");
        Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>().Uri
            .Should().NotContain("/demo-dashboard");
    }

    [Fact]
    public void CreateSandbox_NaarOprettelseLykkes_NavigererTilDemoDashboardUdenFejllog()
    {
        var cut = RenderPage(userId: "u1", email: null);

        ClickSandboxButton(cut);

        cut.WaitForAssertion(() =>
            Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>().Uri
                .Should().EndWith("/demo-dashboard"));
        logger.Entries.Should().BeEmpty();
        cut.FindAll(".status-danger").Should().BeEmpty();
    }

    private IRenderedComponent<OnboardingWelcomePage> RenderPage(string? userId, string? email)
    {
        var claims = new List<Claim>();
        if (userId is not null)
        {
            claims.Add(new Claim(ClaimTypes.NameIdentifier, userId));
        }

        if (email is not null)
        {
            claims.Add(new Claim(ClaimTypes.Email, email));
        }

        var identity = claims.Count == 0 ? new ClaimsIdentity() : new ClaimsIdentity(claims, "test");
        var state = new AuthenticationState(new ClaimsPrincipal(identity));

        return Render<OnboardingWelcomePage>(p => p.AddCascadingValue(Task.FromResult(state)));
    }

    private static AngleSharp.Dom.IElement SandboxButton(IRenderedComponent<OnboardingWelcomePage> cut) =>
        cut.FindAll("button").Single(b => b.TextContent.Contains("Opret gratis prøveperiode"));

    private static void ClickSandboxButton(IRenderedComponent<OnboardingWelcomePage> cut) =>
        SandboxButton(cut).Click();

    private sealed class ListLogger : ILogger<OnboardingWelcomePage>
    {
        public List<LogEntry> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add(new LogEntry(logLevel, eventId, exception, formatter(state, exception)));
    }

    private sealed record LogEntry(LogLevel Level, EventId EventId, Exception? Exception, string Message);
}