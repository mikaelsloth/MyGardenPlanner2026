namespace MyGardenPlanner2026.Components.Domain.Subscriptions;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Core.Entities.Layer1;
using System.Globalization;

/// <summary>
/// Viser basisprisen pr. adgangskategori, grupperet pr. abonnementslag,
/// med valg af betalingscyklus.
/// </summary>
public partial class PricingMatrixTable
{
    private static readonly CultureInfo DanishCulture = new("da-DK");
    private static readonly BillingCycle[] cycleOptions =
        [BillingCycle.Annual, BillingCycle.Monthly, BillingCycle.Perpetual];

    [Inject]
    private ISubscriptionPricingService PricingService { get; set; } = default!;

    private BillingCycle selectedCycle = BillingCycle.Annual;
    private IReadOnlyList<SubscriptionTierDto>? tiers;

    /// <summary>
    /// Henter priserne for den forvalgte betalingscyklus, når komponenten initialiseres.
    /// </summary>
    /// <returns>En opgave, der afsluttes, når priserne er hentet.</returns>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke nås, eller forespørgslen fejler.</exception>
    protected override Task OnInitializedAsync() => LoadTiersAsync();

    /// <summary>
    /// Henter alle abonnementsniveauer for den valgte betalingscyklus og gemmer dem til visning.
    /// </summary>
    /// <returns>En opgave, der afsluttes, når priserne er hentet.</returns>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke nås, eller forespørgslen fejler.</exception>
    private async Task LoadTiersAsync() =>
            tiers = await PricingService.GetAllTiersAsync(selectedCycle);

    /// <summary>
    /// Skifter betalingscyklus, viser indlæsningstilstanden og henter priserne igen.
    /// Gør intet, hvis cyklussen allerede er valgt.
    /// </summary>
    /// <param name="cycle">Den valgte betalingscyklus.</param>
    /// <returns>En opgave, der afsluttes, når priserne er hentet.</returns>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke nås, eller forespørgslen fejler.</exception>
    private Task SelectCycleAsync(BillingCycle cycle)
    {
        if (selectedCycle == cycle)
        {
            return Task.CompletedTask;
        }

        selectedCycle = cycle;
        tiers = null;
        return LoadTiersAsync();
    }

    /// <summary>
    /// De hentede abonnementsniveauer grupperet pr. lag og sorteret efter lag.
    /// Er tom, mens priserne indlæses.
    /// </summary>
    private IEnumerable<IGrouping<GardenAccessLevel, SubscriptionTierDto>> GroupedTiers =>
            tiers?.GroupBy(t => t.Level).OrderBy(g => g.Key) ?? Enumerable.Empty<IGrouping<GardenAccessLevel, SubscriptionTierDto>>();

    /// <summary>
    /// Oversætter en betalingscyklus til den danske knaptekst.
    /// </summary>
    /// <param name="cycle">Betalingscyklussen.</param>
    /// <returns>Den danske tekst, eller enum-navnet for en ukendt værdi.</returns>
    private static string CycleLabel(BillingCycle cycle) => cycle switch
    {
        BillingCycle.Annual => "Årligt",
        BillingCycle.Monthly => "Månedligt",
        BillingCycle.Perpetual => "Engangsbeløb",
        _ => cycle.ToString()
    };

    /// <summary>
    /// Giver det suffiks, der vises efter prisen for en betalingscyklus.
    /// </summary>
    /// <param name="cycle">Betalingscyklussen.</param>
    /// <returns>Suffikset, eller en tom streng for en ukendt værdi.</returns>
    private static string PriceSuffix(BillingCycle cycle) => cycle switch
    {
        BillingCycle.Annual => "/år",
        BillingCycle.Monthly => "/md.",
        BillingCycle.Perpetual => "(engang)",
        _ => string.Empty
    };
}