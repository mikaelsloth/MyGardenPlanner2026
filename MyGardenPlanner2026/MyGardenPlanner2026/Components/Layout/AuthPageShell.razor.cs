namespace MyGardenPlanner2026.Components.Layout;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Layout-wrapper til kontosider med et dekorativt brandpanel og et formularkort.
/// Brandpanelet er skjult for skærmlæsere og vises ikke under 940 px.
/// </summary>
public partial class AuthPageShell
{
    /// <summary>
    /// Sidens titel. Vises som <c>h1</c> øverst i formularkortet.
    /// </summary>
    [Parameter, EditorRequired]
    public string Title { get; set; } = default!;

    /// <summary>
    /// Valgfri undertitel under titlen. Vises ikke, hvis den er <see langword="null"/>,
    /// tom eller kun består af mellemrum.
    /// </summary>
    [Parameter]
    public string? Subtitle { get; set; }

    /// <summary>
    /// Sidens indhold, fx statusbesked og formular. Vises i formularkortet under titel og undertitel.
    /// </summary>
    [Parameter, EditorRequired]
    public RenderFragment ChildContent { get; set; } = default!;
}