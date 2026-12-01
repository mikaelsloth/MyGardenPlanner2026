namespace MyGardenPlanner2026.Components.Account.Shared;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Knap, der kopierer teksten i elementet med id'et <see cref="TargetId"/> til udklipsholderen.
/// Virker uden en interaktiv rendermode: CopyButton.razor.js lytter på klik på [data-copy-target].
/// </summary>
public partial class CopyButton
{
    [Parameter, EditorRequired]
    public string TargetId { get; set; } = string.Empty;

    [Parameter]
    public string Text { get; set; } = "Kopiér";

    [Parameter]
    public string CopiedText { get; set; } = "Kopieret";

    [Parameter]
    public string FailedText { get; set; } = "Kunne ikke kopiere";
}