namespace MyGardenPlanner2026.Components.Domain.Admin;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Admin;

/// <summary>
/// Ændring af admin-API rate limit-policyen er en følsom "core policy"-handling (§3.2)
/// og kræver step-up re-autentificering (se <see cref="PolicyEditorBase"/>).
/// </summary>
public partial class AdminApiRateLimitEditor
{
    [Inject]
    private IAdminApiRateLimitPolicyAdminService AdminService { get; set; } = default!;

    [Inject]
    private ILogger<AdminApiRateLimitEditor> Logger { get; set; } = default!;

    private AdminApiRateLimitPolicyDto? settings;
    private int permitEdit;
    private int windowEdit;
    private int segmentsEdit;

    /// <summary>Succesbesked for admin-API rate limit-policyen, uden tidspunkt. Ingen parametre eller exceptions.</summary>
    /// <value>Den faste gemt-tekst, som basisklassen tilføjer tidspunkt til.</value>
    protected override string SavedMessage => "Admin-API rate limit-policyen er opdateret og trådt i kraft.";

    [LoggerMessage(EventId = 1076, Level = LogLevel.Information, Message = "Opdatering af admin-API rate limit-policy afvist: {Reason}")]
    static partial void AdminApiRateLimitPolicySaveFailed(ILogger logger, string Reason);

    /// <summary>Logger en afvist opdatering af admin-API rate limit-policyen (EventId 1076).</summary>
    /// <param name="reason">Fejlbeskeden fra valideringen.</param>
    /// <exception cref="AggregateException">En logprovider fejler.</exception>
    protected override void LogSaveRejected(string reason) => AdminApiRateLimitPolicySaveFailed(Logger, reason);

    [LoggerMessage(EventId = 1264, Level = LogLevel.Error, Message = "Indlæsning af admin-API rate limit-policy fejlede.")]
    static partial void AdminApiRateLimitPolicyLoadFailed(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 1265, Level = LogLevel.Error, Message = "Uventet fejl ved opdatering af admin-API rate limit-policy.")]
    static partial void AdminApiRateLimitPolicySaveUnexpectedFailure(ILogger logger, Exception exception);

    /// <inheritdoc />
    protected override void LogLoadFailed(Exception exception) => AdminApiRateLimitPolicyLoadFailed(Logger, exception);

    /// <inheritdoc />
    protected override void LogSaveFailed(Exception exception) => AdminApiRateLimitPolicySaveUnexpectedFailure(Logger, exception);

    /// <summary>Henter policyen og udfylder redigeringsfelterne. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når felterne er udfyldt.</returns>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    /// <exception cref="OperationCanceledException">Datakaldet annulleres.</exception>
    protected override async Task LoadAsync()
    {
        settings = await AdminService.GetAsync();
        permitEdit = settings.PermitLimit;
        windowEdit = settings.WindowSeconds;
        segmentsEdit = settings.SegmentsPerWindow;
    }

    /// <summary>Gemmer de redigerede værdier som ny admin-API rate limit-policy.</summary>
    /// <param name="userId">Id på brugeren, der ændrer policyen.</param>
    /// <returns>En task, der afsluttes, når policyen er gemt og sikkerhedsalarmen behandlet.</returns>
    /// <exception cref="ArgumentException">Bruger-id'et er tomt.</exception>
    /// <exception cref="ArgumentOutOfRangeException">En værdi er mindre end 1.</exception>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Ændringen kan ikke gemmes.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    /// <exception cref="OperationCanceledException">Et datakald annulleres.</exception>
    /// <exception cref="FormatException">En e-mailadresse i SMTP-opsætningen er ugyldig. Ændringen er da allerede gemt.</exception>
    protected override Task UpdateAsync(string userId) =>
        AdminService.UpdateAsync(new AdminApiRateLimitPolicyDto(permitEdit, windowEdit, segmentsEdit), userId);
}