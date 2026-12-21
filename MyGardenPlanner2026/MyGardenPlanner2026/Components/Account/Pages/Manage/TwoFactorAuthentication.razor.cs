namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http.Features;

/// <summary>
/// Kodebag for siden <c>/Account/Manage/TwoFactorAuthentication</c>. Indlæser og viser brugerens
/// status for totrinsbekræftelse (2FA) og lader brugeren glemme den husket browser.
/// Siden renderes som statisk SSR og kræver login.
/// </summary>
public partial class TwoFactorAuthentication
{
    private bool canTrack;

    private bool hasAuthenticator;

    private int recoveryCodesLeft;

    private bool is2faEnabled;

    private bool isMachineRemembered;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [LoggerMessage(EventId = 1193, Level = LogLevel.Information, Message = "User with ID '{UserId}' has forgotten the 2FA-remembered browser.")]
    static partial void BrowserForgotten(ILogger logger, string? UserId);

    /// <summary>
    /// Indlæser den aktuelle brugers 2FA-status: sporingssamtykke, om der findes en authenticator-nøgle,
    /// om 2FA er aktiveret, om browseren er husket, og antallet af resterende gendannelseskoder.
    /// Kan brugeren ikke indlæses, omdirigeres der til <c>Account/InvalidUser</c> med en statusbesked,
    /// og indlæsningen stopper.
    /// </summary>
    /// <returns>Et <see cref="Task"/>, der fuldføres, når statussen er indlæst, eller omdirigeringen er udløst.</returns>
    /// <exception cref="NullReferenceException">
    /// Kastes implicit, hvis <c>HttpContext</c> er <c>null</c> (siden renderes uden HTTP-kontekst).
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// Kan kastes implicit af <c>UserManager</c>, hvis dens afhængigheder er frigivet.
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        var user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        canTrack = HttpContext.Features.Get<ITrackingConsentFeature>()?.CanTrack ?? true;
        hasAuthenticator = await UserManager.GetAuthenticatorKeyAsync(user) is not null;
        is2faEnabled = await UserManager.GetTwoFactorEnabledAsync(user);
        isMachineRemembered = await SignInManager.IsTwoFactorClientRememberedAsync(user);
        recoveryCodesLeft = await UserManager.CountRecoveryCodesAsync(user);
    }

    /// <summary>
    /// Håndterer formularen <c>forget-browser</c>: fjerner husket 2FA-status for den aktuelle browser
    /// og genindlæser siden med en statusbesked (<see cref="AccountMessages.BrowserWasForgotten"/>).
    /// </summary>
    /// <returns>Et <see cref="Task"/>, der fuldføres, når browseren er glemt, og omdirigeringen er udløst.</returns>
    /// <exception cref="InvalidOperationException">
    /// Kan kastes implicit af <c>SignInManager.ForgetTwoFactorClientAsync</c>, hvis der ikke er en aktiv
    /// <c>HttpContext</c> (ikke verificeret i frameworkets kildekode).
    /// </exception>
    /// <exception cref="NullReferenceException">
    /// Kastes implicit, hvis <c>HttpContext</c> er <c>null</c>.
    /// </exception>
    private async Task OnSubmitForgetBrowserAsync()
    {
        await SignInManager.ForgetTwoFactorClientAsync();
        if (Logger.IsEnabled(LogLevel.Information))
        {
            string? userId = UserManager.GetUserId(HttpContext.User);
            BrowserForgotten(Logger, userId);
        }

        RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.BrowserWasForgotten, HttpContext);
    }
}
