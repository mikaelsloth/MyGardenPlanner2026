# Dokumentation: AdminLayout

| Felt | Værdi |
| ---- | ---- |
| Bruges af | Alle sider i `Components/Pages/Admin/` via `_Imports.razor` (`@layout AdminLayout`): `/admin/subscriptions`, `/admin/security-policies`, `/admin/jit-requests`, `/admin/audit-log` |
| Filer | `Components/Layout/AdminLayout.razor` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Arvet. `Routes` har ingen `@rendermode` i `App.razor`, så layoutet renderes statisk (SSR). Sidernes egen render mode gælder ikke layoutet. |
| Adgang | Ingen egne tjek. Siderne beskytter sig selv med `[Authorize]`; `AuthorizeRouteView` i `Routes.razor` håndhæver det. |

## Funktionalitet
Fælles layout for admin-siderne. Viser `AdminNavMenu` til venstre og sidens indhold til højre. Under 992px (Bootstrap `lg`) stables de, med menuen øverst.

## Primære filer
`AdminLayout.razor` / `AdminLayout.razor.css`

Layoutet arver `LayoutComponentBase` og er selv indlejret i `MainLayout`.

Bemærk: Layoutet omslutter også `NotAuthorized`-indholdet på admin-sider. `AdminNavMenu` filtrerer selv sine links efter adgang.

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `AdminNavMenu` | Navigation mellem admin-siderne. Se `AdminNavMenu.md`. |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Ingen egne | `Body` er arvet fra `LayoutComponentBase` (se nedenfor). |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| RenderFragment | `Body`, `RenderFragment?`, arvet. Sidens indhold, vises i højre kolonne (`col-lg-9`). |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| Ingen egne | Eventuelle tilstande håndteres af `AdminNavMenu` og de enkelte sider. |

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
| Ingen egne | - | Links ligger i `AdminNavMenu`. | - |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Ingen. Komponenten har ingen logik, så der foreslås ingen logging. | - | - |

## XML-dokumentation
* Opdaterede medlemmer: Ingen. Komponenten har ingen code-behind.
* Udeladt (internal/protected/private): Ingen.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| AL-01 | `AdminLayout.razor`, linje 5 | Hardkodning | `g-4` giver fast Bootstrap-gutter (1.5rem). Den følger ikke `[data-density]`. | Sæt `--bs-gutter-x` og `--bs-gutter-y` til `var(--mgp-section-gap)` på `.admin-layout-row` og fjern `g-4`. |
| AL-02 | `AdminLayout.razor`, linje 5, 6 og 9 | Hardkodning (afvigelse fra Appendiks A) | Kolonneskift sker ved 992px (`col-lg-*`). Appendiks A bruger 940px til skift mellem desktop og mobil. | Erstat Bootstrap-kolonnerne med CSS grid i `AdminLayout.razor.css` med media query `max-width: 939.98px`. |
| AL-03 | `AdminLayout.razor`, linje 6-8 | Hardkodning (afvigelse fra Appendiks A, print) | `NavMenu` skal skjules ved print. `print.css` skjuler hverken `.admin-nav-menu` eller dens kolonne. | Tilføj `screen-only` på kolonnen. |
| AL-04 | `AdminLayout.razor.css`, linje 4-5 | Dublet (betinget) | `padding-left/right: var(--mgp-page-x)`. `reset.css` giver allerede `main` samme vandrette padding. Ligger layoutet i `<main>`, bliver indrykningen dobbelt. | Fjern de to linjer, hvis `MainLayout` renderer `@Body` i `<main>`. |
| AL-05 | `AdminLayout.razor.css`, linje 1-2 | Dublet | Samme kommentar står to gange. | Slet den ene. |

## Åbne punkter
* AL-04 skal bekræftes mod `MainLayout.razor`.
* `AdminLayout` er ikke beskrevet i komponentordbogen i Appendiks A.
* Sidelisten under "Bruges af" bygger på links i `AdminNavMenu` og sidedokumentationen. Indholdet af `Components/Pages/Admin/` er ikke kontrolleret.
