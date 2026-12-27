namespace MyGardenPlanner2026.Components.Domain.Subscriptions;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using MyGardenPlanner2026.Core.Entities.Layer1;
using System.Globalization;

/// <summary>
/// Simuleret betalingstrin, da ingen rigtig betalingsudbyder er integreret endnu. Viser en
/// opsummering af den beregnede pris og lader forælderen afgøre, hvad "betaling gennemført"
/// udløser. Bruges af OnboardingCheckoutPage (trin 3) og af InviteAcceptancePage ved selv-opgradering.
/// </summary>
public partial class PaymentMockPage
{
    private static readonly CultureInfo DanishCulture = new("da-DK");

    /// <summary>Navnet på den have, der betales for.</summary>
    [Parameter, EditorRequired] public string GardenName { get; set; } = default!;

    /// <summary>Den beregnede pris. Have-subtotal, tilkøb og total vises.</summary>
    /// <exception cref="NullReferenceException">Kastes under rendering, hvis værdien er <c>null</c>.</exception>
    [Parameter, EditorRequired] public PricingCalculationResultDto PriceResult { get; set; } = default!;

    /// <summary>Den valgte betalingsfrekvens.</summary>
    [Parameter, EditorRequired] public BillingCycle BillingCycle { get; set; }

    /// <summary>Teksten på bekræft-knappen. Standard er "Gennemfør betaling og opret have".</summary>
    [Parameter] public string ConfirmButtonLabel { get; set; } = "Gennemfør betaling og opret have";

    /// <summary>Viser spinner og deaktiverer knappen, mens betalingen behandles.</summary>
    [Parameter] public bool IsProcessing { get; set; }

    /// <summary>Fejlbesked, der vises over knappen. <c>null</c> skjuler fejlboksen.</summary>
    [Parameter] public string? ErrorMessage { get; set; }

    /// <summary>Udløses, når brugeren bekræfter betalingen.</summary>
    /// <exception cref="Exception">Undtagelser fra forælderens handler sendes videre.</exception>
    [Parameter] public EventCallback OnConfirmPayment { get; set; }

    /// <summary>
    /// Dansk visningstekst for <see cref="BillingCycle"/>. Ukendte værdier vises med enum-værdiens navn.
    /// </summary>
    private string CycleLabel => BillingCycle switch
    {
        BillingCycle.Annual => "Årligt",
        BillingCycle.Monthly => "Månedligt",
        BillingCycle.Perpetual => "Engangsbeløb",
        _ => BillingCycle.ToString()
    };
}