namespace MyGardenPlanner2026.Components.Domain.Admin;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Admin;

/// <summary>
/// Ændring af login rate limit-policyen er en følsom "core policy"-handling (§3.2) og
/// kræver step-up re-autentificering (se <see cref="PolicyEditorBase"/>). Selve forbruget
/// (ReloadableLoginRateLimiter) reagerer på ændringer via IOptionsMonitor.
/// </summary>
public partial class LoginRateLimitEditor
{
    [Inject]
    private ILoginRateLimitPolicyAdminService AdminService { get; set; } = default!;

    [Inject]
    private ILogger<LoginRateLimitEditor> Logger { get; set; } = default!;

    private LoginRateLimitPolicyDto? settings;
    private int permitEdit;
    private int windowEdit;

    /// <summary>Succesbesked uden tidspunkt for login rate limit-policyen. Ingen parametre eller exceptions.</summary>
    /// <value>Den faste gemt-tekst.</value>
    protected override string SavedMessage => "Login rate limit-policyen er opdateret og trådt i kraft.";

    [LoggerMessage(EventId = 1077, Level = LogLevel.Information, Message = "Opdatering af login rate limit-policy afvist: {Reason}")]
    static partial void LoginRateLimitPolicySaveFailed(ILogger logger, string Reason);

    /// <summary>Logger en afvist opdatering af login rate limit-policyen (EventId 1077).</summary>
    /// <param name="reason">Fejlbeskeden fra valideringen.</param>
    /// <exception cref="AggregateException">En eller flere logger-providere fejler.</exception>
    protected override void LogSaveRejected(string reason) => LoginRateLimitPolicySaveFailed(Logger, reason);

    [LoggerMessage(EventId = 1266, Level = LogLevel.Error, Message = "Indlæsning af login rate limit-policy fejlede.")]
    static partial void LoginRateLimitPolicyLoadFailed(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 1267, Level = LogLevel.Error, Message = "Uventet fejl ved opdatering af login rate limit-policy.")]
    static partial void LoginRateLimitPolicySaveUnexpectedFailure(ILogger logger, Exception exception);

    /// <inheritdoc />
    protected override void LogLoadFailed(Exception exception) => LoginRateLimitPolicyLoadFailed(Logger, exception);

    /// <inheritdoc />
    protected override void LogSaveFailed(Exception exception) => LoginRateLimitPolicySaveUnexpectedFailure(Logger, exception);

    /// <summary>Henter login rate limit-policyen og udfylder redigeringsfelterne. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når felterne er udfyldt.</returns>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    protected override async Task LoadAsync()
    {
        settings = await AdminService.GetAsync();
        permitEdit = settings.PermitLimit;
        windowEdit = settings.WindowSeconds;
    }

    /// <summary>Gemmer de redigerede værdier via <see cref="ILoginRateLimitPolicyAdminService"/>.</summary>
    /// <param name="userId">Id på brugeren, der ændrer policyen.</param>
    /// <returns>En task, der afsluttes, når policyen er gemt og sikkerhedsalarmen behandlet.</returns>
    /// <exception cref="ArgumentException">Bruger-id'et er tomt.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Antal forsøg eller vindue er mindre end 1.</exception>
    /// <exception cref="InvalidOperationException">Policyen er ikke seedet.</exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Ændringen kan ikke gemmes.</exception>
    /// <exception cref="System.Data.Common.DbException">Databasen kan ikke læses.</exception>
    /// <exception cref="FormatException">En konfigureret e-mailadresse til alarmen er ugyldig. Policyen er da allerede gemt.</exception>
    protected override Task UpdateAsync(string userId) =>
        AdminService.UpdateAsync(new LoginRateLimitPolicyDto(permitEdit, windowEdit), userId);
}