namespace MyGardenPlanner2026.Components.Domain.Admin;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Admin;

/// <summary>
/// Ændring af step-up re-autentificeringspolicyen er en følsom "core policy"-handling
/// (§3.2) og kræver step-up re-autentificering (se <see cref="PolicyEditorBase"/>).
/// </summary>
public partial class ReAuthenticationPolicyEditor
{
    private const int MaxAgeMinutes = IReAuthenticationPolicyAdminService.MaxAllowedAgeMinutes;

    [Inject]
    private IReAuthenticationPolicyAdminService AdminService { get; set; } = default!;

    [Inject]
    private ILogger<ReAuthenticationPolicyEditor> Logger { get; set; } = default!;

    private ReAuthenticationPolicyDto? settings;
    private int maxAgeEdit;

    /// <summary>Succesbesked uden tidspunkt. Sendes til siden efter et vellykket gem.</summary>
    /// <value>Gemt-teksten for step-up re-auth-policyen.</value>
    protected override string SavedMessage => "Step-up re-auth-policyen er opdateret og trådt i kraft.";

    [LoggerMessage(EventId = 1074, Level = LogLevel.Information, Message = "Opdatering af step-up re-auth-policy afvist: {Reason}")]
    static partial void ReAuthPolicySaveFailed(ILogger logger, string Reason);

    /// <summary>Logger en afvist opdatering af step-up re-auth-policyen (EventId 1074).</summary>
    /// <param name="reason">Fejlbeskeden fra valideringen.</param>
    protected override void LogSaveRejected(string reason) => ReAuthPolicySaveFailed(Logger, reason);

    [LoggerMessage(EventId = 1260, Level = LogLevel.Error, Message = "Indlæsning af step-up re-auth-policy fejlede.")]
    static partial void ReAuthPolicyLoadFailed(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 1261, Level = LogLevel.Error, Message = "Uventet fejl ved opdatering af step-up re-auth-policy.")]
    static partial void ReAuthPolicySaveUnexpectedFailure(ILogger logger, Exception exception);

    /// <inheritdoc />
    protected override void LogLoadFailed(Exception exception) => ReAuthPolicyLoadFailed(Logger, exception);

    /// <inheritdoc />
    protected override void LogSaveFailed(Exception exception) => ReAuthPolicySaveUnexpectedFailure(Logger, exception);

    /// <summary>Henter step-up re-auth-policyen og nulstiller redigeringsfeltet. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når feltet er udfyldt.</returns>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    protected override async Task LoadAsync()
    {
        settings = await AdminService.GetAsync();
        maxAgeEdit = settings.MaxAgeMinutes;
    }

    /// <summary>Gemmer den redigerede maks. alder via admin-servicen.</summary>
    /// <param name="userId">Id på brugeren, der ændrer policyen.</param>
    /// <returns>En task, der afsluttes, når policyen er gemt, og sikkerhedsalarmen er behandlet.</returns>
    /// <exception cref="ArgumentException">Bruger-id'et er tomt, eller mailkonfigurationen har en tom adresse.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Maks. alder er uden for det tilladte interval, eller SMTP-porten er negativ.</exception>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Ændringen kan ikke gemmes.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    /// <exception cref="AggregateException">Genindlæsning af options fejler efter gem.</exception>
    /// <exception cref="FormatException">En e-mailadresse i konfigurationen er ugyldig.</exception>
    protected override Task UpdateAsync(string userId) =>
        AdminService.UpdateAsync(new ReAuthenticationPolicyDto(maxAgeEdit), userId);
}