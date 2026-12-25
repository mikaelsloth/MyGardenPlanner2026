namespace MyGardenPlanner2026.Tests.UI.Components.Layout;

using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Components.Layout;
using MyGardenPlanner2026.Configuration.Extensions;
using MyGardenPlanner2026.Core.Contracts.Admin;
using NSubstitute;
using System.Security.Claims;
using Xunit;

public class AdminNavMenuTests : BunitContext
{
    private readonly IAuthorizationService authorizationService = Substitute.For<IAuthorizationService>();
    private readonly IAuditLogExportJobService exportJobService = Substitute.For<IAuditLogExportJobService>();
    private readonly ILogger<AdminNavMenu> logger = Substitute.For<ILogger<AdminNavMenu>>();

    public AdminNavMenuTests()
    {
        Services.AddSingleton(authorizationService);
        Services.AddSingleton(exportJobService);
        Services.AddSingleton(logger);
        logger.IsEnabled(Arg.Any<LogLevel>()).Returns(true);

        exportJobService.CountUnseenCompletedAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(0));

        // Default: alle policies fejler, medmindre andet er sat op eksplicit i den enkelte test.
        authorizationService
            .AuthorizeAsync(Arg.Any<ClaimsPrincipal>(), Arg.Any<object>(), Arg.Any<string>())
            .Returns(AuthorizationResult.Failed());
    }

    private void SetSucceedingPolicies(params string[] policyNames)
    {
        foreach (var policy in policyNames)
        {
            authorizationService
                .AuthorizeAsync(Arg.Any<ClaimsPrincipal>(), Arg.Any<object>(), Arg.Is<string>(p => p == policy))
                .Returns(AuthorizationResult.Success());
        }
    }

    private IRenderedComponent<AdminNavMenu> RenderWithAuthState() =>
        Render<AdminNavMenu>(p => p.AddCascadingValue(TestPrincipals.CreateAuthStateAsync()));

    [Fact]
    public void AllPoliciesSucceed_RendersAllFourNavLinks()
    {
        SetSucceedingPolicies(
            AuthorizationServicesExtensions.RequireGlobalAdminPolicy,
            AuthorizationServicesExtensions.RequirePolicyAdminPolicy,
            AuthorizationServicesExtensions.RequireAnyAdminRolePolicy,
            AuthorizationServicesExtensions.RequireAuditViewerPolicy);

        var cut = RenderWithAuthState();

        cut.FindAll("a.nav-link-item").Should().HaveCount(4);
    }

    [Fact]
    public void OnlyAuditViewerPolicySucceeds_RendersOnlyAuditLogLink()
    {
        SetSucceedingPolicies(AuthorizationServicesExtensions.RequireAuditViewerPolicy);

        var cut = RenderWithAuthState();

        var link = cut.FindAll("a.nav-link-item").Should().ContainSingle().Subject;
        link.TextContent.Trim().Should().Be("AuditLog");
        link.GetAttribute("href").Should().Be("admin/audit-log");
    }

    [Fact]
    public void NoPoliciesSucceed_RendersNoLinks()
    {
        var cut = RenderWithAuthState();

        cut.FindAll("a.nav-link-item").Should().BeEmpty();
    }

    [Fact]
    public void NullAuthenticationStateTask_RendersNoLinks_WithoutCallingAuthorizationService()
    {
        var cut = Render<AdminNavMenu>();

        cut.FindAll("a.nav-link-item").Should().BeEmpty();
        _ = authorizationService.DidNotReceive().AuthorizeAsync(
            Arg.Any<ClaimsPrincipal>(), Arg.Any<object?>(), Arg.Any<string>());
    }

    [Fact]
    public void JitRequestsLink_UsesAnyAdminRolePolicy()
    {
        // Bekræfter blot at nav-menuen spørger på RequireAnyAdminRolePolicy for
        // JIT-siden -- selve JIT-vs-direkte-rolle-logikken ligger i
        // AnyAdminRoleAuthorizationHandler og duplikeres bevidst ikke her.
        SetSucceedingPolicies(AuthorizationServicesExtensions.RequireAnyAdminRolePolicy);

        var cut = RenderWithAuthState();

        var link = cut.FindAll("a.nav-link-item").Should().ContainSingle().Subject;
        link.GetAttribute("href").Should().Be("admin/jit-requests");
    }

    [Fact]
    public void AuditViewerPolicySucceeds_UnseenExportJobsExist_ShowsBadgeWithCount()
    {
        SetSucceedingPolicies(AuthorizationServicesExtensions.RequireAuditViewerPolicy);
        exportJobService.CountUnseenCompletedAsync("user-1", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(3));

        var cut = RenderWithAuthState();

        cut.Find("a.nav-link-item .nav-badge").TextContent.Trim().Should().Be("3");
    }

    [Fact]
    public void AuditViewerPolicySucceeds_NoUnseenExportJobs_DoesNotShowBadge()
    {
        SetSucceedingPolicies(AuthorizationServicesExtensions.RequireAuditViewerPolicy);

        var cut = RenderWithAuthState();

        cut.FindAll(".nav-badge").Should().BeEmpty();
    }

    [Fact]
    public void AuditViewerPolicyFails_DoesNotCallCountUnseenCompletedAsync()
    {
        RenderWithAuthState();

        _ = exportJobService.DidNotReceive().CountUnseenCompletedAsync(
            Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public void NullAuthenticationStateTask_DoesNotCallCountUnseenCompletedAsync()
    {
        Render<AdminNavMenu>();

        _ = exportJobService.DidNotReceive().CountUnseenCompletedAsync(
            Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    private List<object?[]> LogCalls() =>
    logger.ReceivedCalls()
        .Where(call => call.GetMethodInfo().Name == nameof(ILogger.Log))
        .Select(call => call.GetArguments())
        .ToList();

    private void SetFailingCount(Exception exception)
    {
        SetSucceedingPolicies(AuthorizationServicesExtensions.RequireAuditViewerPolicy);
        exportJobService.CountUnseenCompletedAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<int>(exception));
    }

    [Fact]
    public void CountUnseenFails_RendersLinkWithoutBadge()
    {
        SetFailingCount(new InvalidOperationException("db"));

        var cut = RenderWithAuthState();

        cut.FindAll("a.nav-link-item").Should().ContainSingle();
        cut.FindAll(".nav-badge").Should().BeEmpty();
    }

    [Fact]
    public void CountUnseenFails_LogsErrorWithEventId1244()
    {
        var exception = new InvalidOperationException("db");
        SetFailingCount(exception);

        RenderWithAuthState();

        var args = LogCalls().Should().ContainSingle().Subject;
        args[0].Should().Be(LogLevel.Error);
        ((EventId)args[1]!).Id.Should().Be(1244);
        args[3].Should().BeSameAs(exception);
    }

    [Fact]
    public void CountUnseenSucceeds_DoesNotLog()
    {
        SetSucceedingPolicies(AuthorizationServicesExtensions.RequireAuditViewerPolicy);

        RenderWithAuthState();

        LogCalls().Should().BeEmpty();
    }
}