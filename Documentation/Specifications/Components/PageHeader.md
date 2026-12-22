# Dokumentation: PageHeader

| Felt | Værdi |
| ---- | ---- |
| Bruges af | AboutPage (`/about`), PrivacyPage (`/privacy`), TermsPage (`/terms`) |
| Filer | `Components\Layout\PageHeader.razor` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Arvet (ingen egen `@rendermode`). Statisk SSR på alle tre sider |
| Adgang | Arves fra forælder |

## Funktionalitet
Sideoverskrift til offentlige indholdssider med titel (`h1`), valgfri introtekst og valgfri "Sidst opdateret"-linje.

## Primære filer
PageHeader.razor / PageHeader.razor.cs / PageHeader.razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | – |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `Title` | `string`, `default!`, **EditorRequired**. Sidens overskrift, vist som `h1` |
| `Intro` | `string?`, `null`, valgfri. Introtekst under titlen. Bruges af `/about` |
| `LastUpdated` | `string?`, `null`, valgfri. Vises efter "Sidst opdateret: ". Bruges af `/privacy` og `/terms` |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | – |

## Tilstande

| Tilstande | Beskrivelse |
| ---- | ---- |
| default | Titlen vises altid |
| Uden intro | `Intro` er `null`, tom eller kun mellemrum: introafsnittet udelades |
| Uden dato | `LastUpdated` er `null`, tom eller kun mellemrum: metalinjen udelades |

Ingen loading, empty, error eller disabled. `EditorRequired` tjekkes kun ved build. Mangler `Title` ved runtime, vises en tom `h1`.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | – | – |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `string.IsNullOrWhiteSpace` | Ekstern (.NET) | `value: string?` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | – | – | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i komponenten | – | Intet behov; ingen poster i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: `PageHeader` (klasse), `Title`, `Intro`, `LastUpdated`
* Udeladt (internal/protected/private): ingen (komponenten har ingen)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| PH-D1 | `PageHeader.razor.css` l. 5 (`max-width: 68ch`) | Hardkodning | `68ch` har intet token. Samme værdi står i `reset.css` (`p`), `forms.css` (`.form-intro`) og `cards.css` (`.card-description`). Intro og meta er `<p>` og får derfor også grænsen fra `reset.css`. | Token `--mgp-measure-readable: 68ch` i `typography.css`, brugt alle fire steder. |
| PH-D2 | `PageHeader.razor.css` l. 3-4 (`display: grid; gap: var(--mgp-space-xs)`) | Dublet | Svarer præcist til den globale `.stack-xs` i `layout-shell.css`. | Tilføj `stack-xs` på `<header>` og fjern de to linjer. |
| PH-D3 | `PageHeader.razor.css` l. 19-23 (`.page-header-meta`) | Dublet | Farve og fontstørrelse svarer til den globale `.meta` i `bootstrap-overrides.css`. `.meta` sætter desuden `line-height: 1.4`. | Brug `class="meta page-header-meta"` og behold kun `margin: 0` lokalt. Linjehøjden ændres fra 1.55 til 1.4. |

## Åbne punkter
* Appendiks A beskriver `PageHeader` i komponentordbogen (B. Layout), men den mangler i mappetræet i afsnit 3.1.
* `LastUpdated` er fritekst. En `DateOnly?` med da-DK-formatering kan overvejes (ændrer også TermsPage og PrivacyPage).
* `about.md`, `terms.md` og `privacy.md` angiver, at `PageHeader` endnu ikke har egen dokumentation. De kan opdateres med link til `PageHeader.md`.
* `Routes.razor` bruger `FocusOnNavigate` med `Selector="h1"`. Komponentens `h1` er dermed fokusmål på siderne.
