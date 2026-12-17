namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;

/// <summary>
/// Kodebag til siden <c>/Account/ForgotPassword</c>, som er statisk server-renderet og offentlig.
/// Lader en bruger angive sin e-mail og få sendt et link til nulstilling af adgangskoden.
/// Siden afslører ikke, om e-mailen findes: alle udfald omdirigeres til <c>Account/ForgotPasswordConfirmation</c>.
/// </summary>
public partial class ForgotPassword
{
    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    [LoggerMessage(EventId = 1229, Level = LogLevel.Information, Message = "Password reset link requested for user with ID '{UserId}'. Delivery failures are logged by the email sender.")]
    static partial void PasswordResetLinkRequested(ILogger logger, string UserId);

    protected override void OnInitialized() => Input ??= new();

    /// <summary>
    /// Håndterer en gyldig indsendelse af formularen "forgot-password". Slår brugeren op via e-mail.
    /// Findes brugeren ikke, eller er e-mailen ikke bekræftet, omdirigeres straks til
    /// <c>Account/ForgotPasswordConfirmation</c> uden at sende noget. Ellers genereres et nulstillingstoken,
    /// som Base64Url-kodes (UTF-8) og lægges som <c>code</c> i et absolut link til <c>Account/ResetPassword</c>.
    /// Linket HTML-encodes og sendes via <c>IEmailSender.SendPasswordResetLinkAsync</c>, hvorefter der
    /// omdirigeres til <c>Account/ForgotPasswordConfirmation</c>.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når afsendelsen er forsøgt (eller opslaget viste, at der ikke skal sendes), og siden er omdirigeret. Om mailen faktisk blev afsendt, kan siden ikke se: <c>IEmailSender.SendPasswordResetLinkAsync</c> returnerer ikke noget udfald.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.FindByEmailAsync</c>, <c>IsEmailConfirmedAsync</c> og
    /// <c>GeneratePasswordResetTokenAsync</c> ved databasefejl.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// Implicit fra <c>GeneratePasswordResetTokenAsync</c>, hvis der ikke er registreret en tokenudbyder til nulstilling af adgangskode.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>IdentityEmailSender</c> → <c>SmtpUserEmailSender.SendAsync</c>, hvis e-mail eller link er tomt.
    /// Kan ikke ske i praksis: <c>Input.Email</c> er <c>[Required]</c>, og linket er altid udfyldt.
    /// </exception>
    private async Task OnValidSubmitAsync()
    {
        var user = await UserManager.FindByEmailAsync(Input.Email);
        if (user is null || !await UserManager.IsEmailConfirmedAsync(user))
        {
            RedirectManager.RedirectTo("Account/ForgotPasswordConfirmation");
            return;
        }

        var code = await UserManager.GeneratePasswordResetTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        var callbackUrl = NavigationManager.GetUriWithQueryParameters(
            NavigationManager.ToAbsoluteUri("Account/ResetPassword").AbsoluteUri,
            new Dictionary<string, object?> { ["code"] = code });

        await EmailSender.SendPasswordResetLinkAsync(user, Input.Email, HtmlEncoder.Default.Encode(callbackUrl));
        PasswordResetLinkRequested(Logger, user.Id);

        RedirectManager.RedirectTo("Account/ForgotPasswordConfirmation");
    }

    /// <summary>
    /// Formularmodel for formularen "forgot-password" (bindes via <c>[SupplyParameterFromForm]</c>).
    /// Valideringsbeskeder kommer fra <c>AccountMessages</c>.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>
        /// Den e-mail, som nulstillingslinket sendes til. Påkrævet og skal være en gyldig e-mailadresse.
        /// Vises med navnet "E-mail".
        /// </summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [EmailAddress(ErrorMessage = AccountMessages.InvalidEmail)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = "";
    }
}
