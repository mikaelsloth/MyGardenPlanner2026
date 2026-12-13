namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

/// <summary>
/// Kodebag siden for <c>/Account/ConfirmEmailChange</c>. Bekræfter skift af e-mail via linket
/// fra bekræftelsesmailen (query: <c>UserId</c>, <c>Email</c>, <c>Code</c>), skifter e-mail og
/// brugernavn og logger brugeren ind igen. Offentlig side, statisk SSR.
/// </summary>
public partial class ConfirmEmailChange
{
    private string? message;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [SupplyParameterFromQuery]
    private string? UserId { get; set; }

    [SupplyParameterFromQuery]
    private string? Email { get; set; }

    [SupplyParameterFromQuery]
    private string? Code { get; set; }

    [LoggerMessage(EventId = 1190, Level = LogLevel.Information, Message = "User {UserId} changed email.")]
    static partial void EmailChanged(ILogger logger, string userId);

    [LoggerMessage(EventId = 1191, Level = LogLevel.Warning, Message = "Email change failed for user {UserId}.")]
    static partial void EmailChangeFailed(ILogger logger, string userId);

    [LoggerMessage(EventId = 1192, Level = LogLevel.Error, Message = "Email changed but username update failed for user {UserId}.")]
    static partial void UserNameUpdateFailed(ILogger logger, string userId);

    /// <summary>
    /// Udfører e-mailskiftet, når siden initialiseres. Mangler <c>UserId</c>, <c>Email</c> eller
    /// <c>Code</c>, redirectes til <c>Account/Login</c> med en fejlbesked i status-cookien.
    /// Ellers slås brugeren op, koden Base64Url-dekodes, e-mailen skiftes
    /// (<c>ChangeEmailAsync</c>) og brugernavnet sættes til den nye e-mail. Ved succes
    /// opdateres loginet (<c>RefreshSignInAsync</c>). Resultatet lægges i <c>message</c>
    /// og vises af <c>StatusMessage</c>. Fejlbeskeder starter med "Error".
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når e-mailskiftet er behandlet.</returns>
    /// <exception cref="NullReferenceException">
    /// <c>HttpContext</c> er <c>null</c> (siden renderes ikke som statisk SSR), og
    /// <c>RedirectToWithStatus</c> forsøger at skrive status-cookien.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// <c>RefreshSignInAsync</c> kan ikke skrive login-cookien, fordi svaret allerede er startet.
    /// </exception>
    /// <exception cref="Exception">
    /// Databasefejl fra <c>UserManager</c>-kaldene (<c>FindByIdAsync</c>, <c>ChangeEmailAsync</c>,
    /// <c>SetUserNameAsync</c>) propagerer uhåndteret.
    /// </exception>
    /// <remarks>
    /// <see cref="FormatException"/> fra <c>WebEncoders.Base64UrlDecode</c> fanges internt og giver
    /// beskeden "Error: Der opstod en fejl ved skift af e-mail." <c>ArgumentNullException</c> fra
    /// <c>FindByIdAsync</c>/<c>ChangeEmailAsync</c> kan ikke opstå, da null-parametre afvises først.
    /// </remarks>
    protected override async Task OnInitializedAsync()
    {
        if (UserId is null || Email is null || Code is null)
        {
            RedirectManager.RedirectToWithStatus(
                "Account/Login", "Error: Ugyldigt link til bekræftelse af e-mailskift.", HttpContext);
            return;
        }

        var user = await UserManager.FindByIdAsync(UserId);
        if (user is null)
        {
            message = $"Error: Kunne ikke finde bruger med ID '{UserId}'.";
            return;
        }

        string code;
        try
        {
            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(Code));
        }
        catch (FormatException)
        {
            EmailChangeFailed(Logger, user.Id);
            message = "Error: Der opstod en fejl ved skift af e-mail.";
            return;
        }

        var result = await UserManager.ChangeEmailAsync(user, Email, code);
        if (!result.Succeeded)
        {
            EmailChangeFailed(Logger, user.Id);
            message = "Error: Der opstod en fejl ved skift af e-mail.";
            return;
        }

        var setUserNameResult = await UserManager.SetUserNameAsync(user, Email);
        if (!setUserNameResult.Succeeded)
        {
            UserNameUpdateFailed(Logger, user.Id);
            message = "Error: Der opstod en fejl ved opdatering af brugernavn.";
            return;
        }

        await SignInManager.RefreshSignInAsync(user);
        EmailChanged(Logger, user.Id);
        message = "Tak, fordi du bekræftede skiftet af din e-mail.";
    }
}