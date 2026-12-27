# Dokumentation: HeroBanner

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `/` (`Components\Pages\LandingPage.razor`, linje 8) |
| Filer | `MyGardenPlanner2026\Components\Domain\Marketing\HeroBanner.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Marketing` |
| Render mode | Arvet (`InteractiveServer` fra `LandingPage`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Forsidens hero-sektion med overskrift (`<h1>`), undertekst, to CTA-links og en tom, dekorativ illustrationsplads.
Indholdet er statisk. Under 992 px (Bootstrap `lg`) stables tekst over illustration.

## Primære filer
`HeroBanner.razor` / `HeroBanner.razor.cs` / `HeroBanner.razor.css`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Kun HTML og Bootstrap-klasser |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Ingen | - |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | - |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| `default` | Eneste tilstand |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | - | - |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | - | - |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/onboarding/welcome` | `href` ("Opret gratis konto") | Ingen | Ingen |
| `/pricing` | `href` ("Se abonnementer") | Ingen | Ingen |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Ingen logning; komponenten har ingen logik | - | - |

## XML-dokumentation
* Opdaterede medlemmer: `HeroBanner` (klassen)
* Udeladt (internal/protected/private): ingen; klassen har ingen medlemmer

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| HB-01 | `HeroBanner.razor.css` / 15 | Appendiks A-afvigelse (accessibility) | `.hero-banner-subtitle` bruger `--mgp-text-muted` på `--mgp-primary-soft`. Kontrasten er ca. 3,7:1; WCAG AA kræver 4,5:1 for denne tekststørrelse. | Brug `--mgp-text` eller `--mgp-primary-dark` (se beregnet kontrast under Åbne punkter). |
| HB-02 | `HeroBanner.razor.css` / 8-10 | Dublet | `color`, `font-size` og `font-weight` på `.hero-banner-title` gentager den globale `h1`-regel i `reset.css`. | Behold kun `margin-bottom`. |
| HB-03 | `HeroBanner.razor.css` / 17 | Hardkodning | `max-width: 52ch` har intet token. Samme værdi findes i `.empty-content` (`feedback.css`). | Indfør fx `--mgp-measure-narrow: 52ch` og brug det begge steder. |
| HB-04 | `HeroBanner.razor.css` / 21-25 | Dublet | `.hero-banner-actions` svarer til `.btn-row` i `forms.css` (flex, gap, wrap). | Brug `class="btn-row"`; fjern den lokale regel. |
| HB-05 | `HeroBanner.razor.css` / 41-44 | Dublet | Fuld bredde på mobil gentager `.btn-mobile-full` (`forms.css`). `justify-content: center` sættes allerede af `.btn`. | Tilføj `btn-mobile-full` på begge links; fjern reglen. |
| HB-06 | `HeroBanner.razor` / 17 | Appendiks A-afvigelse (formål) | Ordbogen kræver visuel illustration. Der vises kun en tom boks. | Indsæt illustration (dekorativ: `alt=""`), eller ret ordbogen. |
| HB-07 | `HeroBanner.razor` / 3-19 | Appendiks A-afvigelse (variants) | Ordbogen angiver `standard` og `split-media`. Komponenten har kun ét fast to-kolonne-layout og ingen variantparameter. | Ret ordbogen til én variant, medmindre `standard` skal bruges. |

## Åbne punkter
* Kontrast på `--mgp-primary-soft`: `--mgp-text-muted` ca. 3,7:1, `--mgp-primary-dark` ca. 7,0:1, `--mgp-text` ca. 10,8:1.
* Ikke vurderet: om `Button`-komponenten kan erstatte de to `<a class="btn">` (kræver `Button.md` eller `Button.razor`).
* Ikke krydstjekket mod sidedokumentationen `Documentation\Specifications\Pages\root.md`.
* Appendiks A nævner tokenet `--mgp-primary-dark` for `HeroBanner`; det bruges ikke lokalt.
