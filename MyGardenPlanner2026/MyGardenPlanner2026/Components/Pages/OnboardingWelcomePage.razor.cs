namespace MyGardenPlanner2026.Components.Pages;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MyGardenPlanner2026.Components.Account.Shared;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using System.Globalization;

/// <summary>
/// Velkomstside (<c>/onboarding/welcome</c>) for en logget ind bruger uden haveadgang.
/// Tilbyder en gratis sandkasse-have (<see cref="CreateSandboxAsync"/>) eller en betalt have via checkout,
/// og viser en info-banner, hvis brugeren har slettede haver, der kan gendannes (R10.1e).
/// </summary>
public partial class OnboardingWelcomePage
{
    [Inject] private IOnboardingService OnboardingService { get; set; } = default!;
    [Inject] private IGardenRestoreService RestoreService { get; set; } = default!;
    [Inject] private NavigationManager NavigationManager { get; set; } = default!;
    [Inject] private ILogger<OnboardingWelcomePage> Logger { get; set; } = default!;

    [CascadingParameter] private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    private bool isCreatingSandbox;
    private string? errorMessage;
    private IReadOnlyList<RestorableGardenDto> restorableGardens = [];

    private string RestorableNames => string.Join(", ", restorableGardens.Select(g => g.Name));

    private string NearestExpiryLabel =>
        restorableGardens.Min(g => g.ExpiresUtc).UtcDateTime.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + " (UTC)";

    [LoggerMessage(EventId = 1235, Level = LogLevel.Warning, Message = "Gendannelige haver kunne ikke indlæses til velkomstsiden.")]
    static partial void RestorableGardensLoadFailed(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 1236, Level = LogLevel.Error, Message = "Oprettelse af sandkasse-have fejlede for bruger '{UserId}'.")]
    static partial void SandboxCreationFailed(ILogger logger, Exception exception, string UserId);

    [LoggerMessage(EventId = 1237, Level = LogLevel.Warning, Message = "Sandkasse-have kunne ikke oprettes: den aktuelle bruger kunne ikke bestemmes.")]
    static partial void SandboxUserNotResolved(ILogger logger);

    /// <summary>
    /// Henter brugerens gendannelige haver (R10.1e), før siden vises.
    /// Den bekræftede e-mail læses fra den cascadede <c>AuthenticationState</c>. Er e-mailen tom eller
    /// mangler, springes opslaget over, og <c>restorableGardens</c> forbliver tom (ingen banner).
    /// Fejler opslaget, logges det (EventId 1235), banneret udelades, og <c>errorMessage</c> sættes, så resten af siden stadig kan bruges.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når opslaget er gennemført, sprunget over eller fejlet.</returns>
    /// <remarks>
    /// Metoden kaster ikke selv. Alle exceptions undtagen <see cref="OperationCanceledException"/> fanges og logges.
    /// Exceptions fra <c>RestoreEmailHasher</c> er ikke undersøgt.
    /// </remarks>
    protected override async Task OnInitializedAsync()
    {
        try
        {
            // R10.1e: gemte haver kan gendannes via et betalt køb (ikke via prøveperioden).
            var email = await CurrentUserEmailResolver.ResolveAsync(AuthenticationStateTask);
            if (!string.IsNullOrWhiteSpace(email))
            {
                restorableGardens = await RestoreService.GetRestorableGardensAsync(email);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            RestorableGardensLoadFailed(Logger, ex);
            restorableGardens = [];
            errorMessage = "Error: Dine gemte haver kunne ikke indlæses. Du kan stadig komme i gang nedenfor.";
        }
    }

    /// <summary>
    /// Opretter en gratis sandkasse-have til den aktuelle bruger og navigerer til <c>/demo-dashboard</c>.
    /// Nulstiller <c>errorMessage</c> ved start. Kan bruger-ID'et ikke bestemmes, logges det (EventId 1237),
    /// <c>errorMessage</c> sættes til "Error: Kunne ikke bestemme den aktuelle bruger.", og der navigeres ikke.
    /// Fejler oprettelsen, logges det (EventId 1236), <c>errorMessage</c> sættes, og der navigeres ikke.
    /// <c>isCreatingSandbox</c> er <c>true</c> under oprettelsen (knappen viser spinner og er deaktiveret) og
    /// nulstilles altid i <c>finally</c>.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når sandkassen er oprettet og navigationen udløst, eller når fejlbeskeden er sat.</returns>
    /// <remarks>
    /// Metoden kaster ikke selv. Alle exceptions fra
    /// <see cref="MyGardenPlanner2026.Core.Contracts.Onboarding.IOnboardingService.CreateSandboxGardenAsync"/>
    /// (fx <see cref="ArgumentException"/> ved blankt bruger-ID eller <see cref="Microsoft.EntityFrameworkCore.DbUpdateException"/>
    /// fra <c>SaveChangesAsync</c>) undtagen <see cref="OperationCanceledException"/> fanges og logges.
    /// </remarks>
    private async Task CreateSandboxAsync()
    {
        errorMessage = null;

        var userId = await CurrentUserIdResolver.ResolveAsync(AuthenticationStateTask);
        if (userId is null)
        {
            SandboxUserNotResolved(Logger);
            errorMessage = "Error: Kunne ikke bestemme den aktuelle bruger.";
            return;
        }

        isCreatingSandbox = true;
        try
        {
            await OnboardingService.CreateSandboxGardenAsync(userId);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            SandboxCreationFailed(Logger, ex, userId);
            errorMessage = "Error: Sandkasse-haven kunne ikke oprettes. Prøv igen, eller kontakt en administrator.";
            return;
        }
        finally
        {
            isCreatingSandbox = false;
        }

        NavigationManager.NavigateTo("/demo-dashboard");
    }

    private void GoToCheckout() => NavigationManager.NavigateTo("/onboarding/checkout");
}