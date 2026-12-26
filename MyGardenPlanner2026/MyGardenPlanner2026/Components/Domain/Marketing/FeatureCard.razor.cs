namespace MyGardenPlanner2026.Components.Domain.Marketing;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Entities.Common;

/// <summary>
/// Visningskort for én funktion på forsiden med adgangsniveau, overskrift og beskrivelse.
/// </summary>
public partial class FeatureCard
{
    /// <summary>
    /// Adgangsniveauet, hvis visningsnavn vises i kortets badge.
    /// </summary>
    [Parameter, EditorRequired]
    public GardenAccessLevel AccessLevel { get; set; }

    /// <summary>
    /// Kortets overskrift.
    /// </summary>
    [Parameter, EditorRequired]
    public string Title { get; set; } = default!;

    /// <summary>
    /// Kortets beskrivende tekst.
    /// </summary>
    [Parameter, EditorRequired]
    public string Description { get; set; } = default!;
}