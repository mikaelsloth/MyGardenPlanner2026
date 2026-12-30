namespace MyGardenPlanner2026.Tests.UI.Components.Admin.Subscriptions;

using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Components.Domain.Admin;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Tests.UI;
using NSubstitute;
using Xunit;

public class VolumeDiscountEditorLoggingTests : BunitContext
{
    private static readonly GardenVolumeDiscountTierDto Tier1 =
        new(Guid.Parse("33333333-3333-3333-3333-333333333333"), 1, 1, 1.00m);

    private readonly IGardenVolumeDiscountAdminService service = Substitute.For<IGardenVolumeDiscountAdminService>();
    private readonly RecordingLogger logger = new();
    private readonly List<string> statusMessages = [];

    public VolumeDiscountEditorLoggingTests()
    {
        service.GetAllAsync(Arg.Any<CancellationToken>()).Returns(TiersAsync());
        Services.AddSingleton(service);
        this.RegisterAdminStepUpFakes<VolumeDiscountEditor>();

        // Sidste registrering vinder over den fake logger fra RegisterAdminStepUpFakes.
        Services.AddSingleton<ILogger<VolumeDiscountEditor>>(logger);
    }

    [Fact]
    public void LoadFails_ShowsErrorMessage_AndLogs1255()
    {
        service.GetAllAsync(Arg.Any<CancellationToken>()).Returns(FailureAsync());

        var cut = RenderEditor();

        cut.Find("[role=alert]").TextContent.Should().Contain("kunne ikke indlæses");
        logger.Entries.Should().ContainSingle(e => e.Id == 1255 && e.Level == LogLevel.Error && e.Exception != null);
    }

    [Fact]
    public void ReloadFailsAfterSave_SendsStatus_AndLogs1255()
    {
        service.GetAllAsync(Arg.Any<CancellationToken>()).Returns(TiersAsync(), FailureAsync());
        var cut = RenderEditor();

        cut.Find("#add-tier").Click();

        statusMessages.Should().ContainSingle();
        logger.Entries.Should().ContainSingle(e => e.Id == 1255);
    }

    [Fact]
    public void ResetFails_ShowsErrorMessage_Reloads_AndLogs1256()
    {
        service.ResetToDefaultAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("db")));
        var cut = RenderEditor();

        ConfirmReset(cut);

        cut.Find("[role=alert]").TextContent.Should().Contain("kunne ikke nulstilles");
        logger.Entries.Should().ContainSingle(e => e.Id == 1256 && e.Level == LogLevel.Error && e.Exception != null);
        statusMessages.Should().BeEmpty();
        _ = service.Received(2).GetAllAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public void ResetSucceedsAfterFailure_ClearsErrorMessage()
    {
        service.ResetToDefaultAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("db")), Task.CompletedTask);
        var cut = RenderEditor();

        ConfirmReset(cut);
        ConfirmReset(cut);

        cut.FindAll("[role=alert]").Should().BeEmpty();
        statusMessages.Should().ContainSingle();
    }

    private IRenderedComponent<VolumeDiscountEditor> RenderEditor() =>
        Render<VolumeDiscountEditor>(p => p
            .AddCascadingValue(TestPrincipals.CreateAuthStateAsync())
            .Add(c => c.OnStatusMessage, message => statusMessages.Add(message)));

    private static void ConfirmReset(IRenderedComponent<VolumeDiscountEditor> cut)
    {
        cut.Find(".danger-zone button.btn-danger").Click();
        cut.Find(".inline-confirm button.btn-danger").Click();
    }

    private static Task<IReadOnlyList<GardenVolumeDiscountTierDto>> TiersAsync() =>
        Task.FromResult<IReadOnlyList<GardenVolumeDiscountTierDto>>([Tier1]);

    private static Task<IReadOnlyList<GardenVolumeDiscountTierDto>> FailureAsync() =>
        Task.FromException<IReadOnlyList<GardenVolumeDiscountTierDto>>(new InvalidOperationException("db"));

    private sealed record LogEntry(LogLevel Level, int Id, Exception? Exception);

    private sealed class RecordingLogger : ILogger<VolumeDiscountEditor>
    {
        public List<LogEntry> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add(new LogEntry(logLevel, eventId.Id, exception));
    }
}