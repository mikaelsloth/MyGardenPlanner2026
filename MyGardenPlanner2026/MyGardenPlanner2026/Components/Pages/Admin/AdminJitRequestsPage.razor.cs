namespace MyGardenPlanner2026.Components.Pages.Admin;

/// <summary>
/// Admin-side på <c>/admin/jit-requests</c> med to faner: anmodning om midlertidig (JIT) adgang
/// og godkendelse af andres anmodninger. Siden ejer det aktive fanevalg og den fælles succesbesked,
/// som underkomponenterne <c>JitElevationRequestForm</c> og <c>JitElevationApprovalQueue</c>
/// sætter via <c>OnStatusMessage</c>.
/// </summary>
/// <remarks>
/// Kræver policyen <c>RequireAnyAdminRole</c> (mindst én admin-rolle, direkte eller via aktiv JIT)
/// samt totrinsbekræftelse (MFA). Kører i render mode <c>InteractiveServer</c>.
/// </remarks>
public partial class AdminJitRequestsPage
{
    private enum AdminTab { Request, Approve }

    private AdminTab activeTab = AdminTab.Request;
    private string? statusMessage;

    /// <summary>
    /// Skifter aktiv fane og rydder den aktuelle statusbesked, så en besked fra den forrige fane
    /// ikke bliver stående. Fanens komponent oprettes på ny og genindlæser sine data.
    /// </summary>
    /// <param name="tab">Fanen, der skal være aktiv (<c>Request</c> eller <c>Approve</c>).</param>
    /// <exception cref="System.Exception">Ingen: metoden kaster ikke og kalder kun simple felttildelinger.</exception>
    private void SelectTab(AdminTab tab)
    {
        activeTab = tab;
        statusMessage = null;
    }

    /// <summary>
    /// Sætter sidens succesbesked. Kaldes af underkomponenterne via <c>OnStatusMessage</c>.
    /// En tom (eller <c>null</c>) streng fjerner beskeden.
    /// </summary>
    /// <param name="message">Beskeden, der skal vises. En tom streng nulstiller den.</param>
    /// <exception cref="System.Exception">Ingen: metoden kaster ikke.</exception>
    private void SetStatusMessage(string message) =>
        statusMessage = string.IsNullOrEmpty(message) ? null : message;
}