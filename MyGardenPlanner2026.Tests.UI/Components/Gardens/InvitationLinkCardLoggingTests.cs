namespace MyGardenPlanner2026.Tests.UI.Components.Gardens;

using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using MyGardenPlanner2026.Components.Domain.Gardens;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using Xunit;

public sealed class InvitationLinkCardLoggingTests : BunitContext
{
    private const string ModulePath = "./Components/Domain/Gardens/InvitationLinkCard.razor.js";

    private readonly RecordingLogger logger = new();
    private readonly BunitJSModuleInterop module;
    private readonly CreateInvitationResultDto result =
        new(Guid.NewGuid(), "raw-token-abc", DateTimeOffset.UtcNow.AddDays(7), false);

    public InvitationLinkCardLoggingTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        module = JSInterop.SetupModule(ModulePath);
        Services.AddSingleton<ILogger<InvitationLinkCard>>(logger);
    }

    [Fact]
    public void CopyFails_LogsErrorAndShowsMessage()
    {
        JSInterop.SetupVoid("navigator.clipboard.writeText", _ => true)
            .SetException(new JSException("denied"));
        var cut = RenderCard();

        cut.FindAll(".card-actions .btn")[0].Click();

        logger.Entries.Should().ContainSingle(e => e.Id == 1250 && e.Level == LogLevel.Error);
        cut.Markup.Should().Contain("Linket kunne ikke kopieres");
        cut.Markup.Should().NotContain("Linket er kopieret.");
    }

    [Fact]
    public void QrRenderFails_LogsErrorOncePerInvitation()
    {
        module.SetupVoid("renderQrCode", _ => true).SetException(new JSException("no QRCode"));
        var cut = RenderCard();

        cut.Render(p => p.Add(c => c.GardenName, "Ny have"));

        logger.Entries.Should().ContainSingle(e => e.Id == 1251 && e.Level == LogLevel.Error);
    }

    [Fact]
    public void QrRender_WhenCircuitDisconnected_DoesNotLog()
    {
        module.SetupVoid("renderQrCode", _ => true)
            .SetException(new JSDisconnectedException("gone"));

        RenderCard();

        logger.Entries.Should().BeEmpty();
    }

    [Fact]
    public void LogMessages_NeverContainRawToken()
    {
        module.SetupVoid("renderQrCode", _ => true).SetException(new JSException("no QRCode"));
        JSInterop.SetupVoid("navigator.clipboard.writeText", _ => true)
            .SetException(new JSException("denied"));
        var cut = RenderCard();

        cut.FindAll(".card-actions .btn")[0].Click();

        logger.Entries.Should().HaveCount(2);
        logger.Entries.Should().OnlyContain(e => !e.Message.Contains(result.RawToken));
    }

    private IRenderedComponent<InvitationLinkCard> RenderCard() =>
        Render<InvitationLinkCard>(p => p
            .Add(c => c.Result, result)
            .Add(c => c.GardenName, "Testhave"));

    private sealed class RecordingLogger : ILogger<InvitationLinkCard>
    {
        public List<(int Id, LogLevel Level, string Message)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add((eventId.Id, logLevel, formatter(state, exception)));
    }
}
