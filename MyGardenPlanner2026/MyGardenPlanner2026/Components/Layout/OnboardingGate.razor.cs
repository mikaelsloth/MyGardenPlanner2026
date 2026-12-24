namespace MyGardenPlanner2026.Components.Layout;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MyGardenPlanner2026.Components.Account.Shared;
using MyGardenPlanner2026.Core.Contracts.Onboarding;

/// <summary>
/// Gateway-tjek for AppShell-sider. Viser kun <see cref="ChildContent"/>, hvis brugeren har
/// aktiv haveadgang (jf. IGardenAccessQueryService.HasAnyGardenAccessAsync). En bruger uden
/// adgang sendes til onboarding-welcome. Tjekket caches ikke.
/// Anonyme kald til [Authorize]-sider afvises normalt af endpoint-autorisationen før rendering.
/// Når en anonym bruger alligevel frem til komponenten, vises intet indhold.
/// </summary>
public partial class OnboardingGate
{
    [Inject] private IGardenAccessQueryService QueryService { get; set; } = default!;
    [Inject] private NavigationManager NavigationManager { get; set; } = default!;

    [CascadingParameter] private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    /// <summary>
    /// Indholdet, der kun vises, når brugeren har aktiv haveadgang.
    /// </summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    private bool isChecking = true;
    private bool hasAccess;

    [Inject] private ILogger<OnboardingGate> Logger { get; set; } = default!;

    /// <summary>
    /// Finder den aktuelle bruger og tjekker haveadgangen. Navigerer til /onboarding/welcome,
    /// hvis brugeren ikke har adgang. Har ingen parametre og returnerer ingen værdi ud over opgaven.
    /// </summary>
    /// <returns>En opgave, der er færdig, når adgangstjekket er udført.</returns>
    /// <exception cref="ArgumentException">Brugerens id-claim er tomt eller kun blanktegn.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke forespørges.</exception>
    protected override async Task OnParametersSetAsync()
    {
        var userId = await CurrentUserIdResolver.ResolveAsync(AuthenticationStateTask);

        if (userId is null)
        {
            OnboardingGateUserNotResolved(Logger);
            isChecking = false;
            hasAccess = false;
            return;
        }

        hasAccess = await QueryService.HasAnyGardenAccessAsync(userId);
        isChecking = false;

        if (!hasAccess)
        {
            RedirectedToOnboarding(Logger, userId);
            NavigationManager.NavigateTo("/onboarding/welcome");
        }
    }

    [LoggerMessage(EventId = 1242, Level = LogLevel.Information,
        Message = "Bruger {UserId} har ingen haveadgang og sendes til onboarding.")]
    static partial void RedirectedToOnboarding(ILogger logger, string userId);

    [LoggerMessage(EventId = 1243, Level = LogLevel.Warning,
        Message = "OnboardingGate kunne ikke finde bruger-id. Indholdet vises ikke.")]
    static partial void OnboardingGateUserNotResolved(ILogger logger);
}