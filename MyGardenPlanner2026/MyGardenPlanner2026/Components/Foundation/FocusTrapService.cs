namespace MyGardenPlanner2026.Components.Foundation;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

/// <summary>
/// Scoped (én pr. circuit). Importerer JS-modulet første gang et trap aktiveres.
/// </summary>
/// <param name="js">JavaScript-runtime til import og kald af fokus-trap-modulet.</param>
public sealed class FocusTrapService(IJSRuntime js) : IFocusTrapService, IAsyncDisposable
{
    private const string ModulePath = "./js/focus-trap.js";

    private readonly SemaphoreSlim moduleLock = new(1, 1);
    private IJSObjectReference? module;

    /// <inheritdoc />
    /// <exception cref="ObjectDisposedException">Servicen er disposed.</exception>
    /// <exception cref="InvalidOperationException">JavaScript interop er ikke tilgængelig, fx under prerendering.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0016:Unguarded JS interop call", Justification = "<Pending>")]
    public async ValueTask<IAsyncDisposable> ActivateAsync(ElementReference container)
    {
        var jsModule = await GetModuleAsync();
        var id = await jsModule.InvokeAsync<int>("activate", container);

        return new Handle(jsModule, id);
    }

    /// <summary>
    /// Returnerer JS-modulet og importerer det ved første kald. En lås sikrer,
    /// at samtidige kald kun importerer én gang. Fejler importen, forsøges den igen ved næste kald.
    /// </summary>
    /// <returns>Referencen til det importerede fokus-trap-modul.</returns>
    /// <exception cref="ObjectDisposedException">Servicen er disposed.</exception>
    /// <exception cref="InvalidOperationException">JavaScript interop er ikke tilgængelig, fx under prerendering.</exception>
    /// <exception cref="JSException">Importen af modulet fejler.</exception>
    /// <exception cref="JSDisconnectedException">Forbindelsen er afbrudt.</exception>
    /// <exception cref="TaskCanceledException">Importen får timeout.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0016:Unguarded JS interop call", Justification = "<Pending>")]
    private async ValueTask<IJSObjectReference> GetModuleAsync()
    {
        await moduleLock.WaitAsync();
        try
        {
            module ??= await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
            return module;
        }
        finally
        {
            moduleLock.Release();
        }
    }

    /// <summary>
    /// Frigiver JS-modulet og den interne lås.
    /// </summary>
    /// <returns>En task, der afsluttes, når ressourcerne er frigivet.</returns>
    /// <exception cref="JSException">Frigivelse af modulet fejler. Afbrudt forbindelse ignoreres.</exception>
    /// <exception cref="TaskCanceledException">JavaScript-kaldet får timeout.</exception>
    public async ValueTask DisposeAsync()
    {
        try
        {
            if (module is not null)
            {
                await module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // Circuit already disconnected — intet at rydde op på klientsiden.
        }

        moduleLock.Dispose();
    }

    /// <summary>
    /// Repræsenterer ét aktivt fokus-trap. Trap'et frigives, når handlet disposes.
    /// </summary>
    /// <param name="module">Det importerede fokus-trap-modul.</param>
    /// <param name="id">Trap-id returneret af <c>activate</c> i JavaScript.</param>
    private sealed class Handle(IJSObjectReference module, int id) : IAsyncDisposable
    {
        private bool disposed;

        /// <summary>
        /// Deaktiverer trap'et. Gentagne kald gør ingenting, også hvis det første kald fejlede.
        /// </summary>
        /// <returns>En task, der afsluttes, når trap'et er deaktiveret.</returns>
        /// <exception cref="ObjectDisposedException">JS-modulet er allerede disposed.</exception>
        /// <exception cref="JSException">JavaScript-kaldet fejler. Afbrudt forbindelse ignoreres.</exception>
        /// <exception cref="TaskCanceledException">JavaScript-kaldet får timeout.</exception>
        public async ValueTask DisposeAsync()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;

            try
            {
                await module.InvokeVoidAsync("deactivate", id);
            }
            catch (JSDisconnectedException)
            {
                // Circuit already disconnected — intet at rydde op på klientsiden.
            }
        }
    }
}