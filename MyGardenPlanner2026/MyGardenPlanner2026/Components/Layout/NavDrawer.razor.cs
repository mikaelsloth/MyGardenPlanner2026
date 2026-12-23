namespace MyGardenPlanner2026.Components.Layout;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MyGardenPlanner2026.Components.Foundation;

/// <summary>
/// Off-canvas navigationsskuffe til mobil og tablet. Fanger tastaturfokus, når den er åben.
/// Skal ligge i samme interaktive ø som den knap, der styrer den.
/// </summary>
public partial class NavDrawer : IAsyncDisposable
{
    private ElementReference drawerElement;
    private FocusTrapScope? focusTrapScope;

    [Inject]
    private IFocusTrapService FocusTrapService { get; set; } = default!;

    /// <summary>
    /// Angiver, om skuffen er åben. Når den er lukket, er den <c>inert</c>. Standard er <c>false</c>.
    /// </summary>
    [Parameter]
    public bool IsOpen { get; set; }

    /// <summary>
    /// Udløses ved klik på baggrunden, Esc eller klik på et link.
    /// Forælderen skal sætte <see cref="IsOpen"/> til <c>false</c>.
    /// </summary>
    [Parameter]
    public EventCallback OnClose { get; set; }

    /// <summary>
    /// Komponentens fokus-trap-livscyklus. Oprettes ved første brug,
    /// da den injicerede service først er sat efter konstruktion.
    /// </summary>
    private FocusTrapScope FocusTrap => focusTrapScope ??= new FocusTrapScope(FocusTrapService);

    /// <summary>
    /// Aktiverer eller frigiver fokus-trap'et, så det matcher <see cref="IsOpen"/>.
    /// </summary>
    /// <param name="firstRender"><c>true</c> ved første rendering. Bruges ikke.</param>
    /// <returns>En task, der afsluttes, når trap'et er synkroniseret.</returns>
    /// <exception cref="Microsoft.JSInterop.JSException">JavaScript-kaldet fejler.</exception>
    /// <exception cref="Microsoft.JSInterop.JSDisconnectedException">Forbindelsen afbrydes under aktivering.</exception>
    /// <exception cref="TaskCanceledException">JavaScript-kaldet får timeout.</exception>
    protected override Task OnAfterRenderAsync(bool firstRender) =>
        FocusTrap.SyncAsync(IsOpen, drawerElement);

    private Task HandleCloseAsync() => OnClose.InvokeAsync();

    /// <summary>
    /// Beder forælderen om at lukke skuffen, når Esc trykkes. Andre taster ignoreres.
    /// </summary>
    /// <param name="e">Tastaturhændelsen.</param>
    /// <returns>En task, der afsluttes, når <see cref="OnClose"/> er håndteret.</returns>
    /// <exception cref="Exception">Fejl fra forælderens <see cref="OnClose"/>-handler videreføres.</exception>
    private async Task HandleKeyDownAsync(KeyboardEventArgs e)
    {
        if (e.Key == "Escape")
        {
            await HandleCloseAsync();
        }
    }

    /// <summary>
    /// Frigiver et eventuelt aktivt fokus-trap.
    /// </summary>
    /// <returns>En task, der afsluttes, når trap'et er frigivet.</returns>
    /// <exception cref="Microsoft.JSInterop.JSException">JavaScript-kaldet fejler. Afbrudt forbindelse ignoreres.</exception>
    /// <exception cref="TaskCanceledException">JavaScript-kaldet får timeout.</exception>
    public async ValueTask DisposeAsync()
    {
        if (focusTrapScope is not null)
        {
            await focusTrapScope.DisposeAsync();
        }

        GC.SuppressFinalize(this);
    }
}