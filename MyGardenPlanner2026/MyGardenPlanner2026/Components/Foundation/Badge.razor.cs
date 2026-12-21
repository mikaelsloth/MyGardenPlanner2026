namespace MyGardenPlanner2026.Components.Foundation;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Kompakt mærkat til visning af fx status eller rolle. Den visuelle variant styres af <see cref="Variant"/>.
/// </summary>
public partial class Badge
{
    /// <summary>
    /// De visuelle varianter, en <see cref="Badge"/> kan vises i.
    /// </summary>
    public enum BadgeVariant
    {
        /// <summary>Neutral standardvisning uden ekstra CSS-klasse.</summary>
        Neutral,

        /// <summary>Primær fremhævning (<c>badge-primary</c>).</summary>
        Primary,

        /// <summary>Accentfremhævning (<c>badge-accent</c>).</summary>
        Accent,

        /// <summary>Dæmpet farevisning (<c>badge-danger-soft</c>).</summary>
        DangerSoft
    }

    /// <summary>
    /// Mærkatets visuelle variant. Standard er <see cref="BadgeVariant.Neutral"/>.
    /// </summary>
    [Parameter] public BadgeVariant Variant { get; set; } = BadgeVariant.Neutral;

    /// <summary>
    /// Indholdet, der vises i mærkatet. Er værdien <see langword="null"/>, vises et tomt mærkat.
    /// </summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// CSS-klassen, der svarer til <see cref="Variant"/>.
    /// </summary>
    /// <value>
    /// Variantens klassenavn. Tom streng for <see cref="BadgeVariant.Neutral"/> og ukendte værdier.
    /// </value>
    private string VariantClass => Variant switch
    {
        BadgeVariant.Primary => "badge-primary",
        BadgeVariant.Accent => "badge-accent",
        BadgeVariant.DangerSoft => "badge-danger-soft",
        _ => string.Empty
    };
}