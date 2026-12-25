namespace MyGardenPlanner2026.Tests.UI.Components.Account.Shared;

using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using MyGardenPlanner2026.Components.Account;
using MyGardenPlanner2026.Components.Account.Shared;
using Xunit;

public class ShowRecoveryCodesTests : BunitContext
{
    private readonly DefaultHttpContext httpContext = new();

    private IRenderedComponent<ShowRecoveryCodes> RenderComponent(string[] codes, string? message = null) =>
        Render<ShowRecoveryCodes>(parameters => parameters
            .AddCascadingValue<HttpContext>(httpContext)
            .Add(component => component.RecoveryCodes, codes)
            .Add(component => component.StatusMessage, message));

    [Fact]
    public void ShowRecoveryCodes_RendersAllCodesAsMonospaceElements()
    {
        var cut = this.RenderWithHttpContext<ShowRecoveryCodes>(parameterBuilder: p => p
            .Add(x => x.RecoveryCodes, ["ABCD-1234", "EFGH-5678"]));

        cut.FindAll("code.recovery-code").Should().HaveCount(2);
        cut.Markup.Should().Contain("ABCD-1234");
        cut.Markup.Should().Contain("EFGH-5678");
    }

    [Fact]
    public void ShowRecoveryCodes_RendersWarningStatusMessage()
    {
        var cut = this.RenderWithHttpContext<ShowRecoveryCodes>(parameterBuilder: p => p
            .Add(x => x.RecoveryCodes, ["ABCD-1234"]));

        cut.Find(".status-warning").Should().NotBeNull();
    }

    [Fact]
    public void Renders_each_code_in_order()
    {
        var cut = this.RenderWithHttpContext<ShowRecoveryCodes>(parameterBuilder: p => p
            .Add(x => x.RecoveryCodes, ["AAAA-1111", "BBBB-2222"]));

        cut.FindAll("code.recovery-code").Select(code => code.TextContent)
            .Should().Equal("AAAA-1111", "BBBB-2222");
    }

    [Fact]
    public void Empty_codes_shows_warning_without_codes()
    {
        var cut = this.RenderWithHttpContext<ShowRecoveryCodes>(parameterBuilder: p => p
            .Add(x => x.RecoveryCodes, []));

        cut.FindAll("code.recovery-code").Should().BeEmpty();
        cut.FindAll(".status-warning").Should().ContainSingle();
    }

    [Theory]
    [InlineData("Koder genereret.", ".status-page.status-success")]
    [InlineData("Error: noget gik galt.", ".status-page.status-danger")]
    public void Shows_status_message_with_variant(string message, string selector)
    {
        var cut = this.RenderWithHttpContext<ShowRecoveryCodes>(parameterBuilder: p => p
            .Add(x => x.RecoveryCodes, [])
            .Add(x => x.StatusMessage, message));

        cut.Find(selector).TextContent.Should().Contain(message);
    }

    [Fact]
    public void Without_message_falls_back_to_status_cookie()
    {
        httpContext.Request.Headers.Cookie = $"{IdentityRedirectManager.StatusCookieName}=Gemt";

        var cut = RenderComponent([]);

        cut.Find(".status-page").TextContent.Should().Contain("Gemt");
    }

    [Fact]
    public void Without_message_and_cookie_shows_no_status()
    {
        var cut = RenderComponent([]);

        cut.FindAll(".status-page").Should().BeEmpty();
    }
}