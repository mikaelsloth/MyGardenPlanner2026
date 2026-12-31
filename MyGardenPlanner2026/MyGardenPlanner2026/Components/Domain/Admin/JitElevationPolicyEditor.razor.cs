namespace MyGardenPlanner2026.Components.Domain.Admin;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Admin;

/// <summary>
/// Ændring af JIT-eskaleringspolicyen er en følsom "core policy"-handling (§3.2) og
/// kræver step-up re-autentificering (se <see cref="PolicyEditorBase"/>).
/// </summary>
public partial class JitElevationPolicyEditor
{
    [Inject]
    private IJitElevationPolicyAdminService AdminService { get; set; } = default!;

    [Inject]
    private ILogger<JitElevationPolicyEditor> Logger { get; set; } = default!;

    private JitElevationPolicyDto? settings;
    private int minEdit;
    private int maxEdit;
    private int sweepEdit;
    private int pendingExpiryEdit;

    /// <inheritdoc />
    protected override string SavedMessage => "JIT-eskaleringspolicyen er opdateret og trådt i kraft.";

    [LoggerMessage(EventId = 1073, Level = LogLevel.Information, Message = "Opdatering af JIT-eskaleringspolicy afvist: {Reason}")]
    static partial void JitPolicySaveFailed(ILogger logger, string Reason);

    /// <summary>Logger en afvist opdatering af JIT-eskaleringspolicyen (EventId 1073).</summary>
    /// <param name="reason">Fejlbeskeden fra valideringen.</param>
    protected override void LogSaveRejected(string reason) => JitPolicySaveFailed(Logger, reason);

    [LoggerMessage(EventId = 1258, Level = LogLevel.Error, Message = "Indlæsning af JIT-eskaleringspolicy fejlede.")]
    static partial void JitPolicyLoadFailed(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 1259, Level = LogLevel.Error, Message = "Uventet fejl ved opdatering af JIT-eskaleringspolicy.")]
    static partial void JitPolicySaveUnexpectedFailure(ILogger logger, Exception exception);

    /// <inheritdoc />
    protected override void LogLoadFailed(Exception exception) => JitPolicyLoadFailed(Logger, exception);

    /// <inheritdoc />
    protected override void LogSaveFailed(Exception exception) => JitPolicySaveUnexpectedFailure(Logger, exception);

    /// <summary>Henter JIT-eskaleringspolicyen og udfylder de fire redigeringsfelter. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når felterne er udfyldt.</returns>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    protected override async Task LoadAsync()
    {
        settings = await AdminService.GetAsync();
        minEdit = settings.MinRequestedMinutes;
        maxEdit = settings.MaxRequestedMinutes;
        sweepEdit = settings.SweepIntervalMinutes;
        pendingExpiryEdit = settings.PendingExpiryHours;
    }

    /// <summary>Gemmer de fire felter som ny JIT-eskaleringspolicy.</summary>
    /// <param name="userId">Id på brugeren, der ændrer policyen.</param>
    /// <returns>En task, der afsluttes, når policyen er gemt, og sikkerhedsalarmen er sendt.</returns>
    /// <exception cref="ArgumentException"><paramref name="userId"/> er tom.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Minutter eller sweep-interval er under 1, minimum er
    /// større end maksimum, eller udløbet er uden for 1-720 timer.</exception>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Ændringen kan ikke gemmes.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    /// <exception cref="OperationCanceledException">Et asynkront kald annulleres.</exception>
    /// <exception cref="AggregateException">En lytter på ændringssignalet fejler. Ændringen er gemt.</exception>
    /// <exception cref="Exception">Fejl fra sikkerhedsalarmen sendes videre. Ændringen er gemt.</exception>
    protected override Task UpdateAsync(string userId) =>
        AdminService.UpdateAsync(new JitElevationPolicyDto(minEdit, maxEdit, sweepEdit, pendingExpiryEdit), userId);
}