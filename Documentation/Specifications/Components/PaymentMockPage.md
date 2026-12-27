# Dokumentation: PaymentMockPage

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `OnboardingCheckoutPage` (`/onboarding/checkout`), `InviteAcceptancePage` (`/invite`) |
| Filer | `Components\Domain\Subscriptions\PaymentMockPage.razor`, `.razor.cs` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Subscriptions` |
| Render mode | Arvet (begge forældresider kører `InteractiveServer`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Viser en opsummering af have, betalingsfrekvens og beregnet pris samt en knap til simuleret betaling.
Komponenten behandler ingen betaling selv. Forælderen afgør via `OnConfirmPayment`, hvad der sker.

## Primære filer
PaymentMockPage.razor / .razor.cs (ingen .css eller .js)

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `Button` (`Components\Foundation`) | `Variant` = `Primary`, `Loading` = `IsProcessing`, `OnClick` = `OnConfirmPayment`, `ChildContent` = `ConfirmButtonLabel`. Se Button.md |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `GardenName` | `string`, ingen default, `EditorRequired`. Havens navn |
| `PriceResult` | `PricingCalculationResultDto`, ingen default, `EditorRequired`. Beregnet pris |
| `BillingCycle` | `BillingCycle`, enum-default `Annual`, `EditorRequired`. Betalingsfrekvens |
| `ConfirmButtonLabel` | `string`, "Gennemfør betaling og opret have". Knaptekst |
| `IsProcessing` | `bool`, `false`. Viser spinner og deaktiverer knappen |
| `ErrorMessage` | `string?`, `null`. Fejltekst. Vises, når den ikke er `null` |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `OnConfirmPayment` | `EventCallback`. Udløses ved klik på bekræft-knappen, når `IsProcessing` er `false` |

Ingen `RenderFragment`-parametre.

## Tilstande

| Tilstand | Visning |
| ---- | ---- |
| default | Opsummering, tre beløb og aktiv knap |
| processing (`IsProcessing`) | Spinner, knappen er deaktiveret, `aria-busy="true"` |
| error (`ErrorMessage`) | Fejlboks med `role="alert"` over knappen. Knappen kan bruges igen, når `IsProcessing` er `false` |

Ingen loading- eller empty-tilstand. `PriceResult` forventes sat ved rendering.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `PricingCalculationResultDto` | DTO | `GardenSubtotal`, `AddOnsTotal`, `Total` |
| `BillingCycle` | Enum | `Annual`, `Monthly`, `Perpetual` |

Ingen services injiceres.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `CycleLabel` | Intern (private property) | Ingen. Bruger `BillingCycle`. Returnerer "Årligt", "Månedligt", "Engangsbeløb", ellers enum-navnet |
| `DanishCulture` | Intern (private static readonly) | `CultureInfo("da-DK")`, bruges til beløbsformat `C2` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | – | – | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen | – | Intet behov: komponenten har ingen logik, der kan fejle eller bør spores. Betalingsfejl logges i forældresiderne og servicelaget |

## XML-dokumentation
* Opdaterede medlemmer: `PaymentMockPage` (klasse), `GardenName`, `PriceResult`, `BillingCycle`, `ConfirmButtonLabel`, `IsProcessing`, `ErrorMessage`, `OnConfirmPayment`, `CycleLabel`
* Udeladt (internal/protected/private): `DanishCulture` (ikke bedt om)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `PaymentMockPage.razor` l. 3 (`<div class="card …">`) | Manglende komponent | Rå `.card`-markup, selv om `Card` findes i `Components\Foundation`. `Card` renderer titlen som `h3`, men her bruges `h2`. | Brug `Card` med et nyt `HeadingLevel`-parameter, eller behold markup bevidst. |
| D2 | `PaymentMockPage.razor` l. 3 (`payment-mock-page`) | Hardkodning | Klassen har ingen regel i de læste globale CSS-filer, og komponenten har ingen `.razor.css`. | Fjern klassen, eller dokumentér den som test-/stylingkrog. |
| D3 | `PaymentMockPage.razor` l. 3 (`data-density="default"`) | Hardkodning | Tvinger default density og overskriver en eventuel `compact`/`comfortable` fra en forælder. | Fjern attributten, så density arves. Behold den kun, hvis betalingstrinnet bevidst skal være låst. |
| D4 | `PaymentMockPage.razor` l. 4 (`<h2 class="h4">`) | Hardkodning | Bootstraps `.h4` slår elementreglen for `h2` i `reset.css`, så skriftstørrelsen ikke kommer fra MGP-tokens. | Fjern `h4`, eller indfør en tokenbaseret klasse, fx med `--font-size-lg`. |
| D5 | `PaymentMockPage.razor` l. 20, 37, 43 (`.summary-grid`, `.status-form`, `.form-actions`) | Dublet | Klasserne har egne marginer (`margin-bottom`/`margin-top: --mgp-space-md`), som lægges oven i `gap` fra `.stack-md`. Afstanden bliver dobbelt. | Nulstil marginerne inde i `.stack-*`, eller fjern dem lokalt i en `.razor.css`. |
| D6 | `PaymentMockPage.razor` l. 9-18 (`.read-only-section`) | Manglende komponent | Appendiks A har `ReadOnlySection`. Her skrives markup direkte, og der opstår en boks i boksen. Ikke verificeret, om komponenten findes. | Brug `ReadOnlySection`, hvis den findes. Ellers opret den, evt. med `<dl>/<dt>/<dd>`. |
| D7 | `PaymentMockPage.razor` l. 20-33 (`.summary-grid`, `.summary-card`) | Manglende komponent | Appendiks A har `SummaryGrid` og `SummaryCard`. Ikke verificeret, om de findes. | Brug komponenterne, eller opret dem. |
| D8 | `PaymentMockPage.razor` l. 37-40 (fejlboks) | Dublet / Manglende komponent | Samme fejlmarkup findes i `PricingCalculator`, `RestoreFromBackupChoice` og forældresiderne. Den eksisterende `StatusMessage` ligger i `Account\Shared` og er lavet til Account-flowet. | Fælles `StatusMessage` i `Components\Foundation` med variant, scope og tekst. |
| D9 | `PaymentMockPage.razor` l. 44-46 (`Button` med `Loading`) | Afvigelse fra Appendiks A | Ordbogen kræver bydeformstekst ved `loading`. Knapteksten er uændret under behandling. | Nyt parameter, fx `ProcessingLabel`, med default "Behandler betaling…". |
| D10 | `PaymentMockPage.razor.cs` l. 16 (`DanishCulture`) | Dublet | Samme `CultureInfo("da-DK")` er defineret i `InviteAcceptancePage` og `PricingCalculator`. | Delt statisk hjælper, fx `AppCulture.Danish`. |

Mobil og print: Knappen får fuld bredde på mobil (`.form-actions .btn`) og skjules ved print. Ingen afvigelser fundet.

## Åbne punkter
* `/invite` sætter ikke `ConfirmButtonLabel`, så knappen siger "… og opret have", når en invitation accepteres (kendt fra invite.md).
* `PriceResult.AddOnLineItems`, rabat og vægtet antal haver vises ikke. Bekræft, at kun totaler ønskes.
* Dobbeltklik-beskyttelsen afhænger af, at forælderen sætter `IsProcessing` med det samme.
* `ErrorMessage = ""` viser en tom fejlboks.
* Navnet slutter på `-Page`, men komponenten har ingen route og findes ikke i komponentordbogen (Appendiks A).
* Brugen i forældresiderne bygger på invite.md og onboarding-checkout.md. Forældrenes `.razor`-filer er ikke læst.
