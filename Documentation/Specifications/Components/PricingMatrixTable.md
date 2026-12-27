# Dokumentation: PricingMatrixTable

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `PricingPage` (`/pricing`) |
| Filer | `Components\Domain\Subscriptions\PricingMatrixTable.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Subscriptions` |
| Render mode | Arvet (`InteractiveServer` fra `PricingPage`) |
| Adgang | Arves fra forælder (offentlig side) |

## Funktionalitet
Viser basisprisen pr. adgangskategori i en tabel for hvert abonnementslag.
Brugeren skifter betalingscyklus (Årligt, Månedligt, Engangsbeløb). Priserne hentes igen ved hvert skift.

## Primære filer
PricingMatrixTable.razor / PricingMatrixTable.razor.cs / PricingMatrixTable.razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Kun HTML-markup |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Ingen | – |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | – |

## Tilstande

| Tilstand | Beskrivelse |
| ---- | ---- |
| loading | `tiers is null` og ingen fejl: to skeleton-linjer |
| default | En overskrift og en tabel pr. lag, sorteret efter lag. Rækker sorteret efter adgangskategori (højeste først) |
| active | Den valgte cyklus har klassen `active` og `aria-selected="true"` |
| empty | Ikke håndteret (se D6) |
| error | Hentning fejler: statusbesked (`role="alert"`) med knappen "Prøv igen" |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `ISubscriptionPricingService` | Kontrakt | `GetAllTiersAsync(cycle, cancellationToken)` |
| `SubscriptionPricingService` | Service | Henter alle `SubscriptionTiers` via `IDbContextFactory<PlannerDbContext>` og mapper med `ToDto(cycle)` |
| `SubscriptionTierDto` | DTO | `Level`, `AccessCategory`, `Price` |
| `ILogger<PricingMatrixTable>` | Service (framework) | Via `PricingTiersLoadFailed` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `LoadTiersAsync` | Intern | Ingen |
| `Dispose` | Intern (`IDisposable`) | Ingen |
| `PricingTiersLoadFailed` | Intern | `logger: ILogger`, `cycle: BillingCycle`, `exception: Exception` |
| `SelectCycleAsync` | Intern | `cycle: BillingCycle` |
| `GroupedTiers` | Intern (property) | Ingen |
| `CycleLabel` | Intern | `cycle: BillingCycle` |
| `PriceSuffix` | Intern | `cycle: BillingCycle` |
| `GardenAccessLevelExtensions.ToDisplayName` | Ekstern | `level: GardenAccessLevel` |
| `AriaExtensions.ToAriaValue` | Ekstern | `value: bool` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | – | – | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1246 | `PricingTiersLoadFailed` | Error | findes |

## XML-dokumentation
* Opdaterede medlemmer: `PricingMatrixTable` (klasse), `OnInitializedAsync`, `LoadTiersAsync`, `SelectCycleAsync`, `GroupedTiers`, `CycleLabel`, `PriceSuffix`, `Dispose`, `PricingTiersLoadFailed`
* Udeladt (internal/protected/private): `PricingService`, `selectedCycle`, `tiers`, `loadFailed`, `loadCts`, `Logger`, `DanishCulture`, `cycleOptions` (private, ikke ønsket dokumenteret)

## Designfund

| ID | Fil / linje | Kategori | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `PricingMatrixTable.razor` l. 56 | Manglende brug af hjælper | `@tier.AccessCategory` viser enum-navnet (fx "ViewerPlus") i stedet for dansk tekst. | `@tier.AccessCategory.ToDisplayName()` |
| D2 | `PricingMatrixTable.razor` l. 4-17 | Appendiks A-afvigelse | `role="tab"` uden `tabpanel`, `aria-controls` og piltast-navigation. Valget fungerer som et filter, ikke som faner. | `role="group"` med `aria-pressed` pr. knap, evt. stylet med `.view-mode-toggle` |
| D3 | `PricingMatrixTable.razor` l. 41-69 | Appendiks A-afvigelse | Ingen kort- eller harmonikavisning under 768px. Kun vandret scroll (`.table-responsive`). | Kort/harmonika pr. lag under 768px |
| D4 | `PricingMatrixTable.razor` l. 4-17 og 45 | Appendiks A-afvigelse | `print.css` skjuler ikke `.context-tabs`, så cyklusknapperne udskrives. Tabellen har ikke `.print-table`. | Tilføj `screen-only` på knapgruppen og `print-table` på tabellen |
| D5 | `PricingMatrixTable.razor` l. 34-37 | Manglende komponent | `.skeleton-table` findes ikke i de globale CSS-filer. Indlæsning annonceres ikke for skærmlæsere (`aria-hidden`). | `.skeleton-row` pr. række samt en `.sr-only`-tekst "Indlæser priser" |
| D6 | `PricingMatrixTable.razor` l. 39-70 | Manglende komponent | Tom liste viser kun cyklusknapperne. | `EmptyState` |
| D7 | `PricingMatrixTable.razor` l. 56 | Appendiks A-afvigelse | `.data-table th` rammer også rækkeoverskrifter, som får versaler, dæmpet baggrund og lille skrift. | Afgræns reglen til `.data-table thead th` i `tables-lists.css`, og style `tbody th` separat |
| D8 | `PricingMatrixTable.razor.css` l. 2-5 | Dublet | `.pricing-matrix-table-wrapper` svarer til den globale `.stack-lg`. | Brug `class="stack-lg"` og slet reglen |
| D9 | `PricingMatrixTable.razor.css` l. 7-9 | Dublet | Margin lægges oven i grid-gap, så overskriften får næsten samme afstand til egen tabel (36px) som til den forrige (40px). | Saml `<h3>` og tabel i en `<section>` pr. lag og fjern den ekstra margin |

## Åbne punkter
* **Konventioner:** `foreach`-løkkerne mangler `@key`.
* **Prerendering:** Data hentes formentlig to gange. Overvej `[PersistentState]`.
* **Mulig dublet:** `PricingCard` har også en privat `PriceSuffix` (ikke sammenlignet her).
* **Ikke læst:** `ToDto`-mapperen. Exceptions derfra indgår ikke i XML-dokumentationen.
