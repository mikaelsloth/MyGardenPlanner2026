namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using System.ComponentModel.DataAnnotations;
using System.Text;

/// <summary>
/// Kodebag til siden <c>/Account/ResetPassword</c>, som er statisk server-renderet og offentlig.
/// Lader brugeren vælge en ny adgangskode med det nulstillingstoken, der er sendt til brugerens e-mail.
/// Tokenet læses fra query-parameteren <c>code</c> (Base64Url-kodet).
/// </summary>
public partial class ResetPassword
{
    private IEnumerable<IdentityError>? identityErrors;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    [SupplyParameterFromQuery]
    private string? Code { get; set; }

    private string? Message => identityErrors is null ? null : $"Error: {string.Join(", ", identityErrors.Select(error => error.Description))}";

    [LoggerMessage(EventId = 1230, Level = LogLevel.Information, Message = "User with ID '{UserId}' reset their password successfully.")]
    static partial void PasswordReset(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1231, Level = LogLevel.Warning, Message = "User with ID '{UserId}' failed to reset password. Error codes: {ErrorCodes}.")]
    static partial void PasswordResetFailed(ILogger logger, string UserId, string ErrorCodes);

    [LoggerMessage(EventId = 1232, Level = LogLevel.Warning, Message = "A password reset was submitted for an unknown user and redirected to the confirmation page.")]
    static partial void PasswordResetUserNotFound(ILogger logger);

    /// <summary>
    /// Opretter <c>Input</c>, hvis formularen ikke er postet. Mangler query-parameteren <c>code</c>, omdirigeres til
    /// <c>Account/InvalidPasswordReset</c>. Ellers Base64Url-dekodes <c>code</c>, tolkes som UTF-8 og gemmes i
    /// <c>Input.Code</c>. Kører også, når formularen postes, så <c>Input.Code</c> er sat, før
    /// <c>OnValidSubmitAsync</c> kaldes.
    /// </summary>
    /// <exception cref="FormatException">
    /// Implicit fra <c>WebEncoders.Base64UrlDecode</c>, når <c>code</c> ikke er gyldig Base64Url. Fejlen fanges ikke.
    /// </exception>
    protected override void OnInitialized()
    {
        Input ??= new();

        if (Code is null)
        {
            RedirectManager.RedirectTo("Account/InvalidPasswordReset");
            return;
        }

        Input.Code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(Code));
    }

    /// <summary>
    /// Håndterer en gyldig indsendelse af formularen "reset-password". Findes e-mailen ikke, logges
    /// <c>PasswordResetUserNotFound</c>, og der omdirigeres til <c>Account/ResetPasswordConfirmation</c> uden at afsløre,
    /// at e-mailen er ukendt. Ellers nulstilles adgangskoden via <c>UserManager.ResetPasswordAsync</c> med
    /// <c>Input.Code</c> og <c>Input.Password</c>. Ved succes logges <c>PasswordReset</c>, og der omdirigeres til
    /// <c>Account/ResetPasswordConfirmation</c>. Ved fejl logges <c>PasswordResetFailed</c> (kun fejlkoder), og
    /// Identity-fejlene gemmes i <c>identityErrors</c>, så <c>Message</c> viser dem (kommasepareret, med præfikset
    /// "Error: "). Siden forbliver på formularen. E-mailadressen logges aldrig.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når brugeren er omdirigeret, eller fejlene er sat.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>FindByEmailAsync</c> og <c>ResetPasswordAsync</c> ved databasefejl.
    /// </exception>
    private async Task OnValidSubmitAsync()
    {
        var user = await UserManager.FindByEmailAsync(Input.Email);
        if (user is null)
        {
            PasswordResetUserNotFound(Logger);
            RedirectManager.RedirectTo("Account/ResetPasswordConfirmation");
            return;
        }

        var result = await UserManager.ResetPasswordAsync(user, Input.Code, Input.Password);
        if (result.Succeeded)
        {
            PasswordReset(Logger, user.Id);
            RedirectManager.RedirectTo("Account/ResetPasswordConfirmation");
            return;
        }

        PasswordResetFailed(Logger, user.Id, string.Join(",", result.Errors.Select(error => error.Code)));
        identityErrors = result.Errors;
    }

    /// <summary>
    /// Formularmodel for formularen "reset-password" (bindes via <c>[SupplyParameterFromForm]</c>).
    /// Valideringsbeskeder kommer fra <c>AccountMessages</c>.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>Brugerens e-mail. Påkrævet og skal være en gyldig e-mailadresse.</summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [EmailAddress(ErrorMessage = AccountMessages.InvalidEmail)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = "";

        /// <summary>Den nye adgangskode. Påkrævet og mellem 6 og 100 tegn (<c>DataType.Password</c>).</summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [StringLength(100, ErrorMessage = AccountMessages.PasswordsLength, MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Adgangskode")]
        public string Password { get; set; } = "";

        /// <summary>
        /// Gentagelse af den nye adgangskode. Skal være identisk med <c>Password</c> (<c>[Compare]</c>).
        /// Har ikke <c>[Required]</c>: en tom bekræftelse afvises af <c>[Compare]</c>, når adgangskoden er udfyldt.
        /// </summary>
        [DataType(DataType.Password)]
        [Display(Name = "Bekræft adgangskode")]
        [Compare(nameof(Password), ErrorMessage = AccountMessages.PasswordsDoNotMatch)]
        public string ConfirmPassword { get; set; } = "";

        /// <summary>
        /// Nulstillingstokenet (UTF-8-dekodet). Påkrævet. Sættes i <c>OnInitialized</c> fra query-parameteren
        /// <c>code</c> og sendes med i et skjult felt.
        /// </summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [Display(Name = "Nulstillingskode")]
        public string Code { get; set; } = "";
    }
}
