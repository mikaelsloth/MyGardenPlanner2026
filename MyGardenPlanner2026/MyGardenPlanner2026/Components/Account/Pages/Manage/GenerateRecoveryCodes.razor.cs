namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Entities;
using System;

/// <summary>
/// Kodebag for siden <c>/Account/Manage/GenerateRecoveryCodes</c> (statisk SSR).
/// Genererer 10 nye gendannelseskoder til 2FA for den indloggede bruger og viser dem via <c>ShowRecoveryCodes</c>.
/// </summary>
public partial class GenerateRecoveryCodes
{
    private string? message;

    private ApplicationUser? user;

    private IEnumerable<string>? recoveryCodes;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [LoggerMessage(EventId = 1017, Level = LogLevel.Information, Message = "User with ID '{UserId}' has generated new 2FA recovery codes.")]
    static partial void RecoveryCodesGenerated(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1213, Level = LogLevel.Warning, Message = "User with ID '{UserId}' requested new 2FA recovery codes without having 2FA enabled.")]
    static partial void TwoFactorNotEnabled(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1214, Level = LogLevel.Warning, Message = "GenerateRecoveryCodes could not load the current user.")]
    static partial void UserNotLoaded(ILogger logger);

    /// <summary>
    /// Indlæser den aktuelle bruger og kontrollerer, at totrinsbekræftelse (2FA) er aktiveret.
    /// Kører både ved GET og ved POST af formularen (statisk SSR).
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når brugeren er indlæst og 2FA-kravet er kontrolleret.</returns>
    /// <exception cref="InvalidOperationException">
    /// Kastes eksplicit, når brugeren ikke har aktiveret 2FA.
    /// </exception>
    /// <exception cref="NullReferenceException">
    /// Implicit (fra <c>HttpContext.User</c>): hvis den cascading <c>HttpContext</c> ikke er leveret.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// Implicit (fra <c>UserManager</c>): hvis brugerlageret ikke understøtter 2FA.
    /// </exception>
    /// <remarks>
    /// Findes brugeren ikke, omdirigeres til <c>Account/InvalidUser</c> via
    /// <see cref="IdentityRedirectManager.RedirectToInvalidUser"/>, og metoden returnerer.
    /// Der kastes ingen <c>NavigationException</c>, fordi <c>BlazorDisableThrowNavigationException</c> er sat.
    /// </remarks>
    protected override async Task OnInitializedAsync()
    {
        user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            UserNotLoaded(Logger);
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        var isTwoFactorEnabled = await UserManager.GetTwoFactorEnabledAsync(user);
        if (!isTwoFactorEnabled)
        {
            TwoFactorNotEnabled(Logger, await UserManager.GetUserIdAsync(user));
            throw new InvalidOperationException("Cannot generate recovery codes for user because they do not have 2FA enabled.");
        }
    }

    /// <summary>
    /// Håndterer POST af formularen <c>generate-recovery-codes</c>: genererer 10 nye gendannelseskoder,
    /// sætter statusbeskeden og logger hændelsen (EventId 1017).
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når koderne er genereret.</returns>
    /// <exception cref="NotSupportedException">
    /// Implicit (fra <c>UserManager</c>): hvis brugerlageret ikke understøtter gendannelseskoder.
    /// </exception>
    /// <remarks>
    /// Findes brugeren ikke, omdirigeres til <c>Account/InvalidUser</c>, og metoden returnerer.
    /// Returnerer Identity <c>null</c> (fejlet opdatering), forbliver <c>recoveryCodes</c> <c>null</c>,
    /// og siden viser formularen igen uden fejlbesked (se Åbne punkter).
    /// </remarks>
    private async Task OnSubmitAsync()
    {
        if (user is null)
        {
            UserNotLoaded(Logger);
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        var userId = await UserManager.GetUserIdAsync(user);
        recoveryCodes = await UserManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
        message = AccountMessages.NewRecoveryCodesGenerated;

        RecoveryCodesGenerated(Logger, userId);
    }
}
