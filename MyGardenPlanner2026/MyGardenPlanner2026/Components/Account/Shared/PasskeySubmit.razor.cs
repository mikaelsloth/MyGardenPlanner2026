namespace MyGardenPlanner2026.Components.Account.Shared;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Components;

/// <summary>
/// Submit-knap, der opretter eller anmoder om en passkey i browseren og poster resultatet med den omgivende formular.
/// </summary>
/// <remarks>
/// Skal placeres i en formular på en statisk SSR-side.
/// Resultatet postes som <c>{Name}.CredentialJson</c> eller <c>{Name}.Error</c>.
/// </remarks>
public partial class PasskeySubmit
{
    private AntiforgeryTokenSet? tokens;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    /// <summary>
    /// Angiver, om der skal oprettes eller anmodes om en passkey.
    /// </summary>
    [Parameter]
    [EditorRequired]
    public PasskeyOperation Operation { get; set; }

    /// <summary>
    /// Præfiks for de formularfelter, som resultatet postes i.
    /// </summary>
    [Parameter]
    [EditorRequired]
    public string Name { get; set; } = default!;

    /// <summary>
    /// Navnet på det formularfelt, der indeholder e-mailen. Bruges kun ved <see cref="PasskeyOperation.Request"/>.
    /// </summary>
    [Parameter]
    public string? EmailName { get; set; }

    /// <summary>
    /// Knappens indhold.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Øvrige attributter, som sættes på knappen, fx <c>class</c> og <c>formnovalidate</c>.
    /// </summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IDictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>
    /// Henter antiforgery-tokens, som JavaScript sender med i kaldene til passkey-endpoints.
    /// Er <see cref="IAntiforgery"/> ikke registreret, hentes ingen tokens.
    /// </summary>
    /// <exception cref="ArgumentNullException">
    /// <see cref="IAntiforgery"/> er registreret, men der er ingen <c>HttpContext</c> (interaktiv rendering).
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Antiforgery-cookien kræver HTTPS (<c>CookieSecurePolicy.Always</c>), men requestet er ikke HTTPS.
    /// </exception>
    protected override void OnInitialized() => tokens = Services.GetService<IAntiforgery>()?.GetTokens(HttpContext);
}
