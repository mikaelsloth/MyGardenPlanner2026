namespace MyGardenPlanner2026.Components.Account.Shared;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Viser brugerens gendannelseskoder til tofaktorgodkendelse med en advarsel om at gemme dem sikkert.
/// </summary>
/// <remarks>
/// Komponenten kræver statisk server-rendering, da børnekomponenten
/// <see cref="Shared.StatusMessage"/> læser <c>HttpContext</c>.
/// </remarks>
/// <exception cref="NullReferenceException">
/// Kastes under rendering, hvis der ikke findes en kaskaderet <c>HttpContext</c>, f.eks. ved interaktiv rendering.
/// </exception>
public partial class ShowRecoveryCodes
{
    /// <summary>
    /// Gendannelseskoderne, der vises i den angivne rækkefølge. Standard er et tomt array.
    /// </summary>
    /// <exception cref="NullReferenceException">Kastes under rendering, hvis værdien er <c>null</c>.</exception>
    [Parameter]
    public string[] RecoveryCodes { get; set; } = [];

    /// <summary>
    /// Valgfri statusbesked, der vises over koderne. En besked, der starter med "Error", vises som fejl.
    /// Ved <c>null</c> vises en eventuel besked fra statuscookien.
    /// </summary>
    [Parameter]
    public string? StatusMessage { get; set; }
}