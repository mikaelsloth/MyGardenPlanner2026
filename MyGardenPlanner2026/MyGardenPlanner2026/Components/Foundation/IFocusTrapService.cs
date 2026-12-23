namespace MyGardenPlanner2026.Components.Foundation;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Fanger tastaturfokus i en container (drawer, dialog). Kan mockes i bUnit.
/// </summary>
public interface IFocusTrapService
{
    /// <summary>
    /// Aktiverer et fokus-trap i <paramref name="container"/>. Containeren skal være renderet.
    /// Initialt fokus: elementet med data-autofocus, ellers det første fokuserbare element.
    /// </summary>
    /// <param name="container">Containeren, som fokus holdes i.</param>
    /// <returns>
    /// Et handle, der frigiver trap'et (idempotent). Fokus returneres til det tidligere element,
    /// hvis trap'et er øverst.
    /// </returns>
    /// <exception cref="Microsoft.JSInterop.JSException">JavaScript-kaldet fejler.</exception>
    /// <exception cref="Microsoft.JSInterop.JSDisconnectedException">Forbindelsen er afbrudt.</exception>
    /// <exception cref="TaskCanceledException">JavaScript-kaldet får timeout.</exception>
    ValueTask<IAsyncDisposable> ActivateAsync(ElementReference container);
}