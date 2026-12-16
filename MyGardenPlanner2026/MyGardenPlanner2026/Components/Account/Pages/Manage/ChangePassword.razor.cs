namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Entities;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Kodebag til siden <c>/Account/Manage/ChangePassword</c>, som er statisk server-renderet og kræver login.
/// Lader brugeren skifte sin lokale adgangskode. Brugere uden lokal adgangskode omdirigeres til
/// <c>Account/Manage/SetPassword</c>.
/// </summary>
public partial class ChangePassword
{
    private string? message;

    private ApplicationUser? user;

    private bool hasPassword;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    [LoggerMessage(EventId = 1018, Level = LogLevel.Information, Message = "User with ID '{UserId}' changed their password successfully.")]
    static partial void PasswordChanged(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1206, Level = LogLevel.Warning, Message = "User with ID '{UserId}' failed to change password. Error codes: {ErrorCodes}.")]
    static partial void PasswordChangeFailed(ILogger logger, string UserId, string ErrorCodes);

    /// <summary>
    /// Opretter <c>Input</c>, hvis formularen ikke er postet, og indlæser den aktuelle bruger fra
    /// <c>HttpContext.User</c>. Kan brugeren ikke indlæses, omdirigeres til <c>Account/InvalidUser</c> med en
    /// statusbesked. Har brugeren ingen lokal adgangskode (fx kun passkey), omdirigeres til
    /// <c>Account/Manage/SetPassword</c>. Kører også, når formularen postes, så <c>user</c> er sat, før
    /// <c>OnValidSubmitAsync</c> kaldes.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når brugeren er indlæst, eller siden er omdirigeret.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.GetUserAsync</c> og <c>UserManager.HasPasswordAsync</c> ved databasefejl.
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

        hasPassword = await UserManager.HasPasswordAsync(user);
        if (!hasPassword)
        {
            RedirectManager.RedirectTo("Account/Manage/SetPassword");
        }
    }

    /// <summary>
    /// Håndterer en gyldig indsendelse af formularen. Er <c>user</c> ikke indlæst, omdirigeres til
    /// <c>Account/InvalidUser</c>. Ellers skiftes adgangskoden via <c>UserManager.ChangePasswordAsync</c>.
    /// Ved fejl vises Identity-fejlbeskederne i <c>message</c> (kommasepareret, med præfikset "Error: "), og siden
    /// forbliver på formularen. Ved succes opdateres login-cookien (<c>RefreshSignInAsync</c>, så brugeren forbliver
    /// logget ind), hændelsen logges (<c>PasswordChanged</c>), og der omdirigeres til samme side med
    /// <c>AccountMessages.PasswordsWasChanged</c> som statusbesked.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når adgangskoden er skiftet og siden omdirigeret, eller fejlbeskeden er sat.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>ChangePasswordAsync</c>, <c>RefreshSignInAsync</c> og <c>GetUserIdAsync</c> ved databasefejl.
    /// </exception>
    private async Task OnValidSubmitAsync()
    {
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        var changePasswordResult = await UserManager.ChangePasswordAsync(user, Input.OldPassword, Input.NewPassword);
        if (!changePasswordResult.Succeeded)
        {
            PasswordChangeFailed(Logger, user.Id, string.Join(",", changePasswordResult.Errors.Select(error => error.Code)));
            message = $"Error: {string.Join(",", changePasswordResult.Errors.Select(error => error.Description))}";
            return;
        }

        await SignInManager.RefreshSignInAsync(user);
        var userId = await UserManager.GetUserIdAsync(user);
        PasswordChanged(Logger, userId);

        RedirectManager.RedirectToCurrentPageWithStatus(AccountMessages.PasswordsWasChanged, HttpContext);
    }

    /// <summary>
    /// Formularmodel for formularen "change-password" (bindes via <c>[SupplyParameterFromForm]</c>).
    /// Valideringsbeskeder kommer fra <c>AccountMessages</c>.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>Brugerens nuværende adgangskode. Påkrævet (<c>DataType.Password</c>).</summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [DataType(DataType.Password)]
        [Display(Name = "Nuværende adgangskode")]
        public string OldPassword { get; set; } = "";

        /// <summary>Den nye adgangskode. Påkrævet og mellem 6 og 100 tegn (<c>DataType.Password</c>).</summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [StringLength(100, ErrorMessage = AccountMessages.PasswordsLength, MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Ny adgangskode")]
        public string NewPassword { get; set; } = "";

        /// <summary>
        /// Gentagelse af den nye adgangskode. Skal være identisk med <c>NewPassword</c> (<c>[Compare]</c>).
        /// Har ikke <c>[Required]</c>: en tom bekræftelse afvises af <c>[Compare]</c>, når den nye adgangskode er udfyldt.
        /// </summary>
        [DataType(DataType.Password)]
        [Display(Name = "Bekræft ny adgangskode")]
        [Compare(nameof(NewPassword), ErrorMessage = AccountMessages.PasswordsDoNotMatch)]
        public string ConfirmPassword { get; set; } = "";
    }
}
