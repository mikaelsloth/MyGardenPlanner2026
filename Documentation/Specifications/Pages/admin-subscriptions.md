# Dokumentation: AdminSubscriptionManagementPage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/admin/subscriptions` |
| Filer | `Components\Pages\Admin\AdminSubscriptionManagementPage.razor`, `Components\Pages\Admin\AdminSubscriptionManagementPage.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.AdminLayout` (via `@layout` i `Components\Pages\Admin\_Imports.razor`). `AdminLayout` bruger selv `@layout MainLayout`. |
| Render mode | `InteractiveServer` (`@rendermode` på siden). `AdminLayout` har ingen egen render mode (statisk, jf. E2E-PageIndex afsnit 3). |
| Adgang | `[Authorize(Policy = RequireGlobalAdmin)]`: rolle `SystemAdmin` (`RequireJitRole`) og `MfaRequirement`. Afvisning håndteres i `Routes.razor`: anonym → `RedirectToLogin`, ellers `RedirectToAccessDenied`. Siden kræver ikke "recent auth"; step-up sker pr. handling i editorerne. |

## Funktionalitet
Administrationsside til redigering af basispriser, volumenrabatter og tilkøbsmoduler (priser ekskl. moms) i tre faner, hvor hver fane renderer en editor. Siden ejer kun den aktive fane og en side-niveau succesbesked, som ryddes ved fanehop. Titel: "Administrer abonnementer – MyGardenPlanner". Sidens `h1` ligger i markup'en (ikke i layoutet).

## Primære filer
AdminSubscriptionManagementPage.razor / AdminSubscriptionManagementPage.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `BasePriceMatrixEditor` (`Components\Domain\Admin`) | `OnStatusMessage: EventCallback<string>` | Ingen (næste iteration) |
| `VolumeDiscountEditor` (`Components\Domain\Admin`) | `OnStatusMessage: EventCallback<string>` | Ingen (næste iteration) |
| `AddOnEditor` (`Components\Domain\Admin`) | `OnStatusMessage: EventCallback<string>` | Ingen (næste iteration) |
| `AdminLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `AdminNavMenu` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `MainLayout` (indirekte via `AdminLayout`) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

Kun én editor er monteret ad gangen (`@switch` på `activeTab`). Ved fanehop afmonteres den forrige editor, og den nye indlæser sine data i `OnInitializedAsync`. Vælges den allerede aktive fane, ryddes kun statusbeskeden.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

Sidens tilstand er to private felter: `activeTab: AdminTab` (standard `BasePrices`) og `statusMessage: string?`. Services, kontrakter og DTO'er ligger i de tre editorer (næste iteration).

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `ToAriaValue` (extension på `bool`, `Components\Foundation\AriaExtensions`) | Intern | `value: bool` (this). Bruges på `aria-selected` for de tre faner. |
| `AuthorizationServicesExtensions.RequireGlobalAdminPolicy` (`const string`, `Configuration\Extensions`) | Intern | – (bruges i `[Authorize(Policy = …)]`) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

Links i `AdminLayout` og `AdminNavMenu` hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov (siden ændrer kun UI-tilstand). Ingen poster for siden i Logging Event Ids.md. Editorerne har egne EventIds (1066-1072). |

## XML-dokumentation
* Opdaterede medlemmer: `AdminSubscriptionManagementPage` (klasse), `SelectTab` (private), `SetStatusMessage` (private)
* Udeladt (internal/protected/private): `AdminTab` (private enum) og felterne `activeTab` og `statusMessage` (private). Kun de to private metoder blev bedt dokumenteret.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `AdminSubscriptionManagementPage.razor` l. 7 (`container-fluid px-3 px-md-4`) | Hardkodning | Siden pakkes i en Bootstrap-container med hardkodet horisontal padding (1rem/1.5rem). `AdminLayout.razor.css` (`.admin-layout-row`) giver allerede sideindrykning via `--mgp-page-x`, så indrykningen lægges to gange. Samme mønster som D1 i terms.md. Om `main`-padding fra `reset.css` også stables ovenpå, er ikke verificeret (`MainLayout` ikke læst). | Fjern `container-fluid px-3 px-md-4` og lad `--mgp-page-x` styre indrykningen. |
| D2 | `AdminSubscriptionManagementPage.razor` l. 8-9 (`<h1>` + `<p class="card-description">`) | Manglende komponent | Sideoverskrift og intro er håndbygget. `PageHeader` (`Title`, `Intro`) findes allerede. `.card-description` (cards.css) bruges uden for et kort; samme klasse bruges til danger-zone-tekst i `VolumeDiscountEditor` og `AddOnEditor`. Appendiks A beskriver `PageHeader` til offentlige sider, så brug på admin-sider kræver en beslutning. | Brug `PageHeader` (evt. udvidet til admin-sider), alternativt `.form-intro` i stedet for `.card-description`. |
| D3 | `AdminSubscriptionManagementPage.razor` l. 11-17 (status-success) og `BasePriceMatrixEditor.razor`, `VolumeDiscountEditor.razor`, `AddOnEditor.razor` (status-danger, `errorMessage`) | Dublet / Manglende komponent | Samme `div.status-message … status-dot … status-message-text`-markup er skrevet i hånden 4 gange (1 success på siden, 1 danger pr. editor). Komponenten `StatusMessage` (Feedback) findes (dækket af StatusMessageTests), men dens parametre er ikke læst. | Erstat med `StatusMessage` (scope `page` på siden, `section` i editorerne). Bevar `role="status"`/`role="alert"`, da E2E læser `.status-success` og `.status-danger`. |
| D4 | `AdminSubscriptionManagementPage.razor` l. 19-32 (`.context-tabs`) | Manglende komponent | Faner er håndbygget. Appendiks A beskriver `ContextTabs`, bundet til `?tab=…` og med piltastnavigation. Siden gemmer fanen i et felt, så genindlæsning eller delt link altid starter på "Basispriser". Der er heller ikke `aria-controls`/`role="tabpanel"` på `.admin-tab-content` (l. 34). Om `ContextTabs` findes som komponent i koden, er ikke verificeret. | `ContextTabs` med `?tab=base-prices\|volume-discounts\|add-ons`. Bevar `role="tab"` og klassen `active` (E2E `TabNavigation.SelectAsync` bruger dem). |
| D5 | `AdminLayout.razor` l. 5-9 (`row g-4`, `col-lg-3`, `col-lg-9`) | Hardkodning | Layoutet styrer sidens placering, men bruger Bootstraps `lg`-breakpoint (992 px) og `g-4`-gutter. Designets breakpoint er 940 px (`layout-shell.css`, Appendiks A), så mellem 940 og 991 px viser shell'en desktop-sidebar, mens admin-navigationen ligger oven over indholdet. | Egne klasser i `AdminLayout.razor.css` med `@media (min-width: 940px)` og `gap: var(--mgp-space-lg)` i stedet for Bootstrap-grid. |

## Åbne punkter
* `AdminNavMenu` og `MainLayout` er ikke læst. Skip-link, `main`-landemærke og eventuel dobbelt padding er ikke verificeret.
* `RequireJitRole` og `MfaRequirement` er ikke læst. At direkte rolle eller aktiv JIT giver adgang, bygger på E2E-PageIndex afsnit 4.4.
* Klasserne `admin-subscription-page` (l. 7) og `admin-tab-content` (l. 34) er ikke defineret i nogen CSS, der er læst, og siden har ingen `.razor.css`. Sandsynligvis kroge. Ikke verificeret i testene.
* Editorerne bruger `<h4 class="h6">` direkte under sidens `h1` (springer h2/h3 over). Tages i editor-iterationen.
* Step-up sker pr. handling i editorerne (`StepUpGuard`, `StepUpReAuthModal`) og dokumenteres dér.