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
| Loading / error | Ingen egen visning. Fejl under initialisering håndteres ikke |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IAuditLogExportJobService` | Service (kontrakt) | `CountUnseenCompletedAsync(userId)` |
| `IAuthorizationService` | Service (framework) | `AuthorizeAsync(user, resource: null, policyName)` |
| `AuthorizationServicesExtensions` | Konfiguration | `RequireGlobalAdminPolicy`, `RequirePolicyAdminPolicy`, `RequireAnyAdminRolePolicy`, `RequireAuditViewerPolicy` |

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
| 1244 (forslag) | `UnseenExportJobCountFailed` / `OnInitializedAsync` | Error | mangler |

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
| ANM-07 | AdminNavMenu.razor, linje 9 | Afvigelse (Appendiks A, NavMenu `collapsed`) | Label er ikke pakket i `.nav-label`, så den skjules ikke i en sammenfoldet sidebar | `<span class="nav-label">@item.Label</span>`, hvis menuen skal kunne foldes sammen |
| ANM-08 | print.css | Afvigelse (Appendiks A, print) | `.admin-nav-menu` er ikke på listen over skjulte elementer. Menuen skrives ud, medmindre AdminLayout skjuler den (ikke verificeret) | Tilføj `screen-only` på `<nav>` |

## Åbne punkter
* Fejler `CountUnseenCompletedAsync`, fanges undtagelsen ikke. Da menuen ligger i AdminLayout, kan det vælte admin-siderne. Forslag: try/catch med log 1244, og skjul badgen.
* `CountUnseenCompletedAsync` kaldes uden `CancellationToken`.
* EventId 1242 og 1243 står ikke i den medsendte `Logging Event Ids.md` (sidste er 1241).
* AdminLayout.razor er ikke gennemgået (ANM-07 og ANM-08 afhænger af den).
