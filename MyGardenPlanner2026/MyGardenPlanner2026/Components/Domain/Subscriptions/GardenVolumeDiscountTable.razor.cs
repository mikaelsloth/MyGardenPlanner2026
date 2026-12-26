namespace MyGardenPlanner2026.Components.Domain.Subscriptions;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Layer1;

/// <summary>
/// Viser volumenrabattens trin for antal haver samt reglen for, hvordan arkiverede haver tæller.
/// </summary>
public partial class GardenVolumeDiscountTable
{
    [Inject]
    private IGardenVolumeDiscountService DiscountService { get; set; } = default!;

    private IReadOnlyList<GardenVolumeDiscountTierDto>? tiers;

    /// <summary>
    /// Henter de gemte volumenrabat-trin, når komponenten initialiseres.
    /// </summary>
    /// <returns>En task, der afsluttes, når trinene er hentet.</returns>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke nås, eller forespørgslen fejler.</exception>
    /// <exception cref="InvalidOperationException">Databasekonteksten er konfigureret forkert.</exception>
    /// <exception cref="OperationCanceledException">Databasekaldet annulleres.</exception>
    protected override async Task OnInitializedAsync() =>
        tiers = await DiscountService.GetAllTiersAsync();

    /// <summary>
    /// Danner teksten for et trins interval af antal haver.
    /// </summary>
    /// <param name="tier">Trinnet, der skal beskrives.</param>
    /// <returns>"{Min}+ haver" uden øvre grænse, "{Min} have" ved ens grænser, ellers "{Min} - {Max} haver".</returns>
    /// <exception cref="NullReferenceException"><paramref name="tier"/> er <see langword="null"/>.</exception>
    private static string RangeLabel(GardenVolumeDiscountTierDto tier) =>
        tier.MaxGardens is null
            ? $"{tier.MinGardens}+ haver"
            : tier.MinGardens == tier.MaxGardens
                ? $"{tier.MinGardens} have"
                : $"{tier.MinGardens} - {tier.MaxGardens} haver";
}