namespace MyGardenPlanner2026.Components.Layout;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MyGardenPlanner2026.Components.Account.Shared;
using MyGardenPlanner2026.Configuration.Extensions;
using MyGardenPlanner2026.Core.Contracts.Admin;

/// <summary>
/// Viser kun links til admin-sider, som den aktuelle bruger har adgang til.
/// Adgang afgøres pr. side ved at spørge den relevante AuthorizationPolicy
/// direkte (samme policies som sidernes egne [Authorize]-attributter), så
/// synligheden automatisk følger både direkte rolle-medlemskab og aktiv
/// JIT-eskalering uden at duplikere den logik her (se JitRoleAuthorizationHandler
/// / AnyAdminRoleAuthorizationHandler).
/// </summary>
public partial class AdminNavMenu
{
    /// <summary>
    /// Et menupunkt i admin-navigationen.
    /// </summary>
    /// <param name="Href">Relativ route til admin-siden.</param>
    /// <param name="Label">Den viste linktekst.</param>
    /// <param name="PolicyName">Navnet på den AuthorizationPolicy, brugeren skal opfylde for at se linket.</param>
    private sealed record AdminNavItem(string Href, string Label, string PolicyName);

    /// <summary>
    /// Alle admin-menupunkter i visningsrækkefølge, før der filtreres efter brugerens adgang.
    /// </summary>
    private static readonly AdminNavItem[] AllItems =
    [
        new("admin/subscriptions", "Abonnementer", AuthorizationServicesExtensions.RequireGlobalAdminPolicy),
        new("admin/security-policies", "Sikkerhedspolicies", AuthorizationServicesExtensions.RequirePolicyAdminPolicy),
        new("admin/jit-requests", "JIT-adgang", AuthorizationServicesExtensions.RequireAnyAdminRolePolicy),
        new("admin/audit-log", "AuditLog", AuthorizationServicesExtensions.RequireAuditViewerPolicy)
    ];

    private const string AuditLogHref = "admin/audit-log";

    [Inject]
    private IAuditLogExportJobService ExportJobService { get; set; } = default!;

    private int unseenExportJobCount;

    [Inject]
    private IAuthorizationService AuthorizationService { get; set; } = default!;

    [Inject]
    private ILogger<AdminNavMenu> Logger { get; set; } = default!;

    [CascadingParameter]
    private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    private IReadOnlyList<AdminNavItem> visibleItems = [];

    /// <summary>
    /// Finder de synlige menupunkter. Har brugeren adgang til AuditLog og et bruger-id,
    /// hentes også antallet af færdige eksportjobs, der ikke er set.
    /// Fejler optællingen, logges fejlen, og menuen vises uden badge.
    /// </summary>
    /// <returns>En task, der fuldføres, når initialiseringen er færdig.</returns>
    /// <exception cref="System.InvalidOperationException">Implicit: en policy i <see cref="AllItems"/> er ikke registreret.</exception>
    protected override async Task OnInitializedAsync()
    {
        visibleItems = await ResolveVisibleItemsAsync();

        if (visibleItems.Any(i => i.Href == AuditLogHref))
        {
            var userId = await CurrentUserIdResolver.ResolveAsync(AuthenticationStateTask);
            if (userId is not null)
            {
                try
                {
                    unseenExportJobCount = await ExportJobService.CountUnseenCompletedAsync(userId);
                }
                catch (Exception ex)
                {
                    LogUnseenExportJobCountFailed(Logger, ex);
                }
            }
        }
    }

    /// <summary>
    /// Filtrerer <see cref="AllItems"/> efter de policies, den aktuelle bruger opfylder.
    /// </summary>
    /// <returns>De tilladte menupunkter i samme rækkefølge. Tom liste, hvis der ingen auth-state er.</returns>
    /// <exception cref="System.InvalidOperationException">Implicit: en policy er ikke registreret.</exception>
    private async Task<IReadOnlyList<AdminNavItem>> ResolveVisibleItemsAsync()
    {
        if (AuthenticationStateTask is null)
        {
            return [];
        }

        var authState = await AuthenticationStateTask;
        var visible = new List<AdminNavItem>();

        foreach (var item in AllItems)
        {
            var result = await AuthorizationService.AuthorizeAsync(authState.User, resource: null, item.PolicyName);
            if (result.Succeeded)
            {
                visible.Add(item);
            }
        }

        return visible;
    }

    [LoggerMessage(EventId = 1244, Level = LogLevel.Error,
    Message = "Antallet af usete eksportjobs kunne ikke hentes.")]
    static partial void LogUnseenExportJobCountFailed(ILogger logger, Exception exception);
}