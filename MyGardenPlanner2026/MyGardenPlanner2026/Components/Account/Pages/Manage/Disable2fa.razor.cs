namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Entities;
using System;

/// <summary>
/// Bekræftelsesside til deaktivering af totrinsbekræftelse (2FA) for den aktuelle bruger
/// (<c>/Account/Manage/Disable2fa</c>). Siden gengives som statisk SSR og kræver login.
/// Deaktiveringen ændrer ikke brugerens authenticator-nøgle.
/// </summary>
public partial class Disable2fa
{
    private ApplicationUser? user;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [LoggerMessage(EventId = 1016, Level = LogLevel.Information, Message = "User with ID '{UserId}' has disabled 2fa.")]
    static partial void TwoFactorDisabled(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1209, Level = LogLevel.Warning, Message = "Disable2fa page could not load a user for principal ID '{UserId}'.")]
    static partial void Disable2faPageUserNotLoaded(ILogger logger, string? UserId);

    [LoggerMessage(EventId = 1210, Level = LogLevel.Warning, Message = "User with ID '{UserId}' requested the disable-2fa page, but 2fa is not enabled.")]
    static partial void Disable2faNotEnabled(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1211, Level = LogLevel.Error, Message = "Disabling 2fa failed for user with ID '{UserId}'. Errors: {Errors}")]
    static partial void Disable2faFailed(ILogger logger, string UserId, string Errors);

    /// <summary>
    /// Indlæser den aktuelle bruger fra <see cref="HttpContext"/>. Ved GET kontrolleres desuden, at 2FA er aktiveret,
    /// før siden vises. Ved POST (indsendelse af formularen <c>disable-2fa</c>) springes 2FA-kontrollen over.
    /// Findes brugeren ikke, omdirigeres til <c>Account/InvalidUser</c> med en statusbesked.
    /// </summary>
    /// <returns>Et <see cref="Task"/>, der fuldføres, når brugeren er indlæst, eller omdirigeringen er sat.</returns>
    /// <exception cref="InvalidOperationException">
    /// Kastes eksplicit, når siden hentes med GET, og 2FA ikke er aktiveret for brugeren.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Implicit fra <c>UserManager.GetUserAsync</c>, hvis <c>HttpContext.User</c> er <c>null</c> (forekommer ikke i static SSR).
    /// </exception>
    /// <exception cref="NullReferenceException">
    /// Implicit, hvis <see cref="HttpContext"/> ikke er leveret (kun uden for static SSR; siden er udelukket fra interaktiv routing).
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// Implicit fra <c>UserManager</c>, hvis den er disposed.
    /// </exception>
    /// <remarks>
    /// Undtagelser fra Identity-store og EF Core (fx <c>DbException</c>) fra <c>GetUserAsync</c> og
    /// <c>GetTwoFactorEnabledAsync</c> propageres uændret.
    /// </remarks>
    protected override async Task OnInitializedAsync()
    {
        user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            Disable2faPageUserNotLoaded(Logger, UserManager.GetUserId(HttpContext.User));
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        if (HttpMethods.IsGet(HttpContext.Request.Method) && !await UserManager.GetTwoFactorEnabledAsync(user))
        {
            Disable2faNotEnabled(Logger, user.Id);
            throw new InvalidOperationException("Cannot disable 2FA for user as it's not currently enabled.");
        }
    }

    /// <summary>
    /// Håndterer indsendelse af formularen <c>disable-2fa</c>. Sætter <c>TwoFactorEnabled</c> til <c>false</c>,
    /// logger handlingen (EventId 1016) og omdirigerer til <c>Account/Manage/TwoFactorAuthentication</c> med statusbeskeden
    /// <see cref="AccountMessages.TwoFactorHasBeenDisabled"/>. Er brugeren ikke indlæst, omdirigeres til
    /// <c>Account/InvalidUser</c>. Authenticator-nøgle og gendannelseskoder ændres ikke.
    /// </summary>
    /// <returns>Et <see cref="Task"/>, der fuldføres, når deaktiveringen og omdirigeringen er gennemført.</returns>
    /// <exception cref="InvalidOperationException">
    /// Kastes eksplicit, når <c>UserManager.SetTwoFactorEnabledAsync</c> returnerer et mislykket
    /// <see cref="Microsoft.AspNetCore.Identity.IdentityResult"/>.
    /// Implicit fra <c>IdentityRedirectManager.RedirectToWithStatus</c>, hvis svaret allerede er startet,
    /// når statuscookien skrives.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// Implicit fra <c>UserManager</c>, hvis den er disposed.
    /// </exception>
    /// <remarks>
    /// Undtagelser fra Identity-store og EF Core (fx <c>DbException</c>) fra <c>SetTwoFactorEnabledAsync</c> og
    /// <c>GetUserIdAsync</c> propageres uændret.
    /// </remarks>
    private async Task OnSubmitAsync()
    {
        if (user is null)
        {
            Disable2faPageUserNotLoaded(Logger, UserManager.GetUserId(HttpContext.User));
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        var userId = await UserManager.GetUserIdAsync(user);
        var disable2faResult = await UserManager.SetTwoFactorEnabledAsync(user, false);
        if (!disable2faResult.Succeeded)
        {
            Disable2faFailed(Logger, userId, string.Join(", ", disable2faResult.Errors.Select(e => e.Code)));
            throw new InvalidOperationException("Unexpected error occurred disabling 2FA.");
        }

        TwoFactorDisabled(Logger, userId);
        RedirectManager.RedirectToWithStatus(
            "Account/Manage/TwoFactorAuthentication",
            AccountMessages.TwoFactorHasBeenDisabled,
            HttpContext);
    }
}
