namespace MyGardenPlanner2026.Components.Account.Shared;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using MyGardenPlanner2026.Core.Entities;

/// <summary>
/// Viser de konfigurerede eksterne login-tjenester som knapper og poster det valgte
/// udbydernavn til <c>Account/PerformExternalLogin</c>. Bruges på <c>/Account/Login</c>
/// og <c>/Account/Register</c>, som er statisk server-renderet.
/// </summary>
public partial class ExternalLoginPicker
{
    private AuthenticationScheme[] externalLogins = [];

    [Inject]
    private SignInManager<ApplicationUser> SignInManager { get; set; } = default!;

    /// <summary>
    /// Adressen fra query-parameteren <c>ReturnUrl</c>. Sendes som skjult felt i formularen,
    /// så den følger med gennem det eksterne login. <c>null</c>, hvis parameteren mangler.
    /// Værdien valideres ikke i komponenten.
    /// </summary>
    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    /// <summary>
    /// Henter de eksterne login-skemaer fra <c>SignInManager</c> og gemmer dem i <c>externalLogins</c>.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når skemaerne er hentet.</returns>
    /// <remarks>
    /// Ingen parametre og ingen eksplicitte exceptions. Undtagelser fra
    /// <c>GetExternalAuthenticationSchemesAsync</c> bobler uændret op.
    /// </remarks>
    protected override async Task OnInitializedAsync() => externalLogins = [.. await SignInManager.GetExternalAuthenticationSchemesAsync()];
}