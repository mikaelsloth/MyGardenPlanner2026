namespace MyGardenPlanner2026.Components.Foundation;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Generisk container til browsing og overblik over entiteter (jf. Appendiks A, Card).
/// Understøtter varianterne Default, Entity, Attention og Archived. Action, Compact og Restricted
/// kræver en anden intern grid-struktur og er bevidst udeladt, indtil et konkret behov opstår.
/// </summary>
public partial class Card
{
    /// <summary>
    /// Kortets visuelle varianter.
    /// </summary>
    public enum CardVariant
    {
        /// <summary>Kort uden ekstra variantklasse.</summary>
        Default,

        /// <summary>Kort til visning af en entitet.</summary>
        Entity,

        /// <summary>Entitetskort med markering for opmærksomhed.</summary>
        Attention,

        /// <summary>Dæmpet entitetskort til arkiverede objekter.</summary>
        Archived
    }

    /// <summary>
    /// Kortets visuelle variant.
    /// </summary>
    /// <value>Standardværdien er <see cref="CardVariant.Default"/>.</value>
    [Parameter] public CardVariant Variant { get; set; } = CardVariant.Default;

    /// <summary>
    /// Valgfri titel, der vises i kortets header.
    /// </summary>
    /// <value><c>null</c> eller blank betyder, at der ikke vises en titel.</value>
    [Parameter] public string? Title { get; set; }

    /// <summary>
    /// Valgfri beskrivelse, der vises under headeren.
    /// </summary>
    /// <value><c>null</c> eller blank betyder, at der ikke vises en beskrivelse.</value>
    [Parameter] public string? Description { get; set; }

    /// <summary>
    /// Kortets datatæthed, som skrives til attributten <c>data-density</c>.
    /// </summary>
    /// <value><c>comfortable</c>, <c>default</c> eller <c>compact</c>. Standard er <c>default</c>.</value>
    [Parameter] public string DataDensity { get; set; } = "default";

    /// <summary>
    /// Valgfrit ekstra indhold i headeren, vist efter titlen.
    /// </summary>
    /// <value><c>null</c> betyder, at der ikke vises ekstra indhold.</value>
    [Parameter] public RenderFragment? HeaderExtra { get; set; }

    /// <summary>
    /// Kortets hovedindhold, vist efter beskrivelsen.
    /// </summary>
    /// <value><c>null</c> betyder, at der ikke vises hovedindhold.</value>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Handlinger, der vises nederst i kortet.
    /// </summary>
    /// <value><c>null</c> betyder, at handlingsområdet ikke renderes.</value>
    [Parameter] public RenderFragment? Actions { get; set; }

    /// <summary>
    /// CSS-klasserne for den valgte <see cref="Variant"/>.
    /// </summary>
    /// <value>En tom streng for <see cref="CardVariant.Default"/> og ukendte værdier.</value>
    private string VariantClass => Variant switch
    {
        CardVariant.Entity => "card-entity",
        CardVariant.Attention => "card-entity card-attention",
        CardVariant.Archived => "card-entity card-archived",
        _ => string.Empty
    };
}