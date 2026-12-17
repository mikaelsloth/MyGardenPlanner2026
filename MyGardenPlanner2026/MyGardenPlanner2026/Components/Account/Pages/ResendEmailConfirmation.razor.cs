namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;

/// <summary>
/// Kodebag til siden <c>/Account/ResendEmailConfirmation</c>, som er statisk server-renderet og offentlig.
/// Lader en bruger få sendt et nyt bekræftelseslink til sin e-mail. Siden viser samme besked, uanset
/// om e-mailen tilhører en bruger, så den ikke afslører, hvilke e-mails der er registreret.
/// </summary>
public partial class ResendEmailConfirmation
{
    private string? message;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    [LoggerMessage(EventId = 1233, Level = LogLevel.Information, Message = "Confirmation email resent for user with ID '{UserId}'.")]
    static partial void ConfirmationEmailResent(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1234, Level = LogLevel.Information, Message = "Confirmation email resend requested for an unknown email address.")]
    static partial void ConfirmationResendUnknownEmail(ILogger logger);

    protected override void OnInitialized() => Input ??= new();

    /// <summary>
    /// Håndterer en gyldig indsendelse af formularen. Slår brugeren op på <c>Input.Email</c>. Findes brugeren ikke,
    /// sættes den samme besked som ved succes, og der sendes ingen mail. Ellers genereres et
    /// e-mailbekræftelses-token (UTF-8, Base64Url-kodet), og der bygges en absolut URL til
    /// <c>Account/ConfirmEmail</c> med <c>userId</c> og <c>code</c>. URL'en HTML-encodes og sendes via
    /// <c>IEmailSender.SendConfirmationLinkAsync</c>. Til sidst sættes <c>message</c> til
    /// "Bekræftelses-e-mail sendt. Tjek venligst din e-mail.". Siden kontrollerer ikke, om e-mailen allerede er bekræftet,
    /// og kan ikke se, om selve afsendelsen fejlede (implementeringen af <c>IEmailSender</c> afgør det).
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når mailen er afsendt, eller beskeden er sat.</returns>
    /// <exception cref="ArgumentNullException">
    /// Implicit fra <c>UserManager.FindByEmailAsync</c> og <c>GenerateEmailConfirmationTokenAsync</c>, hvis e-mail
    /// eller bruger er <c>null</c>. Kan ikke forekomme efter validering (<c>[Required]</c>).
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// Implicit fra <c>GenerateEmailConfirmationTokenAsync</c>, hvis der ikke er registreret en token-provider
    /// til e-mailbekræftelse.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>IEmailSender.SendConfirmationLinkAsync</c> (<c>IdentityEmailSender</c> → <c>EmailTemplates</c>
    /// og <c>SmtpUserEmailSender</c>), hvis modtager eller link er tomt.
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>FindByEmailAsync</c>, <c>GetUserIdAsync</c> og <c>GenerateEmailConfirmationTokenAsync</c> ved databasefejl.
    /// </exception>
    private async Task OnValidSubmitAsync()
    {
        var user = await UserManager.FindByEmailAsync(Input.Email!);
        if (user is null)
        {
            ConfirmationResendUnknownEmail(Logger);
            message = "Bekræftelses-e-mail sendt. Tjek venligst din e-mail.";
            return;
        }

        var userId = await UserManager.GetUserIdAsync(user);
        var code = await UserManager.GenerateEmailConfirmationTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        var callbackUrl = NavigationManager.GetUriWithQueryParameters(
            NavigationManager.ToAbsoluteUri("Account/ConfirmEmail").AbsoluteUri,
            new Dictionary<string, object?> { ["userId"] = userId, ["code"] = code });
        await EmailSender.SendConfirmationLinkAsync(user, Input.Email, HtmlEncoder.Default.Encode(callbackUrl));
        ConfirmationEmailResent(Logger, userId);

        message = "Bekræftelses-e-mail sendt. Tjek venligst din e-mail.";
    }

    /// <summary>
    /// Formularmodel for formularen "resend-email-confirmation" (bindes via <c>[SupplyParameterFromForm]</c>).
    /// Valideringsbeskeder kommer fra <c>AccountMessages</c>.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>Den e-mail, der skal have et nyt bekræftelseslink. Påkrævet og skal være en gyldig e-mailadresse.</summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [EmailAddress(ErrorMessage = AccountMessages.InvalidEmail)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = "";
    }
}
