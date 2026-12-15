namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Kodebag til siden <c>/Account/Manage/PersonalData</c> (statisk server-renderet), hvor den
/// loggede ind bruger kan downloade eller slette sine personlige data. Siden kontrollerer kun,
/// at den aktuelle bruger kan indlæses. Selve download og sletning udføres af
/// <c>Account/Manage/DownloadPersonalData</c> og <c>Account/Manage/DeletePersonalData</c>.
/// </summary>
public partial class PersonalData
{
    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    /// <summary>
    /// Slår den aktuelle bruger op med <c>UserManager.GetUserAsync</c> på <c>HttpContext.User</c>.
    /// Findes brugeren ikke (fx slettet, mens login-cookien stadig er gyldig), omdirigeres til
    /// <c>Account/InvalidUser</c> via <c>IdentityRedirectManager.RedirectToInvalidUser</c>, og
    /// statuscookien får <c>AccountMessages.UserNotLoaded</c> som besked.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når brugeren er slået op, og en eventuel omdirigering er udløst.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>UserManager.GetUserAsync</c> (Identity-store) ved databasefejl.
    /// </exception>
    /// <remarks>
    /// <c>NavigationManager.NavigateTo</c> kaster ikke <c>NavigationException</c>, fordi
    /// <c>BlazorDisableThrowNavigationException</c> er <c>true</c> i projektfilen.
    /// </remarks>
    protected override async Task OnInitializedAsync()
    {
        var user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
        }
    }
}
