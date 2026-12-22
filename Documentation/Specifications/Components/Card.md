# Dokumentation: Card

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `DemoDashboardPage` (`/demo-dashboard`, 1 forekomst), `OnboardingWelcomePage` (`/onboarding/welcome`, 2 forekomster) |
| Filer | `Components\Foundation\Card.razor`, `Components\Foundation\Card.razor.cs` |
| Namespace | `MyGardenPlanner2026.Components.Foundation` |
| Render mode | Arvet (ingen egen `@rendermode`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Generisk kort-container med valgfri titel, beskrivelse, indhold og handlinger. Udseendet styres af `Variant` og `DataDensity`.

## Primære filer
Card.razor / Card.razor.cs. Ingen lokal CSS eller JS. Styling ligger globalt i `wwwroot\03-components\cards.css`.

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Komponenten renderer kun HTML og de tre `RenderFragment`-slots |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `Variant` | `CardVariant`, `Default`, nej. Visuel variant: `Default`, `Entity`, `Attention`, `Archived` |
| `Title` | `string?`, `null`, nej. Vises som `h3` i kortets header |
| `Description` | `string?`, `null`, nej. Vises som afsnit under headeren |
| `DataDensity` | `string`, `"default"`, nej. Skrives til `data-density`: `comfortable`, `default`, `compact` |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `HeaderExtra` | `RenderFragment?`. Vises i headeren efter titlen. Headeren renderes også uden titel |
| `ChildContent` | `RenderFragment?`. Vises efter beskrivelsen |
| `Actions` | `RenderFragment?`. Vises nederst i `div.card-actions`, kun hvis sat |

Ingen events.

## Tilstande

| Tilstand | Understøttelse |
| ---- | ---- |
| archived | Via `Variant="Archived"` |
| hover / focus-within / selected | Ikke understøttet af komponenten |
| loading / empty / error / disabled | Ikke understøttet |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `VariantClass` (private property) | Intern | Ingen. Oversætter `Variant` til CSS-klasser: `Entity` = `card-entity`, `Attention` = `card-entity card-attention`, `Archived` = `card-entity card-archived`, ellers tom |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging | – | Intet behov (ren visning) |

## XML-dokumentation
* Opdaterede medlemmer: `Card`, `CardVariant` (inkl. værdier), `Variant`, `Title`, `Description`, `DataDensity`, `HeaderExtra`, `ChildContent`, `Actions`, `VariantClass`
* Udeladt (internal/protected/private): ingen

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `Card.razor` l. 6, `cards.css` (`.card-header`) | Afvigelse (Appendiks A) | Klassenavnet `.card-header` findes også i Bootstrap. Den lokale regel nulstiller ikke Bootstraps padding, baggrund og `border-bottom`, så headeren får ekstra indrykning, tonet bund og streg. | Sæt `padding: 0; background: none; border: 0;` på `.card > .card-header`, eller omdøb til `.mgp-card-header`. |
| D2 | `Card.razor` l. 9 (`<h3 class="h6">`) | Hardkodning | Bootstraps `.h6` overstyrer `h3`-reglen i `reset.css`, så størrelse, vægt og linjehøjde ikke kommer fra MGP-tokens. | Fjern `h6`, og brug klassen `.card-title` med `--font-size-base` og `--font-weight-heavy`. |
| D3 | `Card.razor` l. 9 | Afvigelse (Appendiks A, accessibility) | Overskriftsniveauet er fast `h3`. Begge brugende sider springer fra `h1` til `h3`. | Parameter `HeadingLevel` (default 2). |
| D4 | `cards.css` (`.card-archived .card-title`), `Card.razor` l. 9 | Afvigelse (Appendiks A, variants) | Reglen rammer aldrig, da titlen ikke har klassen `.card-title`. | Tilføj `.card-title` på titlen (se D2). |
| D5 | `cards.css` (`.card-description`, `.card-archived`) | Afvigelse (Appendiks A, variants) | `.card-description` sætter `color: var(--mgp-text)`, så beskrivelsen ikke dæmpes i `Archived`. | Tilføj `.card-archived .card-description { color: var(--mgp-text-muted); }`. |
| D6 | `Card.razor.cs` l. 17, `Card.razor` l. 3 | Afvigelse (Appendiks A, density) | `data-density="default"` skrives altid. Det overstyrer en density sat på en forælder. | `string? DataDensity` uden default, så attributten udelades. Overvej en enum. |
| D7 | `cards.css` (`.card-actions`, `.card-entity`) | Dublet | I grid-varianterne lægges `margin-top` oven i `gap`, så afstanden før handlinger bliver dobbelt. | `.card-entity > .card-actions { margin-top: 0; }` |
| D8 | `cards.css` (`.card-attention`) | Hardkodning | `border-left: 5px` er uden token. `.has-attention-level-2/3` bruger 4px til samme formål. | Fælles token, fx `--mgp-attention-border-width`. |
| D9 | `Card.razor.cs` l. 12 | Afvigelse (Appendiks A, variants/states) | `action`, `compact`, `restricted` og `selected` mangler. Klikbart kort (`<a class="card-clickable">`) kan ikke laves. `action`, `compact` og `restricted` er bevidst udeladt ifølge klassekommentaren. | Tilføj ved konkret behov (`Href`, `Selected`, flere enum-værdier). |
| D10 | `Components\Foundation\Card.razor` | Afvigelse (Appendiks A, struktur) | Appendiks A afsnit 3.1 placerer `Card` i `Layout`, koden i `Foundation`. | Ret Appendiks A. |

## Åbne punkter
* D1 og D2 bygger på standard Bootstrap 5.3-CSS (CDN-filen er ikke læst) og er ikke verificeret visuelt.
