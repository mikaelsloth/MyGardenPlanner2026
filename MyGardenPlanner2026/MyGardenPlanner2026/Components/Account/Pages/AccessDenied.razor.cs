namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Side for nægtet adgang (<c>/Account/AccessDenied</c>). Viser beskeden "Du har ikke adgang til denne ressource."
/// i <c>AuthPageShell</c>. Er den aktuelle bruger logget ind uden totrinsbekræftelse (2FA), omdirigeres der i stedet
/// til <c>Account/Manage/EnableAuthenticator</c> med en statusbesked. Siden er offentlig og rendres som statisk SSR.
/// </summary>
public partial class AccessDenied
{
    private bool requiresTwoFactorSetup;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    /// <summary>
    /// Slår den aktuelle bruger op og tjekker, om totrinsbekræftelse (2FA) er aktiveret. Er den ikke det, omdirigeres der til
    /// <c>Account/Manage/EnableAuthenticator</c> med en statusbesked i cookien <c>Identity.StatusMessage</c>.
    /// Er brugeren anonym (ikke fundet), sker der intet, og siden viser blot beskeden om nægtet adgang.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når opslaget og en eventuel omdirigering er udført.</returns>
    /// <exception cref="NullReferenceException">
    /// Hvis <c>HttpContext</c> er <c>null</c>, fx hvis siden rendres uden for statisk SSR.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Hvis svaret allerede er påbegyndt, så statuscookien ikke kan skrives (fra <c>IdentityRedirectManager.RedirectToWithStatus</c>).
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">
    /// Ved databasefejl under opslag af bruger eller 2FA-status i Identity-lageret (fra <c>UserManager</c>).
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        var user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            return;
        }

        requiresTwoFactorSetup = !await UserManager.GetTwoFactorEnabledAsync(user);

        if (requiresTwoFactorSetup)
        {
            RedirectManager.RedirectToWithStatus(
                "Account/Manage/EnableAuthenticator",
                "Adgang til denne funktion kræver, at du har totrinsbekræftelse aktiveret på din konto.",
                HttpContext);
        }
    }
}