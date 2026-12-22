namespace MyGardenPlanner2026.Components.Layout;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Sideoverskrift til offentlige indholdssider med titel, valgfri introtekst
/// og valgfri dato for seneste opdatering.
/// </summary>
/// <remarks>Exceptions: Ingen.</remarks>
public partial class PageHeader
{
    /// <summary>
    /// Sidens overskrift, som vises i et <c>h1</c>-element.
    /// </summary>
    /// <remarks>Påkrævet (<c>EditorRequired</c>, tjekkes kun ved build). Exceptions: Ingen.</remarks>
    [Parameter, EditorRequired]
    public string Title { get; set; } = default!;

    /// <summary>
    /// Valgfri introtekst under titlen. Udelades, hvis værdien er <c>null</c>, tom eller kun mellemrum.
    /// </summary>
    /// <remarks>Exceptions: Ingen.</remarks>
    [Parameter]
    public string? Intro { get; set; }

    /// <summary>
    /// Valgfri dato for seneste opdatering som fritekst. Vises efter "Sidst opdateret: ".
    /// Udelades, hvis værdien er <c>null</c>, tom eller kun mellemrum.
    /// </summary>
    /// <remarks>Exceptions: Ingen.</remarks>
    [Parameter]
    public string? LastUpdated { get; set; }
}