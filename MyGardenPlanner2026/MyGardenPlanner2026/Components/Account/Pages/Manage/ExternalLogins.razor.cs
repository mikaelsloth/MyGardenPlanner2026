namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using MyGardenPlanner2026.Core.Entities;

/// <summary>
/// Kodebag til siden <c>/Account/Manage/ExternalLogins</c>, som er statisk server-renderet og kræver login.
/// Viser brugerens tilknyttede eksterne logins (med "Fjern") og de konfigurerede udbydere, som endnu ikke er knyttet.
/// Håndterer også returkaldet fra udbyderen (<c>?Action=LinkLoginCallback</c>), når et nyt eksternt login knyttes til kontoen.
/// </summary>
public partial class ExternalLogins
{
    /// <summary>
    /// Værdien af query-parameteren <c>Action</c>, som endpointet <c>Account/Manage/LinkExternalLogin</c> sætter på
    /// returadressen. Når siden åbnes med GET og denne værdi, afsluttes tilknytningen af det nye eksterne login
    /// i <c>OnGetLinkLoginCallbackAsync</c>.
    /// </summary>
    public const string LinkLoginCallbackAction = "LinkLoginCallback";

    private ApplicationUser? user;

    private IList<UserLoginInfo>? currentLogins;

    private IList<AuthenticationScheme>? otherLogins;

    private bool showRemoveButton;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [SupplyParameterFromForm]
    private string? LoginProvider { get; set; }

    [SupplyParameterFromForm]
    private string? ProviderKey { get; set; }

    [SupplyParameterFromQuery]
    private string? Action { get; set; }

    [LoggerMessage(EventId = 1218, Level = LogLevel.Warning, Message = "External logins page: user with ID '{UserId}' could not be loaded.")]
    static partial void ExternalLoginsPageUserNotLoaded(ILogger logger, string? UserId);

    [LoggerMessage(EventId = 1219, Level = LogLevel.Information, Message = "User with ID '{UserId}' removed external login '{LoginProvider}'.")]
    static partial void ExternalLoginRemoved(ILogger logger, string UserId, string? LoginProvider);

    [LoggerMessage(EventId = 1220, Level = LogLevel.Warning, Message = "User with ID '{UserId}' failed to remove external login '{LoginProvider}'. Error codes: {ErrorCodes}.")]
    static partial void ExternalLoginRemoveFailed(ILogger logger, string UserId, string? LoginProvider, string ErrorCodes);

    [LoggerMessage(EventId = 1221, Level = LogLevel.Information, Message = "User with ID '{UserId}' added external login '{LoginProvider}'.")]
    static partial void ExternalLoginAdded(ILogger logger, string UserId, string LoginProvider);

    [LoggerMessage(EventId = 1222, Level = LogLevel.Warning, Message = "User with ID '{UserId}' failed to add external login '{LoginProvider}'. Error codes: {ErrorCodes}.")]
    static partial void ExternalLoginAddFailed(ILogger logger, string UserId, string LoginProvider, string ErrorCodes);

    [LoggerMessage(EventId = 1223, Level = LogLevel.Warning, Message = "External login info could not be loaded for user with ID '{UserId}'.")]
    static partial void ExternalLoginInfoNotLoaded(ILogger logger, string UserId);

    /// <summary>
    /// Indlæser den aktuelle bruger fra <c>HttpContext.User</c>. Kan brugeren ikke indlæses, omdirigeres til
    /// <c>Account/InvalidUser</c> med en statusbesked. Ellers indlæses brugerens eksterne logins
    /// (<c>currentLogins</c>) og de konfigurerede udbydere, brugeren endnu ikke har knyttet (<c>otherLogins</c>).
    /// "Fjern"-knapperne vises (<c>showRemoveButton</c>), hvis brugeren har en adgangskode eller mere end ét eksternt login,
    /// så brugeren ikke fjerner sin sidste loginmetode. Er forespørgslen en GET med <c>Action=LinkLoginCallback</c>,
    /// afsluttes tilknytningen via <c>OnGetLinkLoginCallbackAsync</c>. Kører også, når en remove-formular postes, så
    /// <c>user</c> er sat, før <c>OnSubmitAsync</c> kaldes.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når data er indlæst, eller siden er omdirigeret.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.GetUserAsync</c>, <c>UserManager.GetLoginsAsync</c> og
    /// <c>IUserPasswordStore.GetPasswordHashAsync</c> ved databasefejl.
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            ExternalLoginsPageUserNotLoaded(Logger, UserManager.GetUserId(HttpContext.User));
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        currentLogins = await UserManager.GetLoginsAsync(user);
        otherLogins = [.. (await SignInManager.GetExternalAuthenticationSchemesAsync()).Where(auth => currentLogins.All(ul => auth.Name != ul.LoginProvider))];

        string? passwordHash = null;
        if (UserStore is IUserPasswordStore<ApplicationUser> userPasswordStore)
        {
            passwordHash = await userPasswordStore.GetPasswordHashAsync(user, HttpContext.RequestAborted);
        }

        showRemoveButton = passwordHash is not null || currentLogins.Count > 1;

        if (HttpMethods.IsGet(HttpContext.Request.Method) && Action == LinkLoginCallbackAction)
        {
            await OnGetLinkLoginCallbackAsync();
        }
    }

    /// <summary>
    /// Håndterer indsendelse af en "Fjern"-formular. Er <c>user</c> ikke indlæst, omdirigeres til
    /// <c>Account/InvalidUser</c>. Ellers fjernes loginet (<c>LoginProvider</c>/<c>ProviderKey</c> fra formularen) via
    /// <c>UserManager.RemoveLoginAsync</c>. Ved fejl omdirigeres til samme side med
    /// <c>AccountMessages.ExternalLoginRemoveFailed</c>. Ved succes opdateres login-cookien
    /// (<c>RefreshSignInAsync</c>), og der omdirigeres til samme side med <c>AccountMessages.ExternalLoginRemoved</c>.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når loginet er fjernet (eller fjernelsen er afvist), og siden er omdirigeret.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.RemoveLoginAsync</c> og <c>SignInManager.RefreshSignInAsync</c> ved databasefejl.
    /// </exception>
    private async Task OnSubmitAsync()
    {
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        var result = await UserManager.RemoveLoginAsync(user, LoginProvider!, ProviderKey!);
        if (!result.Succeeded)
        {
            ExternalLoginRemoveFailed(Logger, user.Id, LoginProvider, string.Join(",", result.Errors.Select(error => error.Code)));
            RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.ExternalLoginRemoveFailed, HttpContext);
        }
        else
        {
            await SignInManager.RefreshSignInAsync(user);
            ExternalLoginRemoved(Logger, user.Id, LoginProvider);
            RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.ExternalLoginRemoved, HttpContext);
        }
    }

    /// <summary>
    /// Afslutter tilknytningen af et nyt eksternt login efter returkaldet fra udbyderen. Er <c>user</c> ikke indlæst,
    /// omdirigeres til <c>Account/InvalidUser</c>. Kan oplysningerne om det eksterne login ikke indlæses
    /// (<c>SignInManager.GetExternalLoginInfoAsync</c> med bruger-ID som XSRF-værdi), omdirigeres til samme side med
    /// <c>AccountMessages.ExternalLoginInfoNotLoaded</c>. Ellers tilføjes loginet via <c>UserManager.AddLoginAsync</c>:
    /// ved succes ryddes <c>ExternalScheme</c>-cookien, og der omdirigeres med <c>AccountMessages.ExternalLoginAdded</c>;
    /// ved fejl omdirigeres med <c>AccountMessages.ExternalLoginNotAdded</c> (cookien ryddes ikke).
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når siden er omdirigeret.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.AddLoginAsync</c> ved databasefejl.
    /// </exception>
    private async Task OnGetLinkLoginCallbackAsync()
    {
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        var userId = await UserManager.GetUserIdAsync(user);
        var info = await SignInManager.GetExternalLoginInfoAsync(userId);
        if (info is null)
        {
            ExternalLoginInfoNotLoaded(Logger, userId);
            RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.ExternalLoginInfoNotLoaded, HttpContext);
            return;
        }

        var result = await UserManager.AddLoginAsync(user, info);
        if (result.Succeeded)
        {
            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLoginAdded(Logger, userId, info.LoginProvider);
            RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.ExternalLoginAdded, HttpContext);
        }
        else
        {
            ExternalLoginAddFailed(Logger, userId, info.LoginProvider, string.Join(",", result.Errors.Select(error => error.Code)));
            RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.ExternalLoginNotAdded, HttpContext);
        }
    }
}
