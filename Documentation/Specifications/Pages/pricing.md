# Dokumentation: PricingPage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/pricing` |
| Filer | `Components\Pages\PricingPage.razor`, `.razor.cs`, `.razor.css` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout`) |
| Render mode | `InteractiveServer` (`@rendermode` på siden) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Viser basispriser, trapperabat, tilkøbsmoduler og en prisberegner. "Fortsæt til oprettelse" sender det valgte lag, adgangskategori og betalingscyklus videre til checkout.

## Primære filer
PricingPage.razor / PricingPage.razor.cs / PricingPage.razor.css

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `PricingMatrixTable` | Ingen | Ingen (næste iteration) |
| `GardenVolumeDiscountTable` | Ingen | Ingen (næste iteration) |
| `SubscriptionAddOnCard` | `AddOn: SubscriptionAddOnDto` (`[EditorRequired]`) | Ingen (næste iteration) |
| `PricingCalculator` | Brugt her: `ContinueButtonLabel: string?`, `OnContinue: EventCallback<PricingSelectionDto>`. Ubrugt her: `FixedActiveGardens: int?`, `FixedArchivedGardens: int?`, `AllowedLevels: IReadOnlyList<GardenAccessLevel>?`, `AllowedCategories: IReadOnlyList<AccessCategory>?`, `InitialLevel: GardenAccessLevel?`, `InitialCategory: AccessCategory?`, `InitialBillingCycle: BillingCycle?` | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `ISubscriptionAddOnService` | Kontrakt | `GetAllAddOnsAsync()` (uden `CancellationToken`) |
| `SubscriptionAddOnService` | Service | Henter tilkøb fra `PlannerDbContext`, sorteret efter `DisplayOrder` |
| `SubscriptionAddOnDto` | DTO | Hele objektet sendes til `SubscriptionAddOnCard` |
| `PricingSelectionDto` | DTO | `Level`, `Category`, `BillingCycle`. `AddOnQuantities` og `PriceResult` bruges ikke |
| `NavigationManager` | Service (framework) | `NavigateTo(string)` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/onboarding/checkout` | NavigateTo | Klik på "Fortsæt til oprettelse", og prisberegningen lykkes | `level`, `category`, `cycle` (enum-navne) |

`OnboardingCheckoutPage` modtager alle tre via `[SupplyParameterFromQuery]` og læser dem med `Enum.TryParse` (verificeret i `.razor.cs`; `.razor` er ikke læst).

Links i layout, header og footer dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden eller `SubscriptionAddOnService` | – | Ingen poster i Logging Event Ids.md, ingen tilføjelser |

## XML-dokumentation
* Opdaterede medlemmer: `PricingPage` (klasse), `HandleContinueToCheckout` (private, medtaget efter aftale)
* Udeladt (internal/protected/private): `OnInitializedAsync` (protected livscyklusmetode), `AddOnService`, `NavigationManager`, `addOns` (private, selvforklarende)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `PricingPage.razor` l. 9 (`container-fluid px-3 px-md-4`) | Hardkodning | Hardkodet horisontal padding oven i `.public-main-content`, der allerede bruger `--mgp-page-x`. Dobbelt indrykning. | Fjern klasserne og lad `--mgp-page-x` styre indrykningen. |
| D2 | `PricingPage.razor` l. 10-11 | Manglende komponent | Egen `<h1>` og intro i stedet for `PageHeader`. Introen låner `.card-description`, selvom den ikke står i et kort. | `<PageHeader Title="Priser & Abonnement" Intro="Alle priser er ekskl. moms." />` |
| D3 | `PricingPage.razor` l. 20-23 (`row g-4`, `col-md-6 col-lg-4`) | Hardkodning | Bootstrap-gutter i stedet for spacing-token. `.row` flades heller ikke ud af `print.css`. | Fælles grid-klasse med `gap: var(--mgp-space-lg)`, tilføjet i `print.css`. |
| D4 | `PricingPage.razor` l. 29 og `PricingCalculator.razor` (`<h3>`) | Dublet | "Beregn din pris" vises to gange lige efter hinanden (h2 og h3). | Fjern sidens `<h2>`, eller gør komponentens overskrift valgfri via parameter. Checkout bruger også komponenten. |

## Åbne punkter
* **Valg går tabt til checkout:** Tilkøbsantal og antal aktive/arkiverede haver sendes ikke med. Checkout fastsætter selv antal haver, så prisen kan afvige fra den viste.
* **Mulig fejl i `PricingCalculator`:** `Convert.ToInt32(e.Value)` på et tilkøbsfelt kaster formentlig `FormatException`, hvis feltet tømmes. Ikke afprøvet.
* **Døde ankre:** `PublicFooter` linker til `/pricing#free`, `#pro` og `#faq`. Ingen af disse id'er findes i sidens indhold.
* **Prerendering:** Intet i de læste filer slår prerendering fra eller bevarer tilstanden. Data hentes derfor formentlig to gange. Overvej `[PersistentState]`.
* **Checkout:** `Enum.TryParse` accepterer også udefinerede talværdier (fx `level=99`). Overvej `Enum.IsDefined`.
* **Til komponent-iterationen:** 25 %/100 % er hardkodet tekst i `GardenVolumeDiscountTable`. `.skeleton-table` findes ikke i de globale CSS-filer. `SubscriptionAddOnCard` springer fra h2 til h4. Adgangskategori vises som enum-navn.
* **E2E:** A1, A2 og F1-F3 berører siden. Navigationen "Fortsæt til oprettelse" er ikke nævnt i E2E-PageIndex. Titel og `h1` stemmer med koden.
