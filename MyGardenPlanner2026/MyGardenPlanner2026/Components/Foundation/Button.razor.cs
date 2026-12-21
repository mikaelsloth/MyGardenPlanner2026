namespace MyGardenPlanner2026.Components.Foundation;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Fælles knap med varianter, størrelser samt disabled- og loading-tilstand (jf. Appendiks A, Button).
/// </summary>
public partial class Button
{
    /// <summary>Knappens visuelle variant.</summary>
    public enum ButtonVariant
    {
        /// <summary>Primær handling.</summary>
        Primary,
        /// <summary>Sekundær handling.</summary>
        Secondary,
        /// <summary>Fremhævet handling i accentfarve.</summary>
        Accent,
        /// <summary>Destruktiv handling.</summary>
        Danger,
        /// <summary>Diskret knap uden synlig kant og baggrund.</summary>
        Ghost,
        /// <summary>Ikonknap. Bør altid have <see cref="AriaLabel"/>.</summary>
        Icon
    }

    /// <summary>Knappens størrelse.</summary>
    public enum ButtonSize
    {
        /// <summary>Standardstørrelse.</summary>
        Default,
        /// <summary>Lille knap.</summary>
        Small,
        /// <summary>Stor knap.</summary>
        Large
    }

    /// <summary>Visuel variant. Standard er <see cref="ButtonVariant.Primary"/>.</summary>
    [Parameter] public ButtonVariant Variant { get; set; } = ButtonVariant.Primary;

    /// <summary>Størrelse. Standard er <see cref="ButtonSize.Default"/>.</summary>
    [Parameter] public ButtonSize Size { get; set; } = ButtonSize.Default;

    /// <summary>HTML-attributten <c>type</c>. Standard er <c>button</c>.</summary>
    [Parameter] public string Type { get; set; } = "button";

    /// <summary>Deaktiverer knappen.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Viser spinner og deaktiverer knappen, mens en handling behandles.</summary>
    [Parameter] public bool Loading { get; set; }

    /// <summary>Tilgængeligt navn til skærmlæsere. Bruges især ved ikonknapper.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Ekstra CSS-klasser på knappen.</summary>
    [Parameter] public string? CssClass { get; set; }

    /// <summary>Udløses ved klik, når knappen hverken er deaktiveret eller indlæser.</summary>
    [Parameter] public EventCallback OnClick { get; set; }

    /// <summary>Knappens indhold.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Øvrige HTML-attributter, som sættes på knap-elementet.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IDictionary<string, object>? AdditionalAttributes { get; set; }

    private string VariantClass => $"btn-{Variant.ToString().ToLowerInvariant()}";

    private string SizeClass => Size switch
    {
        ButtonSize.Small => "btn-sm",
        ButtonSize.Large => "btn-lg",
        _ => string.Empty
    };

    /// <summary>
    /// Videresender klik til <see cref="OnClick"/>, medmindre <see cref="Disabled"/> eller <see cref="Loading"/> er sat.
    /// Metoden har ingen parametre.
    /// </summary>
    /// <returns>En opgave, der afsluttes, når <see cref="OnClick"/> er behandlet.</returns>
    /// <exception cref="Exception">Undtagelser fra forælderens <see cref="OnClick"/>-handler sendes videre.</exception>
    private async Task HandleClickAsync()
    {
        if (!Disabled && !Loading)
        {
            await OnClick.InvokeAsync();
        }
    }
}