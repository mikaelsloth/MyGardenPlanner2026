namespace MyGardenPlanner2026.Components.Domain.Admin;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MyGardenPlanner2026.Components.Account.Shared;
using MyGardenPlanner2026.Configuration.Extensions;
using MyGardenPlanner2026.Core.Contracts.Admin;
using System.Globalization;

/// <summary>
/// Fælles flow for sikkerhedspolicy-editors (§3.2/§4.1): indlæs → Gem → step-up (StepUpGuard)
/// → admin-rate limit (AdminActionGuard) → opdatering → genindlæsning → statusbesked.
/// Hver editor leverer kun sine felter, service-kaldet, beskeden og sine logmetoder.
/// </summary>
public abstract class PolicyEditorBase : ComponentBase
{
    private const string LoadFailedMessage =
        "Error: Policyen kunne ikke indlæses. Genindlæs siden og prøv igen.";

    private const string SaveFailedMessage =
        "Error: Der opstod en fejl under gem. Genindlæs siden for at se, om ændringen er gemt.";

    [Inject]
    protected IAuthorizationService AuthorizationService { get; set; } = default!;

    [Inject]
    protected IAdminActionRateLimiter RateLimiter { get; set; } = default!;

    [Inject]
    protected IServiceProvider ServiceProvider { get; set; } = default!;

    [CascadingParameter]
    protected Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    /// <summary>Modtager succesbeskeden efter et vellykket gem, inkl. tidspunkt i UTC.</summary>
    [Parameter]
    public EventCallback<string> OnStatusMessage { get; set; }

    protected bool IsSaving { get; private set; }

    /// <summary>Gem er deaktiveret, mens gemningen kører, og mens step-up-modalen er åben.</summary>
    /// <value><c>true</c>, hvis et nyt gem ikke må startes.</value>
    protected bool SaveDisabled => IsSaving || StepUpGuard.ShowModal;

    private TimeProvider Clock => ServiceProvider.GetService<TimeProvider>() ?? TimeProvider.System;
    protected string? ErrorMessage { get; private set; }

    protected StepUpGuard StepUpGuard { get; private set; } = default!;

    private AdminActionGuard adminActionGuard = default!;

    /// <summary>Succesbesked uden tidspunkt. Sendes til siden efter et vellykket gem.</summary>
    /// <value>Editorens egen gemt-tekst.</value>
    protected abstract string SavedMessage { get; }

    /// <summary>Henter policyen og nulstiller editorens redigeringsfelter. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når felterne er udfyldt.</returns>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    protected abstract Task LoadAsync();

    /// <summary>Gemmer editorens felter via den konkrete admin-service.</summary>
    /// <param name="userId">Id på brugeren, der ændrer policyen.</param>
    /// <returns>En task, der afsluttes, når policyen er gemt.</returns>
    /// <exception cref="ArgumentException">Bruger-id'et er tomt.</exception>
    /// <exception cref="ArgumentOutOfRangeException">En værdi afvises.</exception>
    /// <exception cref="Exception">Øvrige fejl fra servicen sendes videre.</exception>
    protected abstract Task UpdateAsync(string userId);

    /// <summary>Logger en afvist opdatering. Hver editor har sit eget EventId.</summary>
    /// <param name="reason">Fejlbeskeden fra valideringen.</param>
    protected abstract void LogSaveRejected(string reason);

    /// <summary>Logger en fejlet indlæsning. Hver editor har sit eget EventId.</summary>
    /// <param name="exception">Fejlen fra <see cref="LoadAsync"/>.</param>
    protected abstract void LogLoadFailed(Exception exception);

    /// <summary>Logger en uventet fejl ved gem. Hver editor har sit eget EventId.</summary>
    /// <param name="exception">Fejlen fra gemningen.</param>
    protected abstract void LogSaveFailed(Exception exception);

    /// <summary>Opretter step-up- og rate limit-guard og indlæser policyen. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når policyen er indlæst, eller fejlen er logget.</returns>
    protected override Task OnInitializedAsync()
    {
        StepUpGuard = new StepUpGuard(AuthorizationService, AuthorizationServicesExtensions.RequireRecentAuthenticationPolicy);
        adminActionGuard = new AdminActionGuard(RateLimiter);
        return TryLoadAsync();
    }

    /// <summary>
    /// Gemmer policyen efter step-up re-autentificering og rate limit-tjek. Gør intet, hvis
    /// <see cref="SaveDisabled"/> er <c>true</c>. Kræver step-up, udskydes gemningen, til modalen
    /// er gennemført. Fejl fra selve gemningen logges og vises i editoren. Ingen parametre.
    /// </summary>
    /// <returns>En task, der afsluttes, når policyen er gemt eller afvist, eller modalen er bedt vist.</returns>
    /// <exception cref="ArgumentException">Bruger-id'et er tomt ved rate limit-tjekket.</exception>
    /// <exception cref="OperationCanceledException">Autorisation eller rate limit annulleres.</exception>
    /// <exception cref="ObjectDisposedException">Rate limiteren er disposed.</exception>
    /// <exception cref="Exception">Fejl fra autorisation eller <see cref="OnStatusMessage"/> sendes videre.</exception>
    protected async Task SaveAsync()
    {
        if (SaveDisabled)
        {
            return;
        }

        IsSaving = true;
        try
        {
            await StepUpGuard.RunAsync(AuthenticationStateTask, SaveGuardedAsync);
        }
        finally
        {
            IsSaving = false;
        }
    }

    // Kører også som den udskudte handling, når step-up-modalen er gennemført.
    private async Task SaveGuardedAsync()
    {
        IsSaving = true;
        try
        {
            await adminActionGuard.RunAsync(AuthenticationStateTask, SaveCoreAsync, message => ErrorMessage = message);
        }
        finally
        {
            IsSaving = false;
        }
    }

    private string BuildStatusMessage() =>
        $"{SavedMessage} Gemt kl. {Clock.GetUtcNow().ToString("HH:mm:ss", CultureInfo.InvariantCulture)} UTC.";

    private async Task TryLoadAsync()
    {
        try
        {
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = LoadFailedMessage;
            LogLoadFailed(ex);
        }
    }

    private async Task SaveCoreAsync()
    {
        ErrorMessage = null;
        try
        {
            var userId = await CurrentUserIdResolver.ResolveAsync(AuthenticationStateTask);
            if (userId is null)
            {
                ErrorMessage = AdminActionGuard.UserUnknownMessage;
                return;
            }

            await UpdateAsync(userId);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            ErrorMessage = $"Error: {ex.Message}";
            LogSaveRejected(ex.Message);
            return;
        }
        catch (Exception ex)
        {
            ErrorMessage = SaveFailedMessage;
            LogSaveFailed(ex);
            return;
        }

        await TryLoadAsync();
        await OnStatusMessage.InvokeAsync(BuildStatusMessage());
    }

    /// <summary>Omsætter værdien fra et inputfelt til et heltal.</summary>
    /// <param name="value">Feltets værdi. Må være <c>null</c>.</param>
    /// <returns>Heltallet, eller 0 hvis værdien ikke kan omsættes.</returns>
    protected static int ParseInt(object? value) =>
        int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out var result) ? result : 0;
}