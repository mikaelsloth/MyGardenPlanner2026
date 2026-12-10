namespace MyGardenPlanner2026.Components.Pages;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Core.Entities.Layer1;

/// <summary>
/// Offentlig forside (<c>/</c>) med hero-sektion, funktionskort, fremhævede abonnementer
/// med årlige priser og en opfordring til at oprette en gratis konto.
/// </summary>
/// <remarks>
/// Bruger <c>PublicLayout</c> og render mode <c>InteractiveServer</c>. Kræver ikke login.
/// </remarks>
public partial class LandingPage
{
    [Inject]
    private ISubscriptionPricingService PricingService { get; set; } = default!;

    [Inject]
    private NavigationManager NavigationManager { get; set; } = default!;

    private IReadOnlyList<SubscriptionTierDto>? featuredTiers;

    protected override async Task OnInitializedAsync() => featuredTiers = await PricingService.GetFeaturedTiersAsync(BillingCycle.Annual);

    private void HandleSelectPlan(Guid tierId)
    {
        var tier = featuredTiers?.FirstOrDefault(t => t.Id == tierId);

        NavigationManager.NavigateTo(tier is null
            ? "/onboarding/checkout"
            : $"/onboarding/checkout?level={tier.Level}&category={tier.AccessCategory}");
    }
}