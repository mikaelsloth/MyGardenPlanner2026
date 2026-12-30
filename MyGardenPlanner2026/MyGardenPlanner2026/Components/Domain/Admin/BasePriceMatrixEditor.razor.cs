namespace MyGardenPlanner2026.Components.Domain.Admin;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MyGardenPlanner2026.Components.Account.Shared;
using MyGardenPlanner2026.Configuration.Extensions;
using MyGardenPlanner2026.Core.Contracts.Admin;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using System.Globalization;

/// <summary>
/// Gemning af basispriser er en følsom "core policy"-handling (§3.2) og kræver derfor
/// step-up re-autentificering — håndhævet via StepUpGuard (PR5).
/// </summary>
public partial class BasePriceMatrixEditor
{
    [Inject]
    private ISubscriptionTierAdminService AdminService { get; set; } = default!;

    [Inject]
    private IAuthorizationService AuthorizationService { get; set; } = default!;

    [Inject]
    private IAdminActionRateLimiter RateLimiter { get; set; } = default!;

    [Inject]
    private ILogger<BasePriceMatrixEditor> Logger { get; set; } = default!;

    [CascadingParameter]
    private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    /// <summary>Udløses med en succesbesked, når en basispris er gemt og listen genindlæst.</summary>[Parameter]
    [Parameter]
    public EventCallback<string> OnStatusMessage { get; set; }

    private IReadOnlyList<SubscriptionTierAdminDto> tiers = [];
    private readonly Dictionary<Guid, decimal> annualEdits = [];
    private readonly Dictionary<Guid, decimal> monthlyEdits = [];
    private readonly Dictionary<Guid, decimal> perpetualEdits = [];
    private string? errorMessage;
    private StepUpGuard stepUpGuard = default!;
    private AdminActionGuard adminActionGuard = default!;

    [LoggerMessage(EventId = 1069, Level = LogLevel.Information, Message = "Opdatering af basispris for abonnement '{TierId}' afvist: {Reason}")]
    static partial void TierPriceUpdateFailed(ILogger logger, Guid TierId, string Reason);

    [LoggerMessage(EventId = 1253, Level = LogLevel.Error, Message = "Uventet fejl ved opdatering af basispris for abonnement '{TierId}'.")]
    static partial void TierPriceUpdateUnexpectedFailure(ILogger logger, Guid TierId, Exception exception);

    [LoggerMessage(EventId = 1254, Level = LogLevel.Error, Message = "Basispriserne kunne ikke indlæses.")]
    static partial void TierPriceLoadFailed(ILogger logger, Exception exception);

    /// <summary>Opretter <see cref="StepUpGuard"/> og <see cref="AdminActionGuard"/> og indlæser basispriserne.</summary>
    /// <returns>Opgaven fra <see cref="LoadAsync"/>.</returns>
    /// <exception cref="Exception">Implicit: fejl fra <see cref="LoadAsync"/> sendes videre.</exception>
    protected override Task OnInitializedAsync()
    {
        stepUpGuard = new StepUpGuard(AuthorizationService, AuthorizationServicesExtensions.RequireRecentAuthenticationPolicy);
        adminActionGuard = new AdminActionGuard(RateLimiter);
        return LoadAsync();
    }

    /// <summary>
    /// Henter alle basisabonnementer og nulstiller redigeringsfelterne til de gemte priser.
    /// Ved fejl logges den, en fejlbesked vises, og de hidtidige data beholdes.
    /// </summary>
    /// <returns>En opgave, der afsluttes, når indlæsningen er behandlet.</returns>
    /// <exception cref="OperationCanceledException">Indlæsningen annulleres.</exception>
    private async Task LoadAsync()
    {
        try
        {
            tiers = await AdminService.GetAllTiersAsync();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            errorMessage = "Error: Kunne ikke indlæse basispriserne. Genindlæs siden.";
            TierPriceLoadFailed(Logger, ex);
            return;
        }

        annualEdits.Clear();
        monthlyEdits.Clear();
        perpetualEdits.Clear();

        foreach (var tier in tiers)
        {
            annualEdits[tier.Id] = tier.AnnualPrice;
            monthlyEdits[tier.Id] = tier.MonthlyPrice;
            perpetualEdits[tier.Id] = tier.PerpetualPrice;
        }
    }

    /// <summary>
    /// Gemmer en række bag step-up re-autentificering og derefter rate limiting.
    /// Kræves step-up, udføres handlingen først efter godkendelse i modalen.
    /// </summary>
    /// <param name="tierId">Id på det abonnement, der skal gemmes.</param>
    /// <returns>En opgave, der afsluttes, når handlingen er udført, afvist eller sat på vent.</returns>
    /// <exception cref="InvalidOperationException">Implicit: fx hvis autorisationspolicyen ikke er registreret.</exception>
    /// <exception cref="ArgumentException">Implicit: brugerens id-claim er tomt.</exception>
    /// <exception cref="OperationCanceledException">Implicit: en underliggende opgave annulleres.</exception>
    /// <exception cref="Exception">Implicit: øvrige fejl fra <see cref="SaveTierCoreAsync"/>.</exception>
    private Task SaveTierAsync(Guid tierId) =>
        stepUpGuard.RunAsync(AuthenticationStateTask, () =>
            adminActionGuard.RunAsync(
                AuthenticationStateTask, () => SaveTierCoreAsync(tierId), message => errorMessage = message));

    /// <summary>
    /// Gemmer rækkens tre priser, genindlæser listen og sender en succesbesked.
    /// Fejl ved gemning vises i komponenten og logges.
    /// </summary>
    /// <param name="tierId">Id på det abonnement, der skal gemmes.</param>
    /// <returns>En opgave, der afsluttes, når gemningen er behandlet.</returns>
    /// <exception cref="OperationCanceledException">En underliggende opgave annulleres.</exception>
    /// <exception cref="Exception">Implicit: fejl fra forælderens <see cref="OnStatusMessage"/>-handler.</exception>
    private async Task SaveTierCoreAsync(Guid tierId)
    {
        errorMessage = null;

        try
        {
            var update = new SubscriptionTierUpdateDto(
                tierId, annualEdits[tierId], monthlyEdits[tierId], perpetualEdits[tierId]);

            await AdminService.UpdateTierAsync(update);
        }
        catch (InvalidOperationException ex)
        {
            errorMessage = ex.Message;
            TierPriceUpdateFailed(Logger, tierId, ex.Message);
            return;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            errorMessage = "Error: Kunne ikke gemme basisprisen. Prøv igen.";
            TierPriceUpdateUnexpectedFailure(Logger, tierId, ex);
            return;
        }

        var savedName = tiers.Single(t => t.Id == tierId).Name;
        await LoadAsync();
        await OnStatusMessage.InvokeAsync($"Basispris for '{savedName}' er opdateret.");
    }

    /// <summary>Konverterer en inputværdi til <see cref="decimal"/> med invariant kultur.</summary>
    /// <param name="value">Værdien fra inputfeltet. Komma tolkes som tusindtalsseparator.</param>
    /// <returns>Det tolkede tal, eller <c>0</c> hvis værdien er tom eller ugyldig.</returns>
    /// <exception cref="Exception">Ingen forventede.</exception>
    private static decimal ParseDecimal(object? value) =>
        decimal.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out var result)
            ? result
            : 0m;
}