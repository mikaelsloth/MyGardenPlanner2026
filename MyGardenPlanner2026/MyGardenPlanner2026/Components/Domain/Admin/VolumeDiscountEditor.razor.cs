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
/// Editor til volumenrabat-trapper. Alle mutationer (gem, tilføj, slet, nulstil) er følsomme
/// "core policy"-handlinger (§3.2) og kræver step-up re-autentificering via <see cref="StepUpGuard"/>
/// samt rate limit-kvote via <see cref="AdminActionGuard"/>.
/// </summary>
public partial class VolumeDiscountEditor
{
    [Inject]
    private IGardenVolumeDiscountAdminService AdminService { get; set; } = default!;

    [Inject]
    private IAuthorizationService AuthorizationService { get; set; } = default!;

    [Inject]
    private IAdminActionRateLimiter RateLimiter { get; set; } = default!;

    [Inject]
    private ILogger<VolumeDiscountEditor> Logger { get; set; } = default!;

    [CascadingParameter]
    private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    /// <summary>Udløses med en succesbesked efter gennemført gem, tilføj, slet eller nulstil.</summary>
    [Parameter]
    public EventCallback<string> OnStatusMessage { get; set; }

    private IReadOnlyList<GardenVolumeDiscountTierDto> tiers = [];
    private readonly Dictionary<Guid, int> minEdits = [];
    private readonly Dictionary<Guid, int?> maxEdits = [];
    private readonly Dictionary<Guid, decimal> multiplierEdits = [];
    private string? errorMessage;
    private bool showResetConfirm;
    private StepUpGuard stepUpGuard = default!;
    private AdminActionGuard adminActionGuard = default!;

    private int newMinGardens = 1;
    private int? newMaxGardens;
    private decimal newPriceMultiplier = 1.00m;

    [LoggerMessage(EventId = 1070, Level = LogLevel.Information, Message = "Opdatering af volumenrabat-trappe '{TierId}' afvist: {Reason}")]
    static partial void VolumeDiscountUpdateFailed(ILogger logger, Guid TierId, string Reason);

    [LoggerMessage(EventId = 1071, Level = LogLevel.Information, Message = "Oprettelse af ny volumenrabat-trappe afvist: {Reason}")]
    static partial void VolumeDiscountCreateFailed(ILogger logger, string Reason);

    [LoggerMessage(EventId = 1072, Level = LogLevel.Information, Message = "Sletning af volumenrabat-trappe '{TierId}' afvist: {Reason}")]
    static partial void VolumeDiscountDeleteFailed(ILogger logger, Guid TierId, string Reason);

    [LoggerMessage(EventId = 1255, Level = LogLevel.Error, Message = "Volumenrabat-trapperne kunne ikke indlæses.")]
    static partial void VolumeDiscountLoadFailed(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 1256, Level = LogLevel.Error, Message = "Volumenrabat-trapperne kunne ikke nulstilles.")]
    static partial void VolumeDiscountResetFailed(ILogger logger, Exception exception);

    /// <summary>Opretter step-up- og rate limit-guards og indlæser trapperne.</summary>
    /// <returns>En opgave, der afsluttes, når trapperne er indlæst.</returns>
    /// <exception cref="Exception">Fejl fra <see cref="LoadAsync"/> sendes videre.</exception>
    protected override Task OnInitializedAsync()
    {
        stepUpGuard = new StepUpGuard(AuthorizationService, AuthorizationServicesExtensions.RequireRecentAuthenticationPolicy);
        adminActionGuard = new AdminActionGuard(RateLimiter);
        return LoadAsync();
    }

    /// <summary>
    /// Henter alle trapper og nulstiller redigeringsværdierne. Ikke-gemte ændringer går tabt.
    /// Fejl vises i <c>errorMessage</c> og logges (EventId 1255); de hidtidige data bevares.
    /// </summary>
    /// <returns>En opgave, der afsluttes, når data er indlæst, eller fejlen er håndteret.</returns>
    /// <exception cref="OperationCanceledException">Kaldet til servicen blev annulleret.</exception>
    private async Task LoadAsync()
    {
        try
        {
            tiers = await AdminService.GetAllAsync();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            errorMessage = "Volumenrabat-trapperne kunne ikke indlæses.";
            VolumeDiscountLoadFailed(Logger, ex);
            return;
        }

        minEdits.Clear();
        maxEdits.Clear();
        multiplierEdits.Clear();

        foreach (var tier in tiers)
        {
            minEdits[tier.Id] = tier.MinGardens;
            maxEdits[tier.Id] = tier.MaxGardens;
            multiplierEdits[tier.Id] = tier.PriceMultiplier;
        }
    }

    /// <summary>
    /// Gemmer et eksisterende trin efter step-up og rate limit-kontrol. Kræves step-up,
    /// gemmes handlingen til efter re-autentificeringen.
    /// </summary>
    /// <param name="tierId">Id på trinnet.</param>
    /// <returns>En opgave, der afsluttes, når handlingen er udført, afvist eller sat på vent.</returns>
    /// <exception cref="Exception">Fejl fra guards eller <see cref="SaveExistingCoreAsync"/> sendes videre.</exception>
    private Task SaveExistingAsync(Guid tierId) =>
        stepUpGuard.RunAsync(AuthenticationStateTask, () =>
            adminActionGuard.RunAsync(
                AuthenticationStateTask, () => SaveExistingCoreAsync(tierId), message => errorMessage = message));

    /// <summary>Opretter et nyt trin efter step-up og rate limit-kontrol.</summary>
    /// <returns>En opgave, der afsluttes, når handlingen er udført, afvist eller sat på vent.</returns>
    /// <exception cref="Exception">Fejl fra guards eller <see cref="AddNewCoreAsync"/> sendes videre.</exception>
    private Task AddNewAsync() =>
        stepUpGuard.RunAsync(AuthenticationStateTask, () =>
            adminActionGuard.RunAsync(AuthenticationStateTask, AddNewCoreAsync, message => errorMessage = message));

    /// <summary>Sletter et trin efter step-up og rate limit-kontrol.</summary>
    /// <param name="id">Id på trinnet.</param>
    /// <returns>En opgave, der afsluttes, når handlingen er udført, afvist eller sat på vent.</returns>
    /// <exception cref="Exception">Fejl fra guards eller <see cref="DeleteCoreAsync"/> sendes videre.</exception>
    private Task DeleteAsync(Guid id) =>
        stepUpGuard.RunAsync(AuthenticationStateTask, () =>
            adminActionGuard.RunAsync(
                AuthenticationStateTask, () => DeleteCoreAsync(id), message => errorMessage = message));

    /// <summary>Lukker bekræftelsen og nulstiller trapperne efter step-up og rate limit-kontrol.</summary>
    /// <returns>En opgave, der afsluttes, når handlingen er udført, afvist eller sat på vent.</returns>
    /// <exception cref="Exception">Fejl fra guards eller <see cref="ConfirmResetCoreAsync"/> sendes videre.</exception>
    private Task ConfirmResetAsync()
    {
        showResetConfirm = false;

        return stepUpGuard.RunAsync(AuthenticationStateTask, () =>
            adminActionGuard.RunAsync(AuthenticationStateTask, ConfirmResetCoreAsync, message => errorMessage = message));
    }

    /// <summary>
    /// Gemmer trinnets redigeringsværdier, genindlæser og sender en statusbesked.
    /// <see cref="InvalidOperationException"/> vises i <c>errorMessage</c> og logges (EventId 1070).
    /// </summary>
    /// <param name="tierId">Id på trinnet.</param>
    /// <returns>En opgave, der afsluttes, når trinnet er gemt eller afvist.</returns>
    /// <exception cref="KeyNotFoundException"><paramref name="tierId"/> findes ikke blandt de indlæste trin.</exception>
    /// <exception cref="Exception">Andre fejl, fx databasefejl, sendes videre.</exception>
    private async Task SaveExistingCoreAsync(Guid tierId)
    {
        errorMessage = null;
        try
        {
            await AdminService.SaveAsync(new GardenVolumeDiscountTierUpsertDto(
                tierId, minEdits[tierId], maxEdits[tierId], multiplierEdits[tierId]));

            var minGardens = minEdits[tierId];
            await LoadAsync();
            await OnStatusMessage.InvokeAsync($"Volumenrabat-trappe fra {minGardens} haver er opdateret.");
        }
        catch (InvalidOperationException ex)
        {
            errorMessage = ex.Message;
            VolumeDiscountUpdateFailed(Logger, tierId, ex.Message);
        }
    }

    /// <summary>
    /// Opretter et trin ud fra tilføj-felterne, genindlæser, sender en statusbesked og nulstiller felterne.
    /// <see cref="InvalidOperationException"/> vises i <c>errorMessage</c> og logges (EventId 1071).
    /// </summary>
    /// <returns>En opgave, der afsluttes, når trinnet er oprettet eller afvist.</returns>
    /// <exception cref="Exception">Andre fejl, fx databasefejl, sendes videre.</exception>
    private async Task AddNewCoreAsync()
    {
        errorMessage = null;
        try
        {
            await AdminService.SaveAsync(new GardenVolumeDiscountTierUpsertDto(
                null, newMinGardens, newMaxGardens, newPriceMultiplier));

            var minGardens = newMinGardens;
            await LoadAsync();
            await OnStatusMessage.InvokeAsync($"Ny volumenrabat-trappe fra {minGardens} haver er oprettet.");

            newMinGardens = 1;
            newMaxGardens = null;
            newPriceMultiplier = 1.00m;
        }
        catch (InvalidOperationException ex)
        {
            errorMessage = ex.Message;
            VolumeDiscountCreateFailed(Logger, ex.Message);
        }
    }

    /// <summary>
    /// Sletter trinnet, genindlæser og sender en statusbesked.
    /// <see cref="InvalidOperationException"/> vises i <c>errorMessage</c> og logges (EventId 1072).
    /// </summary>
    /// <param name="id">Id på trinnet.</param>
    /// <returns>En opgave, der afsluttes, når trinnet er slettet eller afvist.</returns>
    /// <exception cref="Exception">Andre fejl, fx databasefejl, sendes videre.</exception>
    private async Task DeleteCoreAsync(Guid id)
    {
        errorMessage = null;
        try
        {
            await AdminService.DeleteAsync(id);
            await LoadAsync();
            await OnStatusMessage.InvokeAsync("Volumenrabat-trappen er slettet.");
        }
        catch (InvalidOperationException ex)
        {
            errorMessage = ex.Message;
            VolumeDiscountDeleteFailed(Logger, id, ex.Message);
        }
    }

    /// <summary>Viser bekræftelsen for nulstilling.</summary>
    private void RequestReset() => showResetConfirm = true;

    /// <summary>Skjuler bekræftelsen uden at nulstille.</summary>
    private void CancelReset() => showResetConfirm = false;

    /// <summary>
    /// Nulstiller til standardkataloget, genindlæser og sender en statusbesked.
    /// Fejler nulstillingen, vises en fejl, fejlen logges (EventId 1256), og trapperne genindlæses.
    /// </summary>
    /// <returns>En opgave, der afsluttes, når nulstillingen er udført eller fejlen håndteret.</returns>
    /// <exception cref="OperationCanceledException">Kaldet til servicen blev annulleret.</exception>
    private async Task ConfirmResetCoreAsync()
    {
        errorMessage = null;
        try
        {
            await AdminService.ResetToDefaultAsync();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            errorMessage = "Volumenrabat-trapperne kunne ikke nulstilles.";
            VolumeDiscountResetFailed(Logger, ex);
            await LoadAsync();
            return;
        }

        await LoadAsync();
        await OnStatusMessage.InvokeAsync("Volumenrabat-trapperne er nulstillet til standardkataloget.");
    }

    /// <summary>
    /// Fortolker en inputværdi som decimaltal med invariant kultur (punktum som decimaltegn;
    /// komma opfattes som tusindtalsseparator).
    /// </summary>
    /// <param name="value">Værdien fra inputfeltet.</param>
    /// <returns>Tallet, eller 0 hvis værdien ikke kan fortolkes.</returns>
    private static decimal ParseDecimal(object? value) =>
        decimal.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out var result)
            ? result
            : 0m;

    /// <summary>Fortolker en inputværdi som heltal.</summary>
    /// <param name="value">Værdien fra inputfeltet.</param>
    /// <returns>Tallet, eller 0 hvis værdien ikke kan fortolkes.</returns>
    private static int ParseInt(object? value) =>
        int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out var result) ? result : 0;

    /// <summary>Fortolker en inputværdi som valgfrit heltal.</summary>
    /// <param name="value">Værdien fra inputfeltet.</param>
    /// <returns><c>null</c> for tom eller blank værdi, ellers tallet.</returns>
    /// <exception cref="FormatException">Værdien er ikke et heltal.</exception>
    /// <exception cref="OverflowException">Tallet er uden for <see cref="int"/>s område.</exception>
    private static int? ParseNullableInt(object? value)
    {
        var text = Convert.ToString(value, CultureInfo.InvariantCulture);
        return string.IsNullOrWhiteSpace(text) ? null : int.Parse(text, CultureInfo.InvariantCulture);
    }
}