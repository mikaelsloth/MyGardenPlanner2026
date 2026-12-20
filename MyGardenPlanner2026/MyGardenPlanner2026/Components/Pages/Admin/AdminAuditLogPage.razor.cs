namespace MyGardenPlanner2026.Components.Pages.Admin;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MyGardenPlanner2026.Components.Account.Shared;
using MyGardenPlanner2026.Components.Domain.Admin;
using MyGardenPlanner2026.Core.Contracts.Admin;

/// <summary>
/// Administrationsside for revisionsloggen (<c>/admin/audit-log</c>). Skrivebeskyttet søgning og
/// filtrering med paginering, detaljevisning af Old/New-værdier, eksport og oversigt over
/// baggrundseksportjobs. Brugerens sidste filter og sidestørrelse gemmes og genindlæses.
/// </summary>
public partial class AdminAuditLogPage
{
    [Inject]
    private IAuditLogQueryService QueryService { get; set; } = default!;

    [Inject]
    private IAuditLogViewerPreferenceService PreferenceService { get; set; } = default!;

    [CascadingParameter]
    private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    private AuditLogFilterDto currentFilter = new(null, null, null, null, null, null, null);
    private IReadOnlyList<string> entityNameOptions = [];
    private AuditLogQueryResultDto? result;
    private AuditLogEntryDto? selectedEntryForDetail;
    private bool filterReady;
    private bool showDetailModal;
    private AuditLogExportJobsPanel exportJobsPanel = default!;

    /// <summary>
    /// Henter de distinkte entitetsnavne til filterets dropdown og indlæser den aktuelle brugers gemte
    /// visningspræference (filter og sidestørrelse). Filterbaren markeres først som klar (<c>filterReady</c>)
    /// bagefter, da den kun synkroniserer fra <c>InitialFilter</c> én gang. Kører til sidst den første søgning.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når første søgning er udført.</returns>
    /// <exception cref="ArgumentException">Kastes af <see cref="IAuditLogViewerPreferenceService.GetAsync"/>, hvis bruger-id'et er tomt eller kun består af blanktegn.</exception>
    /// <exception cref="System.Text.Json.JsonException">Kastes ved indlæsning af præferencen, hvis det gemte filter ikke er gyldig JSON.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Kastes af <see cref="IAuditLogQueryService.SearchAsync"/>, hvis <c>PageNumber</c> eller <c>PageSize</c> er under 1.</exception>
    /// <exception cref="InvalidOperationException">Databasefejl (EF Core/SQL Server) fra <see cref="IAuditLogQueryService"/> og <see cref="IAuditLogViewerPreferenceService"/> sendes videre uden håndtering.</exception>
    protected override async Task OnInitializedAsync()
    {
        entityNameOptions = await QueryService.GetDistinctEntityNamesAsync();

        var userId = await CurrentUserIdResolver.ResolveAsync(AuthenticationStateTask);
        if (userId is not null)
        {
            var preference = await PreferenceService.GetAsync(userId);
            currentFilter = (preference.LastFilter ?? currentFilter) with
            {
                PageNumber = 1,
                PageSize = preference.PageSize
            };
        }

        // AuditLogFilterBar synkroniserer kun ÉN gang fra InitialFilter, så den må først
        // oprettes, når det gemte filter er indlæst.
        filterReady = true;

        await RunSearchAsync();
    }

    /// <summary>
    /// Udfører søgningen med det aktuelle filter (<c>currentFilter</c>) og gemmer resultatet i <c>result</c>.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når resultatet er sat.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Kastes af <see cref="IAuditLogQueryService.SearchAsync"/>, hvis <c>PageNumber</c> eller <c>PageSize</c> i filteret er under 1.</exception>
    /// <exception cref="ArgumentNullException">Kastes af <see cref="IAuditLogQueryService.SearchAsync"/>, hvis filteret er <c>null</c> (kan ikke ske, da <c>currentFilter</c> aldrig er <c>null</c>).</exception>
    /// <exception cref="InvalidOperationException">Databasefejl (EF Core/SQL Server) fra søgningen sendes videre.</exception>
    private async Task RunSearchAsync() =>
        result = await QueryService.SearchAsync(currentFilter);

    /// <summary>
    /// Håndterer "Søg" fra <see cref="AuditLogFilterBar"/>: gør det modtagne filter gældende, kører
    /// søgningen og gemmer derefter brugerens præference.
    /// </summary>
    /// <param name="filter">Det nye filter (<c>PageNumber</c> er 1) udsendt af filterbaren.</param>
    /// <returns>En <see cref="Task"/>, der fuldføres, når søgning og lagring er udført.</returns>
    /// <exception cref="ArgumentNullException">Kastes via <see cref="RunSearchAsync"/>, hvis <paramref name="filter"/> er <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Kastes via <see cref="RunSearchAsync"/> og <see cref="SavePreferenceAsync"/>, hvis <c>PageNumber</c> eller <c>PageSize</c> er under 1.</exception>
    /// <exception cref="ArgumentException">Kastes via <see cref="SavePreferenceAsync"/>, hvis bruger-id'et er tomt eller kun blanktegn.</exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Kastes via <see cref="SavePreferenceAsync"/>, hvis præferencen ikke kan gemmes.</exception>
    private async Task HandleSearchAsync(AuditLogFilterDto filter)
    {
        currentFilter = filter;
        await RunSearchAsync();
        await SavePreferenceAsync();
    }

    /// <summary>
    /// Håndterer sideskift fra <see cref="AuditLogResultsTable"/>: opdaterer sidenummeret i det
    /// gældende filter og kører søgningen igen. Præferencen gemmes ikke ved sideskift.
    /// </summary>
    /// <param name="pageNumber">Det ønskede sidenummer (1-indekseret).</param>
    /// <returns>En <see cref="Task"/>, der fuldføres, når den nye side er indlæst.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Kastes via <see cref="RunSearchAsync"/>, hvis <paramref name="pageNumber"/> er under 1.</exception>
    /// <exception cref="InvalidOperationException">Databasefejl (EF Core/SQL Server) fra søgningen sendes videre.</exception>
    private Task HandlePageChangedAsync(int pageNumber)
    {
        currentFilter = currentFilter with { PageNumber = pageNumber };
        return RunSearchAsync();
    }

    /// <summary>
    /// Gemmer den aktuelle brugers visningspræference (sidestørrelse og senest anvendte filter).
    /// Gør intet, hvis bruger-id'et ikke kan bestemmes.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når præferencen er gemt (eller sprunget over).</returns>
    /// <exception cref="ArgumentException">Kastes af <see cref="IAuditLogViewerPreferenceService.SaveAsync"/>, hvis bruger-id'et er tomt eller kun blanktegn.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Kastes af <see cref="IAuditLogViewerPreferenceService.SaveAsync"/>, hvis <c>PageSize</c> er under 1.</exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Kastes, hvis lagring i databasen fejler (inkl. <c>DbUpdateConcurrencyException</c>).</exception>
    private async Task SavePreferenceAsync()
    {
        var userId = await CurrentUserIdResolver.ResolveAsync(AuthenticationStateTask);
        if (userId is not null)
        {
            await PreferenceService.SaveAsync(
                userId, new AuditLogViewerPreferenceDto(currentFilter.PageSize, currentFilter));
        }
    }

    private Task HandleJobEnqueuedAsync() => exportJobsPanel.RefreshAsync();

    /// <summary>
    /// Åbner detaljemodalen for den valgte revisionslog-række.
    /// </summary>
    /// <param name="entry">Den række, brugeren klikkede "Detaljer" på.</param>
    private void HandleViewDetails(AuditLogEntryDto entry)
    {
        selectedEntryForDetail = entry;
        showDetailModal = true;
    }

    private void HandleCloseDetail() => showDetailModal = false;
}