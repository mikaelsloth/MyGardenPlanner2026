namespace MyGardenPlanner2026.Core.Entities.Common;

/// <summary>Visningshjælpere til <see cref="AccessCategory"/>.</summary>
public static class AccessCategoryExtensions
{
    /// <summary>Oversætter en adgangskategori til dansk klartekst.</summary>
    /// <param name="category">Kategorien, der skal vises.</param>
    /// <returns>Det danske navn. Ukendte værdier returneres som <c>category.ToString()</c>.</returns>
    /// <exception cref="Exception">Ingen.</exception>
    public static string ToDisplayName(this AccessCategory category) => category switch
    {
        AccessCategory.Administrator => "Administrator",
        AccessCategory.Editor => "Redaktør",
        AccessCategory.ViewerPlus => "Læser+",
        AccessCategory.Viewer => "Læser",
        _ => category.ToString()
    };
}