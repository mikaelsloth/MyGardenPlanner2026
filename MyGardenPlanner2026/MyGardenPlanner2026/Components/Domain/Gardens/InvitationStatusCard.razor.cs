namespace MyGardenPlanner2026.Components.Domain.Gardens;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using MyGardenPlanner2026.Core.Entities.Common;
using System.Globalization;

/// <summary>Rækkevisning af én haveinvitation med status og evt. tilbagekaldelses-handling (jf. Appendiks A, InvitationStatusCard).</summary>
public partial class InvitationStatusCard
{
    private static readonly CultureInfo DanishCulture = new("da-DK");

    /// <summary>Invitationen, som kortet viser.</summary>
    [Parameter, EditorRequired] public GardenInvitationDto Invitation { get; set; } = default!;

    /// <summary>True hvis kalderen tillader tilbagekaldelse generelt (kombineres internt med pending-status).</summary>
    [Parameter] public bool AllowRevoke { get; set; }

    /// <summary>
    /// Udløses, når brugeren klikker på "Tilbagekald invitation". Argumentet er invitationens id.
    /// Komponenten beder ikke selv om bekræftelse; det er forælderens ansvar.
    /// </summary>
    [Parameter] public EventCallback<Guid> OnRevoke { get; set; }

    private string RoleLabel => $"{Invitation.TargetLayer.ToDisplayName()} · {Invitation.TargetCategory.ToDisplayName()}";

    private bool IsPending => !Invitation.IsRevoked && !Invitation.IsAccepted && Invitation.ExpiresUtc >= DateTimeOffset.UtcNow;

    private bool CanRevoke => AllowRevoke && IsPending;

    /// <summary>
    /// Dansk statustekst for invitationen. Prioritet: Tilbagekaldt, Accepteret, Udløbet, Afventer.
    /// </summary>
    /// <exception cref="NullReferenceException"><see cref="Invitation"/> er <c>null</c>.</exception>
    private string StatusLabel => Invitation switch
    {
        { IsRevoked: true } => "Tilbagekaldt",
        { IsAccepted: true } => "Accepteret",
        _ when Invitation.ExpiresUtc < DateTimeOffset.UtcNow => "Udløbet",
        _ => "Afventer"
    };

    /// <summary>
    /// CSS-klasse til statusbadgen. Følger samme prioritet som <see cref="StatusLabel"/>.
    /// </summary>
    /// <exception cref="NullReferenceException"><see cref="Invitation"/> er <c>null</c>.</exception>
    private string StatusBadgeClass => Invitation switch
    {
        { IsRevoked: true } => "badge-danger-soft",
        { IsAccepted: true } => "badge-primary",
        _ when Invitation.ExpiresUtc < DateTimeOffset.UtcNow => "badge-archived",
        _ => "badge-accent"
    };

    /// <summary>Videresender invitationens id til <see cref="OnRevoke"/>.</summary>
    /// <returns>En opgave, der fuldføres, når forælderens håndtering er færdig.</returns>
    /// <exception cref="NullReferenceException"><see cref="Invitation"/> er <c>null</c>.</exception>
    /// <remarks>Exceptions fra forælderens <see cref="OnRevoke"/>-håndtering sendes videre.</remarks>
    private Task HandleRevokeAsync() => OnRevoke.InvokeAsync(Invitation.Id);
}