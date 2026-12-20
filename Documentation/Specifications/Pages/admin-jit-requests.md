# Dokumentation: AdminJitRequestsPage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/admin/jit-requests` |
| Filer | `Components\Pages\Admin\AdminJitRequestsPage.razor` |
| Layout | `MyGardenPlanner2026.Components.Layout.AdminLayout` (via `Components\Pages\Admin\_Imports.razor`), som selv har `MainLayout` som layout |
| Render mode | `InteractiveServer` (`@rendermode` på siden) |
| Adgang | `[Authorize(Policy = AuthorizationServicesExtensions.RequireAnyAdminRolePolicy)]` ("RequireAnyAdminRole"): mindst én af SystemAdmin, DataAdmin, PolicyAdmin, AuditViewer (direkte eller via aktiv JIT-eskalering) + `MfaRequirement` |

## Funktionalitet
Samler to faner for just-in-time-adgang: "Anmod om adgang" (`JitElevationRequestForm`) og "Godkend anmodninger" (`JitElevationApprovalQueue`). Siden ejer fanevalget og den fælles succesbesked, som begge underkomponenter sætter via `OnStatusMessage`. Titel: "JIT-adgang – MyGardenPlanner". Sidens `h1`: "JIT-adgang".

## Primære filer
AdminJitRequestsPage.razor / AdminJitRequestsPage.razor.cs / AdminJitRequestsPage.razor.css

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `JitElevationRequestForm` (`Components\Domain\Admin`) | `OnStatusMessage: EventCallback<string>` | Ingen (næste iteration) |
| `JitElevationApprovalQueue` (`Components\Domain\Admin`) | `OnStatusMessage: EventCallback<string>` | Ingen (næste iteration) |
| `AdminLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `AdminNavMenu` (indirekte via `AdminLayout`) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

Siden injicerer ingen services. Al dataadgang ligger i underkomponenterne (`IJitElevationService` m.fl.). Sidens eneste tilstand er `activeTab` (`AdminTab`: `Request` / `Approve`, standard `Request`) og `statusMessage` (`string?`).

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `AriaExtensions.ToAriaValue` (`Components\Foundation`) | Intern | `value: bool` (extension). Giver "true"/"false" til `aria-selected`. |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

Navigationslinks (fx AdminNavMenu) hører til `AdminLayout` og dokumenteres dér. Redirect til login, AccessDenied og EnableAuthenticator håndteres af `Routes.razor` og auth-middleware, ikke af siden.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov. Ingen poster for AdminJitRequestsPage i Logging Event Ids.md. Underkomponenternes EventIds (1078, 1139, 1140, 1149, 1150, 1079, 1080, 1136–1138) findes og gennemgås i næste iteration. |

## XML-dokumentation
* Opdaterede medlemmer: `AdminJitRequestsPage` (klasse), `SelectTab` (private), `SetStatusMessage` (private)
* Udeladt (internal/protected/private): `AdminTab` (private enum), `activeTab` og `statusMessage` (private felter). Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `AdminJitRequestsPage.razor` l. 7 (`container-fluid px-3 px-md-4`) | Hardkodning | Indholdet pakkes i en Bootstrap-container med hardkodet horisontal padding (1rem/1.5rem). `AdminLayout.razor.css` (`.admin-layout-row`) giver allerede sideindrykning via `--mgp-page-x`, så indrykningen lægges flere gange oven på hinanden. Samme mønster som D1 i terms.md. Ikke verificeret, om de øvrige admin-sider har det. | Fjern `container-fluid px-3 px-md-4` og lad `--mgp-page-x` (via layoutet) styre indrykningen. |
| D2 | `AdminJitRequestsPage.razor.css` l. 3-6 (`.admin-jit-requests-page { padding-top/bottom: var(--mgp-page-y) }`) | Dublet | `main` har allerede `padding: var(--mgp-page-y) var(--mgp-page-x) var(--mgp-space-2xl)` i `reset.css`. Forudsat at `MainLayout` renderer `Body` i `main` (ikke læst), får siden lodret padding to gange. | Fjern reglen (og klassen i markup), eller bekræft i `MainLayout`, at `main` bruges. |
| D3 | `AdminJitRequestsPage.razor.css` l. 1-2 | Dublet | Samme kommentar (`/* CSS for AdminJitRequestsPage component */`) står to gange. Mønstret ses også i `AdminLayout.razor.css`, `JitElevationRequestForm.razor.css` og `JitElevationApprovalQueue.razor.css`. | Fjern den ene linje i alle filerne (skabelonfejl). |
| D4 | `AdminJitRequestsPage.razor` l. 11-17 (`div.status-message.status-success.status-page`) | Manglende komponent | Succesbeskeden er håndskrevet markup med `status-dot` og `status-message-text`. Appendiks A har `StatusMessage` (`Components\Feedback\StatusMessage.razor`) til netop persistent feedback. Samme markup findes i `JitElevationRequestForm`, `JitElevationApprovalQueue` og `AddOnEditor` (ikke gennemgået her). | Brug `StatusMessage` (scope `page`, variant `success`). Tjek, om præfiks-konventionen "Error" (se E2E-PageIndex afsnit 3) passer, da siden kun viser succes. |
| D5 | `AdminJitRequestsPage.razor` l. 19-28 (`div.context-tabs` + 2 × `button.context-tab`) | Manglende komponent | Fanerne er håndskrevet med `context-tabs`/`context-tab`, `role="tab"` og `ToAriaValue()`. Appendiks A har `ContextTabs` (`Components\Interaction\ContextTabs.razor`, pill-tabs, piltastnavigation). Ikke verificeret, om `ContextTabs` understøtter tilstandsbaserede faner (den er beskrevet som bundet til `?tab=`). | Brug `ContextTabs` med fanelisten som parameter, eller udvid komponenten, så den også kan bruges uden URL-binding. |
| D6 | `AdminJitRequestsPage.razor` l. 8-9 (`h1` + `p.card-description`) | Manglende komponent | Sideoverskrift og intro er håndskrevet. `card-description` er en kort-klasse (`cards.css`) brugt uden for et kort. Appendiks A har `PageHeader` (`Title`, `Intro`) med h1 og 68ch-bredde, i dag beskrevet til offentlige sider. | Brug `PageHeader` (`Title="JIT-adgang"`, `Intro="…"`), eller indfør en fælles admin-header. |

## Åbne punkter
* `AdminNavMenu` og `MainLayout` er ikke læst. D2 forudsætter, at `MainLayout` bruger `main`.
* Fanerne har `role="tablist"`/`role="tab"`, men ingen `role="tabpanel"`, `id` eller `aria-controls`, og ingen piltastnavigation. Appendiks A kræver piltaster for `ContextTabs`. Ikke verificeret, om det er dækket andetsteds.
* `@switch` destruerer og genopretter fanens komponent ved hvert fanehop. Det er tilsigtet: fanehop genindlæser kø/liste (E2E-PageIndex afsnit 3).
* `SetStatusMessage("")` nulstiller beskeden. `JitElevationRequestForm` bruger det til at rydde den gamle besked før et nyt forsøg.
* Fejlbeskeder vises i underkomponenterne (`status-danger`), ikke på siden.
* E2E-dækning: Tjekliste E (`ManualSmoke/TjeklisteE/`), page-object `JitRequestsPage`. Titel og `h1` i E2E-PageIndex stemmer med koden.