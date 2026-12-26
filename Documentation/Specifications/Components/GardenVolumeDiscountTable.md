# Dokumentation: GardenVolumeDiscountTable

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `/pricing` (`Components\Pages\PricingPage.razor`, linje 17) |
| Filer | `Components\Domain\Subscriptions\GardenVolumeDiscountTable.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Subscriptions` |
| Render mode | Arvet (`InteractiveServer` fra `PricingPage`) |
| Adgang | Arves fra forælder (offentlig) |

## Funktionalitet
Viser volumenrabattens trin (antal haver og pris pr. have i procent af basisprisen), som admin har gemt i databasen. Under tabellen forklares, hvordan arkiverede haver tæller.

## Primære filer
GardenVolumeDiscountTable.razor / .razor.cs / .razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Kun HTML med globale klasser (`.data-table`, `.status-message`) og Bootstraps `.table-responsive` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Ingen | n/a |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | n/a |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| loading | Ingen indikator. Tabelhovedet vises med tom `tbody`, indtil data er hentet |
| empty | Tom `tbody` uden besked |
| error | Ikke håndteret. En fejl fra servicen kastes videre |
| default | Én række pr. trin, sorteret efter `MinGardens` |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IGardenVolumeDiscountService` | Kontrakt | `GetAllTiersAsync()` (uden `CancellationToken`) |
| `GardenVolumeDiscountService` | Service | Henter `GardenVolumeDiscountTiers` fra `PlannerDbContext` |
| `GardenVolumeDiscountTierDto` | DTO | `MinGardens`, `MaxGardens`, `PriceMultiplier`. `Id` bruges ikke |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `RangeLabel` | Intern | `tier: GardenVolumeDiscountTierDto` |

`RangeLabel` returnerer:

* `MaxGardens` er `null`: "{Min}+ haver"
* `MinGardens` er lig `MaxGardens`: "{Min} have"
* Ellers: "{Min} - {Max} haver"

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1245 | `LogVolumeDiscountTiersLoadFailed` | Error | Mangler (leveres i separat PR) |

## XML-dokumentation
* Opdaterede medlemmer: `GardenVolumeDiscountTable` (klasse), `OnInitializedAsync` (protected, medtaget efter aftale), `RangeLabel` (private, medtaget efter aftale)
* Udeladt (internal/protected/private): `DiscountService`, `tiers` (private, selvforklarende)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `.razor` l. 18 og `wwwroot/03-components/tables-lists.css` (`.data-table th`) | Afvigelse | Selektoren rammer også rækkeoverskrifterne (`th scope="row"`). De får kolonneoverskriftens stil: versaler, lille og dæmpet tekst på grå baggrund. | Begræns selektoren til `.data-table thead th`, eller tilføj en stil for `tbody th`. Kontrollér andre tabeller først. |
| D2 | `.razor` l. 5 og 18-19 | Afvigelse | Appendiks A kræver compact rows på mobil. Tabellen har hverken `.data-table-responsive-stacked` eller `data-label`. | Tilføj klassen og `data-label` på cellerne. |
| D3 | `.razor` l. 5 | Afvigelse | Appendiks A angiver varianterne `standard` og `compact` samt tokenet `--mgp-accent`. Komponenten er altid compact og bruger ikke tokenet. | Tilføj en variant-parameter, eller ret Appendiks A. |
| D4 | `.razor` l. 4-5 og 27 | Dublet | `.data-table` har `margin-bottom` oven i gridets `gap`, så afstanden bliver dobbelt. `.status-section` giver desuden en margin efter sidste element. | `margin-bottom: 0` på `.data-table` i `.razor.css`, og fjern `status-section`. |
| D5 | `.razor` l. 31-33 | Hardkodning | Vægtningen 25 % og 100 % står som fast tekst og kan komme ud af trit med beregningen. | Hent værdierne fra samme kilde som prisberegningen. |
| D6 | `.razor` l. 12-23 | Manglende komponent | Ingen besked, når der ikke findes trin. | Brug `EmptyState`. |
| D7 | `.razor` l. 12-23 | Afvigelse | Ingen loading-tilstand. | `.inline-loading` eller `.skeleton-row`, mens `tiers` er `null`. |
| D8 | `.razor` l. 27 | Afvigelse | `role="status"` gør en statisk infotekst til en live region. | Fjern `role="status"`. |

## Åbne punkter
* **Forkert flertal:** Et trin med `MinGardens` = `MaxGardens` større end 1 vises som fx "2 have".
* **Manglende `@key`:** `foreach` har ikke `@key`, som projektets konvention kræver. `tier.Id` kan bruges.
* **Prerendering:** Siden er `InteractiveServer`, så data hentes formentlig to gange (antagelse: prerendering er slået til, og tilstanden bevares ikke). Overvej `[PersistentState]`.
* **Afrunding:** `ToString("0")` viser fx 87,5 % som 88 %.
