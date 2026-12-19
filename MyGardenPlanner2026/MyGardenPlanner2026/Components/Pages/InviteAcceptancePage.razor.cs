namespace MyGardenPlanner2026.Components.Pages;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.WebUtilities;
using MyGardenPlanner2026.Components.Account.Shared;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Core.Entities.Layer1;
using System.Globalization;

/// <summary>
/// Side til acceptering af en haveinvitation (<c>/invite?token=…</c>). Validerer tokenet,
/// viser invitationens have, rolle og udløb, og lader den inviterede acceptere som tilbudt
/// eller (hvis invitationen tillader selv-opgradering) betale for et højere niveau via
/// <c>PricingCalculator</c> og <c>PaymentMockPage</c>.
/// </summary>
/// <remarks>
/// Trin "vælg opgradering" (PricingCalculator) foregår inden for samme kredsløb. Login/
/// Register kræver derimod en rigtig HTTP-navigation (static SSR, jf. OnboardingCheckoutPage) —
/// en evt. igangværende opgraderingskonfiguration overlever IKKE denne navigation, kun
/// selve invitations-tokenet (stateløst, bæres videre via query-strengen). Brugeren skal
/// derfor konfigurere en opgradering igen efter login/registrering, hvis den ønskes.
/// </remarks>
public partial class InviteAcceptancePage
{
    private enum InviteStep { Details, ChooseAuthentication, Payment }

    private static readonly CultureInfo DanishCulture = new("da-DK");

    [LoggerMessage(EventId = 1241, Level = LogLevel.Warning, Message = "Accept af invitation til have '{GardenId}' fejlede for bruger '{UserId}': {Reason}")]
    static partial void InvitationAcceptFailed(ILogger logger, Guid GardenId, string UserId, string Reason);

    [Inject] private IOnboardingService OnboardingService { get; set; } = default!;
    [Inject] private IGardenAccessQueryService QueryService { get; set; } = default!;
    [Inject] private NavigationManager NavigationManager { get; set; } = default!;
    [Inject] private ILogger<InviteAcceptancePage> Logger { get; set; } = default!;

    [CascadingParameter] private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    /// <summary>
    /// Det rå invitations-token fra query-strengen <c>?token=</c>. Er public (samme fravigelse som
    /// DraftId i OnboardingCheckoutPage), så bUnit kan navigere direkte til URL'en med parameteren.
    /// Mangler tokenet eller er det tomt, vises siden som ugyldig invitation.
    /// </summary>    
    [SupplyParameterFromQuery(Name = "token")]
    public string? Token { get; set; }

    private bool isLoading = true;
    private bool isAuthenticated;
    private string? currentUserId;

    private bool isTokenValid;
    private GardenInvitationDto invitation = default!;
    private string gardenName = string.Empty;

    private InviteStep currentStep = InviteStep.Details;

    private IReadOnlyList<GardenAccessLevel> allowedLevels = [];
    private IReadOnlyList<AccessCategory> allowedCategories = [];

    private PricingSelectionDto? pendingUpgradeSelection;
    private bool isAccepting;
    private string? acceptErrorMessage;

    /// <summary>
    /// Aflæser loginstatus og bruger-ID, validerer invitationstokenet, henter havens navn og
    /// beregner de Lag og adgangskategorier, der kan vælges ved selv-opgradering
    /// (<c>MaxAllowedLayer</c>..<c>TargetLayer</c> og <c>TargetCategory</c>..<c>MaxAllowedCategory</c>).
    /// Sætter til sidst <c>isLoading</c> til false.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når siden er klar til visning.</returns>
    /// <exception cref="InvalidOperationException">
    /// Implicit fra servicelaget (fx hvis opslaget af token eller have ikke er entydigt, <c>SingleOrDefaultAsync</c>).
    /// Fanges ikke her. Ingen eksplicitte <c>throw</c> i metoden.
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        var authState = AuthenticationStateTask is null ? null : await AuthenticationStateTask;
        isAuthenticated = authState?.User.Identity?.IsAuthenticated == true;
        currentUserId = isAuthenticated ? await CurrentUserIdResolver.ResolveAsync(AuthenticationStateTask) : null;

        var token = Token;
        if (string.IsNullOrWhiteSpace(token))
        {
            isTokenValid = false;
            isLoading = false;
            return;
        }

        var validation = await OnboardingService.ValidateInvitationTokenAsync(token);
        isTokenValid = validation.IsValid;

        if (isTokenValid)
        {
            invitation = validation.Invitation!;

            var garden = await QueryService.GetGardenSummaryAsync(invitation.GardenId);
            gardenName = garden?.Name ?? string.Empty;

            allowedLevels = [.. Enum.GetValues<GardenAccessLevel>()
                .Where(l => (int)l >= (int)invitation.MaxAllowedLayer && (int)l <= (int)invitation.TargetLayer)];
            allowedCategories = [.. Enum.GetValues<AccessCategory>()
                .Where(c => (int)c >= (int)invitation.TargetCategory && (int)c <= (int)invitation.MaxAllowedCategory)];
        }

        isLoading = false;
    }

    /// <summary>
    /// Accepterer invitationen på det tilbudte niveau (<c>TargetLayer</c>/<c>TargetCategory</c>) uden
    /// opgradering. Er brugeren ikke logget ind, skifter siden i stedet til trinnet
    /// <c>ChooseAuthentication</c>. Nulstiller først <c>acceptErrorMessage</c>.
    /// </summary>
    /// <returns>
    /// <see cref="Task.CompletedTask"/> ved skift til Login/Register-valg, ellers den task, der
    /// returneres af <c>AcceptAsync</c>.
    /// </returns>
    /// <exception cref="ArgumentException">Implicit fra <c>AcceptAsync</c> (se dér). Ingen eksplicitte <c>throw</c> i metoden.</exception>
    private Task AcceptBaselineAsync()
    {
        acceptErrorMessage = null;

        if (!isAuthenticated || currentUserId is null)
        {
            currentStep = InviteStep.ChooseAuthentication;
            return Task.CompletedTask;
        }

        return AcceptAsync(invitation.TargetLayer, invitation.TargetCategory, upgradeBillingCycle: null, new Dictionary<Guid, int>());
    }

    /// <summary>
    /// Callback fra <c>PricingCalculator.OnContinue</c>. Gemmer den valgte konfiguration og
    /// beregnede pris og går videre til betaling (<c>Payment</c>) for loggede brugere, ellers til
    /// valg af login/registrering (<c>ChooseAuthentication</c>).
    /// </summary>
    /// <param name="selection">Den valgte opgradering (niveau, kategori, betalingscyklus, tilkøb, prisresultat).</param>
    /// <returns>Altid <see cref="Task.CompletedTask"/>.</returns>
    /// <exception cref="Exception">Ingen: metoden kaster ikke (en null-værdi for <paramref name="selection"/> kontrolleres ikke).</exception>
    private Task HandleUpgradeContinueAsync(PricingSelectionDto selection)
    {
        pendingUpgradeSelection = selection;
        currentStep = isAuthenticated ? InviteStep.Payment : InviteStep.ChooseAuthentication;
        return Task.CompletedTask;
    }

    /// <summary>
    /// Returnerer fra trinnet <c>ChooseAuthentication</c> til <c>Details</c> og rydder
    /// <c>acceptErrorMessage</c>. Den gemte <c>pendingUpgradeSelection</c> bevares.
    /// </summary>
    /// <exception cref="Exception">Ingen.</exception>
    private void BackToDetails()
    {
        currentStep = InviteStep.Details;
        acceptErrorMessage = null;
    }

    private Task ContinueToRegisterAsync() => RedirectToAuthenticationAsync("/Account/Register");
    private Task ContinueToLoginAsync() => RedirectToAuthenticationAsync("/Account/Login");

    /// <summary>
    /// Navigerer til Login eller Register med fuld sideindlæsning (<c>forceLoad: true</c>). Bygger
    /// en absolut <c>ReturnUrl</c> til <c>/invite?token=&lt;token&gt;</c>, så brugeren vender tilbage til
    /// invitationen efter login. Et manglende token erstattes af en tom streng.
    /// </summary>
    /// <param name="authPath">Stien til autentificeringssiden, fx <c>/Account/Login</c> eller <c>/Account/Register</c>.</param>
    /// <returns>Altid <see cref="Task.CompletedTask"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// Implicit fra <c>NavigationManager.ToAbsoluteUri</c>/<c>QueryHelpers.AddQueryString</c>, hvis <paramref name="authPath"/> er null.
    /// Kaldes kun med konstante stier.
    /// </exception>
    private Task RedirectToAuthenticationAsync(string authPath)
    {
        var token = Token ?? string.Empty;

        var returnUrl = QueryHelpers.AddQueryString(
            NavigationManager.ToAbsoluteUri("/invite").AbsoluteUri, "token", token);

        var target = QueryHelpers.AddQueryString(
            NavigationManager.ToAbsoluteUri(authPath).AbsoluteUri, "ReturnUrl", returnUrl);

        NavigationManager.NavigateTo(target, forceLoad: true);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Callback fra <c>PaymentMockPage.OnConfirmPayment</c>. Accepterer invitationen på det
    /// opgraderede niveau fra <c>pendingUpgradeSelection</c> (niveau, kategori, betalingscyklus, tilkøb).
    /// </summary>
    /// <returns>
    /// <see cref="Task.CompletedTask"/>, hvis ingen opgradering er valgt, ellers den task, der
    /// returneres af <c>AcceptAsync</c>.
    /// </returns>
    /// <exception cref="ArgumentException">Implicit fra <c>AcceptAsync</c> (se dér). Ingen eksplicitte <c>throw</c> i metoden.</exception>
    private Task ConfirmUpgradePaymentAsync() => pendingUpgradeSelection is null
            ? Task.CompletedTask
            : AcceptAsync(
            pendingUpgradeSelection.Level, pendingUpgradeSelection.Category,
            pendingUpgradeSelection.BillingCycle, pendingUpgradeSelection.AddOnQuantities);

    /// <summary>
    /// Kalder <c>IOnboardingService.AcceptInvitationAsync</c> for den loggede bruger og navigerer ved
    /// succes til <c>/gardens/{GardenId}/access</c>. Sætter <c>isAccepting</c> under kaldet.
    /// Returnerer uden handling, hvis bruger-ID eller token mangler.
    /// </summary>
    /// <param name="grantedLayer">Det Lag, brugeren tildeles (invitationens <c>TargetLayer</c> eller det opgraderede).</param>
    /// <param name="grantedCategory">Den adgangskategori, brugeren tildeles.</param>
    /// <param name="upgradeBillingCycle">Betalingscyklus ved selvbetalt opgradering; <c>null</c> betyder ingen opgradering (intet entitlement oprettes).</param>
    /// <param name="addOnQuantities">Valgte tilkøb (tilkøbs-Id → antal). Tom ved accept uden opgradering.</param>
    /// <returns>En <see cref="Task"/>, der fuldføres, når accept og navigation er afsluttet eller fejlen er vist.</returns>
    /// <exception cref="InvalidOperationException">
    /// Fanges og vises i <c>acceptErrorMessage</c> (servicens danske tekst), fx invitation ugyldig, tilbagekaldt,
    /// allerede accepteret eller udløbet; valgt niveau over invitationens loft; allerede medlem af haven; ukendt tilkøb.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>AcceptInvitationAsync</c> (token eller bruger-ID tomt, <see cref="ArgumentNullException"/> ved null-request). Fanges ikke.
    /// </exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Implicit fra lagring i servicen. Fanges ikke.</exception>
    private async Task AcceptAsync(
        GardenAccessLevel grantedLayer, AccessCategory grantedCategory,
        BillingCycle? upgradeBillingCycle, IReadOnlyDictionary<Guid, int> addOnQuantities)
    {
        var token = Token;
        if (currentUserId is null || token is null)
        {
            return;
        }

        acceptErrorMessage = null;
        isAccepting = true;

        try
        {
            var request = new AcceptInvitationRequestDto(
                token, currentUserId, grantedLayer, grantedCategory, upgradeBillingCycle, addOnQuantities);

            var result = await OnboardingService.AcceptInvitationAsync(request);

            // OBS: /dashboard findes endnu ikke (kommer i Prompt 4 / AppShell) — navigerer
            // midlertidigt til havens adgangsside.
            NavigationManager.NavigateTo($"/gardens/{result.GardenId}/access");
        }
        catch (InvalidOperationException ex)
        {
            acceptErrorMessage = ex.Message;
            InvitationAcceptFailed(Logger, invitation.GardenId, currentUserId, ex.Message);
        }
        finally
        {
            isAccepting = false;
        }
    }
}