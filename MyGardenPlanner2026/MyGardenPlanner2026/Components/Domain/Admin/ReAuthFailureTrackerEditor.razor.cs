namespace MyGardenPlanner2026.Components.Domain.Admin;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Admin;

/// <summary>
/// Ændring af fejl-tracker-policyen er en følsom "core policy"-handling (§3.2) og
/// kræver step-up re-autentificering (se <see cref="PolicyEditorBase"/>).
/// </summary>
public partial class ReAuthFailureTrackerEditor
{
    [Inject]
    private IReAuthFailureTrackerPolicyAdminService AdminService { get; set; } = default!;

    [Inject]
    private ILogger<ReAuthFailureTrackerEditor> Logger { get; set; } = default!;

    private ReAuthFailureTrackerPolicyDto? settings;
    private int thresholdEdit;
    private int windowDaysEdit;

    /// <summary>Succesbesked uden tidspunkt for fejl-tracker-policyen.</summary>
    /// <value>Teksten, der vises efter et vellykket gem.</value>
    protected override string SavedMessage => "Fejl-tracker-policyen er opdateret og trådt i kraft.";

    [LoggerMessage(EventId = 1075, Level = LogLevel.Information, Message = "Opdatering af fejl-tracker-policy afvist: {Reason}")]
    static partial void ReAuthFailureTrackerPolicySaveFailed(ILogger logger, string Reason);

    /// <summary>Logger en afvist opdatering af fejl-tracker-policyen (EventId 1075).</summary>
    /// <param name="reason">Fejlbeskeden fra valideringen.</param>
    protected override void LogSaveRejected(string reason) => ReAuthFailureTrackerPolicySaveFailed(Logger, reason);

    [LoggerMessage(EventId = 1262, Level = LogLevel.Error, Message = "Indlæsning af fejl-tracker-policy fejlede.")]
    static partial void ReAuthFailureTrackerPolicyLoadFailed(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 1263, Level = LogLevel.Error, Message = "Uventet fejl ved opdatering af fejl-tracker-policy.")]
    static partial void ReAuthFailureTrackerPolicySaveUnexpectedFailure(ILogger logger, Exception exception);

    /// <inheritdoc />
    protected override void LogLoadFailed(Exception exception) => ReAuthFailureTrackerPolicyLoadFailed(Logger, exception);

    /// <inheritdoc />
    protected override void LogSaveFailed(Exception exception) => ReAuthFailureTrackerPolicySaveUnexpectedFailure(Logger, exception);

    /// <summary>Henter fejl-tracker-policyen og nulstiller redigeringsfelterne. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når felterne er udfyldt.</returns>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    protected override async Task LoadAsync()
    {
        settings = await AdminService.GetAsync();
        thresholdEdit = settings.Threshold;
        windowDaysEdit = settings.WindowDays;
    }

    /// <summary>Gemmer tærskel og tidsvindue fra redigeringsfelterne.</summary>
    /// <param name="userId">Id på brugeren, der ændrer policyen.</param>
    /// <returns>En task, der afsluttes, når policyen er gemt, og sikkerhedsalarmen er behandlet.</returns>
    /// <exception cref="ArgumentException">Bruger-id'et er tomt.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Tærsklen eller tidsvinduet er under 1.</exception>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Ændringen kan ikke gemmes.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    /// <exception cref="FormatException">En e-mailadresse til sikkerhedsalarmen er ugyldig. Policyen er da allerede gemt.</exception>
    protected override Task UpdateAsync(string userId) =>
        AdminService.UpdateAsync(new ReAuthFailureTrackerPolicyDto(thresholdEdit, windowDaysEdit), userId);
}