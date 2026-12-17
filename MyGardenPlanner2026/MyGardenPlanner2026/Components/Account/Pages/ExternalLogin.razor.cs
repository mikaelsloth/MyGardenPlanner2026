namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using MyGardenPlanner2026.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

/// <summary>
/// Kodebag til siden <c>/Account/ExternalLogin</c>, som er statisk server-renderet. Siden er landingssted for en
/// ekstern udbyders callback (<c>Action=LoginCallback</c>) og kræver et gyldigt midlertidigt eksternt login-cookie.
/// Findes brugeren allerede, logges vedkommende ind. Ellers vises en formular, hvor brugeren bekræfter sin e-mail
/// og opretter en lokal konto knyttet til den eksterne udbyder.
/// </summary>
public partial class ExternalLogin
{
    /// <summary>
    /// Værdien af query-parameteren <c>Action</c>, der markerer, at udbyderen har sendt brugeren tilbage til siden.
    /// Sættes i redirect-URL'en af <c>POST /Account/PerformExternalLogin</c>.
    /// </summary>
    public const string LoginCallbackAction = "LoginCallback";

    private string? message;

    private ExternalLoginInfo? externalLoginInfo;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    [SupplyParameterFromQuery]
    private string? RemoteError { get; set; }

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    [SupplyParameterFromQuery]
    private string? Action { get; set; }

    private string? ProviderDisplayName => externalLoginInfo?.ProviderDisplayName;

    [LoggerMessage(EventId = 1003, Level = LogLevel.Information, Message = "User created an account using {Name} provider.")]
    static partial void UserCreatedAccount(ILogger logger, string? name);

    [LoggerMessage(EventId = 1001, Level = LogLevel.Information, Message = "{Name} logged in with {LoginProvider} provider.")]
    static partial void UserLoggedIn(ILogger logger, string? name, string LoginProvider);

    [LoggerMessage(EventId = 1224, Level = LogLevel.Warning, Message = "External login failed at the provider. Error: {RemoteError}.")]
    static partial void ExternalLoginRemoteError(ILogger logger, string remoteError);

    [LoggerMessage(EventId = 1225, Level = LogLevel.Warning, Message = "External login information could not be loaded.")]
    static partial void ExternalLoginInfoNotLoaded(ILogger logger);

    [LoggerMessage(EventId = 1226, Level = LogLevel.Warning, Message = "User account locked out during external login with {LoginProvider} provider.")]
    static partial void ExternalLoginAccountLockedOut(ILogger logger, string loginProvider);

    [LoggerMessage(EventId = 1227, Level = LogLevel.Warning, Message = "Failed to create user via {LoginProvider} provider. Error codes: {ErrorCodes}.")]
    static partial void ExternalLoginUserCreationFailed(ILogger logger, string loginProvider, string errorCodes);

    [LoggerMessage(EventId = 1228, Level = LogLevel.Warning, Message = "User with ID '{UserId}' was created, but the {LoginProvider} login could not be added. Error codes: {ErrorCodes}.")]
    static partial void ExternalLoginAddLoginFailed(ILogger logger, string userId, string loginProvider, string errorCodes);

    /// <summary>
    /// Opretter <c>Input</c>, hvis formularen ikke er postet, og håndterer sidens indgangsscenarier i rækkefølge:
    /// er <c>RemoteError</c> sat, omdirigeres til <c>Account/Login</c> med en fejlbesked. Kan
    /// <c>SignInManager.GetExternalLoginInfoAsync</c> ikke indlæse oplysningerne, omdirigeres til <c>Account/Login</c>
    /// med en fejlbesked. Ved GET med <c>Action=LoginCallback</c> kaldes <c>OnLoginCallbackAsync</c>; ved øvrige GET
    /// omdirigeres til <c>Account/Login</c>. Ved POST (formularen) er <c>externalLoginInfo</c> sat, før
    /// <c>OnValidSubmitAsync</c> kaldes.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når oplysningerne er indlæst, eller siden er omdirigeret.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>OnLoginCallbackAsync</c> (<c>ExternalLoginSignInAsync</c>) ved databasefejl.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>IdentityRedirectManager.RedirectTo</c> (via <c>NavigationManager.ToBaseRelativePath</c>), hvis
    /// <c>ReturnUrl</c> er en absolut URL uden for appens base-URI.
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        Input ??= new();

        if (RemoteError is not null)
        {
            ExternalLoginRemoteError(Logger, RemoteError);
            RedirectManager.RedirectToWithStatus("Account/Login", $"Error: Fejl fra ekstern udbyder: {RemoteError}", HttpContext);
            return;
        }

        var info = await SignInManager.GetExternalLoginInfoAsync();
        if (info is null)
        {
            ExternalLoginInfoNotLoaded(Logger);
            RedirectManager.RedirectToWithStatus("Account/Login", "Error: Kunne ikke indlæse oplysninger om ekstern login.", HttpContext);
            return;
        }

        externalLoginInfo = info;

        if (HttpMethods.IsGet(HttpContext.Request.Method))
        {
            if (Action == LoginCallbackAction)
            {
                await OnLoginCallbackAsync();
                return;
            }

            RedirectManager.RedirectTo("Account/Login");
        }
    }

    /// <summary>
    /// Forsøger at logge brugeren ind med det eksterne login via <c>SignInManager.ExternalLoginSignInAsync</c>
    /// (ikke vedvarende, <c>bypassTwoFactor: true</c>). Ved succes logges hændelsen (<c>UserLoggedIn</c>), og der
    /// omdirigeres til <c>ReturnUrl</c> (tom = roden). Er kontoen låst, omdirigeres til <c>Account/Lockout</c>.
    /// Ellers (ingen lokal bruger knyttet til udbyderen, eller login ikke tilladt) forudfyldes <c>Input.Email</c> fra
    /// udbyderens e-mail-claim, hvis den findes, og formularen vises. Er <c>externalLoginInfo</c> null, omdirigeres til
    /// <c>Account/Login</c> med en fejlbesked.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når login er forsøgt, og siden er omdirigeret eller klar til visning.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>ExternalLoginSignInAsync</c> ved databasefejl.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>IdentityRedirectManager.RedirectTo</c>, hvis <c>ReturnUrl</c> er en absolut URL uden for appens base-URI.
    /// </exception>
    private async Task OnLoginCallbackAsync()
    {
        if (externalLoginInfo is null)
        {
            RedirectManager.RedirectToWithStatus("Account/Login", "Error: Kunne ikke indlæse oplysninger om ekstern login.", HttpContext);
            return;
        }

        var result = await SignInManager.ExternalLoginSignInAsync(
            externalLoginInfo.LoginProvider,
            externalLoginInfo.ProviderKey,
            isPersistent: false,
            bypassTwoFactor: true);

        if (result.Succeeded)
        {
            UserLoggedIn(Logger, externalLoginInfo.Principal.Identity?.Name,
                externalLoginInfo.LoginProvider);
            RedirectManager.RedirectTo(ReturnUrl);
            return;
        }
        else if (result.IsLockedOut)
        {
            ExternalLoginAccountLockedOut(Logger, externalLoginInfo.LoginProvider);
            RedirectManager.RedirectTo("Account/Lockout");
            return;
        }

        if (externalLoginInfo.Principal.HasClaim(c => c.Type == ClaimTypes.Email))
        {
            Input.Email = externalLoginInfo.Principal.FindFirstValue(ClaimTypes.Email) ?? "";
        }
    }

    /// <summary>
    /// Håndterer en gyldig indsendelse af formularen. Opretter en ny <c>ApplicationUser</c> med den indtastede e-mail
    /// som brugernavn og e-mail, tilknytter det eksterne login (<c>AddLoginAsync</c>) og logger hændelsen
    /// (<c>UserCreatedAccount</c>). Derefter genereres et e-mailbekræftelsestoken (Base64Url-kodet), og
    /// bekræftelseslinket til <c>Account/ConfirmEmail</c> sendes via <c>EmailSender</c>. Kræver kontoen bekræftelse
    /// (<c>RequireConfirmedAccount</c>), omdirigeres til <c>Account/RegisterConfirmation</c> med e-mailen som query.
    /// Ellers logges brugeren ind (<c>SignInAsync</c>) og omdirigeres til <c>ReturnUrl</c>. Fejler <c>CreateAsync</c>, vises
    /// Identity-fejlbeskederne i <c>message</c> (kommasepareret, med præfikset "Error: "). Er <c>externalLoginInfo</c>
    /// null, omdirigeres til <c>Account/Login</c> med en fejlbesked. Fejler <c>AddLoginAsync</c>, vises ingen besked.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når kontoen er oprettet og siden omdirigeret, eller fejlen er sat.</returns>
    /// <exception cref="InvalidOperationException">
    /// Implicit fra <c>CreateUser</c>, hvis <c>ApplicationUser</c> ikke kan instantieres.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// Implicit fra <c>GetEmailStore</c>, hvis brugerlageret ikke understøtter e-mail.
    /// </exception>
    /// <exception cref="InvalidCastException">
    /// Implicit fra <c>GetEmailStore</c>, hvis <c>UserStore</c> ikke implementerer <c>IUserEmailStore&lt;ApplicationUser&gt;</c>.
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>CreateAsync</c>, <c>AddLoginAsync</c>, <c>GetUserIdAsync</c>, <c>GenerateEmailConfirmationTokenAsync</c>
    /// og <c>SignInAsync</c> ved databasefejl.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>IdentityRedirectManager.RedirectTo</c>, hvis <c>ReturnUrl</c> er en absolut URL uden for appens base-URI.
    /// </exception>
    /// <remarks>
    /// Fejl i <c>EmailSender.SendConfirmationLinkAsync</c> (afhænger af implementeringen) håndteres ikke og slår
    /// igennem som exception, efter kontoen er oprettet.
    /// </remarks>
    private async Task OnValidSubmitAsync()
    {
        if (externalLoginInfo is null)
        {
            RedirectManager.RedirectToWithStatus("Account/Login", "Error: Kunne ikke indlæse oplysninger om ekstern login under bekræftelse.", HttpContext);
            return;
        }

        var emailStore = GetEmailStore();
        var user = CreateUser();

        await UserStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
        await emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);

        var result = await UserManager.CreateAsync(user);
        if (result.Succeeded)
        {
            result = await UserManager.AddLoginAsync(user, externalLoginInfo);
            if (result.Succeeded)
            {
                UserCreatedAccount(Logger, externalLoginInfo.LoginProvider);

                var userId = await UserManager.GetUserIdAsync(user);
                var code = await UserManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                var callbackUrl = NavigationManager.GetUriWithQueryParameters(
                    NavigationManager.ToAbsoluteUri("Account/ConfirmEmail").AbsoluteUri,
                    new Dictionary<string, object?> { ["userId"] = userId, ["code"] = code });
                await EmailSender.SendConfirmationLinkAsync(user, Input.Email, HtmlEncoder.Default.Encode(callbackUrl));

                if (UserManager.Options.SignIn.RequireConfirmedAccount)
                {
                    RedirectManager.RedirectTo("Account/RegisterConfirmation", new() { ["email"] = Input.Email });
                }
                else
                {
                    await SignInManager.SignInAsync(user, isPersistent: false, externalLoginInfo.LoginProvider);
                    RedirectManager.RedirectTo(ReturnUrl);
                }
            }
            else
            {
                ExternalLoginAddLoginFailed(Logger, user.Id, externalLoginInfo.LoginProvider,
                    string.Join(",", result.Errors.Select(error => error.Code)));
            }
        }
        else
        {
            ExternalLoginUserCreationFailed(Logger, externalLoginInfo.LoginProvider,
                string.Join(",", result.Errors.Select(error => error.Code)));
            message = $"Error: {string.Join(",", result.Errors.Select(error => error.Description))}";
        }
    }

    /// <summary>
    /// Opretter en ny, tom <see cref="ApplicationUser"/> via <see cref="Activator.CreateInstance{T}"/>.
    /// </summary>
    /// <returns>En ny <see cref="ApplicationUser"/>.</returns>
    /// <exception cref="InvalidOperationException">
    /// Hvis <see cref="ApplicationUser"/> ikke kan instantieres (abstrakt klasse eller ingen parameterløs konstruktør).
    /// </exception>
    private ApplicationUser CreateUser()
    {
        try
        {
            return Activator.CreateInstance<ApplicationUser>();
        }
        catch
        {
            throw new InvalidOperationException($"Can't create an instance of '{nameof(ApplicationUser)}'. " +
                $"Ensure that '{nameof(ApplicationUser)}' is not an abstract class and has a parameterless constructor");
        }
    }

    /// <summary>
    /// Returnerer brugerlageret som <c>IUserEmailStore&lt;ApplicationUser&gt;</c>, så e-mail kan sættes direkte på brugeren.
    /// </summary>
    /// <returns>Brugerlageret som <c>IUserEmailStore&lt;ApplicationUser&gt;</c>.</returns>
    /// <exception cref="NotSupportedException">Hvis <c>UserManager.SupportsUserEmail</c> er falsk.</exception>
    /// <exception cref="InvalidCastException">
    /// Implicit, hvis <c>UserStore</c> ikke implementerer <c>IUserEmailStore&lt;ApplicationUser&gt;</c>.
    /// </exception>
    private IUserEmailStore<ApplicationUser> GetEmailStore() => !UserManager.SupportsUserEmail
            ? throw new NotSupportedException("The default UI requires a user store with email support.")
            : (IUserEmailStore<ApplicationUser>)UserStore;

    /// <summary>
    /// Formularmodel for formularen "confirmation" (bindes via <c>[SupplyParameterFromForm]</c>).
    /// Valideringsbeskeder kommer fra <c>AccountMessages</c>.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>
        /// Brugerens e-mailadresse. Påkrævet og skal være en gyldig e-mailadresse. Forudfyldes fra udbyderens
        /// e-mail-claim ved callback. Bruges som både brugernavn og e-mail på den nye konto.
        /// </summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [EmailAddress(ErrorMessage = AccountMessages.InvalidEmail)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = "";
    }
}