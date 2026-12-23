namespace MyGardenPlanner2026.Components.Foundation;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Styrer livscyklussen for ét fokus-trap i en komponent (drawer, dialog).
/// Kald <see cref="SyncAsync"/> fra OnAfterRenderAsync med komponentens "er åben"-tilstand og
/// containerens ElementReference, og <see cref="DisposeAsync"/> fra komponentens egen DisposeAsync.
///
/// Bevidst IKKE en Blazor-komponent eller DI-registreret service — en almindelig klasse ejet som
/// felt af komponenten, så tilstanden er isoleret pr. komponent-instans.
/// </summary>
/// <param name="focusTrapService">Servicen, der aktiverer fokus-trap'et.</param>
public sealed class FocusTrapScope(IFocusTrapService focusTrapService) : IAsyncDisposable
{
    private bool isActive;
    private int version;
    private IAsyncDisposable? trap;

    /// <summary>
    /// Aktiverer eller frigiver trap'et, så det matcher <paramref name="shouldBeActive"/>.
    /// Gør ingenting, hvis tilstanden er uændret.
    /// </summary>
    /// <param name="shouldBeActive">Om trap'et skal være aktivt.</param>
    /// <param name="container">Den renderede container, som fokus holdes i.</param>
    /// <returns>En task, der afsluttes, når tilstanden er synkroniseret.</returns>
    /// <exception cref="Microsoft.JSInterop.JSException">JavaScript-kaldet fejler.</exception>
    /// <exception cref="Microsoft.JSInterop.JSDisconnectedException">Forbindelsen afbrydes under aktivering.</exception>
    /// <exception cref="TaskCanceledException">JavaScript-kaldet får timeout.</exception>
    public async Task SyncAsync(bool shouldBeActive, ElementReference container)
    {
        if (shouldBeActive == isActive)
        {
            return;
        }

        isActive = shouldBeActive;
        var myVersion = ++version;

        if (!shouldBeActive)
        {
            await ReleaseAsync();
            return;
        }

        var activated = await focusTrapService.ActivateAsync(container);

        // Tilstanden er ændret (lukket, genåbnet eller disposed), mens aktiveringen afventede.
        if (myVersion == version)
        {
            trap = activated;
        }
        else
        {
            await activated.DisposeAsync();
        }
    }

    /// <summary>
    /// Frigiver et aktivt trap og kasserer en eventuel igangværende aktivering, når den afsluttes.
    /// </summary>
    /// <returns>En task, der afsluttes, når det aktive trap er frigivet.</returns>
    /// <exception cref="Microsoft.JSInterop.JSException">JavaScript-kaldet fejler.</exception>
    /// <exception cref="TaskCanceledException">JavaScript-kaldet får timeout.</exception>
    public async ValueTask DisposeAsync()
    {
        isActive = false;
        version++;
        await ReleaseAsync();
    }

    /// <summary>
    /// Frigiver det aktive trap, hvis der er et. Referencen nulstilles før frigivelsen,
    /// så samme trap ikke frigives to gange.
    /// </summary>
    /// <returns>En task, der afsluttes, når trap'et er frigivet.</returns>
    /// <exception cref="Microsoft.JSInterop.JSException">JavaScript-kaldet fejler.</exception>
    /// <exception cref="TaskCanceledException">JavaScript-kaldet får timeout.</exception>
    private async ValueTask ReleaseAsync()
    {
        var current = trap;
        trap = null;

        if (current is not null)
        {
            await current.DisposeAsync();
        }
    }
}