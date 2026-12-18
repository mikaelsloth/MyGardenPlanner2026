namespace MyGardenPlanner2026.Components.Pages;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MyGardenPlanner2026.Components.Account.Shared;
using MyGardenPlanner2026.Components.Domain.Subscriptions;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Core.Entities.Layer1;

/// <summary>
/// Trin 1 (konfiguration) og trin 3 (betaling) foregår inden for samme kredsløb/side —
/// ingen navigation, kun et lokalt trin-skift, så tilstanden bevares uden videre. Trin 2
/// (Opret konto/Log ind) kræver derimod en rigtig HTTP-navigation, da Identity's
/// Register/Login-sider er static SSR (kan sætte auth-cookien), hvilket river dette
/// kredsløb ned — konfigurationen persisteres derfor til en CheckoutDraft først, og
/// genindlæses via ?draft=-parameteren, når brugeren vender tilbage.
/// R10.1e: er brugeren logget ind og har gemte (slettede) haver, tilbydes gendannelse i
/// betalingstrinnet i stedet for at oprette en ny have; købet skal dække havens tidligere niveau.
/// </summary>
public partial class OnboardingCheckoutPage
{
    private enum CheckoutStep { Configuration, ChooseAuthentication, Payment }

    [Inject] private IOnboardingService OnboardingService { get; set; } = default!;
    [Inject] private IGardenAccessQueryService QueryService { get; set; } = default!;
    [Inject] private IGardenRestoreService RestoreService { get; set; } = default!;
    [Inject] private IBackupImportService BackupImportService { get; set; } = default!;
    [Inject] private IPricingCalculatorService CalculatorService { get; set; } = default!;
    [Inject] private NavigationManager NavigationManager { get; set; } = default!;
    [Inject] private ILogger<OnboardingCheckoutPage> Logger { get; set; } = default!;

    [LoggerMessage(EventId = 1238, Level = LogLevel.Warning, Message = "Genberegning af prisen for checkout-kladde '{DraftId}' fejlede for bruger '{UserId}'.")]
    static partial void DraftPriceRecalculationFailed(ILogger logger, Exception exception, Guid DraftId, string UserId);

    [LoggerMessage(EventId = 1239, Level = LogLevel.Information, Message = "Provisionering ved betaling afvist for bruger '{UserId}': {Reason}")]
    static partial void PaymentProvisioningRejected(ILogger logger, string UserId, string Reason);

    [CascadingParameter] private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    /// <summary>
    /// Id på en gemt checkout-kladde (query-parameteren <c>draft</c>). Sættes, når brugeren vender tilbage fra
    /// Login/Register (se <see cref="RedirectToAuthentication"/>); kladden indlæses i <see cref="OnInitializedAsync"/>.
    /// Public (fraviger ellers privat konvention for SupplyParameterFromQuery), så bUnit kan sætte den direkte uden router-integration.
    /// </summary>
    /// <value>Kladdens <see cref="Guid"/>, eller <c>null</c>, hvis siden åbnes uden kladde.</value>
    [SupplyParameterFromQuery(Name = "draft")]
    public Guid? DraftId { get; set; }

    /// <summary>
    /// Forvalgt lag fra query-parameteren <c>level</c> (navnet på en <see cref="GardenAccessLevel"/>-værdi). Bruges til at
    /// deep-linke fra fx landingssidens prisknapper. Ugyldige værdier ignoreres.
    /// </summary>
    /// <value>Lagnavn som tekst, eller <c>null</c>.</value>
    [SupplyParameterFromQuery(Name = "level")]
    public string? PreselectedLevel { get; set; }

    /// <summary>
    /// Forvalgt adgangskategori fra query-parameteren <c>category</c> (navnet på en <see cref="AccessCategory"/>-værdi).
    /// Ugyldige værdier ignoreres.
    /// </summary>
    /// <value>Kategorinavn som tekst, eller <c>null</c>.</value>
    [SupplyParameterFromQuery(Name = "category")]
    public string? PreselectedCategory { get; set; }

    /// <summary>
    /// Forvalgt betalingscyklus fra query-parameteren <c>cycle</c> (navnet på en <see cref="BillingCycle"/>-værdi).
    /// Ugyldige værdier ignoreres.
    /// </summary>
    /// <value>Cyklusnavn som tekst, eller <c>null</c>.</value>
    [SupplyParameterFromQuery(Name = "cycle")]
    public string? PreselectedCycle { get; set; }

    // Valg fra en indlæst kladde har forrang for query-parametrene (bruges, når brugeren vender
    // tilbage til konfigurationen fra betalingstrinnet).

    private GardenAccessLevel? InitialLevel
    {
        get =>
        field ?? (Enum.TryParse<GardenAccessLevel>(PreselectedLevel, out var level) ? level : default(GardenAccessLevel?)); set;
    }

    private AccessCategory? InitialCategory
    {
        get =>
        field ?? (Enum.TryParse<AccessCategory>(PreselectedCategory, out var category) ? category : default(AccessCategory?)); set;
    }

    private BillingCycle? InitialCycle
    {
        get =>
        field ?? (Enum.TryParse<BillingCycle>(PreselectedCycle, out var cycle) ? cycle : default(BillingCycle?)); set;
    }

    private bool isLoading = true;
    private bool isAuthenticated;
    private string? currentUserId;
    private string? currentUserEmail;
    private bool draftNotFound;
    private string? loadErrorMessage;
    private Guid? loadedDraftId;

    private CheckoutStep currentStep = CheckoutStep.Configuration;

    private string gardenName = string.Empty;
    private string? description;
    private string? configurationErrorMessage;

    private int fixedActiveGardens = 1;
    private int fixedArchivedGardens;

    private IReadOnlyList<RestorableGardenDto> restorableGardens = [];
    private Guid? selectedRestoreId;
    private readonly BackupImportSession backupSession = new();

    private PricingSelectionDto? pendingSelection;
    private bool isSubmittingPayment;
    private string? paymentErrorMessage;

    private RestorableGardenDto? SelectedRestore =>
        selectedRestoreId is { } id ? restorableGardens.FirstOrDefault(g => g.PendingRestoreId == id) : null;

    private string PaymentGardenName =>
        backupSession.SelectedGarden?.Name ?? SelectedRestore?.Name ?? gardenName;

    private string ConfirmButtonLabel => backupSession.SelectedGarden is not null
                ? "Gennemfør betaling og gendan fra backup"
                : SelectedRestore is null
                ? "Gennemfør betaling og opret have"
                : "Gennemfør betaling og gendan have";

    /// <summary>
    /// Afgør, om brugeren er logget ind, og slår bruger-id og e-mail op. For en logget ind bruger beregnes antallet af egne
    /// haver (til volumenrabatten) og de gendannelige haver hentes. Er <see cref="DraftId"/> sat, indlæses kladden.
    /// Slår til sidst indlæsningstilstanden fra.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når siden er klar til at blive vist.</returns>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>IGardenAccessQueryService.GetOwnedGardenCountsAsync</c>, hvis bruger-id kun består af blanktegn.
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        var authState = AuthenticationStateTask is null ? null : await AuthenticationStateTask;
        isAuthenticated = authState?.User.Identity?.IsAuthenticated == true;
        currentUserId = isAuthenticated ? await CurrentUserIdResolver.ResolveAsync(AuthenticationStateTask) : null;

        if (isAuthenticated && currentUserId is not null)
        {
            var ownedCounts = await QueryService.GetOwnedGardenCountsAsync(currentUserId);
            fixedActiveGardens = ownedCounts.ActiveCount + 1;
            fixedArchivedGardens = ownedCounts.ArchivedCount;

            currentUserEmail = await CurrentUserEmailResolver.ResolveAsync(AuthenticationStateTask);
            await RefreshRestorableGardensAsync();
        }

        if (DraftId is { } draftId)
        {
            await LoadDraftAsync(draftId);
        }

        isLoading = false;
    }

    /// <summary>
    /// Indlæser en gemt kladde og forbereder betalingstrinnet. Findes kladden ikke eller er udløbet, sættes
    /// <c>draftNotFound</c>. Er brugeren ikke logget ind, sendes brugeren til login igen med samme kladde. Ellers genberegnes
    /// prisen med brugerens aktuelle antal haver, og siden går direkte til betalingstrinnet.
    /// </summary>
    /// <param name="draftId">Id på den kladde, der skal indlæses.</param>
    /// <returns>En <see cref="Task"/>, der fuldføres, når kladden er indlæst eller afvist.</returns>
    /// <exception cref="InvalidOperationException">
    /// Implicit fra <c>IPricingCalculatorService.CalculateAsync</c> (intet matchende abonnement eller ingen rabattrappe).
    /// Fanges og vises som <c>loadErrorMessage</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Implicit fra <c>IPricingCalculatorService.CalculateAsync</c> (negativt antal haver eller ukendt <see cref="BillingCycle"/>).
    /// Fanges og vises som <c>loadErrorMessage</c>.
    /// </exception>
    private async Task LoadDraftAsync(Guid draftId)
    {
        var draft = await OnboardingService.GetCheckoutDraftAsync(draftId);
        if (draft is null)
        {
            draftNotFound = true;
            return;
        }

        gardenName = draft.GardenName;
        description = draft.Description;

        if (!isAuthenticated || currentUserId is null)
        {
            // Bør ikke normalt ske (ReturnUrl sender kun hertil efter gennemført login),
            // men send brugeren til login igen for en sikkerheds skyld, med samme draft.
            RedirectToAuthentication("/Account/Login", draftId);
            return;
        }

        try
        {
            var priceRequest = new PricingCalculationRequestDto(
                draft.Layer, draft.Category, draft.BillingCycle,
                fixedActiveGardens, fixedArchivedGardens, draft.AddOnQuantities);
            var priceResult = await CalculatorService.CalculateAsync(priceRequest);

            pendingSelection = new PricingSelectionDto(
                draft.Layer, draft.Category, draft.BillingCycle, draft.AddOnQuantities, priceResult);
            loadedDraftId = draftId;
            InitialLevel = draft.Layer;
            InitialCategory = draft.Category;
            InitialCycle = draft.BillingCycle;
            currentStep = CheckoutStep.Payment;
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
        {
            DraftPriceRecalculationFailed(Logger, ex, draftId, currentUserId);
            loadErrorMessage = "Kunne ikke genberegne prisen for din konfiguration. Kontakt venligst support.";
        }
    }

    /// <summary>
    /// Håndterer "Fortsæt" i prisberegneren. Kræver et udfyldt havenavn. Gemmer valget, nulstiller en tidligere kladde,
    /// et gendannelsesvalg og et backupvalg, og går til betalingstrinnet (logget ind) eller kontotrinnet (anonym).
    /// </summary>
    /// <param name="selection">Den valgte konfiguration og det beregnede prisresultat.</param>
    /// <returns>En allerede fuldført <see cref="Task"/>.</returns>
    private Task HandleConfigurationContinueAsync(PricingSelectionDto selection)
    {
        configurationErrorMessage = null;

        if (string.IsNullOrWhiteSpace(gardenName))
        {
            configurationErrorMessage = "Angiv venligst et navn til din have.";
            return Task.CompletedTask;
        }

        pendingSelection = selection;

        // Et nyt valg erstatter en evt. indlæst kladde og et tidligere gendannelsesvalg (som skal dækkes af det nye køb).
        loadedDraftId = null;
        selectedRestoreId = null;
        backupSession.ClearSelection();

        currentStep = isAuthenticated ? CheckoutStep.Payment : CheckoutStep.ChooseAuthentication;

        return Task.CompletedTask;
    }

    /// <summary>
    /// Gemmer valget af gemt have (eller "opret ny have" ved <c>null</c>) og rydder et evt. backupvalg, da de to
    /// gendannelseskilder udelukker hinanden.
    /// </summary>
    /// <param name="pendingRestoreId">Gendannelsesbilletten, eller <c>null</c> for en ny have.</param>
    private void HandleRestoreSelectionChanged(Guid? pendingRestoreId)
    {
        selectedRestoreId = pendingRestoreId;
        backupSession.ClearSelection();
    }

    /// <summary>
    /// Reagerer på ændret valg i <see cref="BackupImportSession"/>. Er en backup-have valgt, ryddes valget af gemt have.
    /// </summary>
    private void HandleBackupSelectionChanged()
    {
        if (backupSession.SelectedGardenId is not null)
        {
            selectedRestoreId = null;
        }
    }

    /// <summary>
    /// Går tilbage til konfigurationstrinnet. Rydder fejlbeskeder, en indlæst kladde, gendannelsesvalget og backupvalget,
    /// så betalingen bruger det nye valg.
    /// </summary>
    private void BackToConfiguration()
    {
        currentStep = CheckoutStep.Configuration;
        configurationErrorMessage = null;
        paymentErrorMessage = null;

        // Betalingen skal bruge det nye valg, ikke den tidligere indlæste kladde.
        loadedDraftId = null;
        selectedRestoreId = null;
        backupSession.ClearSelection();
    }

    private Task ContinueToRegisterAsync() => SaveDraftAndRedirectAsync("/Account/Register");
    private Task ContinueToLoginAsync() => SaveDraftAndRedirectAsync("/Account/Login");

    /// <summary>
    /// Gemmer den aktuelle konfiguration som checkout-kladde og sender brugeren til Login eller Register med kladden som
    /// returparameter. Gør intet, hvis der ikke er et valg (<c>pendingSelection</c>).
    /// </summary>
    /// <param name="authPath">Målsiden: <c>/Account/Login</c> eller <c>/Account/Register</c>.</param>
    /// <returns>En <see cref="Task"/>, der fuldføres, når kladden er gemt og navigationen er startet.</returns>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>IOnboardingService.SaveCheckoutDraftAsync</c>, hvis havenavnet er tomt.
    /// </exception>
    private async Task SaveDraftAndRedirectAsync(string authPath)
    {
        if (pendingSelection is null)
        {
            return;
        }

        var request = new SaveCheckoutDraftRequestDto(
            null, gardenName, description, pendingSelection.Level, pendingSelection.Category,
            pendingSelection.BillingCycle, pendingSelection.AddOnQuantities);

        var draftId = await OnboardingService.SaveCheckoutDraftAsync(request);

        RedirectToAuthentication(authPath, draftId);
    }

    /// <summary>
    /// Navigerer med <c>forceLoad</c> til Login eller Register. <c>ReturnUrl</c> er den absolutte adresse
    /// <c>/onboarding/checkout?draft=&lt;draftId&gt;</c>, så brugeren vender tilbage til betalingstrinnet.
    /// </summary>
    /// <param name="authPath">Målsiden: <c>/Account/Login</c> eller <c>/Account/Register</c>.</param>
    /// <param name="draftId">Id på den gemte kladde, der bæres med som returparameter.</param>
    private void RedirectToAuthentication(string authPath, Guid draftId)
    {
        var returnUrl = NavigationManager.GetUriWithQueryParameters(
            NavigationManager.ToAbsoluteUri("/onboarding/checkout").AbsoluteUri,
            new Dictionary<string, object?> { ["draft"] = draftId.ToString() });

        var target = NavigationManager.GetUriWithQueryParameters(
            NavigationManager.ToAbsoluteUri(authPath).AbsoluteUri,
            new Dictionary<string, object?> { ["ReturnUrl"] = returnUrl });

        NavigationManager.NavigateTo(target, forceLoad: true);
    }

    /// <summary>
    /// Henter brugerens gendannelige haver via den bekræftede e-mail og fjerner et valg, der ikke længere findes (fx udløbet).
    /// Gør intet uden e-mail.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når listen er opdateret.</returns>
    private async Task RefreshRestorableGardensAsync()
    {
        if (string.IsNullOrWhiteSpace(currentUserEmail))
        {
            return;
        }

        restorableGardens = await RestoreService.GetRestorableGardensAsync(currentUserEmail);

        if (selectedRestoreId is { } id && restorableGardens.All(g => g.PendingRestoreId != id))
        {
            selectedRestoreId = null;
        }
    }

    /// <summary>
    /// Gennemfører den simulerede betaling: provisionerer haven (ny, gendannet eller fra backup) og navigerer til
    /// <c>/gardens/{GardenId}/access</c>. Ved <see cref="InvalidOperationException"/> vises beskeden, listen over
    /// gendannelige haver genindlæses, og en backup-session nulstilles. Gør intet uden valg eller bruger.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når provisioneringen er afsluttet eller afvist.</returns>
    /// <exception cref="ArgumentException">
    /// Implicit fra servicekaldene (<c>ThrowIfNullOrWhiteSpace</c> på bruger-id, e-mail eller havenavn). Fanges ikke.
    /// </exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">
    /// Implicit ved databasefejl under provisionering. Fanges ikke.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Fra <see cref="ProvisionAsync"/> (fx ugyldig eller udløbet kladde/gendannelse, ugyldig backup, utilstrækkeligt niveau,
    /// ukendt tilkøb). Fanges og vises som <c>paymentErrorMessage</c>.
    /// </exception>
    private async Task ConfirmPaymentAsync()
    {
        if (pendingSelection is null || currentUserId is null)
        {
            return;
        }

        paymentErrorMessage = null;
        isSubmittingPayment = true;

        var restore = currentUserEmail is null ? null : SelectedRestore;

        try
        {
            var result = await ProvisionAsync(currentUserId, restore);

            // OBS: /dashboard findes endnu ikke (kommer i Prompt 4 / AppShell) — navigerer
            // midlertidigt til havens adgangsside, som er den eneste fungerende destination.
            NavigationManager.NavigateTo($"/gardens/{result.GardenId}/access");
        }
        catch (InvalidOperationException ex)
        {
            PaymentProvisioningRejected(Logger, currentUserId, ex.Message);
            paymentErrorMessage = ex.Message;

            if (restore is not null)
            {
                // Fx udløbet gendannelse: opdater listen, så brugeren ikke fastholdes i et ugyldigt valg.
                await RefreshRestorableGardensAsync();
            }

            if (backupSession.SelectedGardenId is not null)
            {
                // Filens preview kan være forældet (fx udløbet bekræftelse): bed brugeren uploade og vælge igen.
                backupSession.Reset();
            }
        }
        finally
        {
            isSubmittingPayment = false;
        }
    }

    /// <summary>
    /// Vælger provisioneringsvej efter prioritet: 1) import fra backup, 2) gendannelse af gemt have (fra kladde eller direkte),
    /// 3) ny have fra kladde, 4) ny have fra den aktuelle konfiguration.
    /// </summary>
    /// <param name="userId">Id på den indloggede bruger.</param>
    /// <param name="restore">Den valgte gemte have, eller <c>null</c>.</param>
    /// <returns>Id'er for have, medlemskab og entitlement.</returns>
    /// <exception cref="InvalidOperationException">
    /// Implicit fra <c>IBackupImportService.ImportGardenAsync</c> og <c>IOnboardingService.Provision*</c>: ugyldig eller
    /// udløbet kladde eller gendannelse, ugyldig backup eller bevis, haven findes ikke eller ejes ikke af brugeren,
    /// købet dækker ikke havens niveau, ukendt tilkøb.
    /// </exception>
    /// <exception cref="ArgumentException">Implicit, hvis bruger-id, e-mail eller havenavn er tomt.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Implicit ved ukendt <see cref="BillingCycle"/> eller bevistype.</exception>
    /// <exception cref="NullReferenceException">
    /// Hvis <c>pendingSelection</c> er <c>null</c> (<c>pendingSelection!</c>). Kaldere sikrer, at det ikke sker.
    /// </exception>
    private async Task<PaidGardenProvisionResultDto> ProvisionAsync(string userId, RestorableGardenDto? restore)
    {
        var selection = pendingSelection!;

        return currentUserEmail is not null
            && backupSession is { File: { } file, Proof: { } proof, SelectedGarden: { } backupGarden }
            ? await BackupImportService.ImportGardenAsync(new BackupGardenImportRequestDto(
                userId, currentUserEmail, file, proof, backupGarden.GardenId, selection.Level, selection.Category,
                selection.BillingCycle, selection.AddOnQuantities, loadedDraftId))
            : restore is not null && currentUserEmail is not null
            ? loadedDraftId is { } restoreDraftId
                ? await OnboardingService.ProvisionRestoredGardenFromDraftAsync(
                    restoreDraftId, userId, currentUserEmail, restore.PendingRestoreId)
                : await OnboardingService.ProvisionRestoredGardenAsync(new PaidGardenRestoreRequestDto(
                    userId, currentUserEmail, restore.PendingRestoreId, selection.Level,
                    selection.Category, selection.BillingCycle, selection.AddOnQuantities))
            : loadedDraftId is { } draftId
            ? await OnboardingService.ProvisionPaidGardenFromDraftAsync(draftId, userId)
            : await OnboardingService.ProvisionPaidGardenAsync(new PaidGardenProvisionRequestDto(
                userId, gardenName, description, selection.Level, selection.Category,
                selection.BillingCycle, selection.AddOnQuantities));
    }
}