namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Entities;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Kontoside (<c>/Account/Manage/SetPassword</c>), hvor en indlogget bruger uden lokal adgangskode kan angive en.
/// Statisk SSR; kræver login. Brugere, der allerede har en adgangskode, sendes til
/// <c>Account/Manage/ChangePassword</c>.
/// </summary>
public partial class SetPassword
{
    private string? message;

    private ApplicationUser? user;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    [LoggerMessage(EventId = 1215, Level = LogLevel.Information, Message = "User with ID '{UserId}' set a local password successfully.")]
    static partial void PasswordSet(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1216, Level = LogLevel.Warning, Message = "User with ID '{UserId}' failed to set a local password. Error codes: {ErrorCodes}.")]
    static partial void PasswordSetFailed(ILogger logger, string UserId, string ErrorCodes);

    [LoggerMessage(EventId = 1217, Level = LogLevel.Warning, Message = "User with ID '{UserId}' could not be loaded on the SetPassword page.")]
    static partial void SetPasswordPageUserNotLoaded(ILogger logger, string? UserId);

    /// <summary>
    /// Opretter formularmodellen, indlæser den aktuelle bruger og kontrollerer, at brugeren mangler en lokal adgangskode.
    /// </summary>
    /// <remarks>
    /// Kan brugeren ikke indlæses, redirectes der til <c>Account/InvalidUser</c> med en statusbesked.
    /// Har brugeren allerede en adgangskode, redirectes der til <c>Account/Manage/ChangePassword</c>.
    /// Projektet sætter <c>BlazorDisableThrowNavigationException</c>, så redirects ikke kaster
    /// <see cref="NavigationException"/>. Metoden afslutter derfor selv med <c>return</c> efter ukendt bruger.
    /// Kører også ved POST af formularen.
    /// </remarks>
    /// <returns>En <see cref="Task"/>, der fuldføres, når brugeren er indlæst og eventuelle redirects er udstedt.</returns>
    /// <exception cref="NullReferenceException">
    /// Implicit: <see cref="HttpContext"/> er <c>null</c> (kun hvis siden køres uden for et SSR-endpoint).
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit: databasefejl fra Identity-storen i <c>GetUserAsync</c> eller <c>HasPasswordAsync</c>. Fanges ikke her.
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        Input ??= new();

        user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            SetPasswordPageUserNotLoaded(Logger, UserManager.GetUserId(HttpContext.User));
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        var hasPassword = await UserManager.HasPasswordAsync(user);
        if (hasPassword)
        {
            RedirectManager.RedirectTo("Account/Manage/ChangePassword");
        }
    }

    /// <summary>
    /// Behandler den gyldige formular: tilføjer adgangskoden til brugeren, opdaterer login-cookien og redirecter med en statusbesked.
    /// </summary>
    /// <remarks>
    /// Ukendt bruger: redirect til <c>Account/InvalidUser</c>.
    /// Afvist adgangskode: <c>message</c> sættes til <c>"Error: ..."</c> (Identity-fejl adskilt af komma), og siden vises igen uden redirect.
    /// Succes: <c>RefreshSignInAsync</c>, derefter redirect til samme side med <see cref="AccountMessages.PasswordsWasSet"/>.
    /// Da brugeren nu har en adgangskode, sender <see cref="OnInitializedAsync"/> videre til <c>ChangePassword</c>.
    /// Logger afvisning (<c>PasswordSetFailed</c>, Warning) og succes (<c>PasswordSet</c>, Information) med bruger-ID og
    /// Identity-fejlkoder, aldrig adgangskoden.
    /// </remarks>
    /// <returns>En <see cref="Task"/>, der fuldføres, når adgangskoden er gemt (eller afvist), og redirect er udstedt.</returns>
    /// <exception cref="ArgumentNullException">
    /// Implicit: <c>AddPasswordAsync</c> får <c>null</c> som adgangskode. Kan kun ske, hvis <c>[Required]</c>-valideringen omgås.
    /// </exception>
    /// <exception cref="NullReferenceException">
    /// Implicit: <see cref="HttpContext"/> er <c>null</c> ved redirect med statuscookie.
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit: databasefejl fra Identity-storen i <c>AddPasswordAsync</c> eller <c>RefreshSignInAsync</c>. Fanges ikke her.
    /// </exception>
    private async Task OnValidSubmitAsync()
    {
        if (user is null)
        {
            SetPasswordPageUserNotLoaded(Logger, UserManager.GetUserId(HttpContext.User));
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        var addPasswordResult = await UserManager.AddPasswordAsync(user, Input.NewPassword!);
        if (!addPasswordResult.Succeeded)
        {
            PasswordSetFailed(Logger, user.Id, string.Join(",", addPasswordResult.Errors.Select(error => error.Code)));
            message = $"Error: {string.Join(",", addPasswordResult.Errors.Select(error => error.Description))}";
            return;
        }

        await SignInManager.RefreshSignInAsync(user);
        PasswordSet(Logger, user.Id);
        RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.PasswordsWasSet, HttpContext);
    }

    /// <summary>
    /// Formularmodel for POST-formularen <c>set-password</c>.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>
        /// Den nye adgangskode. Påkrævet; 6-100 tegn.
        /// </summary>
        /// <value>Adgangskoden i klartekst, som indtastet. Ingen exceptions.</value>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [StringLength(100, ErrorMessage = AccountMessages.PasswordsLength, MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Ny adgangskode")]
        public string? NewPassword { get; set; }

        /// <summary>
        /// Gentagelse af den nye adgangskode. Skal være lig <see cref="NewPassword"/> (<c>[Compare]</c>).
        /// </summary>
        /// <value>Bekræftelsen i klartekst, som indtastet. Ingen exceptions.</value>
        [DataType(DataType.Password)]
        [Display(Name = "Bekræft ny adgangskode")]
        [Compare(nameof(NewPassword), ErrorMessage = AccountMessages.PasswordsDoNotMatch)]
        public string? ConfirmPassword { get; set; }
    }
}
