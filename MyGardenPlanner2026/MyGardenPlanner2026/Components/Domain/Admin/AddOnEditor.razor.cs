namespace MyGardenPlanner2026.Components.Domain.Admin;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MyGardenPlanner2026.Components.Account.Shared;
using MyGardenPlanner2026.Configuration.Extensions;
using MyGardenPlanner2026.Core.Contracts.Admin;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Core.Entities.Common;
using System.Globalization;

/// <summary>
/// Redigerer, opretter, sletter og nulstiller tilkøbsmoduler og deres priser.
/// </summary>
/// <remarks>
/// Alle mutationer er følsomme "core policy"-handlinger (§3.2) og kræver step-up
/// re-autentificering (<c>StepUpGuard</c>) og ledig kvote (<c>AdminActionGuard</c>).
/// </remarks>
public partial class AddOnEditor
{
    [Inject]
    private ISubscriptionAddOnAdminService AdminService { get; set; } = default!;

    [Inject]
    private IAuthorizationService AuthorizationService { get; set; } = default!;

    [Inject]
    private IAdminActionRateLimiter RateLimiter { get; set; } = default!;

    [Inject]
    private ILogger<AddOnEditor> Logger { get; set; } = default!;

    [CascadingParameter]
    private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    /// <summary>Udløses med en succesbesked efter opdatering, oprettelse, sletning eller nulstilling.</summary>
    [Parameter]
    public EventCallback<string> OnStatusMessage { get; set; }

    private IReadOnlyList<SubscriptionAddOnDto> addOns = [];
    private readonly Dictionary<Guid, string> nameEdits = [];
    private readonly Dictionary<Guid, string> unitEdits = [];
    private readonly Dictionary<Guid, decimal> annualEdits = [];
    private readonly Dictionary<Guid, decimal> monthlyEdits = [];
    private readonly Dictionary<Guid, decimal> perpetualEdits = [];
    private string? errorMessage;
    private bool showResetConfirm;
    private StepUpGuard stepUpGuard = default!;
    private AdminActionGuard adminActionGuard = default!;

    private AddOnType newType = AddOnType.BedforslagNiveau2;
    private string newName = string.Empty;
    private string newUnitDescription = string.Empty;
    private decimal newAnnualPrice;
    private decimal newMonthlyPrice;
    private decimal newPerpetualPrice;

    [LoggerMessage(EventId = 1066, Level = LogLevel.Information, Message = "Opdatering af tilkøb '{AddOnId}' afvist: {Reason}")]
    static partial void AddOnUpdateFailed(ILogger logger, Guid AddOnId, string Reason);

    [LoggerMessage(EventId = 1067, Level = LogLevel.Information, Message = "Oprettelse af nyt tilkøb afvist: {Reason}")]
    static partial void AddOnCreateFailed(ILogger logger, string Reason);

    [LoggerMessage(EventId = 1068, Level = LogLevel.Information, Message = "Sletning af tilkøb '{AddOnId}' afvist: {Reason}")]
    static partial void AddOnDeleteFailed(ILogger logger, Guid AddOnId, string Reason);

    [LoggerMessage(EventId = 1257, Level = LogLevel.Error, Message = "Uventet fejl i tilkøbseditoren under {Operation}.")]
    static partial void AddOnOperationFailed(ILogger logger, Exception exception, string Operation);

    private const string UnexpectedErrorMessage =
        "Error: Der opstod en uventet fejl. Genindlæs siden, og kontrollér resultatet.";

    /// <summary>Opretter step-up- og rate limit-guards og indlæser tilkøbene. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når tilkøbene er indlæst.</returns>
    /// <exception cref="System.Data.Common.DbException">Implicit: databasen kan ikke læses.</exception>
    /// <exception cref="OperationCanceledException">Implicit: databasekaldet annulleres.</exception>
    protected override Task OnInitializedAsync()
    {
        stepUpGuard = new StepUpGuard(AuthorizationService, AuthorizationServicesExtensions.RequireRecentAuthenticationPolicy);
        adminActionGuard = new AdminActionGuard(RateLimiter);
        return LoadAsync();
    }

    /// <summary>
    /// Henter tilkøbene og genopbygger redigeringsfelterne. Ikke-gemte ændringer overskrives. Ingen parametre.
    /// </summary>
    /// <returns>En task, der afsluttes, når listen og felterne er opdateret.</returns>
    /// <exception cref="System.Data.Common.DbException">Implicit: databasen kan ikke læses.</exception>
    /// <exception cref="OperationCanceledException">Implicit: databasekaldet annulleres.</exception>
    private async Task LoadAsync()
    {
        addOns = await AdminService.GetAllAsync();

        nameEdits.Clear();
        unitEdits.Clear();
        annualEdits.Clear();
        monthlyEdits.Clear();
        perpetualEdits.Clear();

        foreach (var addOn in addOns)
        {
            nameEdits[addOn.Id] = addOn.Name;
            unitEdits[addOn.Id] = addOn.UnitDescription;
            annualEdits[addOn.Id] = addOn.AnnualPrice;
            monthlyEdits[addOn.Id] = addOn.MonthlyPrice;
            perpetualEdits[addOn.Id] = addOn.PerpetualPrice;
        }
    }

    /// <summary>Gemmer en række efter step-up og rate limit-tjek.</summary>
    /// <param name="addOnId">Id på tilkøbet.</param>
    /// <returns>En task, der afsluttes, når handlingen er udført, afvist eller sat på pause til step-up.</returns>
    /// <exception cref="OperationCanceledException">Implicit: authentication state eller et kald annulleres.</exception>
    /// <exception cref="Exception">Ufangede fejl fra <see cref="SaveExistingCoreAsync"/> sendes videre.</exception>
    private Task SaveExistingAsync(Guid addOnId) =>
        stepUpGuard.RunAsync(AuthenticationStateTask, () =>
            adminActionGuard.RunAsync(
                AuthenticationStateTask, () => SaveExistingCoreAsync(addOnId), message => errorMessage = message));

    /// <summary>Opretter et nyt tilkøb efter step-up og rate limit-tjek. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når handlingen er udført, afvist eller sat på pause til step-up.</returns>
    /// <exception cref="OperationCanceledException">Implicit: authentication state eller et kald annulleres.</exception>
    /// <exception cref="Exception">Ufangede fejl fra <see cref="AddNewCoreAsync"/> sendes videre.</exception>
    private Task AddNewAsync() =>
        stepUpGuard.RunAsync(AuthenticationStateTask, () =>
            adminActionGuard.RunAsync(AuthenticationStateTask, AddNewCoreAsync, message => errorMessage = message));

    /// <summary>Sletter et tilkøb efter step-up og rate limit-tjek.</summary>
    /// <param name="id">Id på tilkøbet.</param>
    /// <returns>En task, der afsluttes, når handlingen er udført, afvist eller sat på pause til step-up.</returns>
    /// <exception cref="OperationCanceledException">Implicit: authentication state eller et kald annulleres.</exception>
    /// <exception cref="Exception">Ufangede fejl fra <see cref="DeleteCoreAsync"/> sendes videre.</exception>
    private Task DeleteAsync(Guid id) =>
        stepUpGuard.RunAsync(AuthenticationStateTask, () =>
            adminActionGuard.RunAsync(
                AuthenticationStateTask, () => DeleteCoreAsync(id), message => errorMessage = message));

    /// <summary>Lukker bekræftelsen og nulstiller kataloget efter step-up og rate limit-tjek. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når handlingen er udført, afvist eller sat på pause til step-up.</returns>
    /// <exception cref="OperationCanceledException">Implicit: authentication state eller et kald annulleres.</exception>
    /// <exception cref="Exception">Fejl fra <see cref="ConfirmResetCoreAsync"/> sendes videre.</exception>
    private Task ConfirmResetAsync()
    {
        showResetConfirm = false;

        return stepUpGuard.RunAsync(AuthenticationStateTask, () =>
            adminActionGuard.RunAsync(AuthenticationStateTask, ConfirmResetCoreAsync, message => errorMessage = message));
    }

    /// <summary>
    /// Gemmer rækkens værdier, genindlæser listen og melder succes.
    /// <see cref="InvalidOperationException"/> fanges, vises og logges.
    /// </summary>
    /// <param name="addOnId">Id på tilkøbet.</param>
    /// <returns>En task, der afsluttes, når gemningen er behandlet.</returns>
    /// <exception cref="OperationCanceledException">Implicit: et kald annulleres.</exception>
    /// <remarks>Uventede fejl fanges, vises i komponenten og logges (EventId 1257).</remarks>
    private async Task SaveExistingCoreAsync(Guid addOnId)
    {
        errorMessage = null;
        try
        {
            var currentType = addOns.Single(a => a.Id == addOnId).Type;

            await AdminService.SaveAsync(new SubscriptionAddOnUpsertDto(
                addOnId,
                currentType,
                nameEdits[addOnId],
                unitEdits[addOnId],
                annualEdits[addOnId],
                monthlyEdits[addOnId],
                perpetualEdits[addOnId]));

            var savedName = nameEdits[addOnId];
            await LoadAsync();
            await OnStatusMessage.InvokeAsync($"Tilkøb '{savedName}' er opdateret.");
        }
        catch (InvalidOperationException ex)
        {
            errorMessage = ex.Message;
            AddOnUpdateFailed(Logger, addOnId, ex.Message);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            errorMessage = UnexpectedErrorMessage;
            AddOnOperationFailed(Logger, ex, "opdatering");
        }
    }

    /// <summary>
    /// Opretter tilkøbet, genindlæser listen, melder succes og rydder felterne (ikke typen).
    /// <see cref="InvalidOperationException"/> fanges, vises og logges. Ingen parametre.
    /// </summary>
    /// <returns>En task, der afsluttes, når oprettelsen er behandlet.</returns>
    /// <exception cref="OperationCanceledException">Implicit: et kald annulleres.</exception>
    /// <remarks>Uventede fejl fanges, vises i komponenten og logges (EventId 1257).</remarks>
    private async Task AddNewCoreAsync()
    {
        errorMessage = null;
        try
        {
            await AdminService.SaveAsync(new SubscriptionAddOnUpsertDto(
                null, newType, newName, newUnitDescription, newAnnualPrice, newMonthlyPrice, newPerpetualPrice));

            var savedName = newName;
            await LoadAsync();
            await OnStatusMessage.InvokeAsync($"Nyt tilkøb '{savedName}' er oprettet.");

            newName = string.Empty;
            newUnitDescription = string.Empty;
            newAnnualPrice = 0m;
            newMonthlyPrice = 0m;
            newPerpetualPrice = 0m;
        }
        catch (InvalidOperationException ex)
        {
            errorMessage = ex.Message;
            AddOnCreateFailed(Logger, ex.Message);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            errorMessage = UnexpectedErrorMessage;
            AddOnOperationFailed(Logger, ex, "oprettelse");
        }
    }

    /// <summary>
    /// Sletter tilkøbet, genindlæser listen og melder succes.
    /// <see cref="InvalidOperationException"/> fanges, vises og logges.
    /// </summary>
    /// <param name="id">Id på tilkøbet.</param>
    /// <returns>En task, der afsluttes, når sletningen er behandlet.</returns>
    /// <exception cref="OperationCanceledException">Implicit: et kald annulleres.</exception>
    /// <remarks>Uventede fejl fanges, vises i komponenten og logges (EventId 1257).</remarks>
    private async Task DeleteCoreAsync(Guid id)
    {
        errorMessage = null;
        try
        {
            await AdminService.DeleteAsync(id);
            await LoadAsync();
            await OnStatusMessage.InvokeAsync("Tilkøbet er slettet.");
        }
        catch (InvalidOperationException ex)
        {
            errorMessage = ex.Message;
            AddOnDeleteFailed(Logger, id, ex.Message);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            errorMessage = UnexpectedErrorMessage;
            AddOnOperationFailed(Logger, ex, "sletning");
        }
    }

    /// <summary>Viser bekræftelsen for nulstilling. Ingen parametre, returværdi eller undtagelser.</summary>
    private void RequestReset() => showResetConfirm = true;

    /// <summary>Skjuler bekræftelsen for nulstilling. Ingen parametre, returværdi eller undtagelser.</summary>
    private void CancelReset() => showResetConfirm = false;

    /// <summary>Nulstiller til standardkataloget, genindlæser listen og melder succes. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når nulstillingen er behandlet.</returns>
    /// <exception cref="OperationCanceledException">Implicit: et kald annulleres.</exception>
    /// <remarks>Uventede fejl fanges, vises i komponenten og logges (EventId 1257).</remarks>
    private async Task ConfirmResetCoreAsync()
    {
        errorMessage = null;
        try
        {
            await AdminService.ResetToDefaultAsync();
            await LoadAsync();
            await OnStatusMessage.InvokeAsync("Tilkøbsmodulerne er nulstillet til standardkataloget.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            errorMessage = UnexpectedErrorMessage;
            AddOnOperationFailed(Logger, ex, "nulstilling");
        }
    }

    /// <summary>Tolker en inputværdi som decimaltal med invariant kultur.</summary>
    /// <param name="value">Værdien fra change-hændelsen.</param>
    /// <returns>Det tolkede tal, eller <c>0</c> hvis værdien er tom eller ugyldig.</returns>
    /// <exception cref="Exception">Ingen for strengværdier.</exception>
    private static decimal ParseDecimal(object? value) =>
        decimal.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out var result)
            ? result
            : 0m;
}