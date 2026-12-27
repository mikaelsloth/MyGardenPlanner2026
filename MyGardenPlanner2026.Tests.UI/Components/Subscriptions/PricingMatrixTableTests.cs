namespace MyGardenPlanner2026.Tests.UI.Components.Subscriptions;

using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Components.Domain.Subscriptions;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Core.Entities.Layer1;
using NSubstitute;
using Xunit;

public class PricingMatrixTableTests : BunitContext
{
    private readonly CapturingLogger logger = new();
    private static SubscriptionTierDto CreateDto(GardenAccessLevel level, AccessCategory category, decimal price) =>
        SubscriptionTestData.Tier(level, category, price, isFeatured: category == AccessCategory.Editor);

    private static Task<IReadOnlyList<SubscriptionTierDto>> TiersAsync(decimal price) =>
         Task.FromResult<IReadOnlyList<SubscriptionTierDto>>(
             [CreateDto(GardenAccessLevel.HaveArkitekt, AccessCategory.Editor, price)]);

    private static Task<IReadOnlyList<SubscriptionTierDto>> FailureAsync() =>
        Task.FromException<IReadOnlyList<SubscriptionTierDto>>(new InvalidOperationException("boom"));

    private ISubscriptionPricingService RegisterFakeService()
    {
        var service = Substitute.For<ISubscriptionPricingService>();
        service.GetAllTiersAsync(Arg.Any<BillingCycle>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<SubscriptionTierDto>>(
            [
                CreateDto(GardenAccessLevel.HaveArkitekt, AccessCategory.Administrator, 336m),
                CreateDto(GardenAccessLevel.HaveArkitekt, AccessCategory.Editor, 168m)
            ]));

        Services.AddSingleton(service);
        Services.AddSingleton<ILogger<PricingMatrixTable>>(logger);
        return service;
    }

    [Fact]
    public void PricingMatrixTable_RendersLevelTitleAndPrices()
    {
        RegisterFakeService();

        var cut = Render<PricingMatrixTable>();

        cut.Markup.Should().Contain("Have Arkitekt");
        cut.Markup.Should().Contain("336");
    }

    [Fact]
    public void PricingMatrixTable_ClickingMonthlyTab_ReloadsTiersWithMonthlyCycle()
    {
        var service = RegisterFakeService();
        var cut = Render<PricingMatrixTable>();

        cut.FindAll(".context-tab")[1].Click();

        _ = service.Received().GetAllTiersAsync(BillingCycle.Monthly, Arg.Any<CancellationToken>());
    }

    [Fact]
    public void PricingMatrixTable_LoadFails_ShowsErrorAndLogsEvent1246()
    {
        var service = RegisterFakeService();
        service.GetAllTiersAsync(Arg.Is(BillingCycle.Annual), Arg.Any<CancellationToken>())
            .Returns(FailureAsync());

        var cut = Render<PricingMatrixTable>();

        cut.Find("[role=alert]").TextContent.Should().Contain("Priserne kunne ikke hentes");
        var entry = logger.Entries.Should().ContainSingle().Subject;
        entry.Level.Should().Be(LogLevel.Error);
        entry.Id.Id.Should().Be(1246);
        entry.Exception.Should().BeOfType<InvalidOperationException>();
    }

    [Fact]
    public void PricingMatrixTable_Retry_ShowsPrices()
    {
        var service = RegisterFakeService();
        service.GetAllTiersAsync(Arg.Is(BillingCycle.Annual), Arg.Any<CancellationToken>())
            .Returns(FailureAsync(), TiersAsync(168m));
        var cut = Render<PricingMatrixTable>();

        cut.Find("[role=alert] button").Click();

        cut.FindAll("[role=alert]").Should().BeEmpty();
        cut.Markup.Should().Contain("168,00");
    }

    [Fact]
    public async Task PricingMatrixTable_SlowEarlierResponse_DoesNotOverwriteNewerCycleAsync()
    {
        var service = RegisterFakeService();
        var annual = new TaskCompletionSource<IReadOnlyList<SubscriptionTierDto>>();
        service.GetAllTiersAsync(Arg.Is(BillingCycle.Annual), Arg.Any<CancellationToken>())
            .Returns(annual.Task);
        service.GetAllTiersAsync(Arg.Is(BillingCycle.Monthly), Arg.Any<CancellationToken>())
            .Returns(TiersAsync(30m));
        var cut = Render<PricingMatrixTable>();
        await cut.FindAll(".context-tab")[1].ClickAsync(new MouseEventArgs());

        await cut.InvokeAsync(() => annual.SetResult(
            [CreateDto(GardenAccessLevel.HaveArkitekt, AccessCategory.Editor, 336m)]));
        await cut.InvokeAsync(() => { });

        cut.Markup.Should().Contain("30,00").And.NotContain("336,00");
    }

    [Fact]
    public async Task PricingMatrixTable_SlowEarlierFailure_IsIgnoredAsync()
    {
        var service = RegisterFakeService();
        var annual = new TaskCompletionSource<IReadOnlyList<SubscriptionTierDto>>();
        service.GetAllTiersAsync(Arg.Is(BillingCycle.Annual), Arg.Any<CancellationToken>())
            .Returns(annual.Task);
        var cut = Render<PricingMatrixTable>();
        await cut.FindAll(".context-tab")[1].ClickAsync(new MouseEventArgs());

        await cut.InvokeAsync(() => annual.SetException(new InvalidOperationException("boom")));
        await cut.InvokeAsync(() => { });

        cut.FindAll("[role=alert]").Should().BeEmpty();
        logger.Entries.Should().BeEmpty();
    }

    [Fact]
    public async Task PricingMatrixTable_Dispose_CancelsPendingLoadAsync()
    {
        var service = RegisterFakeService();
        var pending = new TaskCompletionSource<IReadOnlyList<SubscriptionTierDto>>();
        CancellationToken token = default;
        service.GetAllTiersAsync(Arg.Is(BillingCycle.Annual), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                token = call.Arg<CancellationToken>();
                return pending.Task;
            });
        Render<PricingMatrixTable>();

        await DisposeComponentsAsync();

        token.IsCancellationRequested.Should().BeTrue();
    }

    private sealed class CapturingLogger : ILogger<PricingMatrixTable>
    {
        public List<(LogLevel Level, EventId Id, Exception? Exception)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, eventId, exception));
    }
}