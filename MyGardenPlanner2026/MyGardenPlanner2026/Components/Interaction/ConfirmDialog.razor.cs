namespace MyGardenPlanner2026.Components.Interaction;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MyGardenPlanner2026.Components.Foundation;

/// <summary>Modal bekræftelsesdialog til destruktive/kritiske handlinger (jf. Appendiks A, ConfirmDialog).</summary>
public partial class ConfirmDialog : IAsyncDisposable
{
    private readonly string titleId = $"confirm-dialog-title-{Guid.NewGuid():N}";

    private ElementReference dialogElement;
    private FocusTrapScope? focusTrapScope;

    private FocusTrapScope FocusTrap => focusTrapScope ??= new FocusTrapScope(FocusTrapService);

    [Inject]
    private IFocusTrapService FocusTrapService { get; set; } = default!;
    [Parameter, EditorRequired] public bool IsOpen { get; set; }
    [Parameter, EditorRequired] public string Title { get; set; } = default!;
    [Parameter, EditorRequired] public string Message { get; set; } = default!;
    [Parameter] public string? ImpactNote { get; set; }
    [Parameter] public string ConfirmLabel { get; set; } = "Bekræft";
    [Parameter] public string CancelLabel { get; set; } = "Annullér";
    [Parameter] public bool IsDangerous { get; set; } = true;
    [Parameter] public bool IsSubmitting { get; set; }
    [Parameter] public bool CloseOnBackdropClick { get; set; } = true;
    [Parameter] public EventCallback OnConfirm { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    /// <summary>
    /// Udløser <see cref="OnConfirm"/>, medmindre <see cref="IsSubmitting"/> er sat.
    /// Metoden har ingen parametre.
    /// </summary>
    /// <returns>En task, der afsluttes, når <see cref="OnConfirm"/> er behandlet.</returns>
    /// <exception cref="Exception">Undtagelser fra forælderens <see cref="OnConfirm"/>-handler sendes videre.</exception>
    private async Task HandleConfirmAsync()
    {
        if (!IsSubmitting)
        {
            await OnConfirm.InvokeAsync();
        }
    }

    /// <summary>
    /// Udløser <see cref="OnCancel"/>, medmindre <see cref="IsSubmitting"/> er sat.
    /// Metoden har ingen parametre.
    /// </summary>
    /// <returns>En task, der afsluttes, når <see cref="OnCancel"/> er behandlet.</returns>
    /// <exception cref="Exception">Undtagelser fra forælderens <see cref="OnCancel"/>-handler sendes videre.</exception>
    private async Task HandleCancelAsync()
    {
        if (!IsSubmitting)
        {
            await OnCancel.InvokeAsync();
        }
    }

    /// <summary>
    /// Håndterer klik på baggrunden. Udløser <see cref="OnCancel"/>, hvis
    /// <see cref="CloseOnBackdropClick"/> er sat, og <see cref="IsSubmitting"/> ikke er.
    /// Metoden har ingen parametre.
    /// </summary>
    /// <returns>En task, der afsluttes, når klikket er behandlet.</returns>
    /// <exception cref="Exception">Undtagelser fra forælderens <see cref="OnCancel"/>-handler sendes videre.</exception>
    private async Task HandleBackdropClickAsync()
    {
        if (CloseOnBackdropClick && !IsSubmitting)
        {
            await OnCancel.InvokeAsync();
        }
    }

    /// <summary>
    /// Aktiverer eller frigiver fokus-trap'et efter render, så det matcher <see cref="IsOpen"/>.
    /// </summary>
    /// <param name="firstRender">Om det er første render. Bruges ikke.</param>
    /// <returns>En task, der afsluttes, når fokus-trap'et er synkroniseret.</returns>
    /// <exception cref="Microsoft.JSInterop.JSException">JavaScript-kaldet fejler.</exception>
    /// <exception cref="Microsoft.JSInterop.JSDisconnectedException">Forbindelsen afbrydes under aktivering.</exception>
    /// <exception cref="TaskCanceledException">JavaScript-kaldet får timeout.</exception>
    /// <exception cref="ObjectDisposedException">Fokus-trap-servicen eller JS-modulet er disposed.</exception>
    protected override Task OnAfterRenderAsync(bool firstRender) =>
        FocusTrap.SyncAsync(IsOpen, dialogElement);

    /// <summary>
    /// Frigiver et eventuelt aktivt fokus-trap. Metoden har ingen parametre.
    /// </summary>
    /// <returns>En task, der afsluttes, når trap'et er frigivet.</returns>
    /// <exception cref="Microsoft.JSInterop.JSException">JavaScript-kaldet fejler. Afbrudt forbindelse ignoreres.</exception>
    /// <exception cref="TaskCanceledException">JavaScript-kaldet får timeout.</exception>
    /// <exception cref="ObjectDisposedException">JS-modulet er allerede disposed.</exception>
    public async ValueTask DisposeAsync()
    {
        if (focusTrapScope is not null)
        {
            await focusTrapScope.DisposeAsync();
        }

        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Annullerer dialogen ved tasten Escape. Andre taster ignoreres.
    /// </summary>
    /// <param name="e">Tastaturhændelsen fra dialogen.</param>
    /// <returns>En task, der afsluttes, når tasten er behandlet.</returns>
    /// <exception cref="Exception">Undtagelser fra forælderens <see cref="OnCancel"/>-handler sendes videre.</exception>
    private async Task HandleKeyDownAsync(KeyboardEventArgs e)
    {
        if (e.Key == "Escape")
        {
            await HandleCancelAsync();
        }
    }
}