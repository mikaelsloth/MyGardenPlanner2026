namespace MyGardenPlanner2026.Components.Domain.Subscriptions;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Core.Entities.Layer1;
using System.Globalization;

/// <summary>
/// Prisberegner for have-abonnementer: Lag, adgangskategori, betalingscyklus, antal haver og tilkøb.
/// Kan sende den valgte konfiguration videre til forælderen via <see cref="OnContinue"/>.
/// </summary>
public partial class PricingCalculator
{
    private static readonly CultureInfo DanishCulture = new("da-DK");

    [Inject]
    private ISubscriptionAddOnService AddOnService { get; set; } = default!;

    [Inject]
    private IPricingCalculatorService CalculatorService { get; set; } = default!;

    [Inject]
    private ILogger<PricingCalculator> Logger { get; set; } = default!;

    /// <summary>Låser og skjuler "Aktive haver"-feltet til denne værdi (fx 1 for en ny, endnu ikke-provisioneret have). Null = brugeren indtaster selv.</summary>
    [Parameter] public int? FixedActiveGardens { get; set; }

    /// <summary>Låser og skjuler "Arkiverede haver"-feltet til denne værdi. Null = brugeren indtaster selv.</summary>
    [Parameter] public int? FixedArchivedGardens { get; set; }

    /// <summary>Begrænser de valgbare Lag-niveauer (fx til en invitations MaxAllowedLayer-loft). Null = alle niveauer.</summary>
    [Parameter] public IReadOnlyList<GardenAccessLevel>? AllowedLevels { get; set; }

    /// <summary>Begrænser de valgbare adgangskategorier. Null = alle kategorier.</summary>
    [Parameter] public IReadOnlyList<AccessCategory>? AllowedCategories { get; set; }

    /// <summary>Forvalgt Lag. Null = HaveArkitekt. Erstattes af første tilladte, hvis det ikke findes i <see cref="AllowedLevels"/>. Læses kun ved initialisering.</summary>
    [Parameter] public GardenAccessLevel? InitialLevel { get; set; }

    /// <summary>Forvalgt adgangskategori. Null = Editor. Erstattes af første tilladte, hvis den ikke findes i <see cref="AllowedCategories"/>. Læses kun ved initialisering.</summary>
    [Parameter] public AccessCategory? InitialCategory { get; set; }

    /// <summary>Forvalgt betalingscyklus. Null = Annual. Læses kun ved initialisering.</summary>
    [Parameter] public BillingCycle? InitialBillingCycle { get; set; }

    /// <summary>Når sat, vises en ekstra "Fortsæt"-knap, der beregner prisen og kalder OnContinue med den valgte konfiguration.</summary>
    [Parameter] public string? ContinueButtonLabel { get; set; }

    /// <summary>Udløses af "Fortsæt"-knappen med valg og beregnet pris, men kun når beregningen lykkes.</summary>
    [Parameter] public EventCallback<PricingSelectionDto> OnContinue { get; set; }

    private IReadOnlyList<SubscriptionAddOnDto> addOns = [];
    private readonly Dictionary<Guid, int> addOnQuantities = [];

    private GardenAccessLevel selectedLevel;
    private AccessCategory selectedCategory;
    private BillingCycle selectedCycle;
    private PricingCalculationResultDto? result;
    private string? errorMessage;

    private IReadOnlyList<GardenAccessLevel> Levels => AllowedLevels ?? [.. Enum.GetValues<GardenAccessLevel>()];
    private IReadOnlyList<AccessCategory> Categories => AllowedCategories ?? [.. Enum.GetValues<AccessCategory>()];

    private int EffectiveActiveGardens { get => FixedActiveGardens ?? field; set; } = 1;
    private int EffectiveArchivedGardens { get => FixedArchivedGardens ?? field; set; }

    /// <summary>Sætter forvalg, henter tilkøb og nulstiller deres antal.</summary>
    /// <returns>En task, der fuldføres, når tilkøbene er hentet.</returns>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    /// <exception cref="InvalidOperationException">Datakonteksten kan ikke oprettes eller forespørges.</exception>
    protected override async Task OnInitializedAsync()
    {
        selectedLevel = InitialLevel ?? GardenAccessLevel.HaveArkitekt;
        selectedCategory = InitialCategory ?? AccessCategory.Editor;
        selectedCycle = InitialBillingCycle ?? BillingCycle.Annual;

        if (AllowedLevels is { Count: > 0 } && !AllowedLevels.Contains(selectedLevel))
        {
            selectedLevel = AllowedLevels[0];
        }

        if (AllowedCategories is { Count: > 0 } && !AllowedCategories.Contains(selectedCategory))
        {
            selectedCategory = AllowedCategories[0];
        }

        addOns = await AddOnService.GetAllAddOnsAsync();

        foreach (var addOn in addOns)
        {
            addOnQuantities[addOn.Id] = 0;
        }
    }

    /// <summary>Henter det valgte antal for et tilkøb.</summary>
    /// <param name="addOnId">Tilkøbets id.</param>
    /// <returns>Antallet, eller 0 hvis id'et er ukendt.</returns>
    private int GetQuantity(Guid addOnId) => addOnQuantities.GetValueOrDefault(addOnId);

    /// <summary>Sætter antallet for et tilkøb. Negative værdier gemmes som 0.</summary>
    /// <param name="addOnId">Tilkøbets id.</param>
    /// <param name="quantity">Ønsket antal.</param>
    private void SetQuantity(Guid addOnId, int quantity) =>
        addOnQuantities[addOnId] = Math.Max(0, quantity);

    /// <summary>
    /// Beregner prisen ud fra de aktuelle valg. <see cref="InvalidOperationException"/> og
    /// <see cref="ArgumentOutOfRangeException"/> fanges og vises som fejlbesked.
    /// </summary>
    /// <returns>En task, der fuldføres, når resultat eller fejlbesked er sat.</returns>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses (fanges ikke).</exception>
    private async Task CalculateAsync()
    {
        errorMessage = null;
        result = null;

        try
        {
            var request = new PricingCalculationRequestDto(
                selectedLevel,
                selectedCategory,
                selectedCycle,
                EffectiveActiveGardens,
                EffectiveArchivedGardens,
                addOnQuantities);

            result = await CalculatorService.CalculateAsync(request);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
        {
            PriceCalculationFailed(Logger, ex, selectedLevel, selectedCategory, selectedCycle);
            errorMessage = ex.Message;
        }
    }

    /// <summary>Beregner prisen og udløser <see cref="OnContinue"/>, hvis beregningen lykkes.</summary>
    /// <returns>En task, der fuldføres, når forælderens callback er afviklet.</returns>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    /// <exception cref="Exception">Exceptions fra forælderens <see cref="OnContinue"/>-handler propageres.</exception>
    private async Task ContinueAsync()
    {
        await CalculateAsync();

        if (result is not null)
        {
            await OnContinue.InvokeAsync(new PricingSelectionDto(
                selectedLevel, selectedCategory, selectedCycle,
                new Dictionary<Guid, int>(addOnQuantities), result));
        }
    }

    [LoggerMessage(EventId = 1247, Level = LogLevel.Warning,
    Message = "Prisberegning afvist for {Level} / {AccessCategory} / {BillingCycle}.")]
    private static partial void PriceCalculationFailed(
    ILogger logger,
    Exception exception,
    GardenAccessLevel level,
    AccessCategory accessCategory,
    BillingCycle billingCycle);
}