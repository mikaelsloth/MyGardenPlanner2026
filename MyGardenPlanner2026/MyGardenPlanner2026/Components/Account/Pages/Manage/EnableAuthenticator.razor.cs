namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;

/// <summary>
/// Statisk SSR-side (<c>/Account/Manage/EnableAuthenticator</c>), hvor en logget ind bruger
/// opsætter en authenticator-app til totrinsbekræftelse (2FA). Siden viser den delte nøgle,
/// verificerer den indtastede bekræftelseskode og aktiverer 2FA. Har brugeren ingen
/// gendannelseskoder, genereres 10, som vises på samme URL via <c>ShowRecoveryCodes</c>.
/// </summary>
public partial class EnableAuthenticator
{
    private static readonly CompositeFormat AuthenticatorUriFormat = CompositeFormat.Parse("otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6");

    private string? message;

    private ApplicationUser? user;

    private string? sharedKey;

    private string? authenticatorUri;

    private IEnumerable<string>? recoveryCodes;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    [LoggerMessage(EventId = 1015, Level = LogLevel.Information, Message = "User with ID '{UserId}' has enabled 2FA with an authenticator app.")]
    static partial void TwoFactorEnabled(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1194, Level = LogLevel.Warning, Message = "User with ID '{UserId}' entered an invalid authenticator verification code while enabling 2FA.")]
    static partial void InvalidVerificationCodeEntered(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1195, Level = LogLevel.Information, Message = "User with ID '{UserId}' generated initial recovery codes while enabling 2FA.")]
    static partial void InitialRecoveryCodesGenerated(ILogger logger, string UserId);

    /// <summary>
    /// Initialiserer formularmodellen, henter den aktuelle bruger og indlæser den delte nøgle
    /// til visning. Findes brugeren ikke, omdirigeres til <c>Account/InvalidUser</c>, og
    /// indlæsningen springes over.
    /// </summary>
    /// <remarks>
    /// Projektet har <c>BlazorDisableThrowNavigationException</c> = true, så omdirigeringen
    /// afbryder ikke metoden. Derfor står der et eksplicit <c>return</c> efter den.
    /// </remarks>
    /// <returns>En <see cref="Task"/>, der fuldføres, når brugeren og nøglen er indlæst, eller omdirigeringen er udført.</returns>
    /// <exception cref="NullReferenceException">Hvis den kaskaderende parameter <c>HttpContext</c> ikke er leveret.</exception>
    /// <exception cref="ArgumentNullException">Hvis brugeren ikke har en e-mailadresse (se <see cref="LoadSharedKeyAndQrCodeUriAsync"/>).</exception>
    /// <exception cref="NotSupportedException">Hvis brugerlageret ikke understøtter authenticator-nøgler.</exception>
    protected override async Task OnInitializedAsync()
    {
        Input ??= new();

        user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        await LoadSharedKeyAndQrCodeUriAsync(user);
    }

    /// <summary>
    /// Håndterer en gyldigt udfyldt formular. Fjerner mellemrum og bindestreger fra koden og
    /// verificerer den mod brugerens authenticator-nøgle. Ved gyldig kode aktiveres 2FA, og
    /// begivenheden logges (EventId 1015). Har brugeren ingen gendannelseskoder, genereres 10
    /// nye, som vises på siden. Ellers omdirigeres til
    /// <c>Account/Manage/TwoFactorAuthentication</c> med statusbeskeden "Din authenticator-app er bekræftet.".
    /// Ved ugyldig kode sættes fejlbeskeden "Error: Bekræftelseskoden er ugyldig.", og siden vises igen.
    /// Findes brugeren ikke, omdirigeres til <c>Account/InvalidUser</c>.
    /// </summary>
    /// <remarks>
    /// Returværdien fra <c>SetTwoFactorEnabledAsync</c> kontrolleres ikke. Fejl fra brugerlageret
    /// (fx databasefejl) fanges ikke her.
    /// </remarks>
    /// <returns>En <see cref="Task"/>, der fuldføres, når formularen er behandlet.</returns>
    /// <exception cref="NotSupportedException">Hvis token-udbyderen ikke er registreret, eller brugerlageret ikke understøtter totrinsbekræftelse eller gendannelseskoder.</exception>
    private async Task OnValidSubmitAsync()
    {
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        // Strip spaces and hyphens
        var verificationCode = Input.Code.Replace(" ", string.Empty).Replace("-", string.Empty);

        var is2faTokenValid = await UserManager.VerifyTwoFactorTokenAsync(
            user, UserManager.Options.Tokens.AuthenticatorTokenProvider, verificationCode);

        if (!is2faTokenValid)
        {
            InvalidVerificationCodeEntered(Logger, await UserManager.GetUserIdAsync(user));
            message = AccountMessages.InvalidVerificationCode;
            return;
        }

        await UserManager.SetTwoFactorEnabledAsync(user, true);
        var userId = await UserManager.GetUserIdAsync(user);
        TwoFactorEnabled(Logger, userId);

        message = AccountMessages.AuthenticatorVerified;

        if (await UserManager.CountRecoveryCodesAsync(user) == 0)
        {
            recoveryCodes = await UserManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
            InitialRecoveryCodesGenerated(Logger, userId);
        }
        else
        {
            RedirectManager.RedirectToWithStatus("Account/Manage/TwoFactorAuthentication", message, HttpContext);
        }
    }

    /// <summary>
    /// Indlæser brugerens authenticator-nøgle (opretter en ny, hvis den mangler), formaterer den til
    /// visning i <c>sharedKey</c> og bygger <c>authenticatorUri</c> ud fra brugerens e-mailadresse.
    /// </summary>
    /// <remarks>
    /// Kaldet kan gemme en ny nøgle i databasen ved første sidevisning (<c>ResetAuthenticatorKeyAsync</c>).
    /// </remarks>
    /// <param name="user">Den aktuelle bruger.</param>
    /// <returns>En <see cref="ValueTask"/>, der fuldføres, når nøgle og URI er sat.</returns>
    /// <exception cref="ArgumentNullException">Hvis brugeren ikke har en e-mailadresse.</exception>
    /// <exception cref="NullReferenceException">Hvis nøglen stadig er null efter nulstilling (null-forgiving operator bruges).</exception>
    /// <exception cref="NotSupportedException">Hvis brugerlageret ikke understøtter authenticator-nøgler.</exception>
    private async ValueTask LoadSharedKeyAndQrCodeUriAsync(ApplicationUser user)
    {
        // Load the authenticator key & QR code URI to display on the form
        var unformattedKey = await UserManager.GetAuthenticatorKeyAsync(user);
        if (string.IsNullOrEmpty(unformattedKey))
        {
            await UserManager.ResetAuthenticatorKeyAsync(user);
            unformattedKey = await UserManager.GetAuthenticatorKeyAsync(user);
        }

        sharedKey = FormatKey(unformattedKey!);

        var email = await UserManager.GetEmailAsync(user);
        authenticatorUri = GenerateQrCodeUri(email!, unformattedKey!);
    }

    /// <summary>
    /// Formaterer en authenticator-nøgle til visning: små bogstaver i grupper på 4 tegn adskilt af mellemrum.
    /// </summary>
    /// <param name="unformattedKey">Nøglen uden formatering (Base32).</param>
    /// <returns>Den formaterede nøgle, fx <c>abcd efgh ij</c> for <c>ABCDEFGHIJ</c>.</returns>
    /// <exception cref="NullReferenceException">Hvis <paramref name="unformattedKey"/> er null.</exception>
    private static string FormatKey(string unformattedKey)
    {
        var result = new StringBuilder();
        int currentPosition = 0;
        while (currentPosition + 4 < unformattedKey.Length)
        {
            result.Append(unformattedKey.AsSpan(currentPosition, 4)).Append(' ');
            currentPosition += 4;
        }

        if (currentPosition < unformattedKey.Length)
        {
            result.Append(unformattedKey.AsSpan(currentPosition));
        }

        return result.ToString().ToLowerInvariant();
    }

    /// <summary>
    /// Bygger en <c>otpauth://totp/</c>-URI til authenticator-apps ud fra <c>AuthenticatorUriFormat</c>.
    /// Issuer og e-mail URL-kodes. Nøglen indsættes uden kodning, og koden har 6 cifre.
    /// </summary>
    /// <param name="email">Brugerens e-mailadresse (kontonavn i appen).</param>
    /// <param name="unformattedKey">Nøglen uden formatering (Base32).</param>
    /// <returns>URI'en, fx <c>otpauth://totp/Microsoft.AspNetCore.Identity.UI:bruger%40test.dk?secret=…&amp;issuer=…&amp;digits=6</c>.</returns>
    /// <exception cref="ArgumentNullException">Hvis <paramref name="email"/> er null (kastes af <c>UrlEncoder.Encode</c>).</exception>
    private string GenerateQrCodeUri(string email, string unformattedKey) => string.Format(
            CultureInfo.InvariantCulture,
            AuthenticatorUriFormat,
            UrlEncoder.Encode("Microsoft.AspNetCore.Identity.UI"),
            UrlEncoder.Encode(email),
            unformattedKey);

    /// <summary>
    /// Formularmodel til bekræftelseskoden fra authenticator-appen.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>
        /// Bekræftelseskoden fra authenticator-appen. Påkrævet, 6-7 tegn (mellemrum og bindestreger tæller
        /// med i længden; de fjernes først ved verificering). Valideringsbeskeder: "Feltet 'Bekræftelseskode'
        /// er påkrævet." og "Bekræftelseskode skal være mellem 6 og 7 tegn.".
        /// </summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [StringLength(7, ErrorMessage = AccountMessages.FieldLengthBetween, MinimumLength = 6)]
        [DataType(DataType.Text)]
        [Display(Name = "Bekræftelseskode")]
        public string Code { get; set; } = "";
    }
}
