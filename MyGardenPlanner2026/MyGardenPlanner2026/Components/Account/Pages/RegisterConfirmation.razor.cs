namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Components;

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