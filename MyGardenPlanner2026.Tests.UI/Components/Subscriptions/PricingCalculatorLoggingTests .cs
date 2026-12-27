namespace MyGardenPlanner2026.Tests.UI.Components.Subscriptions;

using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Components.Domain.Subscriptions;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using NSubstitute;

public sealed class PricingCalculatorLoggingTests : BunitContext
{
    private readonly IPricingCalculatorService calculatorService = Substitute.For<IPricingCalculatorService>();
    private readonly CapturingLogger logger = new();

    public PricingCalculatorLoggingTests()
    {
        var addOnService = Substitute.For<ISubscriptionAddOnService>();
        addOnService.GetAllAddOnsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<SubscriptionAddOnDto>>([]));

        Services.AddSingleton(addOnService);
        Services.AddSingleton(calculatorService);
        Services.AddSingleton<ILogger<PricingCalculator>>(logger);
    }

    [Theory]
    [InlineData(typeof(InvalidOperationException))]
    [InlineData(typeof(ArgumentOutOfRangeException))]
    public void Calculate_WhenRejected_LogsWarning1247AndShowsError(Type exceptionType)
    {
        var exception = (Exception)Activator.CreateInstance(exceptionType)!;
        SetupFailure(exception);
        var cut = Render<PricingCalculator>();

        cut.Find("button.btn-primary").Click();

        var entry = logger.Entries.Should().ContainSingle().Which;
        entry.Level.Should().Be(LogLevel.Warning);
        entry.EventId.Id.Should().Be(1247);
        entry.Exception.Should().BeSameAs(exception);
        cut.Find("[role='alert']").TextContent.Should().Contain(exception.Message);
    }

    [Fact]
    public void Calculate_WhenSuccessful_DoesNotLog()
    {
        calculatorService
            .CalculateAsync(Arg.Any<PricingCalculationRequestDto>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new PricingCalculationResultDto(100m, 1m, 1m, 100m, [], 0m, 100m)));
        var cut = Render<PricingCalculator>();

        cut.Find("button.btn-primary").Click();

        logger.Entries.Should().BeEmpty();
    }

    [Fact]
    public void Continue_WhenRejected_LogsOnceAndDoesNotInvokeOnContinue()
    {
        SetupFailure(new InvalidOperationException("Afvist"));
        PricingSelectionDto? selection = null;
        var cut = Render<PricingCalculator>(parameters => parameters
            .Add(p => p.ContinueButtonLabel, "Fortsæt")
            .Add(p => p.OnContinue, value => selection = value));

        cut.Find("button.btn-accent").Click();

        logger.Entries.Should().ContainSingle(e => e.EventId.Id == 1247);
        selection.Should().BeNull();
    }

    private void SetupFailure(Exception exception) =>
        calculatorService
            .CalculateAsync(Arg.Any<PricingCalculationRequestDto>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<PricingCalculationResultDto>(exception));

    private sealed class CapturingLogger : ILogger<PricingCalculator>
    {
        public List<(LogLevel Level, EventId EventId, Exception? Exception)> Entries { get; } = [];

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