namespace MyGardenPlanner2026.Tests.UI.Components.Account.Pages.Manage;

using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using MyGardenPlanner2026.Components.Account.Pages.Manage;
using MyGardenPlanner2026.Core.Entities;
using MyGardenPlanner2026.Tests.UI;
using NSubstitute;
using System.Net;
using System.Security.Claims;
using Xunit;

public class EmailTests : BunitContext
{
    private const string CurrentEmail = "gammel@example.dk";
    private const string NewEmail = "ny@example.dk";

    // Base64Url("token") uden padding.
    private const string EncodedToken = "dG9rZW4";

    private const string ChangeEmailForm = "form:not(#send-verification-form)";
    private const string SendVerificationForm = "#send-verification-form";
    private const string AnyConfirmationLink = "a[href*='ConfirmEmail']";
    private const string SentMessage = "Bekræftelseslink til skift af e-mail er sendt. Tjek din e-mail.";
    private const string VerificationSentMessage = "Bekræftelses-e-mail er sendt. Tjek din e-mail.";

    [Fact]
    public async Task OnValidSubmitAsync_SendsConfirmationLinkToNewEmailWithoutShowingIt()
    {
        var (_, emailSender) = Arrange();

        var cut = this.RenderWithHttpContext<Email>();
        await cut.Find("#Input\\.NewEmail").ChangeAsync(NewEmail);
        await cut.Find(ChangeEmailForm).SubmitAsync();

        cut.Markup.Should().Contain(SentMessage);
        cut.FindAll(AnyConfirmationLink).Should().BeEmpty();
        await emailSender.Received(1).SendConfirmationLinkAsync(
            Arg.Is<ApplicationUser>(u => u.Id == "user-1"),
            Arg.Is<string>(e => e == NewEmail),
            Arg.Is<string>(l => LinkHasParts(l, "Account/ConfirmEmailChange", $"email={Uri.EscapeDataString(NewEmail)}")));
    }

    [Fact]
    public async Task OnValidSubmitAsync_UnchangedEmail_ShowsUnchangedMessageAndSendsNothing()
    {
        var (userManager, emailSender) = Arrange();

        var cut = this.RenderWithHttpContext<Email>();

        // Feltet "Ny e-mail" er forudfyldt med den nuværende e-mail.
        await cut.Find(ChangeEmailForm).SubmitAsync();

        cut.Markup.Should().Contain("Din e-mail er uændret.");
        await userManager.DidNotReceive().GenerateChangeEmailTokenAsync(
            Arg.Any<ApplicationUser>(), Arg.Any<string>());
        await emailSender.DidNotReceive().SendConfirmationLinkAsync(
            Arg.Any<ApplicationUser>(), Arg.Any<string>(), Arg.Any<string>());
    }

    [Fact]
    public async Task OnSendEmailVerificationAsync_SendsVerificationLinkToCurrentEmailWithoutShowingIt()
    {
        var (_, emailSender) = Arrange(emailConfirmed: false);

        var cut = this.RenderWithHttpContext<Email>();
        await cut.Find(SendVerificationForm).SubmitAsync();

        cut.Markup.Should().Contain(VerificationSentMessage);
        cut.FindAll(AnyConfirmationLink).Should().BeEmpty();
        await emailSender.Received(1).SendConfirmationLinkAsync(
            Arg.Is<ApplicationUser>(u => u.Id == "user-1"),
            Arg.Is<string>(e => e == CurrentEmail),
            Arg.Is<string>(l => LinkHasParts(l, "Account/ConfirmEmail?") && !WebUtility.HtmlDecode(l).Contains("ConfirmEmailChange")));
    }

    // Linket sendes HTML-encodet (HtmlEncoder), så det dekodes før sammenligning.
    private static bool LinkHasParts(string encodedLink, params string[] parts)
    {
        var link = WebUtility.HtmlDecode(encodedLink);
        return link.Contains("userId=user-1")
            && link.Contains($"code={EncodedToken}")
            && parts.All(link.Contains);
    }

    private (UserManager<ApplicationUser> UserManager, IEmailSender<ApplicationUser> EmailSender) Arrange(
        bool emailConfirmed = true)
    {
        var user = new ApplicationUser { Id = "user-1" };
        var userManager = IdentityTestDoubles.CreateUserManager();

        userManager.GetUserAsync(Arg.Any<ClaimsPrincipal>()).Returns(Task.FromResult<ApplicationUser?>(user));
        userManager.GetEmailAsync(user).Returns(Task.FromResult<string?>(CurrentEmail));
        userManager.IsEmailConfirmedAsync(user).Returns(Task.FromResult(emailConfirmed));
        userManager.GetUserIdAsync(user).Returns(Task.FromResult("user-1"));
        userManager.GenerateChangeEmailTokenAsync(user, NewEmail).Returns(Task.FromResult("token"));
        userManager.GenerateEmailConfirmationTokenAsync(user).Returns(Task.FromResult("token"));

        var emailSender = Substitute.For<IEmailSender<ApplicationUser>>();
        Services.AddSingleton(userManager);
        Services.AddSingleton(emailSender);
        this.UseIdentityRedirectManager();

        return (userManager, emailSender);
    }
}