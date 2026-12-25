namespace MyGardenPlanner2026.Components.Account.Shared;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Components.Account;

/// <summary>
/// Viser en statusbesked fra <see cref="Message"/> eller fra status-cookien.
/// </summary>
/// <remarks>
/// <see cref="Message"/> har forrang for cookien. Cookien slettes altid, når den er læst.
/// Komponenten kræver statisk SSR, da den bruger <c>HttpContext</c>.
/// </remarks>
public partial class StatusMessage
{
    private string? messageFromCookie;

    /// <summary>
    /// Beskeden, der skal vises. Har forrang for beskeden i status-cookien.
    /// </summary>
    /// <value>
    /// <c>null</c> (default) viser cookiebeskeden. En tom streng skjuler komponenten.
    /// Starter teksten med <c>Error</c>, vises den som fejl.
    /// </value>
    [Parameter]
    public string? Message { get; set; }

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    private string? DisplayMessage => Message ?? messageFromCookie;

    /// <summary>
    /// Bestemmer beskedens visuelle variant ud fra beskedens præfiks.
    /// </summary>
    /// <value>
    /// <c>danger</c>, hvis den viste besked starter med <c>Error</c>; ellers <c>success</c>.
    /// </value>
    /// <remarks>
    /// Præfikset <c>Error</c> skal forblive engelsk, da det styrer varianten.
    /// Se <c>AccountMessages</c> og E2E-PageIndex afsnit 3.
    /// </remarks>
    private string StatusVariant =>
        DisplayMessage is not null && DisplayMessage.StartsWith("Error") ? "danger" : "success";

    /// <summary>
    /// Læser beskeden fra status-cookien og sletter cookien, hvis den findes.
    /// </summary>
    /// <exception cref="NullReferenceException">
    /// Implicit: <c>HttpContext</c> er <c>null</c>, fx ved interaktiv rendering.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Implicit: cookien skal slettes, efter at svarets headers er sendt.
    /// </exception>
    protected override void OnInitialized()
    {
        messageFromCookie = HttpContext.Request.Cookies[IdentityRedirectManager.StatusCookieName];

        if (messageFromCookie is not null)
        {
            HttpContext.Response.Cookies.Delete(IdentityRedirectManager.StatusCookieName);
        }
    }
}