namespace MyGardenPlanner2026.Tests.UI.Components.Admin.Subscriptions;

using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Components.Domain.Admin;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Tests.UI;
using NSubstitute;
using Xunit;

public class BasePriceMatrixEditorLoggingTests : BunitContext
{
    private static readonly Guid TierId = Guid.Parse("44444444-4444-4444-4444-444444444444");

    private static readonly IReadOnlyList<SubscriptionTierAdminDto> Tiers =
    [
        new(TierId, GardenAccessLevel.HaveArkitekt, AccessCategory.Administrator,
            "Have Arkitekt · Administrator", 336m, 28m, 840m)
    ];

    private readonly ISubscriptionTierAdminService adminService = Substitute.For<ISubscriptionTierAdminService>();
    private readonly ListLogger logger = new();
    private string? statusMessage;

    public BasePriceMatrixEditorLoggingTests()
    {
        adminService.GetAllTiersAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult(Tiers));
        Services.AddSingleton(adminService);
        this.RegisterAdminStepUpFakes<BasePriceMatrixEditor>();

        // Registreres efter hjælperen, så denne logger vinder.
        Services.AddSingleton<ILogger<BasePriceMatrixEditor>>(logger);
    }

    private IRenderedComponent<BasePriceMatrixEditor> RenderEditor() =>
        Render<BasePriceMatrixEditor>(p => p
            .Add(x => x.OnStatusMessage, EventCallback.Factory.Create<string>(this, m => statusMessage = m))
            .AddCascadingValue(TestPrincipals.CreateAuthStateAsync()));

    [Fact]
    public void Save_UnexpectedException_Logs1253_AndShowsError()
    {
        adminService.UpdateTierAsync(Arg.Any<SubscriptionTierUpdateDto>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new TimeoutException("db")));
        var cut = RenderEditor();

        cut.Find("button.btn-primary").Click();

        logger.Entries.Should().ContainSingle().Which.Should().Be(new Entry(1253, LogLevel.Error));
        cut.Find(".status-danger").TextContent.Should().Contain("Kunne ikke gemme basisprisen");
        statusMessage.Should().BeNull();
    }

    [Fact]
    public void Save_InvalidOperation_Logs1069_Only()
    {
        adminService.UpdateTierAsync(Arg.Any<SubscriptionTierUpdateDto>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("Ikke fundet.")));
        var cut = RenderEditor();

        cut.Find("button.btn-primary").Click();

        logger.Entries.Should().ContainSingle().Which.Should().Be(new Entry(1069, LogLevel.Information));
    }

    [Fact]
    public void InitialLoad_Fails_Logs1254_AndShowsError()
    {
        adminService.GetAllTiersAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<IReadOnlyList<SubscriptionTierAdminDto>>(new TimeoutException("db")));

        var cut = RenderEditor();

        logger.Entries.Should().ContainSingle().Which.Should().Be(new Entry(1254, LogLevel.Error));
        cut.Find(".status-danger").TextContent.Should().Contain("Kunne ikke indlæse basispriserne");
        cut.FindAll("tbody tr").Should().BeEmpty();
    }

    [Fact]
    public void Reload_FailsAfterSave_Logs1254_AndStillReportsSaved()
    {
        adminService.GetAllTiersAsync(Arg.Any<CancellationToken>()).Returns(
            Task.FromResult(Tiers),
            Task.FromException<IReadOnlyList<SubscriptionTierAdminDto>>(new TimeoutException("db")));
        var cut = RenderEditor();

        cut.Find("button.btn-primary").Click();

        logger.Entries.Should().ContainSingle().Which.Should().Be(new Entry(1254, LogLevel.Error));
        statusMessage.Should().Contain("opdateret");
    }

    private sealed record Entry(int EventId, LogLevel Level);

    private sealed class ListLogger : ILogger<BasePriceMatrixEditor>
    {
        public List<Entry> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => Entries.Add(new Entry(eventId.Id, logLevel));
    }
}