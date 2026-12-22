namespace MyGardenPlanner2026.Components.Foundation;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Logisk wrapper-komponent til betinget adgang/visning (jf. Appendiks A, PermissionGate).
/// </summary>
/// <remarks>
/// Komponenten styrer kun visningen og er ikke en sikkerhedsgrænse. Adgang skal håndhæves i services eller på siden.
/// Disable-tilstand kan ikke sætte disabled-attributten på det indpakkede, opake indhold.
/// I stedet ombrydes det visuelt (pointer-events/opacity). Det blokerer ikke tastaturbetjening.
/// ReadOnly-tilstand (jf. Appendiks A) er ikke implementeret.
/// </remarks>
public partial class PermissionGate
{
    /// <summary>Angiver, hvordan indholdet vises for en bruger uden adgang.</summary>
    public enum PermissionGateMode
    {
        /// <summary>Indholdet renderes ikke.</summary>
        Hide,

        /// <summary>Indholdet vises dæmpet og uden mus- og touch-interaktion.</summary>
        Disable
    }

    /// <summary>Angiver, om brugeren har adgang. Beregnes af forælderen.</summary>
    [Parameter, EditorRequired] public bool IsAuthorized { get; set; }

    /// <summary>Visning uden adgang. Standard er <see cref="PermissionGateMode.Disable"/>.</summary>
    [Parameter] public PermissionGateMode Mode { get; set; } = PermissionGateMode.Disable;

    /// <summary>
    /// Forklaring, der vises i en <see cref="PermissionHint"/> under deaktiveret indhold.
    /// Ignoreres, når brugeren har adgang, eller <see cref="Mode"/> er <see cref="PermissionGateMode.Hide"/>.
    /// </summary>
    [Parameter] public string? HintText { get; set; }

    /// <summary>Det indhold, adgangen gælder for.</summary>
    [Parameter, EditorRequired] public RenderFragment ChildContent { get; set; } = default!;
}