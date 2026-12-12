namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Statisk SSR-side (<c>/Account/LoginWithRecoveryCode</c>), hvor en bruger med aktiveret
/// totrinsbekræftelse logger ind med en gendannelseskode i stedet for en godkendelseskode.
/// Kræver en igangværende 2FA-login-session (adgangskoden er allerede bekræftet i login-trinnet).
/// </summary>
public partial class LoginWithRecoveryCode
{
    private string? message;

    private ApplicationUser user = default!;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    [LoggerMessage(EventId = 1005, Level = LogLevel.Information, Message = "User with ID '{UserId}' logged in with a recovery code.")]
    static partial void UserLoggedIn(ILogger logger, string? UserId);

    [LoggerMessage(EventId = 1011, Level = LogLevel.Warning, Message = "User account locked out.")]
    static partial void RecoveryCodeLoginAccountLockedOut(ILogger logger);

    [LoggerMessage(EventId = 1013, Level = LogLevel.Warning, Message = "Invalid recovery code entered for user with ID '{UserId}'.")]
    static partial void InvalidRecoveryCodeEntered(ILogger logger, string UserId);

    /// <summary>
    /// Initialiserer formularmodellen og indlæser den bruger, der er midt i en 2FA-login-session.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når brugeren er indlæst.</returns>
    /// <exception cref="InvalidOperationException">
    /// Kastes eksplicit, hvis <c>SignInManager.GetTwoFactorAuthenticationUserAsync</c> returnerer <c>null</c>,
    /// dvs. hvis der ikke er en igangværende 2FA-login-session (fx ved direkte adgang til siden).
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        Input ??= new();

        user = await SignInManager.GetTwoFactorAuthenticationUserAsync() ??
            throw new InvalidOperationException("Unable to load two-factor authentication user.");
    }

    /// <summary>
    /// Håndterer indsendelse af en gyldigt udfyldt formular: fjerner mellemrum fra koden og forsøger login med
    /// gendannelseskoden. Ved succes markeres re-autentificering, fejltælleren ryddes, og brugeren sendes til
    /// <c>ReturnUrl</c> (eller forsiden). Ved låst bruger registreres et fejlforsøg, og brugeren sendes til
    /// <c>Account/Lockout</c>. Ved forkert eller brugt kode registreres et fejlforsøg, og en fejlbesked vises.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når login-forsøget er behandlet.</returns>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>IReAuthFailureTracker.ClearFailuresAsync</c> og <c>RecordFailureAsync</c>, hvis bruger-ID er
    /// <c>null</c> eller tomt.
    /// </exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">
    /// Implicit fra <c>IReAuthFailureTracker</c>, hvis fejltælleren ikke kan gemmes eller ryddes i databasen.
    /// </exception>
    private async Task OnValidSubmitAsync()
    {
        var recoveryCode = Input.RecoveryCode.Replace(" ", string.Empty);

        var result = await SignInManager.TwoFactorRecoveryCodeSignInAsync(recoveryCode);

        var userId = await UserManager.GetUserIdAsync(user);

        if (result.Succeeded)
        {
            ReAuthenticationService.MarkReAuthenticated();
            UserLoggedIn(Logger, userId);
            await ReAuthFailureTracker.ClearFailuresAsync(userId);
            RedirectManager.RedirectTo(ReturnUrl);
        }
        else if (result.IsLockedOut)
        {
            await RecordFailureAsync(userId);
            RecoveryCodeLoginAccountLockedOut(Logger);
            RedirectManager.RedirectTo("Account/Lockout");
        }
        else
        {
            await RecordFailureAsync(userId);
            InvalidRecoveryCodeEntered(Logger, userId);
            message = "Error: Ugyldig gendannelseskode indtastet.";
        }
    }

    /// <summary>
    /// Registrerer et fejlet forsøg for brugeren sammen med klientens IP-adresse. Antallet af fejl i vinduet kan udløse
    /// en sikkerhedsalarm (se <see cref="IReAuthFailureTracker"/>).
    /// </summary>
    /// <param name="userId">ID på den bruger, forsøget gælder.</param>
    /// <returns>En <see cref="Task"/>, der fuldføres, når fejlen er registreret.</returns>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>IReAuthFailureTracker.RecordFailureAsync</c>, hvis <paramref name="userId"/> er <c>null</c> eller tom.
    /// </exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">
    /// Implicit fra <c>IReAuthFailureTracker.RecordFailureAsync</c>, hvis fejlen ikke kan gemmes.
    /// </exception>
    private async Task RecordFailureAsync(string userId)
    {
        var ip = CurrentUserAccessor.GetCurrent().IpAddress;
        await ReAuthFailureTracker.RecordFailureAsync(userId, ip);
    }

    /// <summary>
    /// Formularmodel for gendannelseskoden.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>
        /// Gendannelseskoden, som brugeren har indtastet. Påkrævet. Mellemrum fjernes før validering mod Identity.
        /// </summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [DataType(DataType.Text)]
        [Display(Name = "Gendannelseskode")]
        public string RecoveryCode { get; set; } = "";
    }
}
