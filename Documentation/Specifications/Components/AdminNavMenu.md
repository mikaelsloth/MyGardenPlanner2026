# Dokumentation: AdminNavMenu

| Felt | Værdi |
| ---- | ---- |
| Bruges af | AdminLayout (`Components\Layout\AdminLayout.razor`, linje 7) |
| Filer | `Components\Layout\AdminNavMenu.razor` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Arvet. Ingen egen `@rendermode`, og `<Routes />` i `App.razor` har heller ingen (statisk SSR) |
| Adgang | Egne tjek: hvert link vises kun, hvis brugeren opfylder linkets AuthorizationPolicy. Siderne beskytter fortsat sig selv |

## Funktionalitet
Viser navigationen til de admin-sider, brugeren har adgang til.
Viser en badge på AuditLog med antal færdige eksportjobs, der ikke er set.

## Primære filer
AdminNavMenu.razor / .razor.cs / .razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| AdminNavMenu | Ingen egne. Kun framework-komponenten `NavLink` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `AuthenticationStateTask` | `Task<AuthenticationState>?`, default `null`, ikke `EditorRequired`. Private `[CascadingParameter]`. Uden værdi vises ingen links |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | - |

## Tilstande

| Tilstande | Beskrivelse |
| ---- | ---- |
| Ingen adgang / ingen auth-state | Tom `<ul>` i `<nav>` |
| Links synlige | Ét link pr. godkendt policy |
| Aktivt link | `NavLink` tilføjer klassen `active` |
| Badge | Vises kun på AuditLog, når antallet er større end 0. Beregnes ved initialisering |
| Loading / error | Ingen egen visning. Fejler optællingen, logges det (1244), og badgen udelades |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IAuditLogExportJobService` | Service (kontrakt) | `CountUnseenCompletedAsync(userId)` |
| `IAuthorizationService` | Service (framework) | `AuthorizeAsync(user, resource: null, policyName)` |
| `AuthorizationServicesExtensions` | Konfiguration | `RequireGlobalAdminPolicy`, `RequirePolicyAdminPolicy`, `RequireAnyAdminRolePolicy`, `RequireAuditViewerPolicy` |
| ILogger<AdminNavMenu> | Service | LogUnseenExportJobCountFailed (intern, logger: ILogger, exception: Exception)

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `AdminNavItem` | Intern (private record) | `Href: string`, `Label: string`, `PolicyName: string` |
| `ResolveVisibleItemsAsync` | Intern | ingen |
| `CurrentUserIdResolver.ResolveAsync` | Ekstern | `authenticationStateTask: Task<AuthenticationState>?` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `admin/subscriptions` | NavLink | `RequireGlobalAdminPolicy` | ingen |
| `admin/security-policies` | NavLink | `RequirePolicyAdminPolicy` | ingen |
| `admin/jit-requests` | NavLink | `RequireAnyAdminRolePolicy` | ingen |
| `admin/audit-log` | NavLink | `RequireAuditViewerPolicy` | ingen |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1244 | `UnseenExportJobCountFailed` / `OnInitializedAsync` | Error | findes |

## XML-dokumentation
* Opdaterede medlemmer: `AdminNavItem`, `AllItems`, `OnInitializedAsync`, `ResolveVisibleItemsAsync`
* Udeladt (internal/protected/private): `AuditLogHref`, `ExportJobService`, `AuthorizationService`, `unseenExportJobCount`, `AuthenticationStateTask`, `visibleItems` (ikke ønsket dokumenteret)
* Klassens eksisterende `<summary>` er uændret

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| ANM-01 | AdminNavMenu.razor.css, linje 1-2 | Dublet | Samme kommentarlinje står to gange | Slet den ene |
| ANM-02 | AdminNavMenu.razor, linje 4 | Dublet | `d-flex flex-column gap-1` svarer til det globale `.stack-2xs` | `class="list-unstyled stack-2xs nav-drawer-list"` |
| ANM-03 | AdminNavMenu.razor, linje 4 | Afvigelse (ubrugt klasse) | `nav-drawer-list` er ikke defineret i de modtagne globale CSS-filer eller i AdminNavMenu.razor.css | Fjern klassen, hvis den ikke er defineret andetsteds med virkning her |
| ANM-04 | AdminNavMenu.razor, linje 12 | Afvigelse (Appendiks A, accessibility) | `aria-label` på et `<span>` uden rolle er ikke tilladt i ARIA og kan blive ignoreret af skærmlæsere, så kun tallet læses op | `aria-hidden="true"` på tallet og tilføj `<span class="sr-only">n nye eksportfiler klar</span>` |
| ANM-05 | navigation.css, linje 29-42 (`.nav-badge`) | Hardkodning | `#653521`, `1.25rem` og `0.35rem` uden token. Farven findes også i `.status-banner-warning` (feedback.css) | Indfør `--mgp-warning-text` i colors.css og brug den begge steder |
| ANM-06 | AdminNavMenu.razor, linje 12 | Manglende komponent | Badgen er rå markup. Appendiks A placerer `NavBadge` under `Badge` | Vurdér `Badge`, hvis den kan gengive samme udseende (ikke verificeret) |
| ANM-07 | print.css / AdminLayout.razor, linje 6-8 | Afvigelse (Appendiks A, print) | Hverken `print.css` eller AdminLayout skjuler `.admin-nav-menu`, så menuen skrives ud | Tilføj `screen-only` på `<nav>` |

## Åbne punkter
* `CountUnseenCompletedAsync` kaldes uden `CancellationToken`.
* EventId 1242 og 1243 står ikke i den medsendte `Logging Event Ids.md` (sidste er 1241).
