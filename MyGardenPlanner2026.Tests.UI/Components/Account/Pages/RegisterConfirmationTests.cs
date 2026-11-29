namespace MyGardenPlanner2026.Tests.UI.Components.Account.Pages;

using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using MyGardenPlanner2026.Components.Account.Pages;
using MyGardenPlanner2026.Tests.UI;
using Xunit;

public class RegisterConfirmationTests : BunitContext
{
    private const string NeutralText = "Tjek venligst din e-mail for at bekræfte din konto.";

    [Fact]
    public void NoEmailParameter_RedirectsToFrontPage()
    {
        var navMan = this.UseIdentityRedirectManager();

        this.RenderWithHttpContext<RegisterConfirmation>();

        navMan.Uri.Should().Be(navMan.BaseUri);
    }

    [Fact]
    public void WithEmailParameter_ShowsNeutralMessageAndNeverAConfirmationLink()
    {
        var navMan = this.UseIdentityRedirectManager();
        navMan.NavigateTo("/Account/RegisterConfirmation?Email=bruger@example.dk&ReturnUrl=%2Fpricing");
        var httpContext = new DefaultHttpContext();

        var cut = this.RenderWithHttpContext<RegisterConfirmation>(httpContext);

        cut.Find("p[role='alert']").TextContent.Should().Contain(NeutralText);
        cut.FindAll("a[href*='Account/ConfirmEmail']").Should().BeEmpty();
        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status200OK);
    }
}