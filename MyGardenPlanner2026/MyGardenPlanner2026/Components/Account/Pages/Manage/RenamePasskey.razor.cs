namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using MyGardenPlanner2026.Core.Entities;
using System;
using System.Buffers.Text;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Kodebag til siden <c>/Account/Manage/RenamePasskey/{Id}</c>, som lader en indlogget bruger
/// omdøbe en af sine passkeys. Siden er statisk server-renderet. Alle udfald redirecter til
/// <c>Account/Manage/Passkeys</c> (eller <c>Account/InvalidUser</c>) med en statusbesked i cookien.
/// </summary>
public partial class RenamePasskey
{
    private ApplicationUser? user;

    private UserPasskeyInfo? passkey;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    /// <summary>
    /// Passkeyens credential-ID fra ruten, Base64Url-kodet. Afkodes i <c>OnInitializedAsync</c>;
    /// et ugyldigt format giver en redirect med <c>AccountMessages.InvalidPasskeyId</c>.
    /// </summary>
    [Parameter]
    public string? Id { get; set; }

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    [LoggerMessage(EventId = 1201, Level = LogLevel.Information, Message = "Passkey renamed.")]
    static partial void PasskeyRenamed(ILogger logger);

    [LoggerMessage(EventId = 1202, Level = LogLevel.Warning, Message = "Passkey rename failed.")]
    static partial void PasskeyRenameFailed(ILogger logger);

    /// <summary>
    /// Opretter <c>Input</c>, hvis formularen ikke er postet, og indlæser den aktuelle bruger og
    /// passkeyen. Redirecter og stopper, hvis (1) brugeren ikke kan indlæses
    /// (<c>Account/InvalidUser</c>), (2) <c>Id</c> ikke er gyldig Base64Url
    /// (<c>AccountMessages.InvalidPasskeyId</c>) eller (3) brugeren ikke har en passkey med
    /// det ID (<c>AccountMessages.PasskeyNotFound</c>). Redirects (2) og (3) går til
    /// <c>Account/Manage/Passkeys</c>.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når brugeren og passkeyen er indlæst, eller siden er omdirigeret.</returns>
    /// <exception cref="FormatException">
    /// Kastes af <c>Base64Url.DecodeFromChars</c>, når <c>Id</c> ikke er gyldig Base64Url. Fanges og giver en redirect.
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.GetUserAsync</c> og <c>UserManager.GetPasskeyAsync</c> ved databasefejl.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Implicit fra <c>IdentityRedirectManager.RedirectToWithStatus</c>, hvis svaret allerede er startet, når statuscookien sættes (ikke verificeret).
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        Input ??= new();

        user = (await UserManager.GetUserAsync(HttpContext.User))!;
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        byte[] credentialId;
        try
        {
            credentialId = Base64Url.DecodeFromChars(Id);
        }
        catch (FormatException)
        {
            RedirectManager.RedirectToWithStatus("Account/Manage/Passkeys", AccountMessages.InvalidPasskeyId, HttpContext);
            return;
        }

        passkey = await UserManager.GetPasskeyAsync(user, credentialId);
        if (passkey is null)
        {
            RedirectManager.RedirectToWithStatus("Account/Manage/Passkeys", AccountMessages.PasskeyNotFound, HttpContext);
            return;
        }
    }

    /// <summary>
    /// Håndterer indsendelse af den gyldige formular (<c>EditForm.OnValidSubmit</c>). Sætter
    /// passkeyens navn til <c>Input.Name</c> og gemmer via <c>UserManager.AddOrUpdatePasskeyAsync</c>.
    /// Redirecter til <c>Account/Manage/Passkeys</c> med <c>AccountMessages.PasskeyUpdated</c> ved
    /// succes eller <c>AccountMessages.PasskeyUpdateFailed</c>, hvis opdateringen ikke lykkes.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når passkeyen er gemt og siden er omdirigeret.</returns>
    /// <exception cref="NullReferenceException">
    /// Implicit, hvis <c>passkey</c> er <c>null</c>. Forventes ikke, da <c>OnInitializedAsync</c> redirecter i det tilfælde; ikke verificeret (se dokumentationens åbne punkter).
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.AddOrUpdatePasskeyAsync</c> ved databasefejl.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Implicit fra <c>IdentityRedirectManager.RedirectToWithStatus</c>, hvis svaret allerede er startet (ikke verificeret).
    /// </exception>
    private async Task RenameAsync()
    {
        passkey!.Name = Input.Name;
        var result = await UserManager.AddOrUpdatePasskeyAsync(user!, passkey);
        if (!result.Succeeded)
        {
            PasskeyRenameFailed(Logger);
            RedirectManager.RedirectToWithStatus("Account/Manage/Passkeys", AccountMessages.PasskeyUpdateFailed, HttpContext);
            return;
        }

        PasskeyRenamed(Logger);
        RedirectManager.RedirectToWithStatus("Account/Manage/Passkeys", AccountMessages.PasskeyUpdated, HttpContext);
    }

    /// <summary>
    /// Formularmodel for omdøbning af en passkey (bindes via <c>[SupplyParameterFromForm]</c>).
    /// Valideringsbeskeder kommer fra <c>AccountMessages</c>.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>Passkeyens nye navn. Påkrævet og højst 200 tegn. Trimmes ikke før lagring.</summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [StringLength(200, ErrorMessage = AccountMessages.PasskeyNameTooLong)]
        [Display(Name = "Passkey-navn")]
        public string Name { get; set; } = "";
    }
}
