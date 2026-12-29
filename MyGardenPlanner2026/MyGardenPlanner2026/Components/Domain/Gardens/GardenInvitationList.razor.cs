namespace MyGardenPlanner2026.Components.Domain.Gardens;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Onboarding;

/// <summary>
/// Grupperer en haves invitationer i Afventende/Accepteret/Udløbet-Tilbagekaldt og
/// håndterer tilbagekaldelse via en delt ConfirmDialog (jf. Adgangsrettigheder.md,
/// HaveInvitation: "Alle" må CRUDA egne invitationer, kun Have Arkitekt\Administrator
/// må CRUDA ALLE — se CanManageAll).
/// </summary>
public partial class GardenInvitationList
{
    /// <summary>
    /// Havens invitationer. Vises grupperet efter status. Uden <see cref="CanManageAll"/>
    /// vises kun dem, som <see cref="CurrentUserId"/> har oprettet.
    /// </summary>
    /// <exception cref="ArgumentNullException">Implicit: ved rendering, hvis værdien er null.</exception>
    [Parameter, EditorRequired] public IReadOnlyList<GardenInvitationDto> Invitations { get; set; } = [];

    /// <summary>Viser alle invitationer og tillader tilbagekaldelse af dem. Standard er <c>false</c>.</summary>
    [Parameter] public bool CanManageAll { get; set; }

    /// <summary>Id på den aktuelle bruger. Sammenlignes med <c>InvitedByUserId</c>.</summary>
    [Parameter, EditorRequired] public string CurrentUserId { get; set; } = default!;

    /// <summary>Udløses med invitationens id, når brugeren har bekræftet tilbagekaldelsen.</summary>
    [Parameter] public EventCallback<Guid> OnRevoke { get; set; }

    private Guid? pendingRevokeId;

    private IReadOnlyList<GardenInvitationDto> VisibleInvitations =>
        CanManageAll ? Invitations : [.. Invitations.Where(i => i.InvitedByUserId == CurrentUserId)];

    private IReadOnlyList<GardenInvitationDto> Pending =>
        [.. VisibleInvitations.Where(i => !i.IsRevoked && !i.IsAccepted && i.ExpiresUtc >= DateTimeOffset.UtcNow)];

    private IReadOnlyList<GardenInvitationDto> Accepted =>
        [.. VisibleInvitations.Where(i => i.IsAccepted)];

    private IReadOnlyList<GardenInvitationDto> ExpiredOrRevoked =>
        [.. VisibleInvitations.Where(i => !i.IsAccepted && (i.IsRevoked || i.ExpiresUtc < DateTimeOffset.UtcNow))];

    /// <summary>Husker den valgte invitation og åbner bekræftelsesdialogen.</summary>
    /// <param name="invitationId">Id på den invitation, der ønskes tilbagekaldt.</param>
    private void RequestRevoke(Guid invitationId) => pendingRevokeId = invitationId;

    /// <summary>Annullerer tilbagekaldelsen og lukker dialogen. Har ingen parametre.</summary>
    private void CancelRevoke() => pendingRevokeId = null;

    /// <summary>
    /// Lukker dialogen og udløser <see cref="OnRevoke"/> for den valgte invitation.
    /// Gør ingenting, hvis ingen invitation er valgt. Har ingen parametre.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når <see cref="OnRevoke"/> er behandlet.</returns>
    /// <exception cref="Exception">Undtagelser fra forælderens <see cref="OnRevoke"/>-handler sendes videre.</exception>
    private async Task ConfirmRevokeAsync()
    {
        if (pendingRevokeId is { } id)
        {
            pendingRevokeId = null;
            await OnRevoke.InvokeAsync(id);
        }
    }
}