namespace MyGardenPlanner2026.Components.Account.Shared;

/// <summary>
/// Navigationsmenu til kontosiderne under <c>Account/Manage</c>.
/// Linket til eksterne logins vises kun, når mindst én ekstern loginudbyder er konfigureret.
/// </summary>
public partial class ManageNavMenu
{
    private bool hasExternalLogins;

    /// <summary>
    /// Henter de eksterne loginudbydere og afgør, om menupunktet "Eksterne logins" skal vises.
    /// Metoden har ingen parametre.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der er fuldført, når udbyderne er hentet.</returns>
    /// <remarks>
    /// Ingen eksplicitte exceptions. Fejl fra
    /// <c>SignInManager.GetExternalAuthenticationSchemesAsync</c> fanges ikke og propagerer til kalderen.
    /// </remarks>
    protected override async Task OnInitializedAsync() => hasExternalLogins = (await SignInManager.GetExternalAuthenticationSchemesAsync()).Any();
}
