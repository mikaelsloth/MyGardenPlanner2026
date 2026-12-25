namespace MyGardenPlanner2026.Components.Account.Shared;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Knap, der kopierer teksten i elementet med id'et <see cref="TargetId"/> til udklipsholderen.
/// Virker uden en interaktiv rendermode: CopyButton.razor.js lytter på klik på [data-copy-target].
/// </summary>
public partial class CopyButton
{
    /// <summary>
    /// Id på det element, hvis tekstindhold (trimmet) kopieres. Findes elementet ikke, ignoreres klikket.
    /// </summary>
    [Parameter, EditorRequired]
    public string TargetId { get; set; } = string.Empty;

    /// <summary>
    /// Knappens normale tekst. Standard er "Kopiér".
    /// </summary>
    [Parameter]
    public string Text { get; set; } = "Kopiér";

    /// <summary>
    /// Tekst, der vises i 2 sekunder efter vellykket kopiering. Standard er "Kopieret".
    /// </summary>
    [Parameter]
    public string CopiedText { get; set; } = "Kopieret";

    /// <summary>
    /// Tekst, der vises i 2 sekunder, hvis skrivning til udklipsholderen fejler. Standard er "Kunne ikke kopiere".
    /// </summary>
    [Parameter]
    public string FailedText { get; set; } = "Kunne ikke kopiere";
}