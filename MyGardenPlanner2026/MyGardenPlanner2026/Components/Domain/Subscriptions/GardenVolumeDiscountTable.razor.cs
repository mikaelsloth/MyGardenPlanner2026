namespace MyGardenPlanner2026.Components.Domain.Subscriptions;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Core.Contracts.Layer1;

/// <summary>
/// Viser volumenrabattens trin for antal haver samt reglen for, hvordan arkiverede haver tæller.
/// </summary>
public partial class GardenVolumeDiscountTable
{
    [Inject]
    private IGardenVolumeDiscountService DiscountService { get; set; } = default!;

    [Inject]
    private ILogger<GardenVolumeDiscountTable> Logger { get; set; } = default!;

    private IReadOnlyList<GardenVolumeDiscountTierDto>? tiers;
    private bool loadFailed;

    /// <summary>
    /// Henter de gemte volumenrabat-trin, når komponenten initialiseres.
    /// Fejl logges og vises som en besked i tabellen.
    /// </summary>
    /// <returns>En task, der afsluttes, når hentningen er gennemført eller fejlet.</returns>
    protected override async Task OnInitializedAsync()
    {
        try
        {
            tiers = await DiscountService.GetAllTiersAsync();
        }
        catch (Exception ex)
        {
            loadFailed = true;
            LogVolumeDiscountTiersLoadFailed(Logger, ex);
        }
    }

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

    [LoggerMessage(EventId = 1245, Level = LogLevel.Error, Message = "Kunne ikke hente volumenrabat-trin.")]
    static partial void LogVolumeDiscountTiersLoadFailed(ILogger logger, Exception exception);
}