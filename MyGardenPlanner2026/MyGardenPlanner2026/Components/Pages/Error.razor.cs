namespace MyGardenPlanner2026.Components.Pages;

using Microsoft.AspNetCore.Components;
using System.Diagnostics;

/// <summary>
/// Fejlsiden på <c>/Error</c>. Viser en generel fejlbesked, et eventuelt forespørgsels-ID og et link til forsiden.
/// </summary>
/// <remarks>
/// Forespørgsels-ID'et er <c>Activity.Current?.Id</c> og ellers <c>HttpContext.TraceIdentifier</c>.
/// <c>HttpContext</c> er kun tilgængelig ved statisk serverside-rendering.
/// </remarks>
public partial class Error
{
    [CascadingParameter]
    private HttpContext? HttpContext { get; set; }

    private string? RequestId { get; set; }

    private bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    protected override void OnInitialized() =>
            RequestId = Activity.Current?.Id ?? HttpContext?.TraceIdentifier;
}
