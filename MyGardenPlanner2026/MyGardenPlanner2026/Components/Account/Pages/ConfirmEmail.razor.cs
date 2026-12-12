namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

/// <summary>
/// Side til bekræftelse af en brugers e-mailadresse via linket i bekræftelsesmailen
/// (<c>/Account/ConfirmEmail?UserId=…&amp;Code=…&amp;ReturnUrl=…</c>).
/// Rendres som statisk SSR og er offentligt tilgængelig.
/// </summary>
public partial class ConfirmEmail
{
    private string? statusMessage;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [SupplyParameterFromQuery]
    private string? UserId { get; set; }

    [SupplyParameterFromQuery]
    private string? Code { get; set; }

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    private bool confirmationSucceeded;

    private string LoginUrl => string.IsNullOrWhiteSpace(ReturnUrl)
        ? "Account/Login"
        : $"Account/Login?ReturnUrl={Uri.EscapeDataString(ReturnUrl)}";

    /// <summary>
    /// Bekræfter brugerens e-mail ud fra query-parametrene <c>UserId</c> og <c>Code</c>.
    /// Mangler en af dem, omdirigeres til forsiden. Ellers slås brugeren op, <c>Code</c>
    /// Base64Url-afkodes, og <see cref="UserManager{TUser}.ConfirmEmailAsync"/> kaldes.
    /// Resultatet lægges i en statusbesked; en besked, der starter med "Error", vises som fejl.
    /// Ukendt bruger giver HTTP 404; ugyldigt kodeformat eller fejlet bekræftelse giver HTTP 200 med fejlbesked.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der er færdig, når bekræftelsen er forsøgt, og statusbeskeden er sat.</returns>
    /// <exception cref="NullReferenceException">
    /// Hvis den cascading <c>HttpContext</c> er <c>null</c>, når brugeren ikke findes
    /// (<c>HttpContext.Response.StatusCode</c> sættes). Forekommer ikke i statisk SSR.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Kan komme fra <c>UserManager</c>/Identity-stores ved konfigurations- eller datafejl
    /// (fx manglende token provider). Håndteres ikke her.
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra Identity-store (EF Core) ved databasefejl i <c>FindByIdAsync</c> og <c>ConfirmEmailAsync</c>.
    /// Håndteres ikke her.
    /// </exception>
    /// <remarks>
    /// <see cref="FormatException"/> fra <c>WebEncoders.Base64UrlDecode</c> fanges og vises som fejlbesked
    /// ("Error: Der opstod en fejl ved bekræftelse af din e-mail.").
    /// Siden kaster ingen eksplicitte exceptions. <c>RedirectTo</c> kaster ikke
    /// <c>NavigationException</c>, fordi <c>BlazorDisableThrowNavigationException</c> er <c>true</c>.
    /// </remarks>
    protected override async Task OnInitializedAsync()
    {
        if (UserId is null || Code is null)
        {
            RedirectManager.RedirectTo("");
            return;
        }

        var user = await UserManager.FindByIdAsync(UserId);
        if (user is null)
        {
            HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
            statusMessage = $"Error: Kunne ikke finde bruger med ID {UserId}.";
        }
        else
        {
            string code;
            try
            {
                code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(Code));
            }
            catch (FormatException)
            {
                statusMessage = "Error: Der opstod en fejl ved bekræftelse af din e-mail.";
                return;
            }

            var result = await UserManager.ConfirmEmailAsync(user, code);
            statusMessage = result.Succeeded
                ? "Tak, fordi du bekræftede din e-mail."
                : "Error: Der opstod en fejl ved bekræftelse af din e-mail.";
            confirmationSucceeded = result.Succeeded;
        }
    }
}
