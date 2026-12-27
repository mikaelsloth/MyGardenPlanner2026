namespace MyGardenPlanner2026.Tests.UI.Components.Domain.Subscriptions;

using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Components.Domain.Subscriptions;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Entities.Common;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

public sealed class RestoreFromBackupChoiceLoggingTests : BunitContext
{
    private readonly ListLogger logger = new();

    public RestoreFromBackupChoiceLoggingTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddSingleton(Substitute.For<IBackupImportService>());
        Services.AddSingleton(Substitute.For<IBackupEmailChallengeService>());
        Services.AddSingleton<ILogger<RestoreFromBackupChoice>>(logger);
    }

    [Fact]
    public async Task UseFileAsync_FileTooLarge_LogsEvent1249()
    {
        var file = Substitute.For<IBrowserFile>();
        file.Size.Returns((5 * 1024 * 1024) + 1L);
        var cut = RenderComponentUnderTest();

        await cut.InvokeAsync(() => cut.Instance.UseFileAsync(file));

        logger.Entries.Should().ContainSingle()
            .Which.Should().Be((1249, LogLevel.Information));
        cut.Markup.Should().Contain("Filen er for stor.");
    }

    [Fact]
    public async Task UseFileAsync_ReadFails_LogsEvent1248()
    {
        var file = Substitute.For<IBrowserFile>();
        file.Size.Returns(10L);
        file.OpenReadStream(Arg.Any<long>(), Arg.Any<CancellationToken>())
            .Throws(new IOException("Læsefejl"));
        var cut = RenderComponentUnderTest();

        await cut.InvokeAsync(() => cut.Instance.UseFileAsync(file));

        logger.Entries.Should().ContainSingle()
            .Which.Should().Be((1248, LogLevel.Error));
        cut.Markup.Should().Contain("Filen kunne ikke læses.");
    }

    private IRenderedComponent<RestoreFromBackupChoice> RenderComponentUnderTest() =>
        Render<RestoreFromBackupChoice>(parameters => parameters
            .Add(p => p.Session, new BackupImportSession())
            .Add(p => p.UserId, "user-1")
            .Add(p => p.Email, "bruger@test.dk")
            .Add(p => p.SelectedLayer, GardenAccessLevel.Planlaegger)
            .Add(p => p.SelectedCategory, AccessCategory.Editor));

    private sealed class ListLogger : ILogger<RestoreFromBackupChoice>
    {
        public List<(int EventId, LogLevel Level)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => Entries.Add((eventId.Id, logLevel));
    }
}