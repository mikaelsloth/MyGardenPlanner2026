namespace MyGardenPlanner2026.Tests.UI.Components.Admin.Subscriptions;

using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Components.Domain.Admin;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Tests.UI;
using NSubstitute;
using Xunit;

public class AddOnEditorLoggingTests : BunitContext
{
    private const int UnexpectedFailureEventId = 1257;

    private static readonly SubscriptionAddOnDto AddOn = new(
        Guid.Parse("55555555-5555-5555-5555-555555555555"),
        AddOnType.BedforslagNiveau2, "Bedforslag (Niveau 2)", "Pakke med 2 bedforslag", 180m, 15m, 450m);

    private readonly ISubscriptionAddOnAdminService service = Substitute.For<ISubscriptionAddOnAdminService>();
    private readonly CapturingLogger logger = new();

    public AddOnEditorLoggingTests()
    {
        service.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<SubscriptionAddOnDto>>([AddOn]));
        Services.AddSingleton(service);
        this.RegisterAdminStepUpFakes<AddOnEditor>();
        Services.AddSingleton<ILogger<AddOnEditor>>(logger);
    }

    [Fact]
    public void Save_UnexpectedError_LogsAndShowsMessage()
    {
        var failure = new TimeoutException("db");
        service.SaveAsync(Arg.Any<SubscriptionAddOnUpsertDto>(), Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromException<SubscriptionAddOnDto>(failure));
        var cut = RenderEditor();

        cut.Find("button.btn-primary.btn-sm").Click();

        AssertUnexpectedFailure(cut, failure);
    }

    [Fact]
    public void Add_UnexpectedError_LogsAndShowsMessage()
    {
        var failure = new TimeoutException("db");
        service.SaveAsync(Arg.Any<SubscriptionAddOnUpsertDto>(), Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromException<SubscriptionAddOnDto>(failure));
        var cut = RenderEditor();

        cut.Find("button.btn-primary:not(.btn-sm)").Click();

        AssertUnexpectedFailure(cut, failure);
    }

    [Fact]
    public void Delete_UnexpectedError_LogsAndShowsMessage()
    {
        var failure = new TimeoutException("db");
        service.DeleteAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromException(failure));
        var cut = RenderEditor();

        cut.Find("button.btn-danger.btn-sm").Click();

        AssertUnexpectedFailure(cut, failure);
    }

    [Fact]
    public void Reset_UnexpectedError_LogsAndShowsMessage()
    {
        var failure = new TimeoutException("db");
        service.ResetToDefaultAsync(Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromException(failure));
        var cut = RenderEditor();

        cut.Find(".danger-zone button.btn-danger").Click();
        cut.Find(".inline-confirm button.btn-danger").Click();

        AssertUnexpectedFailure(cut, failure);
    }

    [Fact]
    public void Delete_ExpectedError_IsNotLoggedAsUnexpected()
    {
        service.DeleteAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromException(new InvalidOperationException("Findes ikke.")));
        var cut = RenderEditor();

        cut.Find("button.btn-danger.btn-sm").Click();

        logger.Entries.Should().ContainSingle(e => e.EventId == 1068);
        logger.Entries.Should().NotContain(e => e.EventId == UnexpectedFailureEventId);
    }

    [Fact]
    public void Delete_Canceled_IsNotLogged()
    {
        service.DeleteAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromException(new OperationCanceledException()));
        var cut = RenderEditor();

        cut.Find("button.btn-danger.btn-sm").Click();

        logger.Entries.Should().BeEmpty();
        cut.FindAll(".status-danger").Should().BeEmpty();
    }

    private IRenderedComponent<AddOnEditor> RenderEditor() =>
        Render<AddOnEditor>(p => p.AddCascadingValue(TestPrincipals.CreateAuthStateAsync()));

    private void AssertUnexpectedFailure(IRenderedComponent<AddOnEditor> cut, Exception failure)
    {
        cut.Find(".status-danger").TextContent.Should().Contain("uventet fejl");
        logger.Entries.Should().ContainSingle(e =>
            e.EventId == UnexpectedFailureEventId && e.Level == LogLevel.Error && e.Exception == failure);
    }

    private sealed record LogEntry(LogLevel Level, int EventId, Exception? Exception);

    private sealed class CapturingLogger : ILogger<AddOnEditor>
    {
        public List<LogEntry> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add(new LogEntry(logLevel, eventId.Id, exception));
    }
}