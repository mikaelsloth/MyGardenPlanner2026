namespace MyGardenPlanner2026.Components.Pages;

/// <summary>
/// Offentlig informationsside (<c>/about</c>) om MyGardenPlanner: intro, fire funktionskort,
/// teknologi, krediteringer og kontakt. Siden er statisk SSR og har hverken services, parametre eller dataadgang.
/// </summary>
/// <remarks>
/// Funktionskortene stammer fra den statiske liste <c>Features</c>. Siden kaster ingen exceptions.
/// </remarks>
public partial class AboutPage
{
    private static readonly IReadOnlyList<(string Title, string Description)> Features =
    [
        ("Projektstyring", "Hold styr på status og deadlines for alle dine haveprojekter."),
        ("Smart Budget", "Få et \"worst-case\" prisoverslag på tværs af plantealternativer, så du aldrig bliver overrasket."),
        ("Botanisk Opslag", "Slå planter op via integration med Perenual API og få korrekte, opdaterede botaniske data."),
        ("Billedarkiv", "Gem dine egne billeder og følg havens udvikling år for år.")
    ];
}