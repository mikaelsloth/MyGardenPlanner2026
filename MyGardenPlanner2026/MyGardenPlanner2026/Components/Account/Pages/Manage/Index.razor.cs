namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Entities;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Kodebag til profilsiden (<c>/Account/Manage</c>), som er statisk server-renderet og kræver login.
/// Viser brugernavnet skrivebeskyttet og lader brugeren redigere sit telefonnummer.
/// </summary>
public partial class Index
{
    private ApplicationUser? user;

    private string? username;

    private string? phoneNumber;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    /// <summary>
    /// Opretter <c>Input</c>, hvis formularen ikke er postet, og indlæser den aktuelle bruger fra
    /// <c>HttpContext.User</c>. Kan brugeren ikke indlæses, omdirigeres til <c>Account/InvalidUser</c>
    /// med en statusbesked, og metoden stopper. Omdirigeringen kaster ikke
    /// (<c>BlazorDisableThrowNavigationException</c> er sat), så metoden afsluttes eksplicit med <c>return</c>.
    /// Ellers hentes brugernavn og telefonnummer, og <c>Input.PhoneNumber</c> forudfyldes med det gemte
    /// telefonnummer, hvis det ikke allerede er sat (fx fra en postet formular).
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når brugeren er indlæst eller siden er omdirigeret.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.GetUserAsync</c> ved databasefejl.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Implicit fra <c>IdentityRedirectManager.RedirectToInvalidUser</c>, hvis svaret allerede er startet, så statuscookien ikke kan skrives (ikke verificeret).
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        Input ??= new();

        user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        username = await UserManager.GetUserNameAsync(user);
        phoneNumber = await UserManager.GetPhoneNumberAsync(user);

        Input.PhoneNumber ??= phoneNumber;
    }

    /// <summary>
    /// Håndterer indsendelse af profilformularen, når den er gyldig. Er brugeren ikke indlæst, omdirigeres
    /// til <c>Account/InvalidUser</c>. Er telefonnummeret ændret, gemmes det via
    /// <c>UserManager.SetPhoneNumberAsync</c>. Mislykkes det, omdirigeres til den aktuelle side med
    /// <c>AccountMessages.PhoneNumberNotSaved</c>. Ellers opdateres login-cookien
    /// (<c>RefreshSignInAsync</c>), og der omdirigeres til den aktuelle side med
    /// <c>AccountMessages.ProfileUpdated</c>. Beskeden vises også, hvis intet er ændret.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når telefonnummeret er gemt (eller afvist), og siden er omdirigeret.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.SetPhoneNumberAsync</c> ved databasefejl (konkurrencefejl returneres som mislykket <c>IdentityResult</c>).
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Implicit fra <c>RefreshSignInAsync</c> eller <c>IdentityRedirectManager</c>, hvis svaret allerede er startet (ikke verificeret).
    /// </exception>
    private async Task OnValidSubmitAsync()
    {
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        if (Input.PhoneNumber != phoneNumber)
        {
            var setPhoneResult = await UserManager.SetPhoneNumberAsync(user, Input.PhoneNumber);
            if (!setPhoneResult.Succeeded)
            {
                RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.PhoneNumberNotSaved, HttpContext);
                return;
            }
        }

        await SignInManager.RefreshSignInAsync(user);
        RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.ProfileUpdated, HttpContext);
    }

    /// <summary>
    /// Formularmodel for profilformularen (bindes via <c>[SupplyParameterFromForm]</c>).
    /// Valideringsbeskeder kommer fra <c>AccountMessages</c>.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>
        /// Brugerens telefonnummer. Valgfrit; hvis udfyldt skal det være et gyldigt telefonnummer
        /// (<c>[Phone]</c>, fejlbesked <c>AccountMessages.InvalidPhone</c>). Forudfyldes med det gemte nummer i <c>OnInitializedAsync</c>.
        /// </summary>
        [Phone(ErrorMessage = AccountMessages.InvalidPhone)]
        [Display(Name = "Telefonnummer")]
        public string? PhoneNumber { get; set; }
    }
}
