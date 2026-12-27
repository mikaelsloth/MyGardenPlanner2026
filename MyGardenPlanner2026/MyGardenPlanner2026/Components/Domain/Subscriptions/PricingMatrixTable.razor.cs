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
public partial class PricingMatrixTable : IDisposable
{
    private static readonly CultureInfo DanishCulture = new("da-DK");
    private static readonly BillingCycle[] cycleOptions =
        [BillingCycle.Annual, BillingCycle.Monthly, BillingCycle.Perpetual];

    [Inject]
    private ISubscriptionPricingService PricingService { get; set; } = default!;

    [Inject]
    private ILogger<PricingMatrixTable> Logger { get; set; } = default!;

    private BillingCycle selectedCycle = BillingCycle.Annual;
    private IReadOnlyList<SubscriptionTierDto>? tiers;
    private bool loadFailed;
    private CancellationTokenSource? loadCts;

    /// <summary>
    /// Henter priserne for den forvalgte betalingscyklus, når komponenten initialiseres.
    /// </summary>
    /// <returns>En opgave, der afsluttes, når indlæsningen er færdig.</returns>
    protected override Task OnInitializedAsync() => LoadTiersAsync();

    /// <summary>
    /// Henter priserne for den valgte betalingscyklus og annullerer en igangværende indlæsning.
    /// Fejl logges og vises som fejltilstand.
    /// </summary>
    /// <returns>En opgave, der afsluttes, når indlæsningen er færdig.</returns>
    private async Task LoadTiersAsync()
    {
        var previous = loadCts;
        var current = new CancellationTokenSource();
        var token = current.Token;
        var cycle = selectedCycle;
        loadCts = current;
        loadFailed = false;

        if (previous is not null)
        {
            await previous.CancelAsync();
            previous.Dispose();
        }

        try
        {
            var result = await PricingService.GetAllTiersAsync(cycle, token);
            if (!token.IsCancellationRequested)
            {
                tiers = result;
            }
        }
        catch (Exception) when (token.IsCancellationRequested)
        {
            // Indlæsningen er afløst eller komponenten lukket.
        }
        catch (Exception ex)
        {
            loadFailed = true;
            PricingTiersLoadFailed(Logger, cycle, ex);
        }
    }

    /// <summary>
    /// Skifter betalingscyklus, viser indlæsningstilstanden og henter priserne igen.
    /// Gør intet, hvis cyklussen allerede er valgt.
    /// </summary>
    /// <param name="cycle">Den valgte betalingscyklus.</param>
    /// <returns>En opgave, der afsluttes, når indlæsningen er færdig.</returns>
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
    /// Er tom, når der ingen priser er indlæst.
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

    /// <summary>
    /// Annullerer en igangværende indlæsning, når komponenten lukkes.
    /// </summary>
    public void Dispose()
    {
        loadCts?.Cancel();
        loadCts?.Dispose();
        loadCts = null;
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Logger, at priserne ikke kunne hentes.
    /// </summary>
    /// <param name="logger">Komponentens logger.</param>
    /// <param name="cycle">Den betalingscyklus, der blev hentet priser for.</param>
    /// <param name="exception">Fejlen fra hentningen.</param>
    [LoggerMessage(EventId = 1246, Level = LogLevel.Error,
        Message = "Failed to load pricing tiers for billing cycle {Cycle}.")]
    static partial void PricingTiersLoadFailed(ILogger logger, BillingCycle cycle, Exception exception);
}