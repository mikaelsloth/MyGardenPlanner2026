namespace MyGardenPlanner2026.Components.Foundation;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Tværgående, vedvarende advarsels-/informationslinje øverst på siden eller under
/// hoved-headeren (jf. Appendiks A, StatusBanner/GlobalBanner) — modsat StatusMessage,
/// der er kontekstuel feedback inde i en sektion/formular. Parent-styret: komponenten
/// skjuler ikke sig selv ved Dismiss, den rejser blot OnDismiss.
/// </summary>
public partial class StatusBanner
{
    /// <summary>Bannerets alvorsgrad. Styrer farver og ARIA-rolle.</summary>
    public enum StatusBannerVariant
    {
        /// <summary>Neutral information (<c>role="status"</c>).</summary>
        Info,

        /// <summary>Advarsel, der kræver opmærksomhed (<c>role="status"</c>).</summary>
        Warning,

        /// <summary>Kritisk besked (<c>role="alert"</c>).</summary>
        Danger
    }

    /// <summary>Bannerets variant. Standard er <see cref="StatusBannerVariant.Info"/>.</summary>
    [Parameter] public StatusBannerVariant Variant { get; set; } = StatusBannerVariant.Info;

    /// <summary>
    /// Bootstrap Icons-klasse, fx <c>bi-info-circle</c>. Er værdien tom, vises intet ikon.
    /// </summary>
    [Parameter] public string? IconClass { get; set; }

    /// <summary>Angiver, om lukkeknappen vises.</summary>
    [Parameter] public bool Dismissible { get; set; }

    /// <summary>
    /// Udløses ved klik på lukkeknappen. Forælderen skal selv skjule banneret.
    /// </summary>
    [Parameter] public EventCallback OnDismiss { get; set; }

    /// <summary>Bannerets indhold.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    private string VariantClass => Variant.ToString().ToLowerInvariant();

    private string Role => Variant == StatusBannerVariant.Danger ? "alert" : "status";

    /// <summary>Rejser <see cref="OnDismiss"/>, når brugeren klikker på lukkeknappen.</summary>
    /// <returns>
    /// En task, der afsluttes, når forælderens handler er færdig. Uden handler sker der intet.
    /// </returns>
    /// <exception cref="Exception">
    /// Implicit: undtagelser fra forælderens <see cref="OnDismiss"/>-handler sendes videre.
    /// </exception>
    private Task HandleDismissAsync() => OnDismiss.InvokeAsync();
}