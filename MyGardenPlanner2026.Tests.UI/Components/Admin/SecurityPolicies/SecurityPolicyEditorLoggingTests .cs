namespace MyGardenPlanner2026.Tests.UI.Components.Admin.SecurityPolicies;

using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Components.Domain.Admin;
using MyGardenPlanner2026.Core.Contracts.Admin;
using MyGardenPlanner2026.Tests.UI;
using NSubstitute;
using Xunit;

public class SecurityPolicyEditorLoggingTests : BunitContext
{
    [Fact]
    public void JitElevationPolicy_LoadFails_LogsAndShowsError()
    {
        var logger = Arrange<JitElevationPolicyEditor>();
        var service = Substitute.For<IJitElevationPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<JitElevationPolicyDto>(Failure()));
        Services.AddSingleton(service);

        var cut = RenderEditor<JitElevationPolicyEditor>();

        AssertLoadFailure(cut, logger, 1258);
    }

    [Fact]
    public void JitElevationPolicy_SaveFails_LogsAndShowsError()
    {
        var logger = Arrange<JitElevationPolicyEditor>();
        var service = Substitute.For<IJitElevationPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new JitElevationPolicyDto(30, 90, 5, 48)));
        service.UpdateAsync(Arg.Any<JitElevationPolicyDto>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<JitElevationPolicyDto>(Failure()));
        Services.AddSingleton(service);
        string? status = null;

        var cut = RenderEditor<JitElevationPolicyEditor>(m => status = m);
        cut.Find("button.btn-primary").Click();

        AssertSaveFailure(cut, logger, 1259);
        status.Should().BeNull();
    }

    [Fact]
    public void ReAuthenticationPolicy_LoadFails_LogsAndShowsError()
    {
        var logger = Arrange<ReAuthenticationPolicyEditor>();
        var service = Substitute.For<IReAuthenticationPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<ReAuthenticationPolicyDto>(Failure()));
        Services.AddSingleton(service);

        var cut = RenderEditor<ReAuthenticationPolicyEditor>();

        AssertLoadFailure(cut, logger, 1260);
    }

    [Fact]
    public void ReAuthenticationPolicy_SaveFails_LogsAndShowsError()
    {
        var logger = Arrange<ReAuthenticationPolicyEditor>();
        var service = Substitute.For<IReAuthenticationPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new ReAuthenticationPolicyDto(15)));
        service.UpdateAsync(Arg.Any<ReAuthenticationPolicyDto>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<ReAuthenticationPolicyDto>(Failure()));
        Services.AddSingleton(service);
        string? status = null;

        var cut = RenderEditor<ReAuthenticationPolicyEditor>(m => status = m);
        cut.Find("button.btn-primary").Click();

        AssertSaveFailure(cut, logger, 1261);
        status.Should().BeNull();
    }

    [Fact]
    public void ReAuthFailureTracker_LoadFails_LogsAndShowsError()
    {
        var logger = Arrange<ReAuthFailureTrackerEditor>();
        var service = Substitute.For<IReAuthFailureTrackerPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<ReAuthFailureTrackerPolicyDto>(Failure()));
        Services.AddSingleton(service);

        var cut = RenderEditor<ReAuthFailureTrackerEditor>();

        AssertLoadFailure(cut, logger, 1262);
    }

    [Fact]
    public void ReAuthFailureTracker_SaveFails_LogsAndShowsError()
    {
        var logger = Arrange<ReAuthFailureTrackerEditor>();
        var service = Substitute.For<IReAuthFailureTrackerPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new ReAuthFailureTrackerPolicyDto(5, 2)));
        service.UpdateAsync(Arg.Any<ReAuthFailureTrackerPolicyDto>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<ReAuthFailureTrackerPolicyDto>(Failure()));
        Services.AddSingleton(service);
        string? status = null;

        var cut = RenderEditor<ReAuthFailureTrackerEditor>(m => status = m);
        cut.Find("button.btn-primary").Click();

        AssertSaveFailure(cut, logger, 1263);
        status.Should().BeNull();
    }

    [Fact]
    public void AdminApiRateLimit_LoadFails_LogsAndShowsError()
    {
        var logger = Arrange<AdminApiRateLimitEditor>();
        var service = Substitute.For<IAdminApiRateLimitPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<AdminApiRateLimitPolicyDto>(Failure()));
        Services.AddSingleton(service);

        var cut = RenderEditor<AdminApiRateLimitEditor>();

        AssertLoadFailure(cut, logger, 1264);
    }

    [Fact]
    public void AdminApiRateLimit_SaveFails_LogsAndShowsError()
    {
        var logger = Arrange<AdminApiRateLimitEditor>();
        var service = Substitute.For<IAdminApiRateLimitPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new AdminApiRateLimitPolicyDto(100, 60, 6)));
        service.UpdateAsync(Arg.Any<AdminApiRateLimitPolicyDto>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<AdminApiRateLimitPolicyDto>(Failure()));
        Services.AddSingleton(service);
        string? status = null;

        var cut = RenderEditor<AdminApiRateLimitEditor>(m => status = m);
        cut.Find("button.btn-primary").Click();

        AssertSaveFailure(cut, logger, 1265);
        status.Should().BeNull();
    }

    [Fact]
    public void LoginRateLimit_LoadFails_LogsAndShowsError()
    {
        var logger = Arrange<LoginRateLimitEditor>();
        var service = Substitute.For<ILoginRateLimitPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<LoginRateLimitPolicyDto>(Failure()));
        Services.AddSingleton(service);

        var cut = RenderEditor<LoginRateLimitEditor>();

        AssertLoadFailure(cut, logger, 1266);
    }

    [Fact]
    public void LoginRateLimit_SaveFails_LogsAndShowsError()
    {
        var logger = Arrange<LoginRateLimitEditor>();
        var service = Substitute.For<ILoginRateLimitPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new LoginRateLimitPolicyDto(5, 60)));
        service.UpdateAsync(Arg.Any<LoginRateLimitPolicyDto>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<LoginRateLimitPolicyDto>(Failure()));
        Services.AddSingleton(service);
        string? status = null;

        var cut = RenderEditor<LoginRateLimitEditor>(m => status = m);
        cut.Find("button.btn-primary").Click();

        AssertSaveFailure(cut, logger, 1267);
        status.Should().BeNull();
    }

    [Fact]
    public void AuditLogExportJobPolicy_LoadFails_LogsAndShowsError()
    {
        var logger = Arrange<AuditLogExportJobPolicyEditor>();
        var service = Substitute.For<IAuditLogExportJobPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<AuditLogExportJobPolicyDto>(Failure()));
        Services.AddSingleton(service);

        var cut = RenderEditor<AuditLogExportJobPolicyEditor>();

        AssertLoadFailure(cut, logger, 1268);
    }

    [Fact]
    public void AuditLogExportJobPolicy_SaveFails_LogsAndShowsError()
    {
        var logger = Arrange<AuditLogExportJobPolicyEditor>();
        var service = Substitute.For<IAuditLogExportJobPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new AuditLogExportJobPolicyDto(24, 3, 50_000)));
        service.UpdateAsync(Arg.Any<AuditLogExportJobPolicyDto>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<AuditLogExportJobPolicyDto>(Failure()));
        Services.AddSingleton(service);
        string? status = null;

        var cut = RenderEditor<AuditLogExportJobPolicyEditor>(m => status = m);
        cut.Find("button.btn-primary").Click();

        AssertSaveFailure(cut, logger, 1269);
        status.Should().BeNull();
    }

    [Fact]
    public void ReloadFailsAfterSave_StillSendsStatusMessage_AndLogsLoadFailure()
    {
        var logger = Arrange<JitElevationPolicyEditor>();
        var service = Substitute.For<IJitElevationPolicyAdminService>();
        service.GetAsync(Arg.Any<CancellationToken>())
            .Returns(
                Task.FromResult(new JitElevationPolicyDto(30, 90, 5, 48)),
                Task.FromException<JitElevationPolicyDto>(Failure()));
        Services.AddSingleton(service);
        string? status = null;

        var cut = RenderEditor<JitElevationPolicyEditor>(m => status = m);
        cut.Find("button.btn-primary").Click();

        status.Should().Contain("opdateret");
        logger.Entries.Should().ContainSingle(e => e.EventId == 1258);
    }

    private static InvalidOperationException Failure() => new("Testfejl");

    private RecordingLogger<TEditor> Arrange<TEditor>() where TEditor : PolicyEditorBase
    {
        this.RegisterAdminStepUpFakes<TEditor>();
        var logger = new RecordingLogger<TEditor>();
        Services.AddSingleton<ILogger<TEditor>>(logger); // sidste registrering vinder
        return logger;
    }

    private IRenderedComponent<TEditor> RenderEditor<TEditor>(Action<string>? onStatus = null)
        where TEditor : PolicyEditorBase =>
        Render<TEditor>(p => p
            .AddCascadingValue(TestPrincipals.CreateAuthStateAsync())
            .Add(x => x.OnStatusMessage, EventCallback.Factory.Create<string>(this, m => onStatus?.Invoke(m))));

    private static void AssertLoadFailure<TEditor>(
        IRenderedComponent<TEditor> cut, RecordingLogger<TEditor> logger, int eventId)
        where TEditor : PolicyEditorBase
    {
        cut.Find(".status-danger[role=alert]").TextContent.Should().Contain("kunne ikke indlæses");
        cut.FindAll(".skeleton-card").Should().BeEmpty();
        AssertLogged(logger, eventId);
    }

    private static void AssertSaveFailure<TEditor>(
        IRenderedComponent<TEditor> cut, RecordingLogger<TEditor> logger, int eventId)
        where TEditor : PolicyEditorBase
    {
        cut.Find(".status-danger[role=alert]").TextContent.Should().Contain("fejl under gem");
        AssertLogged(logger, eventId);
    }

    private static void AssertLogged<TEditor>(RecordingLogger<TEditor> logger, int eventId)
    {
        var entry = logger.Entries.Should().ContainSingle(e => e.EventId == eventId).Subject;
        entry.Level.Should().Be(LogLevel.Error);
        entry.Exception.Should().BeOfType<InvalidOperationException>();
    }

    private sealed class RecordingLogger<T> : ILogger<T>
    {
        public List<(LogLevel Level, int EventId, Exception? Exception)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, eventId.Id, exception));
    }
}