namespace MyGardenPlanner2026.Components.Domain.Gardens;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MyGardenPlanner2026.Core.Contracts.Onboarding;

/// <summary>
/// Viser invitationslinket til manuel kopiering (IdentityNoOpEmailSender er stadig en
/// no-op) samt en printbar version med QR-kode. QR-rendering sker klientside via
/// CDN-biblioteket "qrcode" (se App.razor) — samme mønster som Bootstrap/Bootstrap Icons.
/// </summary>
public partial class InvitationLinkCard : IAsyncDisposable
{
    private const string ModulePath = "./Components/Domain/Gardens/InvitationLinkCard.razor.js";

    [Inject] private IJSRuntime JS { get; set; } = default!;
    [Inject] private NavigationManager NavigationManager { get; set; } = default!;
    [Inject] private ILogger<InvitationLinkCard> Logger { get; set; } = default!;

    [LoggerMessage(EventId = 1250, Level = LogLevel.Error, Message = "Kopiering af invitationslink fejlede for invitation '{InvitationId}'.")]
    private static partial void InvitationLinkCopyFailed(ILogger logger, Guid invitationId, Exception exception);

    [LoggerMessage(EventId = 1251, Level = LogLevel.Error, Message = "QR-kode kunne ikke dannes for invitation '{InvitationId}'.")]
    private static partial void InvitationQrRenderFailed(ILogger logger, Guid invitationId, Exception exception);

    /// <summary>
    /// Resultatet af den netop oprettede invitation. <c>RawToken</c> indgår i invitationslinket.
    /// </summary>
    [Parameter, EditorRequired] public CreateInvitationResultDto Result { get; set; } = default!;

    /// <summary>Navnet på haven, der inviteres til. Vises i printblokken.</summary>
    [Parameter, EditorRequired] public string GardenName { get; set; } = default!;

    /// <summary>Den inviteredes e-mail. Vises i printblokken. Kan være <see langword="null"/>.</summary>
    [Parameter] public string? InvitedEmail { get; set; }

    private ElementReference qrCanvasElement;
    private IJSObjectReference? module;
    private bool copied;
    private bool copyFailed;
    private Guid? qrFailureLoggedFor;

    /// <summary>
    /// Absolut invitationslink (<c>/invite?token={RawToken}</c>) ud fra applikationens værtsadresse.
    /// Indeholder det rå token og må ikke logges.
    /// </summary>
    /// <value>Linket som tekst.</value>
    /// <exception cref="NullReferenceException">Implicit: hvis <see cref="Result"/> er <see langword="null"/>.</exception>
    private string InviteUrl => NavigationManager.ToAbsoluteUri($"/invite?token={Result.RawToken}").ToString();

    /// <summary>
    /// Importerer komponentens JavaScript-modul ved første rendering og tegner derefter QR-koden
    /// efter hver rendering, hvor modulet er indlæst.
    /// </summary>
    /// <param name="firstRender"><see langword="true"/> ved komponentens første rendering.</param>
    /// <returns>En <see cref="Task"/>, der fuldføres, når JS-kaldene er afsluttet.</returns>
    /// <exception cref="NullReferenceException">Implicit: hvis <see cref="Result"/> er <see langword="null"/>.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0016:Unguarded JS interop call", Justification = "<Pending>")]
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        try
        {
            if (firstRender)
            {
                module = await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            }

            if (module is not null)
            {
                await module.InvokeVoidAsync("renderQrCode", qrCanvasElement, InviteUrl);
            }
        }
        catch (JSDisconnectedException)
        {
            // Circuit allerede afbrudt.
        }
        catch (Exception ex) when (ex is JSException or TaskCanceledException)
        {
            if (qrFailureLoggedFor != Result.InvitationId)
            {
                qrFailureLoggedFor = Result.InvitationId;
                InvitationQrRenderFailed(Logger, Result.InvitationId, ex);
            }
        }
    }

    /// <summary>
    /// Kopierer invitationslinket til udklipsholderen og viser en kvittering.
    /// Metoden har ingen parametre.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når linket er kopieret.</returns>
    /// <exception cref="JSDisconnectedException">Implicit: circuit'et er afbrudt.</exception>
    /// <exception cref="NullReferenceException">Implicit: hvis <see cref="Result"/> er <see langword="null"/>.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0016:Unguarded JS interop call", Justification = "<Pending>")]
    private async Task CopyLinkAsync()
    {
        try
        {
            await JS.InvokeVoidAsync("navigator.clipboard.writeText", InviteUrl);
            copied = true;
            copyFailed = false;
        }
        catch (Exception ex) when (ex is JSException or TaskCanceledException)
        {
            copied = false;
            copyFailed = true;
            InvitationLinkCopyFailed(Logger, Result.InvitationId, ex);
        }
    }

    /// <summary>
    /// Åbner browserens printdialog via komponentens JavaScript-modul.
    /// Gør intet, hvis modulet ikke er indlæst. Metoden har ingen parametre.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når JS-kaldet er afsluttet.</returns>
    /// <exception cref="JSException">Implicit: <c>printSection</c> fejler.</exception>
    /// <exception cref="JSDisconnectedException">Implicit: circuit'et er afbrudt.</exception>
    /// <exception cref="TaskCanceledException">Implicit: JS-kaldet overskrider timeout.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0016:Unguarded JS interop call", Justification = "<Pending>")]
    private async Task PrintAsync()
    {
        if (module is not null)
        {
            await module.InvokeVoidAsync("printSection");
        }
    }

    /// <summary>
    /// Frigiver JavaScript-modulet. Et afbrudt circuit ignoreres. Metoden har ingen parametre.
    /// </summary>
    /// <returns>En <see cref="ValueTask"/>, der fuldføres, når modulet er frigivet.</returns>
    /// <exception cref="JSException">Implicit: frigivelsen fejler i browseren.</exception>
    /// <exception cref="TaskCanceledException">Implicit: JS-kaldet overskrider timeout.</exception>
    public async ValueTask DisposeAsync()
    {
        if (module is not null)
        {
            try
            {
                await module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // Circuit allerede afbrudt.
            }
        }

        GC.SuppressFinalize(this);
    }
}