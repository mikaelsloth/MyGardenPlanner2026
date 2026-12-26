# Dokumentation: SubscriptionAddOnCard

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `/pricing` / `PricingPage` |
| Filer | `Components\Domain\Subscriptions\SubscriptionAddOnCard.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Subscriptions` |
| Render mode | Arvet (`InteractiveServer` fra `PricingPage`) |
| Adgang | Arves fra forælder (`/pricing` er offentlig) |

## Funktionalitet
Viser ét tilkøbsmodul med navn, enhedsbeskrivelse og pris pr. år, pr. måned og som engangsbeløb. Priserne formateres med dansk kultur (`da-DK`, format `C2`).

## Primære filer
SubscriptionAddOnCard.razor / .razor.cs / .razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | n/a |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `[Parameter]` | `AddOn: SubscriptionAddOnDto`, default `default!`, `EditorRequired`. Tilkøbsmodulet, der vises. |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | n/a |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| `default` | Eneste tilstand. Ingen loading, empty, error, disabled eller selected. |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `SubscriptionAddOnDto` | DTO | `Name`, `UnitDescription`, `AnnualPrice`, `MonthlyPrice`, `PerpetualPrice`. `Id` og `Type` bruges ikke. |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `DanishCulture` (`CultureInfo`, statisk felt) | Intern | Ingen |
| `FormattedAnnualPrice`, `FormattedMonthlyPrice`, `FormattedPerpetualPrice` (beregnede properties) | Intern | Ingen |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging. Ren visning uden handlinger eller fejlhåndtering. | – | Ingen tilføjelser |

## XML-dokumentation
* Opdaterede medlemmer: `SubscriptionAddOnCard` (klasse), `AddOn`
* Udeladt (internal/protected/private): `DanishCulture`, `FormattedAnnualPrice`, `FormattedMonthlyPrice`, `FormattedPerpetualPrice` (private, ikke ønsket dokumenteret)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `SubscriptionAddOnCard.razor` l. 3 | Manglende komponent | Kortet bygges med rå `card card-entity`-markup, selvom `Card` findes. `Card.razor` er ikke læst, så parametrene er ikke verificeret. | Brug `Card` med entity-varianten. |
| D2 | `SubscriptionAddOnCard.razor` l. 3 (`data-density="default"`) | Hardkodning | Density er låst. En overordnet `data-density="compact"` eller `"comfortable"` slår ikke igennem på kortet. | Fjern attributten. Standardværdierne kommer fra `:root` i `density.css`. |
| D3 | `SubscriptionAddOnCard.razor` l. 4 (`card-header`) | Dublet | Klassenavnet findes også i Bootstrap 5.3, som giver padding, baggrundstone og bundkant. `cards.css` nulstiller dem ikke. Vurderet ud fra CSS, ikke set i browser. | Fjern wrapperen, da den kun indeholder overskriften. Navnesammenfaldet bør også løses i `cards.css`. |
| D4 | `SubscriptionAddOnCard.razor` l. 5 og `.razor.css` l. 7-10 | Dublet | `<h4>` springer et niveau over ifølge `pricing.md` (h2 til h4). `h4` er heller ikke dækket af overskriftsreglerne i `reset.css`. Lokal `font-size` gentager den globale `h3`-størrelse. | Brug `<h3>`. Behold kun `margin: 0` lokalt. |
| D5 | `.razor.css` l. 2-5 | Dublet | `display: grid` findes allerede i `.card-entity`. Kun `gap` afviger (`xs` mod `sm`). | Fjern `.addon-card`, hvis `sm` kan accepteres. Ellers behold kun `gap`. |
| D6 | `.razor.css` l. 12-17 og `.razor` l. 8 | Dublet | `.addon-card-prices` gentager `.card-meta-row` (flex, `gap: sm`) og `.meta` (dæmpet farve, `font-size-sm`). Den mangler også `flex-wrap`, så tre priser kan blive klemt i smalle kolonner. | `class="card-meta-row meta"` og fjern den lokale regel. |
| D7 | `SubscriptionAddOnCard.razor` | Afvigelse (Appendiks A, F.17) | Varianten `selectable` og tilstandene `hover` og `selected` findes ikke. | Implementér ved behov (`.card-selected` findes), eller ret Appendiks A. |

## Åbne punkter
* Appendiks A nævner kun månedlig og årlig pris. Komponenten viser også engangspris. Afklar, om appendikset skal opdateres.
* `.addon-card-unit` har ingen CSS-regel i de læste filer. Kontrollér, om tests bruger den, før den fjernes.
* `AddOn = null` giver `NullReferenceException` ved rendering. `EditorRequired` fanger kun en manglende attribut, ikke en `null`-værdi.
