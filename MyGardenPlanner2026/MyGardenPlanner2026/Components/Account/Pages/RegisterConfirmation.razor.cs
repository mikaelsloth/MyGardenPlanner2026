namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Bekræftelsesside efter registrering (<c>/Account/RegisterConfirmation</c>). Viser en neutral besked om at
/// tjekke sin e-mail og afslører ikke, om e-mailadressen findes. Er query-parameteren <c>email</c> ikke angivet,
/// redirectes brugeren til forsiden.
/// </summary>
/// <remarks>
/// Statisk SSR, offentlig, bruger <c>PublicLayout</c>. Bekræftelseslinket sendes kun som mail.
/// </remarks>
public partial class RegisterConfirmation
{
    // Siden slår aldrig brugeren op: den neutrale besked vises uanset om e-mailen findes
    // (ingen afsløring af eksisterende brugere). Bekræftelseslinket sendes kun som mail.
    [SupplyParameterFromQuery]
    private string? Email { get; set; }

    protected override void OnInitialized()
    {
        if (Email is null)
        {
            RedirectManager.RedirectTo("");
        }
    }
}