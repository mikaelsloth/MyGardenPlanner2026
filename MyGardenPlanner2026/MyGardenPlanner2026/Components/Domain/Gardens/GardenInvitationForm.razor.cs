namespace MyGardenPlanner2026.Components.Domain.Gardens;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using MyGardenPlanner2026.Core.Entities.Common;

/// <summary>
/// Formular til oprettelse af en ny haveinvitation. TargetLayer/TargetCategory-valg
/// begrænses altid til afsenderens (RequesterMembership) egne rettigheder — det samme
/// håndhæves serverside i OnboardingService som en sikkerhedsforanstaltning mod
/// manipuleret klientdata.
/// </summary>
public partial class GardenInvitationForm
{
    [Inject] private IOnboardingService OnboardingService { get; set; } = default!;
    [Inject] private ILogger<GardenInvitationForm> Logger { get; set; } = default!;

    [LoggerMessage(EventId = 1252, Level = LogLevel.Error, Message = "Uventet fejl ved oprettelse af invitation til have '{GardenId}' for bruger '{UserId}'.")]
    private static partial void InvitationSubmitFailed(ILogger logger, Exception exception, Guid gardenId, string userId);

    /// <summary>Id på den have, der inviteres til.</summary>
    [Parameter, EditorRequired] public Guid GardenId { get; set; }

    /// <summary>
    /// Afsenderens medlemskab af haven. Bestemmer loftet for valg af niveau og adgangskategori
    /// samt forvalget.
    /// </summary>
    [Parameter, EditorRequired] public GardenMembershipDto RequesterMembership { get; set; } = default!;

    /// <summary>Afsenderens kvote af gratis invitationer for haven.</summary>
    [Parameter, EditorRequired] public FreeInvitationQuotaDto FreeQuota { get; set; } = default!;

    /// <summary>
    /// Udløses, når en invitation er oprettet, med resultatet (<c>Result</c>) og den inviterede
    /// e-mail (<c>Email</c>).
    /// </summary>
    [Parameter] public EventCallback<(CreateInvitationResultDto Result, string Email)> OnInvitationCreated { get; set; }

    private string email = string.Empty;
    private GardenAccessLevel selectedLayer;
    private AccessCategory selectedCategory;
    private bool allowSelfUpgrade;
    private bool useFreeSlot;
    private bool isSubmitting;
    private string? errorMessage;

    /// <summary>
    /// Forvælger niveau og adgangskategori til afsenderens egne. Kører, hver gang parametrene sættes,
    /// og overskriver derfor et eventuelt brugervalg.
    /// </summary>
    /// <exception cref="NullReferenceException">Implicit: hvis <see cref="RequesterMembership"/> er <c>null</c>.</exception>
    protected override void OnParametersSet()
    {
        selectedLayer = RequesterMembership.Layer;
        selectedCategory = RequesterMembership.Category;
    }

    /// <summary>De niveauer, afsenderen må invitere til: eget niveau og lavere adgang (højere talværdi).</summary>
    /// <returns>En doven sekvens af <see cref="GardenAccessLevel"/>.</returns>
    /// <exception cref="NullReferenceException">Implicit: ved gennemløb, hvis <see cref="RequesterMembership"/> er <c>null</c>.</exception>
    private IEnumerable<GardenAccessLevel> AllowedLayers =>
        Enum.GetValues<GardenAccessLevel>().Where(l => (int)l >= (int)RequesterMembership.Layer);

    /// <summary>De adgangskategorier, afsenderen må invitere til: egen kategori og lavere.</summary>
    /// <returns>En doven sekvens af <see cref="AccessCategory"/>.</returns>
    /// <exception cref="NullReferenceException">Implicit: ved gennemløb, hvis <see cref="RequesterMembership"/> er <c>null</c>.</exception>
    private IEnumerable<AccessCategory> AllowedCategories =>
        Enum.GetValues<AccessCategory>().Where(c => (int)c <= (int)RequesterMembership.Category);

    /// <summary>Angiver, om en gratis invitation kan bruges med det aktuelle valg.</summary>
    /// <returns>
    /// <c>true</c>, hvis der er gratis invitationer tilbage, og valgt niveau og kategori svarer til
    /// afsenderens egne; ellers <c>false</c>.
    /// </returns>
    /// <exception cref="NullReferenceException">
    /// Implicit: hvis <see cref="FreeQuota"/> er <c>null</c>, eller hvis der er kvote tilbage, og
    /// <see cref="RequesterMembership"/> er <c>null</c>.
    /// </exception>
    private bool CanUseFreeSlot =>
        FreeQuota.RemainingFreeSlots > 0
        && selectedLayer == RequesterMembership.Layer
        && selectedCategory == RequesterMembership.Category;

    /// <summary>
    /// Validerer, at e-mail er udfyldt, opretter invitationen med 7 dages gyldighed, rydder formularen
    /// og udløser <see cref="OnInvitationCreated"/>. Metoden har ingen parametre.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når afsendelsen er behandlet.</returns>
    /// <exception cref="OperationCanceledException">Implicit: hvis servicekaldet annulleres.</exception>
    /// <exception cref="Exception">Implicit: fejl fra <see cref="OnInvitationCreated"/> sendes videre.</exception>
    private async Task SubmitAsync()
    {
        errorMessage = null;

        if (string.IsNullOrWhiteSpace(email))
        {
            errorMessage = "Angiv venligst modtagerens e-mail.";
            return;
        }

        isSubmitting = true;
        try
        {
            var maxLayer = allowSelfUpgrade ? RequesterMembership.Layer : selectedLayer;
            var maxCategory = allowSelfUpgrade ? RequesterMembership.Category : selectedCategory;

            var request = new CreateInvitationRequestDto(
                GardenId, RequesterMembership.UserId, email,
                selectedLayer, selectedCategory, maxLayer, maxCategory,
                AllowSelfUpgrade: allowSelfUpgrade,
                UseFreeSlot: useFreeSlot && CanUseFreeSlot,
                ValidFor: TimeSpan.FromDays(7));

            var result = await TryCreateInvitationAsync(request);
            if (result is null)
            {
                return;
            }

            var invitedEmail = email;
            email = string.Empty;
            allowSelfUpgrade = false;
            useFreeSlot = false;

            await OnInvitationCreated.InvokeAsync((result, invitedEmail));
        }
        finally
        {
            isSubmitting = false;
        }
    }

    /// <summary>
    /// Opretter invitationen og omsætter fejl til en fejlbesked i formularen.
    /// Uventede fejl logges med EventId 1252.
    /// </summary>
    /// <param name="request">Oplysningerne om invitationen.</param>
    /// <returns>Resultatet, eller <c>null</c> hvis oprettelsen fejlede.</returns>
    /// <exception cref="OperationCanceledException">Implicit: annullering fanges ikke.</exception>
    private async Task<CreateInvitationResultDto?> TryCreateInvitationAsync(CreateInvitationRequestDto request)
    {
        try
        {
            return await OnboardingService.CreateInvitationAsync(request);
        }
        catch (InvalidOperationException ex)
        {
            errorMessage = ex.Message;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            InvitationSubmitFailed(Logger, ex, request.GardenId, request.InvitedByUserId);
            errorMessage = "Invitationen kunne ikke oprettes. Prøv igen.";
        }

        return null;
    }
}