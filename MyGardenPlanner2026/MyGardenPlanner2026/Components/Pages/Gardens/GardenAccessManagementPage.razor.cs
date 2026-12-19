namespace MyGardenPlanner2026.Components.Pages.Gardens;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MyGardenPlanner2026.Components.Account.Shared;
using MyGardenPlanner2026.Configuration.Extensions;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using MyGardenPlanner2026.Core.Entities.Common;

/// <summary>
/// Administrationsside for adgang til én have (<c>/gardens/{GardenId}/access</c>). Viser medlemmer
/// og invitationer, opretter invitationer og tilbagekalder afventende invitationer. Kræver login og
/// medlemskab af haven (<see cref="AuthorizationServicesExtensions.RequireGardenMemberPolicy"/>).
/// </summary>
public partial class GardenAccessManagementPage
{
    /// <summary>Id på haven, hvis adgang administreres. Kommer fra routeparameteren <c>{GardenId:guid}</c>.</summary>
    [Parameter] public Guid GardenId { get; set; }

    [Inject] private IGardenAccessQueryService QueryService { get; set; } = default!;
    [Inject] private IOnboardingService OnboardingService { get; set; } = default!;
    [Inject] private IAuthorizationService AuthorizationService { get; set; } = default!;
    [Inject] private ILogger<GardenAccessManagementPage> Logger { get; set; } = default!;

    [LoggerMessage(EventId = 1240, Level = LogLevel.Information, Message = "Adgang til haveadgangssiden for have '{GardenId}' afvist for bruger '{UserId}'.")]
    private static partial void GardenAccessDenied(ILogger logger, Guid gardenId, string? userId);

    [CascadingParameter] private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    private bool isLoading = true;
    private bool isAuthorized;
    private string? currentUserId;
    private GardenMembershipDto? currentMembership;
    private GardenSummaryDto? garden;
    private IReadOnlyList<GardenMembershipDto> members = [];
    private IReadOnlyList<GardenInvitationDto> invitations = [];
    private FreeInvitationQuotaDto freeQuota = new(0, 0, 0);
    private string? statusMessage;
    private CreateInvitationResultDto? lastResult;
    private string? lastInvitedEmail;

    private bool CanManageAllInvitations =>
        currentMembership is { Layer: GardenAccessLevel.HaveArkitekt, Category: AccessCategory.Administrator };

    /// <summary>
    /// Indlæser siden: finder den aktuelle bruger, tjekker havemedlemskab via policyen
    /// <c>RequireGardenMember</c> (med <see cref="GardenId"/> som ressource) og henter havens resumé,
    /// brugerens medlemskab, medlemmer, invitationer og gratis invitationskvote.
    /// Kan brugeren ikke bestemmes, eller opfyldes policyen ikke, sættes <c>isAuthorized = false</c>,
    /// og der hentes ingen havedata.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når indlæsningen er afsluttet.</returns>
    /// <exception cref="InvalidOperationException">
    /// Implicit: fra <c>AuthorizeAsync</c>, hvis policyen ikke er registreret, og fra
    /// <c>GetMembershipAsync</c> (i handleren og i siden) samt <c>GetGardenSummaryAsync</c>, hvis flere rækker matcher (<c>SingleOrDefaultAsync</c>).
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Implicit: fra <see cref="ReloadDataAsync"/>, hvis bruger-id er en tom streng.
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">Implicit: databasefejl i opslagene.</exception>
    protected override async Task OnInitializedAsync()
    {
        currentUserId = await CurrentUserIdResolver.ResolveAsync(AuthenticationStateTask);

        if (currentUserId is null || AuthenticationStateTask is null)
        {
            GardenAccessDenied(Logger, GardenId, currentUserId);
            isAuthorized = false;
            isLoading = false;
            return;
        }

        var authState = await AuthenticationStateTask;
        var authResult = await AuthorizationService.AuthorizeAsync(
            authState.User, GardenId, AuthorizationServicesExtensions.RequireGardenMemberPolicy);

        isAuthorized = authResult.Succeeded;

        if (!isAuthorized)
        {
            GardenAccessDenied(Logger, GardenId, currentUserId);
            isLoading = false;
            return;
        }

        garden = await QueryService.GetGardenSummaryAsync(GardenId);
        currentMembership = await QueryService.GetMembershipAsync(GardenId, currentUserId);
        await ReloadDataAsync();

        isLoading = false;
    }

    /// <summary>
    /// Genindlæser medlemmer, invitationer og den aktuelle brugers gratis invitationskvote for
    /// <see cref="GardenId"/>. Forudsætter, at <c>currentUserId</c> er sat.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når alle tre opslag er afsluttet.</returns>
    /// <exception cref="ArgumentException">
    /// Implicit: fra <c>GetFreeInvitationQuotaAsync</c>, hvis bruger-id er null (<see cref="ArgumentNullException"/>) eller blankt.
    /// </exception>
    /// <exception cref="System.Data.Common.DbException">Implicit: databasefejl i opslagene.</exception>
    private async Task ReloadDataAsync()
    {
        members = await QueryService.GetMembersAsync(GardenId);
        invitations = await QueryService.GetInvitationsAsync(GardenId);
        freeQuota = await OnboardingService.GetFreeInvitationQuotaAsync(GardenId, currentUserId!);
    }

    /// <summary>
    /// Callback fra <c>GardenInvitationForm.OnInvitationCreated</c>. Gemmer resultatet til visning i
    /// <c>InvitationLinkCard</c>, sætter statusbeskeden og genindlæser data.
    /// </summary>
    /// <param name="created">Resultatet af oprettelsen (<c>Result</c>) og den inviterede e-mail (<c>Email</c>).</param>
    /// <returns>Den <see cref="Task"/>, som <see cref="ReloadDataAsync"/> returnerer.</returns>
    /// <exception cref="ArgumentException">Implicit: som beskrevet for <see cref="ReloadDataAsync"/>.</exception>
    /// <exception cref="System.Data.Common.DbException">Implicit: databasefejl ved genindlæsning. Invitationen er da allerede oprettet.</exception>
    private Task HandleInvitationCreatedAsync((CreateInvitationResultDto Result, string Email) created)
    {
        lastResult = created.Result;
        lastInvitedEmail = created.Email;
        statusMessage = $"Invitation sendt til {created.Email}.";
        return ReloadDataAsync();
    }

    /// <summary>
    /// Tilbagekalder en invitation via <c>IOnboardingService.RevokeInvitationAsync</c>, sætter
    /// statusbeskeden og genindlæser data. Fejl fanges ikke.
    /// </summary>
    /// <param name="invitationId">Id på den invitation, der skal tilbagekaldes.</param>
    /// <returns>En <see cref="Task"/>, der fuldføres, når tilbagekaldelsen og genindlæsningen er afsluttet.</returns>
    /// <exception cref="InvalidOperationException">
    /// Implicit: fra <c>RevokeInvitationAsync</c>, hvis invitationen ikke findes, eller hvis den allerede er accepteret.
    /// </exception>
    /// <exception cref="ArgumentException">Implicit: hvis bruger-id er null eller blankt, og som beskrevet for <see cref="ReloadDataAsync"/>.</exception>
    /// <exception cref="System.Data.Common.DbException">Implicit: databasefejl.</exception>
    private async Task HandleRevokeAsync(Guid invitationId)
    {
        await OnboardingService.RevokeInvitationAsync(invitationId, currentUserId!);
        statusMessage = "Invitationen er tilbagekaldt.";
        await ReloadDataAsync();
    }
}