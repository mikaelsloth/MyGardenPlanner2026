namespace MyGardenPlanner2026.Components.Foundation;

using Microsoft.AspNetCore.Components;

/// <summary>Kompakt forklarende tekst under deaktiverede knapper/felter (jf. Appendiks A, PermissionHint).</summary>
public partial class PermissionHint
{
    /// <summary>Den forklarende tekst, der vises i hintet.</summary>
    /// <remarks>
    /// Parametre: ingen.
    /// Returns: <see cref="RenderFragment"/> med hintets indhold.
    /// Exceptions: ingen, hverken eksplicitte eller implicitte. Uden indhold renderes et tomt afsnit.
    /// </remarks>
    [Parameter, EditorRequired] public RenderFragment ChildContent { get; set; } = default!;
}