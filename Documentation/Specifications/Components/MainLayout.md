# Dokumentation: MainLayout

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `Routes.razor` (`DefaultLayout`), `AdminLayout.razor` (`@layout`), `ManageLayout.razor` (`@layout`), `GardenAccessManagementPage.razor` (implicit via `DefaultLayout`) |
| Filer | `Components\Layout\MainLayout.razor`, `Components\Layout\MainLayout.razor.css` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Arvet. `Routes` har ingen `@rendermode` i `App.razor`, så layoutet renderes statisk (SSR), også når siden selv er interaktiv |
| Adgang | Arves fra forælder (`AuthorizeRouteView` i `Routes.razor`) |

## Funktionalitet
Applikationens standardlayout. Viser sidens indhold (`@Body`) og Blazors fejlbanner `#blazor-error-ui`. Har ingen navigation eller shell.

## Primære filer
`MainLayout.razor` / `MainLayout.razor.css`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| MainLayout | Ingen |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Body | `RenderFragment?`, default `null`, ikke `EditorRequired`. Arvet fra `LayoutComponentBase`. Indholdet af den aktuelle side eller det indlejrede layout |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| RenderFragment | `Body` vises altid |
| Events | Ingen |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| Normal | Fejlbanneret er skjult (`display: none`) |
| error | Blazors script viser `#blazor-error-ui` ved en uhåndteret fejl i interaktiv rendering |
| dismissed | Klik på `.dismiss` skjuler banneret |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | - | - |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `blazor.web.js` (håndterer `.reload` og `.dismiss`) | Ekstern | Ingen |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Aktuel side genindlæses (`href="."` er fallback til app-roden) | href | Kun synlig, når fejlbanneret vises | Ingen |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Ingen logning. Komponenten har ingen C#-logik | - | - |

## XML-dokumentation
* Opdaterede medlemmer: Ingen (ingen code-behind).
* Udeladt (internal/protected/private): Ingen.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| ML-01 | `MainLayout.razor` 6-7 | Hardkodning (afvigelse fra Appendiks A §1.1) | Brugerrettede tekster er på engelsk | "Der opstod en uventet fejl." og "Genindlæs" |
| ML-02 | `MainLayout.razor` 8 | Manglende komponent | Luk-knappen er en `<span>`: ikke tastaturbetjent, intet `aria-label`, intet minimum touch target | `<button type="button" class="dismiss icon-button" aria-label="Luk fejlbesked">` med transparent baggrund og ingen kant |
| ML-03 | `MainLayout.razor` 5 | Manglende komponent (afvigelse fra Appendiks A, accessibility) | Fejlbanneret har ingen `role` til skærmlæsere | Tilføj `role="alert"` og verificér oplæsningen med skærmlæser |
| ML-04 | `MainLayout.razor` 3 | Manglende komponent | Intet `main`-landemærke og intet "Spring til hovedindhold"-link (krav til `AppShell`) | Afklar først, om sider og underlayouts selv har `<main>`, så der ikke opstår indlejrede landemærker |
| ML-05 | `MainLayout.razor.css` 3 | Hardkodning | `background: lightyellow` | `var(--mgp-warning-bg)` og `color: var(--mgp-text)` |
| ML-06 | `MainLayout.razor.css` 5 | Hardkodning | `box-shadow` med rå `rgba`. `--shadow-sm` peger nedad og passer ikke til et banner i bunden | `border-top: 1px solid var(--mgp-border)` i stedet for skygge |
| ML-07 | `MainLayout.razor.css` 6 | Dublet | `box-sizing: border-box` er sat globalt i `reset.css` | Fjern linjen |
| ML-08 | `MainLayout.razor.css` 9 | Hardkodning | `padding: 0.6rem 1.25rem 0.7rem 1.25rem` | `var(--mgp-space-sm) var(--mgp-space-lg)` |
| ML-09 | `MainLayout.razor.css` 12 | Hardkodning | `z-index: 1000` ligger under `.nav-drawer` (1050), `.confirm-dialog-backdrop` (1060) og `.toast-stack` (1080). Fejlbanneret kan blive dækket | Nyt token, fx `--mgp-z-error: 1090` |
| ML-10 | `MainLayout.razor.css` 18-19 | Hardkodning | `right: 0.75rem; top: 0.5rem` | `var(--mgp-space-sm)` og `var(--mgp-space-xs)` |
| ML-11 | `MainLayout.razor.css` 1 / `print.css` | Manglende komponent (afvigelse fra Appendiks A, print) | Et synligt fejlbanner kommer med på print | Tilføj `#blazor-error-ui` til skjul-listen i `print.css` |

## Åbne punkter
* `App.razor` har `lang="en"`, selv om UI-tekster skal være danske. Uden for scope.
* ML-01: Tjek, om tests søger efter de engelske tekster, før de ændres.
