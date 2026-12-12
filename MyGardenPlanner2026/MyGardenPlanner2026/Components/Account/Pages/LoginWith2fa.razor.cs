namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Andet trin i login for brugere med totrinsbekræftelse (2FA). Siden er statisk renderet (SSR)
/// og validerer en TOTP-kode fra brugerens authenticator-app mod den bruger, som password-trinnet
/// har lagt i 2FA-cookien. Fejlede forsøg registreres i <c>IReAuthFailureTracker</c>.
/// </summary>
public partial class LoginWith2fa
{
    private string? message;

    private ApplicationUser user = default!;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    [SupplyParameterFromQuery]
    private bool RememberMe { get; set; }

    [LoggerMessage(EventId = 1004, Level = LogLevel.Information, Message = "User with ID '{UserId}' logged in with 2fa.")]
    static partial void UserLoggedIn(ILogger logger, string? UserId);

    [LoggerMessage(EventId = 1009, Level = LogLevel.Warning, Message = "User with ID '{UserId}' account locked out.")]
    static partial void TwoFactorLoginAccountLockedOut(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1010, Level = LogLevel.Warning, Message = "Invalid authenticator code entered for user with ID '{UserId}'.")]
    static partial void InvalidAuthenticatorCodeEntered(ILogger logger, string UserId);

    /// <summary>
    /// Opretter formularmodellen, hvis den ikke er bundet fra en POST, og indlæser den bruger,
    /// der har bestået password-trinnet og afventer 2FA.
    /// </summary>
    /// <returns>En opgave, der fuldføres, når brugeren er indlæst.</returns>
    /// <exception cref="InvalidOperationException">
    /// Kastes eksplicit, når der ikke findes en igangværende 2FA-login (ingen gyldig 2FA-cookie),
    /// fx ved direkte adgang til siden. Fejlteksten er engelsk og giver HTTP 500.
    /// Implicit kan <c>SignInManager</c> også kaste, hvis <c>HttpContext</c> ikke er tilgængelig
    /// (ikke verificeret).
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        Input ??= new();

        user = await SignInManager.GetTwoFactorAuthenticationUserAsync() ??
            throw new InvalidOperationException("Unable to load two-factor authentication user.");
    }

    /// <summary>
    /// Håndterer en gyldig formularafsendelse. Fjerner mellemrum og bindestreger fra koden og
    /// forsøger 2FA-login med <c>RememberMe</c> (query) og <see cref="InputModel.RememberMachine"/>.
    /// <list type="bullet">
    /// <item><description>Succes: markerer re-auth (kun request-scope), rydder fejlforsøg, logger EventId 1004 og redirecter til <c>ReturnUrl</c>.</description></item>
    /// <item><description>Låst bruger: registrerer et fejlforsøg, logger EventId 1009 og redirecter til <c>Account/Lockout</c>.</description></item>
    /// <item><description>Ugyldig kode: registrerer et fejlforsøg, logger EventId 1010 og viser "Error: Ugyldig godkendelseskode.".</description></item>
    /// </list>
    /// </summary>
    /// <returns>En opgave, der fuldføres, når login-forsøget er behandlet og evt. redirect er udløst.</returns>
    /// <exception cref="ArgumentException">
    /// Kastes implicit af <c>ReAuthFailureTracker</c> (<c>ArgumentException.ThrowIfNullOrWhiteSpace</c>),
    /// hvis bruger-ID'et er tomt (<see cref="ArgumentNullException"/> ved null).
    /// </exception>
    /// <exception cref="NullReferenceException">
    /// Kan i teorien opstå, hvis <see cref="InputModel.TwoFactorCode"/> er <c>null</c>. Forhindres af
    /// <c>[Required]</c>, da metoden kun kaldes efter vellykket validering.
    /// </exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">
    /// Kastes implicit, hvis <c>ReAuthFailureTracker</c> ikke kan gemme eller rydde fejlforsøg i databasen.
    /// </exception>
    private async Task OnValidSubmitAsync()
    {
        var authenticatorCode = Input.TwoFactorCode!.Replace(" ", string.Empty).Replace("-", string.Empty);
        var result = await SignInManager.TwoFactorAuthenticatorSignInAsync(authenticatorCode, RememberMe, Input.RememberMachine);
        var userId = await UserManager.GetUserIdAsync(user);

        if (result.Succeeded)
        {
            ReAuthenticationService.MarkReAuthenticated();
            await ReAuthFailureTracker.ClearFailuresAsync(userId);
            UserLoggedIn(Logger, userId);
            RedirectManager.RedirectTo(ReturnUrl);
        }
        else if (result.IsLockedOut)
        {
            await RecordFailureAsync(userId);
            TwoFactorLoginAccountLockedOut(Logger, userId);
            RedirectManager.RedirectTo("Account/Lockout");
        }
        else
        {
            await RecordFailureAsync(userId);
            InvalidAuthenticatorCodeEntered(Logger, userId);
            message = "Error: Ugyldig godkendelseskode.";
        }
    }

    /// <summary>
    /// Registrerer et fejlet 2FA-forsøg for brugeren sammen med klientens IP-adresse
    /// (fra <c>ICurrentUserAccessor</c>). Når antallet af fejl i vinduet er et multiplum af
    /// tærsklen, sender trackeren en sikkerhedsalarm. Trackerens returværdi (om en alarm blev sendt)
    /// bruges ikke her.
    /// </summary>
    /// <param name="userId">Bruger-ID for den bruger, der forsøgte at logge ind.</param>
    /// <returns>En opgave, der fuldføres, når forsøget er registreret.</returns>
    /// <exception cref="ArgumentException">
    /// Kastes implicit af <c>ReAuthFailureTracker.RecordFailureAsync</c>, hvis <paramref name="userId"/>
    /// er tomt eller kun whitespace (<see cref="ArgumentNullException"/> ved null).
    /// </exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">
    /// Kastes implicit, hvis forsøget ikke kan gemmes i databasen.
    /// </exception>
    private async Task RecordFailureAsync(string userId)
    {
        var ip = CurrentUserAccessor.GetCurrent().IpAddress;
        await ReAuthFailureTracker.RecordFailureAsync(userId, ip);
    }

    /// <summary>
    /// Formularmodel for 2FA-login (bindes via <c>[SupplyParameterFromForm]</c>).
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>
        /// TOTP-koden fra authenticator-appen. Påkrævet og 6-7 tegn (7 giver plads til ét mellemrum
        /// eller én bindestreg, som fjernes før validering mod Identity).
        /// </summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [StringLength(7, ErrorMessage = AccountMessages.FieldLengthBetween, MinimumLength = 6)]
        [DataType(DataType.Text)]
        [Display(Name = "Godkendelseskode")]
        public string? TwoFactorCode { get; set; }

        /// <summary>
        /// Angiver, om enheden skal huskes, så 2FA ikke kræves ved næste login fra den.
        /// </summary>
        [Display(Name = "Husk denne enhed")]
        public bool RememberMachine { get; set; }
    }
}
