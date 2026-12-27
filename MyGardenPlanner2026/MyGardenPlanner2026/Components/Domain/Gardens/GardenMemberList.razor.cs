namespace MyGardenPlanner2026.Components.Domain.Gardens;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using System.Globalization;

/// <summary>
/// Viser en haves medlemmer i en tabel med bruger-id, rolle (<see cref="RoleBadge"/>) og indmeldelsesdato.
/// </summary>
/// <remarks>OBS: viser UserId rå — e-mail-opslag mod Identity er ikke koblet på endnu (se antagelse #12).</remarks>
public partial class GardenMemberList
{
    private static readonly CultureInfo DanishCulture = new("da-DK");

    /// <summary>
    /// Medlemmerne, der vises, i den rækkefølge de modtages. Parameteren er påkrævet; default er en tom liste.
    /// </summary>
    /// <exception cref="NullReferenceException">
    /// Implicit: ved rendering, hvis listen eller et element i den er <c>null</c>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Implicit: ved rendering, hvis to medlemmer har samme <c>Id</c> (dublet <c>@key</c>).
    /// </exception>
    [Parameter, EditorRequired] public IReadOnlyList<GardenMembershipDto> Members { get; set; } = [];
}