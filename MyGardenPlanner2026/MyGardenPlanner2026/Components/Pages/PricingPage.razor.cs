namespace MyGardenPlanner2026.Components.Pages;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Core.Contracts.Onboarding;

/// <summary>
/// Offentlig prisside (<c>/pricing</c>) med basispriser, trapperabat, tilkøbsmoduler og prisberegner.
/// </summary>
public partial class PricingPage
{
    [Inject]
    private ISubscriptionAddOnService AddOnService { get; set; } = default!;

    [Inject]
    private NavigationManager NavigationManager { get; set; } = default!;

    private IReadOnlyList<SubscriptionAddOnDto> addOns = [];

    protected override async Task OnInitializedAsync() => addOns = await AddOnService.GetAllAddOnsAsync();

    /// <summary>
    /// Sender brugeren videre til checkout, når prisberegneren har beregnet prisen,
    /// og der er klikket på "Fortsæt til oprettelse".
    /// </summary>
    /// <param name="selection">
    /// Den valgte konfiguration og det beregnede resultat. Kun <see cref="PricingSelectionDto.Level"/>,
    /// <see cref="PricingSelectionDto.Category"/> og <see cref="PricingSelectionDto.BillingCycle"/>
    /// sendes med som query-parametrene <c>level</c>, <c>category</c> og <c>cycle</c>.
    /// </param>
    /// <remarks>
    /// Tilkøbsantal, antal haver og den beregnede pris sendes ikke med.
    /// Returnerer intet, og der forventes ingen exceptions.
    /// </remarks>
    private void HandleContinueToCheckout(PricingSelectionDto selection) =>
        NavigationManager.NavigateTo(
        $"/onboarding/checkout?level={selection.Level}&category={selection.Category}&cycle={selection.BillingCycle}");

}