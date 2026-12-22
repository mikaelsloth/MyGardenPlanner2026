namespace MyGardenPlanner2026.Components.Foundation;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Generisk tom-tilstand til sider, sektioner og søgeresultater uden data — svarer på
/// "hvad er tomt, hvorfor, og hvad er næste skridt" (jf. Appendiks A, EmptyState).
/// </summary>
public partial class EmptyState
{
    /// <summary>Visuelle varianter af den tomme tilstand (jf. Appendiks A, EmptyState).</summary>
    public enum EmptyStateVariant
    {
        /// <summary>Første brug: der er endnu ikke oprettet data.</summary>
        FirstUse,

        /// <summary>Tom sektion i en bestemt kontekst. Ser ud som <see cref="FirstUse"/>.</summary>
        Context,

        /// <summary>De valgte filtre giver ingen resultater.</summary>
        Filtered,

        /// <summary>Søgningen giver ingen resultater.</summary>
        Search,

        /// <summary>Brugeren har ikke adgang til indholdet.</summary>
        Restricted,

        /// <summary>Indholdet er under behandling.</summary>
        Processing,

        /// <summary>Indholdet kunne ikke vises på grund af en fejl.</summary>
        Error
    }

    /// <summary>Visuel variant. Default <see cref="EmptyStateVariant.FirstUse"/>.</summary>
    [Parameter] public EmptyStateVariant Variant { get; set; } = EmptyStateVariant.FirstUse;

    /// <summary>Bootstrap Icons-klasse, fx <c>bi-exclamation-triangle</c>. Klassen <c>bi</c> tilføjes af komponenten.</summary>
    [Parameter, EditorRequired] public string IconClass { get; set; } = default!;

    /// <summary>Overskriften, der forklarer, hvad der er tomt.</summary>
    [Parameter, EditorRequired] public string Title { get; set; } = default!;

    /// <summary>Valgfri forklaring under overskriften. Udelades, hvis den er <c>null</c> eller blank.</summary>
    [Parameter] public string? Description { get; set; }

    /// <summary>Angiver, om komponenten vises venstrestillet og kompakt. Default <c>false</c>.</summary>
    [Parameter] public bool Inline { get; set; }

    /// <summary>
    /// Overskriftsniveau: 1 giver h1, 3 giver h3, og alle andre værdier giver h2.
    /// Default 2, da komponenten typisk indsættes i en side, der allerede har sin egen h1.
    /// </summary>
    [Parameter] public int HeadingLevel { get; set; } = 2;

    /// <summary>Valgfrit ekstra indhold efter beskrivelsen.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Valgfrie handlinger, fx knapper eller links til næste skridt.</summary>
    [Parameter] public RenderFragment? Actions { get; set; }

    /// <summary>
    /// CSS-klassen for den valgte <see cref="Variant"/>.
    /// Tom streng for <see cref="EmptyStateVariant.FirstUse"/>, <see cref="EmptyStateVariant.Context"/> og ukendte værdier.
    /// </summary>
    private string VariantClass => Variant switch
    {
        EmptyStateVariant.Filtered => "empty-filtered",
        EmptyStateVariant.Search => "empty-search",
        EmptyStateVariant.Error => "empty-error",
        EmptyStateVariant.Restricted => "empty-restricted",
        EmptyStateVariant.Processing => "empty-processing",
        _ => string.Empty
    };
}