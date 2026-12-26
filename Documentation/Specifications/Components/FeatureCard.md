# Dokumentation: FeatureCard

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `LandingPage` (`/`), 3 instanser (`LandingPage.razor` l. 14, 19, 24) |
| Filer | `Components\Domain\Marketing\FeatureCard.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Marketing` |
| Render mode | Arvet (på `/`: `InteractiveServer`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Viser ét funktionskort med adgangsniveau (badge), overskrift og beskrivelse.
Rent visningskort uden interaktion.

## Primære filer
FeatureCard.razor / FeatureCard.razor.cs / FeatureCard.razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Kun HTML-markup |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `AccessLevel` | `GardenAccessLevel`, ingen reel default (udeladt giver `0`), `EditorRequired`. Niveauet i badgen: "Have Arkitekt", "Bed Designer" eller "Planlægger". |
| `Title` | `string`, `default!`, `EditorRequired`. Kortets overskrift (`h3`). |
| `Description` | `string`, `default!`, `EditorRequired`. Kortets beskrivende tekst. |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | – |

## Tilstande

| Tilstande | Beskrivelse |
| ---- | ---- |
| `default` | Kort med skygge fra `.card`. |
| `hover` | Kortet løftes 2px og får `--shadow-md`. |

Ingen loading, empty, error eller disabled.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `GardenAccessLevel` | Kontrakt (enum) | Værdien af `AccessLevel` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `GardenAccessLevelExtensions.ToDisplayName` | Ekstern (`MyGardenPlanner2026.Core`) | `level: GardenAccessLevel` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | – | – | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logning; komponenten har ingen logik, der kræver det | – | – |

## XML-dokumentation
* Opdaterede medlemmer: `FeatureCard` (klasse), `AccessLevel`, `Title`, `Description`
* Udeladt (internal/protected/private): Ingen findes

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `FeatureCard.razor.css` l. 3-4 | Dublet | `display: grid` og `gap: var(--mgp-space-sm)` findes allerede i `.card-entity` (`cards.css`), som kortet bruger. | Fjern de to linjer. |
| D2 | `FeatureCard.razor.css` l. 19 | Dublet | `font-size: var(--font-size-md)` gentager `h3` i `reset.css`. `margin: 0` skal blive. | Fjern `font-size`-linjen. |
| D3 | `FeatureCard.razor.css` l. 10 | Hardkodning | `translateY(-2px)` er uden token og afviger fra `.card-clickable` (`-1px`). Løftet kan få kortet til at virke klikbart. | Behold hover (Appendiks A kræver tilstanden), men uden løft, eller brug `-1px` som øvrige kort. |
| D4 | `FeatureCard.razor.css` l. 5 | Hardkodning | `0.15s ease` er uden token. Samme værdi går igen i de globale CSS-filer. | Fælles token, fx `--mgp-transition-fast: 0.15s ease`. |
| D5 | `FeatureCard.razor` l. 3 | Hardkodning | `data-density="default"` låser tætheden og tilsidesætter en eventuel `data-density` på en forælder. | Fjern attributten; `:root` giver samme standard. |
| D6 | `FeatureCard.razor` l. 4 | Manglende komponent | Badgen er håndskrevet (`badge-role badge-primary`), selvom `Badge` findes i `Components\Foundation`. | Brug `Badge` med primary-variant. API'et er ikke verificeret. |
| D7 | `FeatureCard.razor` l. 3 | Manglende komponent | Kortet er håndskrevet (`card card-entity`), selvom `Card` findes i `Components\Foundation`. | Brug `Card` med entity-variant. API'et er ikke verificeret. |

## Åbne punkter
* Appendiks A beskriver `FeatureCard` som Layer 1-3 (Master Data, Design, Eksekvering). Komponenten viser `GardenAccessLevel`, som ifølge enum-kommentaren ikke er det samme som arkitekturens lag. Ret formuleringen i Appendiks A.
* Appendiks A nævner varianten `icon-top`. Den findes ikke i komponenten.
* Overskriftsniveauet er fast `h3`. På `/` følger det direkte efter `h1` uden `h2` (jf. root.md).
* Klassen `feature-card-description` har ingen regel i de gennemgåede CSS-filer. Afklar, om tests bruger den; ellers kan den fjernes.
* `GardenAccessLevelExtensions` mangler XML-dokumentation. Den ligger i en `.cs`-fil uden for opgavens filtyper.
