namespace MyGardenPlanner2026.Components.Domain.Subscriptions;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Layer1;
using System.Globalization;

/// <summary>
/// Viser ét tilkøbsmodul med navn, enhedsbeskrivelse og priser (årlig, månedlig og engangsbeløb)
/// formateret med dansk kultur.
/// </summary>
public partial class SubscriptionAddOnCard
{
    private static readonly CultureInfo DanishCulture = new("da-DK");

    /// <summary>
    /// Tilkøbsmodulet, der vises på kortet. Skal angives.
    /// </summary>
    /// <value>Modulets navn, enhedsbeskrivelse og priser.</value>
    /// <exception cref="NullReferenceException">
    /// Kastes ved rendering, hvis værdien er <see langword="null"/>.
    /// </exception>
    [Parameter, EditorRequired]
    public SubscriptionAddOnDto AddOn { get; set; } = default!;

    private string FormattedAnnualPrice => AddOn.AnnualPrice.ToString("C2", DanishCulture);
    private string FormattedMonthlyPrice => AddOn.MonthlyPrice.ToString("C2", DanishCulture);
    private string FormattedPerpetualPrice => AddOn.PerpetualPrice.ToString("C2", DanishCulture);
}