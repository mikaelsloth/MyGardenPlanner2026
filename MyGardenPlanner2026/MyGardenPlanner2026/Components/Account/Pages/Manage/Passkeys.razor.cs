namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using MyGardenPlanner2026.Core.Entities;
using System;
using System.Buffers.Text;

/// <summary>
/// Kodebag til siden <c>/Account/Manage/Passkeys</c> (statisk SSR). Viser brugerens
/// passkeys og håndterer tilføjelse, videresendelse til omdøbning og sletning.
/// </summary>
public partial class Passkeys
{
    private const int MaxPasskeyCount = 100;

    private ApplicationUser? user;

    private IList<UserPasskeyInfo>? currentPasskeys;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [SupplyParameterFromForm]
    private string? Action { get; set; }

    [SupplyParameterFromForm]
    private string? CredentialId { get; set; }

    [SupplyParameterFromForm(FormName = "add-passkey")]
    private PasskeyInputModel Input { get; set; } = default!;

    [LoggerMessage(EventId = 1196, Level = LogLevel.Information, Message = "Passkey added to user account.")]
    static partial void PasskeyAdded(ILogger logger);

    [LoggerMessage(EventId = 1197, Level = LogLevel.Warning, Message = "Passkey attestation failed; passkey not added.")]
    static partial void PasskeyAttestationFailed(ILogger logger);

    [LoggerMessage(EventId = 1198, Level = LogLevel.Warning, Message = "Passkey could not be stored on the user account.")]
    static partial void PasskeyAddFailed(ILogger logger);

    [LoggerMessage(EventId = 1199, Level = LogLevel.Information, Message = "Passkey deleted.")]
    static partial void PasskeyDeleted(ILogger logger);

    [LoggerMessage(EventId = 1200, Level = LogLevel.Warning, Message = "Passkey could not be deleted.")]
    static partial void PasskeyDeleteFailed(ILogger logger);

    /// <summary>
    /// Opretter <see cref="Input"/> hvis den mangler, indlæser den aktuelle bruger fra
    /// <c>HttpContext.User</c> og henter brugerens registrerede passkeys.
    /// Kan brugeren ikke indlæses, omdirigeres til <c>Account/InvalidUser</c>, og passkeys indlæses ikke.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når brugeren og passkeys er indlæst, eller omdirigeringen er udført.</returns>
    /// <exception cref="NullReferenceException">
    /// Implicit: hvis <c>HttpContext</c> ikke er leveret (fx ved interaktiv rendering).
    /// </exception>
    /// <remarks>
    /// Ingen eksplicitte <c>throw</c>. Undtagelser fra Identity-storen (<c>GetUserAsync</c>, <c>GetPasskeysAsync</c>)
    /// bobler op. Typerne er ikke verificeret.
    /// </remarks>
    protected override async Task OnInitializedAsync()
    {
        Input ??= new();

        user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        currentPasskeys = await UserManager.GetPasskeysAsync(user);
    }

    /// <summary>
    /// Registrerer en ny passkey ud fra den credential, som <c>PasskeySubmit</c> har postet i <see cref="Input"/>.
    /// Trin: valider bruger, browserfejl (<c>Input.Error</c>), manglende credential og maksgrænsen
    /// (<c>MaxPasskeyCount</c>), verificér attestationen via <c>SignInManager</c>, gem passkeyen via
    /// <c>UserManager</c> og omdiriger til <c>Account/Manage/RenamePasskey/{credentialId}</c>.
    /// Alle fejl giver en statusbesked via <c>RedirectToCurrentPageWithStatus</c>.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når passkeyen er gemt og omdirigeringen er udført, eller en fejl er meldt.</returns>
    /// <exception cref="NullReferenceException">
    /// Implicit: hvis metoden køres uden forudgående <see cref="OnInitializedAsync"/> (<c>currentPasskeys!</c>, <c>Input</c>).
    /// </exception>
    /// <remarks>
    /// Ingen eksplicitte <c>throw</c>. Undtagelser fra <c>PerformPasskeyAttestationAsync</c> og
    /// <c>AddOrUpdatePasskeyAsync</c> bobler op. Typerne er ikke verificeret.
    /// </remarks>
    private async Task AddPasskeyAsync()
    {
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        if (!string.IsNullOrEmpty(Input.Error))
        {
            RedirectManager.RedirectToCurrentPageWithStatus($"Error: {Input.Error}", HttpContext);
            return;
        }

        if (string.IsNullOrEmpty(Input.CredentialJson))
        {
            RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.PasskeyBrowserDidNotProvide, HttpContext);
            return;
        }

        if (currentPasskeys!.Count >= MaxPasskeyCount)
        {
            RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.PasskeyLimitReached, HttpContext);
            return;
        }

        var attestationResult = await SignInManager.PerformPasskeyAttestationAsync(Input.CredentialJson);
        if (!attestationResult.Succeeded)
        {
            PasskeyAttestationFailed(Logger);
            RedirectManager.RedirectToCurrentPageWithStatus(
                AccountMessages.PasskeyNotAdded(attestationResult.Failure.Message), HttpContext);
            return;
        }

        var addPasskeyResult = await UserManager.AddOrUpdatePasskeyAsync(user, attestationResult.Passkey);
        if (!addPasskeyResult.Succeeded)
        {
            PasskeyAddFailed(Logger);
            RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.PasskeyNotAddedToAccount, HttpContext);
            return;
        }

        PasskeyAdded(Logger);

        // Immediately prompt the user to enter a name for the credential

        // Immediately prompt the user to enter a name for the credential
        var credentialIdBase64Url = Base64Url.EncodeToString(attestationResult.Passkey.CredentialId);
        RedirectManager.RedirectTo($"Account/Manage/RenamePasskey/{credentialIdBase64Url}");
    }

    /// <summary>
    /// Router en post fra en passkey-række efter formfeltet <see cref="Action"/>:
    /// <c>rename</c> omdirigerer til <c>Account/Manage/RenamePasskey/{CredentialId}</c>,
    /// <c>delete</c> kalder <see cref="DeletePasskeyAsync"/>, og alt andet giver en fejlbesked
    /// ("Error: Unknown action '…'.").
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når den valgte handling er udført.</returns>
    /// <exception cref="NullReferenceException">
    /// Implicit fra <see cref="DeletePasskeyAsync"/> (<c>HttpContext</c> ikke leveret).
    /// </exception>
    /// <remarks>
    /// Ingen eksplicitte <c>throw</c>. <c>CredentialId</c> valideres ikke ved <c>rename</c>.
    /// </remarks>
    private async Task UpdatePasskeyAsync()
    {
        switch (Action)
        {
            case "rename":
                RedirectManager.RedirectTo($"Account/Manage/RenamePasskey/{CredentialId}");
                break;
            case "delete":
                await DeletePasskeyAsync();
                break;
            default:
                RedirectManager.RedirectToCurrentPageWithStatus($"Error: Unknown action '{Action}'.", HttpContext);
                break;
        }
    }

    /// <summary>
    /// Sletter den passkey, der svarer til <see cref="CredentialId"/> (Base64Url), fra den aktuelle bruger.
    /// Ved ukendt bruger omdirigeres til <c>Account/InvalidUser</c>. Ugyldigt Base64Url-format og mislykket
    /// sletning giver en fejlbesked, og succes giver "Passkeyen er slettet." via <c>RedirectToCurrentPageWithStatus</c>.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når sletningen er udført og omdirigeringen er sket.</returns>
    /// <remarks>
    /// Ingen eksplicitte <c>throw</c>. <see cref="FormatException"/> fra <c>Base64Url.DecodeFromChars</c> fanges internt
    /// og vises som <c>AccountMessages.InvalidPasskeyId</c>. Undtagelser fra <c>RemovePasskeyAsync</c> bobler op.
    /// </remarks>
    private async Task DeletePasskeyAsync()
    {
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        byte[] credentialId;
        try
        {
            credentialId = Base64Url.DecodeFromChars(CredentialId);
        }
        catch (FormatException)
        {
            RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.InvalidPasskeyId, HttpContext);
            return;
        }

        var result = await UserManager.RemovePasskeyAsync(user, credentialId);
        if (!result.Succeeded)
        {
            PasskeyDeleteFailed(Logger);
            RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.PasskeyDeleteFailed, HttpContext);
            return;
        }

        PasskeyDeleted(Logger);
        RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.PasskeyDeleted, HttpContext);
    }
}
