# Dokumentation: AdminAuditLogPage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/admin/audit-log` |
| Filer | `Components\Pages\Admin\AdminAuditLogPage.razor`, `AdminAuditLogPage.razor.cs`, `AdminAuditLogPage.razor.css` |
| Layout | `MyGardenPlanner2026.Components.Layout.AdminLayout` (via `Pages\Admin\_Imports.razor`), som selv har `@layout MainLayout` |
| Render mode | `InteractiveServer` (`@rendermode` på siden) |
| Adgang | `[Authorize(Policy = RequireAuditViewerPolicy)]` ("RequireAuditViewer": JIT-rolle `AuditViewer`, direkte eller via aktiv JIT, plus `MfaRequirement`) |

## Funktionalitet
Skrivebeskyttet søgning og filtrering i revisionsloggen (`admin.AuditLogs`) med paginering, detaljemodal med Old/New JSON, eksport (CSV/JSON/Excel) og liste over baggrundseksportjobs. Brugerens sidste filter og sidestørrelse gemmes og genindlæses ved næste besøg. Sidens eneste `h1` er "AuditLog". Titel: "AuditLog – MyGardenPlanner".

## Primære filer
AdminAuditLogPage.razor / .razor.cs / .razor.css

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuditLogFilterBar` (`Components\Domain\Admin`) | `InitialFilter: AuditLogFilterDto` (`[EditorRequired]`), `EntityNameOptions: IReadOnlyList<string>` (`[EditorRequired]`), `OnSearch: EventCallback<AuditLogFilterDto>`. Renderes først, når `filterReady` er sand. | Ingen (næste iteration) |
| `AuditLogResultsTable` | `Result: AuditLogQueryResultDto?`, `OnPageChanged: EventCallback<int>`, `OnViewDetails: EventCallback<AuditLogEntryDto>` | Ingen (næste iteration) |
| `AuditLogExportPanel` | `CurrentFilter: AuditLogFilterDto` (`[EditorRequired]`), `OnJobEnqueued: EventCallback` | Ingen (næste iteration) |
| `AuditLogExportJobsPanel` (`@ref`) | Ingen parametre. Offentlig metode `RefreshAsync()` kaldes af siden. | Ingen (næste iteration) |
| `AuditLogDetailModal` | `Entry: AuditLogEntryDto?`, `IsOpen: bool`, `OnClose: EventCallback` | Ingen (næste iteration) |
| `AdminLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`). Indeholder `AdminNavMenu` | Ingen (næste iteration) |
| `MainLayout` (indirekte via `AdminLayout`) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IAuditLogQueryService` (impl. `AuditLogQueryService`) | Service | `GetDistinctEntityNamesAsync()`, `SearchAsync(filter)` |
| `IAuditLogViewerPreferenceService` (impl. `AuditLogViewerPreferenceService`) | Service | `GetAsync(userId)`, `SaveAsync(userId, preference)` |
| `AuditLogFilterDto` | DTO | Alle felter. Siden bruger `with { PageNumber, PageSize }`. Standardfilter: `new(null, null, null, null, null, null, null)` (PageNumber 1, PageSize 25, SortDescending true). |
| `AuditLogViewerPreferenceDto` | DTO | `PageSize`, `LastFilter` |
| `AuditLogQueryResultDto` | DTO | Gemmes som `result` og sendes til `AuditLogResultsTable` |
| `AuditLogEntryDto` | DTO | Valgt række til detaljemodalen (`selectedEntryForDetail`) |
| `AuthenticationState` (cascading `Task<AuthenticationState>?`) | Framework | Bruges kun via `CurrentUserIdResolver` |
| `AuthorizationServicesExtensions.RequireAuditViewerPolicy` | Konstant | Policynavn i `[Authorize]` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `CurrentUserIdResolver.ResolveAsync` (`Components\Account\Shared`) | Ekstern | `authenticationStateTask: Task<AuthenticationState>?`. Returnerer `NameIdentifier`-claim eller `null`. |
| `RunSearchAsync` | Intern | Ingen. Kører søgning med `currentFilter` og sætter `result`. |
| `SavePreferenceAsync` | Intern | Ingen. Gemmer sidestørrelse og filter for den aktuelle bruger. |
| `HandleJobEnqueuedAsync` | Intern | Ingen. Kalder `exportJobsPanel.RefreshAsync()`. |
| `HandleCloseDetail` | Intern | Ingen. Sætter `showDetailModal = false`. |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen i siden selv | – | – | – |

Links i underkomponenter dokumenteres dér (næste iteration):
* `AuditLogExportPanel` åbner `/admin/audit-log/export` via `window.open` (JS).
* `AuditLogExportJobsPanel` har `href` til `/admin/audit-log/export-jobs/{id}/download`, kun hvis jobbet kan downloades.
* Links i `AdminLayout`/`AdminNavMenu` hører til layoutet.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i `AdminAuditLogPage` | – | Ingen poster i Logging Event Ids.md for siden. Ingen dubletter. Se åbne punkter. |

EventId 1042-1046 og 1157 (`AuditLogExportPanel`) og 1047-1052, 1158 (`AuditLogEndpointsExtension`) hører til underkomponenter/endpoints.

## XML-dokumentation
* Opdaterede medlemmer: `AdminAuditLogPage` (klasse), `OnInitializedAsync`, `RunSearchAsync`, `HandleSearchAsync`, `HandlePageChangedAsync`, `SavePreferenceAsync`, `HandleViewDetails`.
* Udeladt (private): `[Inject]`-properties `QueryService` og `PreferenceService`, `[CascadingParameter] AuthenticationStateTask`, felterne, `HandleJobEnqueuedAsync` og `HandleCloseDetail`. Begrundelse: ikke bedt om, og siden har ingen `[Parameter]`.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `AdminAuditLogPage.razor` l. 7 (`container-fluid px-3 px-md-4`) | Hardkodning | Bootstrap-container med hardkodet horisontal padding (1rem/1,5rem, skifter ved Bootstraps md = 768 px, ikke ved designets 940 px). `AdminLayout.razor.css` (`.admin-layout-row`) giver allerede sideindrykning via `--mgp-page-x`, så indrykningen lægges to gange. Samme mønster som D1 i terms.md. | Fjern `container-fluid px-3 px-md-4` og lad `--mgp-page-x` styre indrykningen. |
| D2 | `AdminAuditLogPage.razor.css` l. 2-5 (`display: grid; gap: var(--mgp-space-lg)`) | Dublet | Samme regler som den globale utility `.stack-lg` i `layout-shell.css`. | Tilføj `stack-lg` på sidens rod-div og fjern `display`/`gap` fra den lokale CSS. |
| D3 | `AdminAuditLogPage.razor.css` l. 3-4 (`padding-top/bottom: var(--mgp-page-y)`) | Dublet (ikke verificeret) | `reset.css` giver `main` `padding: var(--mgp-page-y) var(--mgp-page-x) …`. Hvis `MainLayout` renderer `@Body` i `<main>`, lægges lodret padding to gange. `MainLayout` er ikke læst. | Afklares med `MainLayout.razor`. Hvis bekræftet, fjern padding fra den lokale CSS. Er D1-D3 rettet, kan `AdminAuditLogPage.razor.css` slettes. |
| D4 | `AdminAuditLogPage.razor` l. 8-9 (`<h1>` + `<p class="card-description">`) | Manglende komponent | Sideoverskrift og intro er håndskrevet. `.card-description` er en kortklasse brugt uden for et kort. Appendiks A har `PageHeader` (titel + intro, indeholder sidens `h1`). | Brug `<PageHeader Title="AuditLog" Intro="Søg og filtrér …" />`. `PageHeader` er beskrevet til offentlige sider, så det skal bekræftes, at den passer i admin. |
| D5 | `AdminAuditLogPage.razor.cs` `OnInitializedAsync`/`RunSearchAsync` | Manglende komponent | Ingen UI-tilstand ved fejl i indlæsning/søgning. Appendiks A har `EmptyState` (variant `error`) og `StatusMessage`. JIT-siderne viser "Error: … kunne ikke indlæses". | Fang fejl og vis `StatusMessage` (danger, "Error: …") eller `EmptyState` (`error`). Kræver ændring af E2E, hvis teksten tilføjes. |

## Åbne punkter
* `MainLayout` er ikke læst. D3 er derfor ikke verificeret.
* `@rendermode InteractiveServer` uden `prerender: false`: `OnInitializedAsync` kører formentlig både ved prerender og ved circuit-forbindelse, så de to opslag og præferenceopslaget udføres to gange. Ikke verificeret.
* Ingen fejlhåndtering eller logging på siden. En fejl i `SearchAsync`, `GetAsync` eller `SaveAsync` ender som ubehandlet circuit-fejl (`#blazor-error-ui`). Næste ledige EventId er 1242.
* Præferencen gemmes kun ved "Søg" (`HandleSearchAsync`), ikke ved sideskift. Tilsigtet jf. `AuditLogViewerPreferenceDto` (pagineringsfelter ignoreres).
* `HandlePageChangedAsync` opdaterer `currentFilter`, som sendes til `AuditLogExportPanel.CurrentFilter`. Eksporten ignorerer paginering (jf. E2E-PageIndex: eksporten bruger sidst søgte filter).
* `AuditLogExportPanel` og `AuditLogDetailModal` renderes altid. `AuditLogDetailModal` viser kun indhold, når `IsOpen` og `Entry` er sat.
* Siden har ingen egne links, og logging findes ikke. Underkomponenter dokumenteres i næste iteration.
* E2E-dækning: J1-J4 (`AuditLogFilterTests`, `AdminHandlingerIAuditLogTests`, `AuditLogDetailTests`, `AuditLogEksportTests`, `AuditLogEksportVolumenTests`) og I1/I2 (adgang).