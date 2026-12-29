namespace MyGardenPlanner2026.Components.Domain.Gardens;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Entities.Common;

/// <summary>
/// Viser en haves medlemsrolle som dansk klartekst (jf. Appendiks A, RoleBadge).
/// Er <see cref="IsOwner"/> sat, vises "Ejer" uanset <see cref="Category"/>.
/// </summary>
public partial class RoleBadge
{
    /// <summary>
    /// Medlemmets adgangskategori. Default er <see cref="AccessCategory.Viewer"/>.
    /// Ignoreres, når <see cref="IsOwner"/> er <c>true</c>.
    /// </summary>
    [Parameter] public AccessCategory Category { get; set; }

    /// <summary>Angiver, om medlemmet er havens ejer. Default er <c>false</c>.</summary>
    [Parameter] public bool IsOwner { get; set; }

    private string Label => IsOwner ? "Ejer" : Category.ToDisplayName();

    /// <summary>
    /// CSS-variantklassen til badget: <c>badge-primary</c> for ejer og administrator,
    /// <c>badge-accent</c> for redaktør og ellers en tom streng.
    /// </summary>
    /// <returns>Klassenavnet eller <see cref="string.Empty"/>.</returns>
    /// <exception cref="Exception">Ingen.</exception>
    private string VariantClass => IsOwner || Category == AccessCategory.Administrator
        ? "badge-primary"
        : Category == AccessCategory.Editor
            ? "badge-accent"
            : string.Empty;
}