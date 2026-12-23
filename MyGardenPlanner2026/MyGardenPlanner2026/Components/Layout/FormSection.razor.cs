namespace MyGardenPlanner2026.Components.Layout;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Visuel opdeling af en formularsektion (jf. Appendiks A, FormSection) med valgfri
/// overskrift, introtekst og et form-grid til felterne.
/// </summary>
public partial class FormSection
{
    /// <summary>Sektionens overskrift. Udelades, hvis værdien er <c>null</c> eller blank.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Introtekst under overskriften. Udelades, hvis værdien er <c>null</c> eller blank.</summary>
    [Parameter] public string? Intro { get; set; }

    /// <summary>Markerer sektionen med en fejlstreg i venstre side. Default er <c>false</c>.</summary>
    [Parameter] public bool HasError { get; set; }

    /// <summary>
    /// Antal kolonner i form-grid'et under sektionen: 1 (default), 2, 3 eller 4.
    /// Andre værdier giver 1 kolonne.
    /// </summary>
    [Parameter] public int Columns { get; set; } = 1;

    /// <summary>Indholdet i form-grid'et, typisk formularfelter.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>CSS-klassen for det antal kolonner, der er angivet i <see cref="Columns"/>.</summary>
    /// <returns>
    /// <c>form-grid-2</c>, <c>form-grid-3</c> eller <c>form-grid-4</c>; ellers en tom streng.
    /// </returns>
    private string GridClass => Columns switch
    {
        2 => "form-grid-2",
        3 => "form-grid-3",
        4 => "form-grid-4",
        _ => string.Empty
    };
}