namespace MyGardenPlanner2026.Components.Pages.Admin;

/// <summary>
/// Administrationsside (<c>/admin/subscriptions</c>) til redigering af basispriser, volumenrabatter og tilkøbsmoduler.
/// Siden holder kun styr på den aktive fane og en side-niveau statusbesked. Redigering og dataadgang ligger i
/// <see cref="MyGardenPlanner2026.Components.Domain.Admin.BasePriceMatrixEditor"/>,
/// <see cref="MyGardenPlanner2026.Components.Domain.Admin.VolumeDiscountEditor"/> og
/// <see cref="MyGardenPlanner2026.Components.Domain.Admin.AddOnEditor"/>.
/// </summary>
/// <remarks>
/// Kræver policyen <c>RequireGlobalAdmin</c> (rolle SystemAdmin og MFA). Kører med render mode <c>InteractiveServer</c>.
/// </remarks>
public partial class AdminSubscriptionManagementPage
{
    private enum AdminTab { BasePrices, VolumeDiscounts, AddOns }

    private AdminTab activeTab = AdminTab.BasePrices;
    private string? statusMessage;

    /// <summary>
    /// Skifter den aktive fane og rydder den viste statusbesked.
    /// </summary>
    /// <param name="tab">Den fane, der skal vises.</param>
    /// <remarks>
    /// Statusbeskeden ryddes altid, også hvis <paramref name="tab"/> allerede er aktiv.
    /// Skifter fanen, afmonteres den forrige editor, og den nye monteres og indlæser sine data på ny.
    /// Metoden kaster ingen undtagelser.
    /// </remarks>
    private void SelectTab(AdminTab tab)
    {
        activeTab = tab;
        statusMessage = null;
    }

    /// <summary>
    /// Viser en succesbesked øverst på siden. Bindes til <c>OnStatusMessage</c> på de tre editorer.
    /// </summary>
    /// <param name="message">Beskeden, der vises i succesfeltet (<c>role="status"</c>). Overskriver en eventuel tidligere besked.</param>
    /// <remarks>
    /// Siden gen-renderes efter kaldet, fordi metoden er bundet som <c>EventCallback&lt;string&gt;</c> på siden.
    /// Metoden kaster ingen undtagelser.
    /// </remarks>
    private void SetStatusMessage(string message) => statusMessage = message;
}