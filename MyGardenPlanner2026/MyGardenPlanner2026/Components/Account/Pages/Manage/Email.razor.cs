namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using MyGardenPlanner2026.Core.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;

/// <summary>
/// Kodebag til siden <c>/Account/Manage/Email</c> (statisk SSR, kræver login). Viser brugerens
/// nuværende e-mail og bekræftelsesstatus, sender bekræftelseslink ved skift af e-mail og
/// gensender bekræftelseslink til en ubekræftet e-mail.
/// </summary>
public partial class Email
{
    private string? message;
    // Kun sat når IdentityNoOpEmailSender bruges (ingen rigtig e-mailudbyder endnu).
    private ApplicationUser? user;
    private string? email;
    private bool isEmailConfirmed;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [SupplyParameterFromForm(FormName = "change-email")]
    private InputModel Input { get; set; } = default!;

    [LoggerMessage(EventId = 1203, Level = LogLevel.Information, Message = "Email change confirmation link sent for user {UserId}.")]
    static partial void EmailChangeConfirmationSent(ILogger logger, string userId);

    [LoggerMessage(EventId = 1204, Level = LogLevel.Information, Message = "Email verification link sent for user {UserId}.")]
    static partial void EmailVerificationSent(ILogger logger, string userId);

    [LoggerMessage(EventId = 1205, Level = LogLevel.Warning, Message = "Current user could not be loaded on the email management page.")]
    static partial void EmailPageUserNotLoaded(ILogger logger);

    /// <summary>
    /// Opretter <c>Input</c>, hvis formularen ikke er postet, og indlæser den aktuelle bruger,
    /// brugerens e-mail og bekræftelsesstatus. <c>Input.NewEmail</c> forudfyldes med den nuværende
    /// e-mail, medmindre formularen allerede har en værdi. Kan brugeren ikke indlæses,
    /// omdirigeres til <c>Account/InvalidUser</c>, og metoden afsluttes.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når siden er initialiseret eller omdirigeret.</returns>
    /// <exception cref="NullReferenceException">
    /// Implicit, hvis <c>HttpContext</c> er <c>null</c> (forventes ikke under statisk SSR).
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.GetUserAsync</c>, <c>GetEmailAsync</c> og <c>IsEmailConfirmedAsync</c> ved databasefejl.
    /// </exception>
    /// <remarks>
    /// <c>NavigationException</c> fra <c>NavigateTo</c> kastes ikke, fordi
    /// <c>BlazorDisableThrowNavigationException</c> er sat i web-projektet. Derfor følger en eksplicit <c>return</c> efter omdirigeringen.
    /// </remarks>
    protected override async Task OnInitializedAsync()
    {
        Input ??= new();

        user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            EmailPageUserNotLoaded(Logger);
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        email = await UserManager.GetEmailAsync(user);
        isEmailConfirmed = await UserManager.IsEmailConfirmedAsync(user);

        Input.NewEmail ??= email;
    }

    /// <summary>
    /// Håndterer formularen <c>change-email</c> efter gyldig validering. Er den nye e-mail tom eller
    /// lig med den nuværende, sættes <c>AccountMessages.EmailUnchanged</c>, og intet sendes.
    /// Ellers genereres et skift-token (Base64Url-kodet), et bekræftelseslink til
    /// <c>Account/ConfirmEmailChange</c> (<c>userId</c>, <c>email</c>, <c>code</c>) bygges og sendes
    /// til den <em>nye</em> adresse, og <c>AccountMessages.EmailChangeConfirmationSent</c> vises.
    /// E-mailen på kontoen skiftes først, når linket bekræftes. Kan brugeren ikke indlæses,
    /// omdirigeres til <c>Account/InvalidUser</c>.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når mailen er afsendt, eller metoden er afsluttet uden afsendelse.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.GetUserIdAsync</c> og <c>GenerateChangeEmailTokenAsync</c> ved databasefejl.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// Implicit fra <c>UserManager.GenerateChangeEmailTokenAsync</c>, hvis der ikke er registreret en token-provider til e-mailskift (ikke verificeret i denne app).
    /// </exception>
    /// <exception cref="Exception">
    /// Implicit fra <c>IEmailSender.SendConfirmationLinkAsync</c>. Med <c>Email:Provider = NoOp</c> sendes intet,
    /// og der kastes forventeligt intet. Med <c>Smtp</c> sendes exceptions fra <c>IUserEmailSender.SendAsync</c> videre (ikke verificeret).
    /// </exception>
    private async Task OnValidSubmitAsync()
    {
        if (Input.NewEmail is null || Input.NewEmail == email)
        {
            message = AccountMessages.EmailUnchanged;
            return;
        }

        if (user is null)
        {
            EmailPageUserNotLoaded(Logger);
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        var userId = await UserManager.GetUserIdAsync(user);
        var code = await UserManager.GenerateChangeEmailTokenAsync(user, Input.NewEmail);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        var callbackUrl = NavigationManager.GetUriWithQueryParameters(
            NavigationManager.ToAbsoluteUri("Account/ConfirmEmailChange").AbsoluteUri,
            new Dictionary<string, object?> { ["userId"] = userId, ["email"] = Input.NewEmail, ["code"] = code });

        await EmailSender.SendConfirmationLinkAsync(user, Input.NewEmail, HtmlEncoder.Default.Encode(callbackUrl));

        EmailChangeConfirmationSent(Logger, userId);
        message = AccountMessages.EmailChangeConfirmationSent;
    }

    /// <summary>
    /// Håndterer formularen <c>send-verification</c> for en ubekræftet e-mail. Genererer et
    /// bekræftelsestoken (Base64Url-kodet), bygger et link til <c>Account/ConfirmEmail</c>
    /// (<c>userId</c>, <c>code</c>), sender det til brugerens nuværende e-mail og sætter
    /// <c>AccountMessages.EmailVerificationSent</c>. Er <c>email</c> <c>null</c>, afsluttes metoden
    /// uden handling. Kan brugeren ikke indlæses, omdirigeres til <c>Account/InvalidUser</c>.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når mailen er afsendt, eller metoden er afsluttet uden afsendelse.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.GetUserIdAsync</c> og <c>GenerateEmailConfirmationTokenAsync</c> ved databasefejl.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// Implicit fra <c>UserManager.GenerateEmailConfirmationTokenAsync</c>, hvis der ikke er registreret en e-mailbekræftelses-token-provider (ikke verificeret i denne app).
    /// </exception>
    /// <exception cref="Exception">
    /// Implicit fra <c>IEmailSender.SendConfirmationLinkAsync</c>. Med <c>Email:Provider = NoOp</c> sendes intet,
    /// og der kastes forventeligt intet. Med <c>Smtp</c> sendes exceptions fra <c>IUserEmailSender.SendAsync</c> videre (ikke verificeret).
    /// </exception>
    private async Task OnSendEmailVerificationAsync()
    {
        if (email is null)
        {
            return;
        }

        if (user is null)
        {
            EmailPageUserNotLoaded(Logger);
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        var userId = await UserManager.GetUserIdAsync(user);
        var code = await UserManager.GenerateEmailConfirmationTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        var callbackUrl = NavigationManager.GetUriWithQueryParameters(
            NavigationManager.ToAbsoluteUri("Account/ConfirmEmail").AbsoluteUri,
            new Dictionary<string, object?> { ["userId"] = userId, ["code"] = code });

        await EmailSender.SendConfirmationLinkAsync(user, email, HtmlEncoder.Default.Encode(callbackUrl));

        EmailVerificationSent(Logger, userId);
        message = AccountMessages.EmailVerificationSent;
    }

    /// <summary>
    /// Formularmodel for formularen <c>change-email</c> (bindes via <c>[SupplyParameterFromForm]</c>).
    /// Valideringsbeskeder kommer fra <c>AccountMessages</c>.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>
        /// Den nye e-mail. Påkrævet og skal være en gyldig e-mailadresse. Forudfyldes med den nuværende e-mail.
        /// </summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [EmailAddress(ErrorMessage = AccountMessages.InvalidEmail)]
        [Display(Name = "Ny e-mail")]
        public string? NewEmail { get; set; }
    }
}
