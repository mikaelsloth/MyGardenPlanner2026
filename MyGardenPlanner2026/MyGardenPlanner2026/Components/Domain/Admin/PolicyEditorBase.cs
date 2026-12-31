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
/// Hver editor leverer kun sine felter, service-kaldet og beskeden.
/// </summary>
public abstract class PolicyEditorBase : ComponentBase
{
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
    /// <exception cref="ArgumentOutOfRangeException">En værdi afvises. Fanges af basisklassen.</exception>
    /// <exception cref="Exception">Øvrige fejl fra servicen sendes videre.</exception>
    protected abstract Task UpdateAsync(string userId);

    /// <summary>Logger en afvist opdatering. Hver editor har sit eget EventId.</summary>
    /// <param name="reason">Fejlbeskeden fra valideringen.</param>
    protected abstract void LogSaveRejected(string reason);

    /// <summary>Opretter step-up- og rate limit-guard og indlæser policyen. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når policyen er indlæst.</returns>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    protected override Task OnInitializedAsync()
    {
        StepUpGuard = new StepUpGuard(AuthorizationService, AuthorizationServicesExtensions.RequireRecentAuthenticationPolicy);
        adminActionGuard = new AdminActionGuard(RateLimiter);
        return LoadAsync();
    }

    /// <summary>
    /// Gemmer policyen efter step-up re-autentificering og rate limit-tjek. Gør intet, hvis
    /// <see cref="SaveDisabled"/> er <c>true</c>. Kræver step-up, udskydes gemningen, til modalen
    /// er gennemført. Ingen parametre.
    /// </summary>
    /// <returns>En task, der afsluttes, når policyen er gemt eller afvist, eller modalen er bedt vist.</returns>
    /// <exception cref="ArgumentException">Bruger-id'et er tomt.</exception>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Ændringen kan ikke gemmes.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    /// <exception cref="OperationCanceledException">Et asynkront kald annulleres.</exception>
    /// <exception cref="ObjectDisposedException">Rate limiteren er disposed.</exception>
    /// <exception cref="Exception">Fejl fra autorisation, ændringssignal, sikkerhedsalarm eller
    /// <see cref="OnStatusMessage"/> sendes videre.</exception>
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

            await LoadAsync();
            await OnStatusMessage.InvokeAsync(BuildStatusMessage());
        }
        catch (ArgumentOutOfRangeException ex)
        {
            ErrorMessage = $"Error: {ex.Message}";
            LogSaveRejected(ex.Message);
        }
    }

    /// <summary>Omsætter værdien fra et inputfelt til et heltal.</summary>
    /// <param name="value">Feltets værdi. Må være <c>null</c>.</param>
    /// <returns>Heltallet, eller 0 hvis værdien ikke kan omsættes.</returns>
    protected static int ParseInt(object? value) =>
        int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out var result) ? result : 0;
}