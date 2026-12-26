namespace MyGardenPlanner2026.Components.Domain.Subscriptions;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Core.Entities.Layer1;
using System.Globalization;

/// <summary>
/// Viser ét abonnementsniveau med pris, inkluderede funktioner og en valgknap.
/// </summary>
public partial class PricingCard
{
    private static readonly CultureInfo DanishCulture = new("da-DK");

    /// <summary>
    /// Abonnementsniveauet, der vises på kortet. Skal angives.
    /// </summary>
    [Parameter, EditorRequired]
    public SubscriptionTierDto Tier { get; set; } = default!;

    /// <summary>
    /// Udløses, når brugeren vælger abonnementet. Argumentet er niveauets <c>Id</c>.
    /// </summary>
    [Parameter]
    public EventCallback<Guid> OnSelectPlan { get; set; }

    private string FormattedPrice => Tier.Price.ToString("C2", DanishCulture);

    /// <summary>
    /// Teksten efter prisen, bestemt af niveauets <see cref="BillingCycle"/>.
    /// </summary>
    /// <returns>
    /// "/år", "/md." eller "(engangsbeløb)". Tom streng ved en ukendt værdi.
    /// </returns>
    /// <exception cref="NullReferenceException">Hvis <see cref="Tier"/> er <c>null</c>.</exception>
    private string PriceSuffix => Tier.BillingCycle switch
    {
        BillingCycle.Annual => "/år",
        BillingCycle.Monthly => "/md.",
        BillingCycle.Perpetual => "(engangsbeløb)",
        _ => string.Empty
    };

    /// <summary>
    /// Sender det valgte niveaus <c>Id</c> til <see cref="OnSelectPlan"/>.
    /// </summary>
    /// <returns>
    /// En opgave, der fuldføres, når forælderens handler er færdig.
    /// Uden handler sker der intet.
    /// </returns>
    /// <exception cref="NullReferenceException">Hvis <see cref="Tier"/> er <c>null</c>.</exception>
    /// <exception cref="Exception">Undtagelser fra forælderens handler sendes videre.</exception>
    private Task HandleSelectAsync() => OnSelectPlan.InvokeAsync(Tier.Id);
}