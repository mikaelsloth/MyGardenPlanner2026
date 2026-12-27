# Dokumentation: PricingCalculator

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `PricingPage` (`/pricing`), `OnboardingCheckoutPage` (`/onboarding/checkout`), `InviteAcceptancePage` (`/invite`) |
| Filer | `Components\Domain\Subscriptions\PricingCalculator.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Subscriptions` |
| Render mode | Arvet (alle tre sider er `InteractiveServer`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Lader brugeren vælge Lag, adgangskategori, betalingscyklus, antal haver og tilkøb og viser den beregnede pris.
Med `ContinueButtonLabel` sat kan valg og pris sendes videre til forælderen via `OnContinue`.

## Primære filer
PricingCalculator.razor / .razor.cs / .razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Komponenten består kun af rå HTML (`select`, `input`, `button`) |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `FixedActiveGardens` | `int?`, `null`, nej. Låser antal aktive haver; feltet erstattes af tekst. |
| `FixedArchivedGardens` | `int?`, `null`, nej. Låser antal arkiverede haver; feltet erstattes af tekst. |
| `AllowedLevels` | `IReadOnlyList<GardenAccessLevel>?`, `null` (alle), nej. Begrænser valgbare Lag. |
| `AllowedCategories` | `IReadOnlyList<AccessCategory>?`, `null` (alle), nej. Begrænser valgbare kategorier. |
| `InitialLevel` | `GardenAccessLevel?`, `null` (`HaveArkitekt`), nej. Forvalgt Lag. Erstattes af første tilladte, hvis det ikke er i `AllowedLevels`. |
| `InitialCategory` | `AccessCategory?`, `null` (`Editor`), nej. Forvalgt kategori. Samme regel mod `AllowedCategories`. |
| `InitialBillingCycle` | `BillingCycle?`, `null` (`Annual`), nej. Forvalgt betalingscyklus. |
| `ContinueButtonLabel` | `string?`, `null`, nej. Tekst på fortsæt-knappen. `null` skjuler knappen. |

Ingen `[CascadingParameter]`. `Initial*` og `Allowed*` læses kun i `OnInitializedAsync`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `OnContinue` | `EventCallback<PricingSelectionDto>`. Udløses ved klik på fortsæt-knappen, når beregningen lykkes. |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| Initialisering | Ingen indikator. Tilkøbslisten er tom, til tilkøbene er hentet. |
| Klar | Formular uden resultat. |
| Låst | Haveantal vises som tekst, når `FixedActiveGardens`/`FixedArchivedGardens` er sat. |
| Fejl | `.status-message.status-danger` med `role="alert"` og exception-teksten. |
| Resultat | Fem summary-kort: vægtet antal haver, rabat-trappe, have-subtotal, tilkøb i alt, total. |
| Beregner / disabled | Findes ikke. |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `ISubscriptionAddOnService` | Kontrakt (`SubscriptionAddOnService`) | `GetAllAddOnsAsync()` uden `CancellationToken` |
| `IPricingCalculatorService` | Kontrakt (`PricingCalculatorService`) | `CalculateAsync(request)` uden `CancellationToken` |
| `SubscriptionAddOnDto` | DTO | `Id`, `Name` |
| `PricingCalculationRequestDto` | DTO | `Level`, `AccessCategory`, `BillingCycle`, `ActiveGardens`, `ArchivedGardens`, `AddOnQuantities` |
| `PricingCalculationResultDto` | DTO | `WeightedGardenCount`, `DiscountMultiplier`, `GardenSubtotal`, `AddOnsTotal`, `Total` |
| `PricingSelectionDto` | DTO | `Level`, `Category`, `BillingCycle`, `AddOnQuantities` (kopi), `PriceResult` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `GetQuantity` | Intern (private) | `addOnId: Guid` |
| `SetQuantity` | Intern (private) | `addOnId: Guid`, `quantity: int` |
| `CalculateAsync` | Intern (private) | Ingen |
| `ContinueAsync` | Intern (private) | Ingen |
| `Levels` / `Categories` | Intern (private property) | Ingen |
| `EffectiveActiveGardens` / `EffectiveArchivedGardens` | Intern (private property) | Låst værdi eller brugerens input (default 1 / 0) |
| `DanishCulture` | Intern (private static) | `CultureInfo("da-DK")` |
| `GardenAccessLevelExtensions.ToDisplayName` | Ekstern | `level: GardenAccessLevel` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | – | – | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1247 | `PriceCalculationFailed` (`CalculateAsync`, catch) | Warning | Mangler. Leveres i separat PR. Ikke dublet; 1238 `DraftPriceRecalculationFailed` dækker kun genberegning i `OnboardingCheckoutPage`. |

## XML-dokumentation
* Opdaterede medlemmer: `PricingCalculator` (klasse), `InitialLevel`, `InitialCategory`, `InitialBillingCycle`, `OnContinue`, `OnInitializedAsync`, `GetQuantity`, `SetQuantity`, `CalculateAsync`, `ContinueAsync`
* Uændret (har allerede `<summary>`): `FixedActiveGardens`, `FixedArchivedGardens`, `AllowedLevels`, `AllowedCategories`, `ContinueButtonLabel`
* Udeladt (internal/protected/private): `AddOnService`, `CalculatorService`, `DanishCulture`, `Levels`, `Categories`, `EffectiveActiveGardens`, `EffectiveArchivedGardens`, felter. Ikke bedt om.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `PricingCalculator.razor.css` l. 2-5 | Dublet | `.pricing-calculator` (`display: grid; gap: var(--mgp-space-md)`) er identisk med `.stack-md`. | Brug klassen `stack-md` og fjern reglen. |
| D2 | `PricingCalculator.razor.css` l. 7-13 | Dublet | `margin-top: var(--mgp-space-md)` på tilkøbsoverskrift og resultat lægges oven i containerens `gap`, så afstanden fordobles. | Fjern de to regler. |
| D3 | `PricingCalculator.razor` l. 3 (`data-density="default"`) | Hardkodning | Tvinger standardtæthed og tilsidesætter forælderens `data-density`. | Fjern attributten. |
| D4 | `PricingCalculator.razor` l. 84 og 87 | Manglende komponent | Rå `<button>` i stedet for `Button`. | `Button` med `Variant` Primary/Accent og `Loading`. |
| D5 | `PricingCalculator.razor` l. 93-96 | Manglende komponent | Inline fejlblok, som også findes i `PaymentMockPage` og checkout. | Fælles statuskomponent. Ikke verificeret, om den eksisterende `StatusMessage` (Account) kan genbruges uden "Error"-præfiks. |
| D6 | `PricingCalculator.razor` l. 101-122 | Manglende komponent | Fem ens `.summary-card`-blokke. Appendiks A har `SummaryGrid`/`SummaryCard`; de står ikke i Komponent-Index. | Opret `SummaryCard` (`Label`, `Value`). |
| D7 | `PricingCalculator.razor` l. 36-42 og 51-57 | Dublet | Låste værdier bygges med `.field-label-placeholder` og `.help`, selvom der findes read-only-klasser. `.help` skjules desuden i `print.css`, så låste haveantal mangler på print. | `.read-only-field`, `.read-only-label`, `.read-only-value`. |
| D8 | `PricingCalculator.razor` l. 30-32 | Dublet / Hardkodning | Danske cyklusnavne er skrevet direkte i markup. `PricingMatrixTable` har en privat `CycleLabel`. | Fælles `BillingCycle.ToDisplayName()`. |
| D9 | `PricingCalculator.razor.cs` (`DanishCulture`) | Dublet | `new CultureInfo("da-DK")` findes også i `PaymentMockPage` og `InviteAcceptancePage`. | Delt `AppCulture.Danish`. Brug den også til vægtet antal og procent (`ToString("0.##")`, `ToString("0")`), som i dag bruger trådens kultur. |
| D10 | `PricingCalculator.razor` l. 22 (`@category`) | Afvigelse (Appendiks A §1.1) | Viser enum-navne ("ViewerPlus") i stedet for dansk tekst. | `@category.ToDisplayName()`. |
| D11 | `PricingCalculator.razor` l. 99-101 | Afvigelse (Appendiks A, accessibility) | Totalsum annonceres ikke; der mangler live region. | Permanent wrapper med `aria-live="polite"` omkring resultatet. |
| D12 | `PricingCalculator.razor` l. 84-88 | Afvigelse (Appendiks A, states) | State `calculating` mangler; knapperne kan klikkes gentagne gange. | `isCalculating`-felt bundet til `Button.Loading`. |
| D13 | `PricingCalculator.razor` l. 4 og 67 | Hardkodning | Faste overskriftsniveauer (`h3`/`h4`). På `/pricing` gentages "Beregn din pris" (h2 efterfulgt af h3). | Parameter til at skjule overskriften eller vælge niveau. |

## Åbne punkter
* **Fejl:** `Convert.ToInt32(e.Value)` på tilkøbsfelterne kaster `FormatException`, når feltet tømmes eller får et decimaltal (`OverflowException` ved for store tal). Exceptionen fanges ikke og vælter circuit. Forslag: `int.TryParse`.
* "Rabat-trappe" viser prisfaktoren (`DiscountMultiplier × 100`). Uden rabat (faktor 1) vises "100 %". Afklar, om der skal stå "Prisfaktor", eller om rabatten (1 − faktor) skal vises.
* `ex.Message` vises direkte. `ArgumentOutOfRangeException` tilføjer den engelske tekst "(Parameter 'request')".
* `min="0"` forhindrer ikke, at der tastes et negativt tal.
* Resultatet nulstilles ikke, når valg ændres. Den viste pris kan være forældet, indtil der beregnes igen.
* En tom liste i `AllowedLevels`/`AllowedCategories` giver en tom dropdown.
* `OnInitializedAsync` har ingen fejlhåndtering; databasefejl når circuit- eller prerender-fejlhåndteringen.
