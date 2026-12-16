namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Code-behind til siden <c>/Account/Manage/ResetAuthenticator</c>. Lader den indloggede bruger
/// nulstille sin authenticator-nøgle. Siden er statisk SSR og kræver login.
/// </summary>
public partial class ResetAuthenticator
{
    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [LoggerMessage(EventId = 1014, Level = LogLevel.Information, Message = "User with ID '{UserId}' has reset their authentication app key.")]
    static partial void AuthenticatorKeyReset(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1212, Level = LogLevel.Warning, Message = "Reset authenticator: the current user could not be loaded.")]
    static partial void ResetAuthenticatorPageUserNotLoaded(ILogger logger);

    /// <summary>
    /// Håndterer POST fra formularen "reset-authenticator". Deaktiverer 2FA, nulstiller
    /// authenticator-nøglen, logger handlingen, opdaterer login-cookien og omdirigerer til
    /// <c>Account/Manage/EnableAuthenticator</c> med <see cref="AccountMessages.AuthenticatorKeyWasReset"/>.
    /// Kan brugeren ikke indlæses, omdirigeres til <c>Account/InvalidUser</c>, og metoden afsluttes.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når handlingen og omdirigeringen er udført.</returns>
    /// <exception cref="NullReferenceException">
    /// Hvis <c>HttpContext</c> er <c>null</c> (kun muligt uden for statisk SSR).
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// Implicit fra <c>UserManager</c>, hvis brugerlageret ikke understøtter 2FA eller authenticator-nøgler
    /// (ikke verificeret mod den konfigurerede store).
    /// </exception>
    /// <exception cref="ObjectDisposedException">Implicit fra <c>UserManager</c>, hvis den er disposed.</exception>
    /// <remarks>
    /// Der kastes ingen <c>NavigationException</c>, fordi <c>BlazorDisableThrowNavigationException</c> er
    /// sat i projektfilen. Derfor afsluttes metoden eksplicit med <c>return</c> efter omdirigeringen til InvalidUser.
    /// </remarks>
    private async Task OnSubmitAsync()
    {
        var user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            ResetAuthenticatorPageUserNotLoaded(Logger);
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        await UserManager.SetTwoFactorEnabledAsync(user, false);
        await UserManager.ResetAuthenticatorKeyAsync(user);
        var userId = await UserManager.GetUserIdAsync(user);
        AuthenticatorKeyReset(Logger, userId);
        await SignInManager.RefreshSignInAsync(user);

        RedirectManager.RedirectToWithStatus(
            "Account/Manage/EnableAuthenticator",
            AccountMessages.AuthenticatorKeyWasReset,
            HttpContext);
    }
}
