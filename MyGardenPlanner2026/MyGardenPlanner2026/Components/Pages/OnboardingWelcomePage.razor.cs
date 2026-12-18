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

    [CascadingParameter] private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    private bool isCreatingSandbox;
    private string? errorMessage;
    private IReadOnlyList<RestorableGardenDto> restorableGardens = [];

    private string RestorableNames => string.Join(", ", restorableGardens.Select(g => g.Name));

    private string NearestExpiryLabel =>
        restorableGardens.Min(g => g.ExpiresUtc).UtcDateTime.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + " (UTC)";

    /// <summary>
    /// Henter brugerens gendannelige haver (R10.1e), før siden vises.
    /// Den bekræftede e-mail læses fra den cascadede <c>AuthenticationState</c>. Er e-mailen tom eller
    /// mangler, springes opslaget over, og <c>restorableGardens</c> forbliver tom (ingen banner).
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når opslaget er gennemført eller sprunget over.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Databasefejl (fx <c>SqlException</c>) fra
    /// <see cref="MyGardenPlanner2026.Core.Contracts.Account.IGardenRestoreService.GetRestorableGardensAsync"/>.
    /// Fanges ikke her og ender som en ubehandlet fejl i kredsløbet.
    /// </exception>
    /// <remarks>
    /// Servicens <see cref="System.ArgumentException"/> ved tom e-mail kan ikke opstå, fordi kaldet er beskyttet
    /// af <c>string.IsNullOrWhiteSpace</c>. Exceptions fra <c>RestoreEmailHasher</c> er ikke undersøgt.
    /// </remarks>
    protected override async Task OnInitializedAsync()
    {
        // R10.1e: gemte haver kan gendannes via et betalt køb (ikke via prøveperioden).
        var email = await CurrentUserEmailResolver.ResolveAsync(AuthenticationStateTask);
        if (!string.IsNullOrWhiteSpace(email))
        {
            restorableGardens = await RestoreService.GetRestorableGardensAsync(email);
        }
    }

    /// <summary>
    /// Opretter en gratis sandkasse-have til den aktuelle bruger og navigerer til <c>/demo-dashboard</c>.
    /// Nulstiller <c>errorMessage</c> ved start. Kan bruger-ID'et ikke bestemmes, sættes
    /// <c>errorMessage</c> til "Error: Kunne ikke bestemme den aktuelle bruger.", og der navigeres ikke.
    /// <c>isCreatingSandbox</c> er <c>true</c> under oprettelsen (knappen viser spinner og er deaktiveret) og
    /// nulstilles altid i <c>finally</c>.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når sandkassen er oprettet og navigationen udløst, eller når fejlbeskeden er sat.</returns>
    /// <exception cref="System.ArgumentException">
    /// Implicit fra <see cref="MyGardenPlanner2026.Core.Contracts.Onboarding.IOnboardingService.CreateSandboxGardenAsync"/>,
    /// hvis bruger-ID'et er tomt eller kun whitespace (claim'et findes, men er blankt).
    /// </exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">
    /// Implicit fra <c>SaveChangesAsync</c> i <c>OnboardingService.CreateSandboxGardenAsync</c>, hvis have, medlemskab
    /// eller entitlement ikke kan gemmes. Fanges ikke her.
    /// </exception>
    /// <remarks>Metoden kaster ikke selv. Der er ingen <c>catch</c>, så fejl når kredsløbet ubehandlet.</remarks>
    private async Task CreateSandboxAsync()
    {
        errorMessage = null;

        var userId = await CurrentUserIdResolver.ResolveAsync(AuthenticationStateTask);
        if (userId is null)
        {
            errorMessage = "Error: Kunne ikke bestemme den aktuelle bruger.";
            return;
        }

        isCreatingSandbox = true;
        try
        {
            await OnboardingService.CreateSandboxGardenAsync(userId);
            NavigationManager.NavigateTo("/demo-dashboard");
        }
        finally
        {
            isCreatingSandbox = false;
        }
    }

    private void GoToCheckout() => NavigationManager.NavigateTo("/onboarding/checkout");
}