namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Identity;
using MyGardenPlanner2026.Components.Account;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Kodebag til loginsiden (<c>/Account/Login</c>), som er statisk server-renderet. Håndterer
/// login med adgangskode eller passkey, omdirigering efter udfald og registrering af
/// fejlede/korrekte forsøg i <c>IReAuthFailureTracker</c>.
/// </summary>
public partial class Login
{
    private string? errorMessage;
    private EditContext editContext = default!;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    /// <summary>
    /// Opretter <c>Input</c>, hvis formularen ikke er postet, og bygger <c>editContext</c>.
    /// Ved GET fjernes den eksisterende eksterne login-cookie, så login starter uden rester
    /// fra et tidligere eksternt login.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når siden er initialiseret.</returns>
    /// <exception cref="InvalidOperationException">
    /// Implicit fra <c>SignOutAsync</c>, hvis skemaet <c>IdentityConstants.ExternalScheme</c> ikke er registreret.
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        Input ??= new();

        editContext = new EditContext(Input);

        if (HttpMethods.IsGet(HttpContext.Request.Method))
        {
            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
        }
    }

    /// <summary>
    /// Håndterer indsendelse af loginformularen. Rækkefølge: (1) en passkey-fejl fra browseren
    /// vises som fejlbesked, (2) passkey-login hvis <c>CredentialJson</c> er sat, ellers
    /// validering og login med e-mail/adgangskode uden lockout-tælling. Derefter:
    /// succes markerer re-autentificering, rydder fejltælleren og omdirigerer til <c>ReturnUrl</c>.
    /// Kræver 2FA omdirigeres til <c>Account/LoginWith2fa</c>. Er brugeren låst, registreres en
    /// fejl og der omdirigeres til <c>Account/Lockout</c>. Ellers registreres en fejl og
    /// <c>AccountMessages.InvalidLoginAttempt</c> vises.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når login er forsøgt og siden er omdirigeret eller har fået en fejlbesked.</returns>
    /// <exception cref="OperationCanceledException">
    /// Implicit, hvis klienten afbryder forespørgslen under validering eller registrering af fejl (<c>HttpContext.RequestAborted</c>).
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>IdentityRedirectManager.RedirectTo</c>, hvis <c>ReturnUrl</c> er en absolut URL uden for appens base-URI (ikke verificeret).
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra Identity-stores og <c>IReAuthFailureTracker</c> ved databasefejl.
    /// </exception>
    public async Task LoginUserAsync()
    {
        if (!string.IsNullOrEmpty(Input.Passkey?.Error))
        {
            errorMessage = $"Error: {Input.Passkey.Error}";
            return;
        }

        SignInResult result;
        if (!string.IsNullOrEmpty(Input.Passkey?.CredentialJson))
        {
            result = await SignInManager.PasskeySignInAsync(Input.Passkey.CredentialJson);
        }
        else
        {
            bool validate = await editContext.ValidateAsync(HttpContext.RequestAborted);
            if (!validate)
            {
                return;
            }

            result = await SignInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
        }

        if (result.Succeeded)
        {
            ReAuthenticationService.MarkReAuthenticated();
            await TrackReAuthOutcomeAsync(succeeded: true);
            PasswordLoginSucceeded(Logger);
            RedirectManager.RedirectTo(ReturnUrl);
        }
        else if (result.RequiresTwoFactor)
        {
            RedirectManager.RedirectTo(
                "Account/LoginWith2fa",
                new() { ["returnUrl"] = ReturnUrl, ["rememberMe"] = Input.RememberMe });
        }
        else if (result.IsLockedOut)
        {
            await TrackReAuthOutcomeAsync(succeeded: false);
            PasswordLoginAccountLockedOut(Logger);
            RedirectManager.RedirectTo("Account/Lockout");
        }
        else
        {
            await TrackReAuthOutcomeAsync(succeeded: false);
            errorMessage = AccountMessages.InvalidLoginAttempt;
        }
    }

    [LoggerMessage(EventId = 1002, Level = LogLevel.Information, Message = "User logged in.")]
    static partial void PasswordLoginSucceeded(ILogger logger);

    [LoggerMessage(EventId = 1008, Level = LogLevel.Warning, Message = "User account locked out.")]
    static partial void PasswordLoginAccountLockedOut(ILogger logger);

    /// <summary>
    /// Registrerer eller rydder fejlede login-forsøg i <c>IReAuthFailureTracker</c> (§4.2).
    /// Springes over, hvis <c>Input.Email</c> er tom (passkey-only login) eller brugeren ikke
    /// findes, så brugerens eksistens aldrig afsløres for klienten.
    /// </summary>
    /// <param name="succeeded">
    /// <c>true</c> rydder brugerens registrerede fejl. <c>false</c> registrerer en fejl med klientens IP-adresse fra <c>ICurrentUserAccessor</c>.
    /// </param>
    /// <returns>En <see cref="Task"/>, der fuldføres, når fejltælleren er opdateret eller metoden er sprunget over.</returns>
    /// <exception cref="OperationCanceledException">
    /// Implicit, hvis klienten afbryder forespørgslen (<c>HttpContext.RequestAborted</c>).
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>IReAuthFailureTracker</c>, hvis bruger-ID er tomt (forventes ikke for en fundet bruger).
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.FindByEmailAsync</c> og <c>IReAuthFailureTracker</c> ved databasefejl.
    /// </exception>
    private async Task TrackReAuthOutcomeAsync(bool succeeded)
    {
        if (string.IsNullOrWhiteSpace(Input.Email))
        {
            return;
        }

        var user = await UserManager.FindByEmailAsync(Input.Email);
        if (user is null)
        {
            return;
        }

        if (succeeded)
        {
            await ReAuthFailureTracker.ClearFailuresAsync(user.Id, HttpContext.RequestAborted);
        }
        else
        {
            var ip = CurrentUserAccessor.GetCurrent().IpAddress;
            await ReAuthFailureTracker.RecordFailureAsync(user.Id, ip, HttpContext.RequestAborted);
        }
    }

    /// <summary>
    /// Formularmodel for loginformularen (bindes via <c>[SupplyParameterFromForm]</c>).
    /// Valideringsbeskeder kommer fra <c>AccountMessages</c>.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>Brugerens e-mail. Påkrævet og skal være en gyldig e-mailadresse. Sendes også til passkey-forespørgslen som <c>username</c>.</summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [EmailAddress(ErrorMessage = AccountMessages.InvalidEmail)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = "";

        /// <summary>Brugerens adgangskode. Påkrævet (<c>DataType.Password</c>).</summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [DataType(DataType.Password)]
        [Display(Name = "Adgangskode")]
        public string Password { get; set; } = "";

        /// <summary>Om login-cookien skal gemmes på tværs af browsersessioner.</summary>
        [Display(Name = "Husk mig")]
        public bool RememberMe { get; set; }

        /// <summary>Passkey-data (credential-JSON eller fejl) fra <c>PasskeySubmit</c>. <c>null</c>, når formularen sendes uden passkey.</summary>
        public PasskeyInputModel? Passkey { get; set; }
    }
}