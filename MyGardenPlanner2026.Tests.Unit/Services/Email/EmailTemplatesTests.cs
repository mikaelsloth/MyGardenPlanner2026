namespace MyGardenPlanner2026.Tests.Unit.Services.Email;

using FluentAssertions;
using MyGardenPlanner2026.Infrastructure.Services.Email;

public sealed class EmailTemplatesTests
{
    private const string EncodedLink = "https://localhost/Account/ConfirmEmail?userId=1&amp;code=abc";

    [Fact]
    public void ConfirmEmail_UsesDanishSubjectAndKeepsEncodedLinkInHref()
    {
        var content = EmailTemplates.ConfirmEmail(EncodedLink);

        content.Subject.Should().Be("Bekræft din e-mail – MyGardenPlanner");
        content.HtmlBody.Should().Contain($"href=\"{EncodedLink}\"");
    }

    [Fact]
    public void ResetPassword_UsesDanishSubjectAndKeepsEncodedLinkInHref()
    {
        var content = EmailTemplates.ResetPassword(EncodedLink);

        content.Subject.Should().Be("Nulstil din adgangskode – MyGardenPlanner");
        content.HtmlBody.Should().Contain($"href=\"{EncodedLink}\"");
    }

    [Fact]
    public void ResetPasswordCode_HtmlEncodesTheCode()
    {
        var content = EmailTemplates.ResetPasswordCode("<b>123</b>");

        content.HtmlBody.Should().Contain("&lt;b&gt;123&lt;/b&gt;");
        content.HtmlBody.Should().NotContain("<b>123</b>");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Templates_RejectBlankInput(string? value)
    {
        var confirm = () => EmailTemplates.ConfirmEmail(value!);
        var reset = () => EmailTemplates.ResetPassword(value!);
        var code = () => EmailTemplates.ResetPasswordCode(value!);

        confirm.Should().Throw<ArgumentException>();
        reset.Should().Throw<ArgumentException>();
        code.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void OwnershipTransferred_UsesGenericSubjectAndEncodesValues()
    {
        var content = EmailTemplates.OwnershipTransferred("Min <have>", "tidligere@example.dk");

        content.Subject.Should().Be("Du er blevet ejer af en have – MyGardenPlanner");
        content.HtmlBody.Should().Contain("Min &lt;have&gt;");
        content.HtmlBody.Should().NotContain("Min <have>");
        content.HtmlBody.Should().Contain("tidligere@example.dk");
    }

    [Fact]
    public void OwnershipTransferred_WithoutFormerEmail_UsesGenericWording()
    {
        var content = EmailTemplates.OwnershipTransferred("Rosenhaven", null);

        content.HtmlBody.Should().Contain("Den tidligere ejer");
        content.HtmlBody.Should().Contain("Rosenhaven");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void OwnershipTransferred_RejectsBlankGardenName(string? gardenName)
    {
        var act = () => EmailTemplates.OwnershipTransferred(gardenName!, "a@b.dk");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void BackupEmailCode_ContainsEncodedCodeLifetimeAndAttempts()
    {
        var content = EmailTemplates.BackupEmailCode("AB<D-EFGH", 360, 5);

        content.Subject.Should().Be("Din engangskode til MyGardenPlanner-backup");
        content.HtmlBody.Should().Contain("AB&lt;D-EFGH").And.Contain("360 dage").And.Contain("5 forkerte");
        content.HtmlBody.Should().NotContain("AB<D-EFGH");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void BackupEmailCode_RejectsBlankCode(string? code)
    {
        var act = () => EmailTemplates.BackupEmailCode(code!, 360, 5);

        act.Should().Throw<ArgumentException>();
    }
}