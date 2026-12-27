namespace MyGardenPlanner2026.Components.Domain.Subscriptions;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Entities.Common;
using System.Globalization;

/// <summary>
/// Valg mellem "opret ny have" og gendannelse af en gemt have (R10.1e). Haver, hvis tidligere
/// ejerniveau ikke dækkes af det valgte køb (GardenRestoreCoverage), er deaktiveret med en
/// opgraderingsbesked. Forælderen styrer valget via @bind-SelectedPendingRestoreId.
/// </summary>
public partial class RestoreGardenChoice
{
    /// <summary>De gemte haver, der vises som valgmuligheder.</summary>
    /// <exception cref="NullReferenceException">Ved rendering, hvis værdien er <c>null</c>.</exception>
    [Parameter, EditorRequired] public IReadOnlyList<RestorableGardenDto> Gardens { get; set; } = default!;

    /// <summary>Det valgte købs niveau, som skal dække havens tidligere niveau.</summary>
    [Parameter, EditorRequired] public GardenAccessLevel SelectedLayer { get; set; }

    /// <summary>Det valgte købs adgangskategori, som skal dække havens tidligere kategori.</summary>
    [Parameter, EditorRequired] public AccessCategory SelectedCategory { get; set; }

    /// <summary>Id på den valgte gendannelse. <c>null</c> = ingen gemt have er valgt.</summary>
    [Parameter] public Guid? SelectedPendingRestoreId { get; set; }

    /// <summary>
    /// Rejses, når brugeren vælger en radioknap. Værdien er <c>null</c> for "Opret en ny have".
    /// </summary>
    [Parameter] public EventCallback<Guid?> SelectedPendingRestoreIdChanged { get; set; }

    /// <summary>Rejses ved klik på "Ændr abonnement" (tilbage til valg af abonnement).</summary>
    [Parameter] public EventCallback OnChangeSubscription { get; set; }

    /// <summary>True, når en anden gendannelseskilde (backup-fil) er valgt: "Opret en ny have" er da ikke markeret.</summary>
    [Parameter] public bool OtherChoiceActive { get; set; }

    /// <summary>Afgør, om det valgte køb dækker havens tidligere ejerniveau.</summary>
    /// <param name="garden">Den gemte have, der vurderes.</param>
    /// <returns><c>true</c>, hvis både lag og adgangskategori er dækket; ellers <c>false</c>.</returns>
    /// <exception cref="NullReferenceException">Hvis <paramref name="garden"/> er <c>null</c>.</exception>
    private bool IsCovered(RestorableGardenDto garden) =>
        GardenRestoreCoverage.Covers(SelectedLayer, SelectedCategory, garden.Layer, garden.Category);

    /// <summary>Melder brugerens valg til forælderen.</summary>
    /// <param name="pendingRestoreId">Den valgte gendannelse, eller <c>null</c> for en ny have.</param>
    /// <returns>En opgave, der fuldføres, når forælderens callback er afviklet.</returns>
    /// <exception cref="Exception">Undtagelser fra forælderens callback videresendes.</exception>
    private Task SelectAsync(Guid? pendingRestoreId) =>
        SelectedPendingRestoreIdChanged.InvokeAsync(pendingRestoreId);

    /// <summary>Formaterer havens udløbsdato til visning.</summary>
    /// <param name="garden">Den gemte have.</param>
    /// <returns>Datoen i UTC på formen <c>dd.MM.yyyy (UTC)</c>.</returns>
    /// <exception cref="NullReferenceException">Hvis <paramref name="garden"/> er <c>null</c>.</exception>
    private static string ExpiryLabel(RestorableGardenDto garden) =>
        garden.ExpiresUtc.UtcDateTime.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + " (UTC)";

    /// <summary>Danner teksten for det niveau, et køb mindst skal have for at dække haven.</summary>
    /// <param name="garden">Den gemte have.</param>
    /// <returns>Lag og adgangskategori på formen <c>Lag / Kategori</c>.</returns>
    /// <exception cref="NullReferenceException">Hvis <paramref name="garden"/> er <c>null</c>.</exception>
    private static string RequiredLabel(RestorableGardenDto garden) =>
        $"{garden.Layer.ToDisplayName()} / {garden.Category.ToDisplayName()}";
}