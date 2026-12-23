# Dokumentation: PublicHeader

| Felt | Værdi |
| ---- | ---- |
| Bruges af | PublicLayout (`Components\Layout\PublicLayout.razor`, linje 11) |
| Filer | `Components\Layout\PublicHeader.razor` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Egen `@rendermode InteractiveServer` |
| Adgang | Arves fra forælder |

## Funktionalitet
Sticky topbar til offentlige sider med logo, navigation og knapperne "Log ind" og "Opret bruger".
Under 940 px erstattes navigationslinks af en menuknap, der åbner `NavDrawer`. Drawer og knap ligger i samme interaktive ø.

## Primære filer
PublicHeader.razor / .razor.cs / .razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| NavDrawer | Mobilmenu. Se `NavDrawer.md` |
| NavLink (framework) | "Forside" og "Priser & Abonnement" |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Ingen | – |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen egne | `NavDrawer.OnClose` (`EventCallback`) håndteres af `CloseMobileMenu` |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| Menu lukket (default) | `isMobileMenuOpen = false`, `aria-expanded="false"` |
| Menu åben | `isMobileMenuOpen = true`, `aria-expanded="true"` |
| Aktivt link | `NavLink` tilføjer klassen `active` (se PH-06) |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | – | – |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `AriaExtensions.ToAriaValue` (`Components\Foundation\AriaExtensions.cs`), returnerer `string` | Ekstern | `value: bool` (extension, `this`) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/` | href (logo) | Altid | Ingen |
| `/` | NavLink (`Match="NavLinkMatch.All"`) | Synlig fra 940 px | Ingen |
| `/pricing` | NavLink | Synlig fra 940 px | Ingen |
| `/account/login` | href | Altid | Ingen |
| `/account/register` | href | Altid | Ingen |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging. Komponenten skifter kun UI-tilstand | – | – |

## XML-dokumentation
* Opdaterede medlemmer: `PublicHeader` (klasse)
* Udeladt (internal/protected/private): `isMobileMenuOpen`, `ToggleMobileMenu`, `CloseMobileMenu` (private, ikke ønsket dokumenteret)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| PH-01 | PublicHeader.razor 25-30, .razor.css 32-35 | Afvigelse (accessibility) | `.header-touch-target` er scoped og rammer ikke `<a>`, som `NavLink` renderer. 44 px touch target er derfor ikke sikret på de to links | `.public-header-links ::deep .header-touch-target` |
| PH-02 | .razor.css 37-57 | Dublet | `.btn-ghost` og `.btn-primary` findes globalt i `bootstrap-overrides.css`. Lokal `.btn-ghost` afviger (tekstfarve og hover-baggrund) | Slet de lokale regler |
| PH-03 | .razor.css 32-35 | Dublet | `.btn` har allerede `min-height: var(--mgp-touch-target-min)` i `accessibility.css` | Behold kun klassen, hvor den tilfører `min-width` eller bruges på ikke-`.btn` |
| PH-04 | PublicHeader.razor 25-30, 35-40 | Dublet | De samme fire links er hardkodet i `NavDrawer.razor` | Fælles linkliste eller `NavMenu` (Appendiks A) |
| PH-05 | PublicHeader.razor 13-15 | Manglende komponent | Inline SVG til menuikon, selv om Bootstrap Icons er indlæst i `App.razor` | `<i class="bi bi-list" aria-hidden="true"></i>` |
| PH-06 | PublicHeader.razor 25-30 | Afvigelse (states) | Ingen lokal eller MGP-styling af `.active`. `text-body` fastlåser farven, så aktiv side ikke fremhæves | Fjern `text-body`, og style `::deep .active` med `--mgp-primary-dark` |
| PH-07 | PublicHeader.razor 18 | Hardkodning | `text-dark` er en Bootstrap-farve uden MGP-token. `fw-bold` overstyres af `.brand-text` | Fjern `text-dark` og `fw-bold` |
| PH-08 | PublicHeader.razor 4, print.css | Afvigelse (print) | `.public-header` skjules ikke ved print. Logo og navigationslinks kan komme med | Tilføj `d-print-none` på `<header>` |
| PH-09 | PublicHeader.razor 4 | Afvigelse (states) | Appendiks A angiver state `scrolled`. Den findes ikke | Implementér, eller fjern fra Appendiks A |
| PH-10 | PublicHeader.razor 8-12 | Afvigelse (accessibility) | Menuknappen mangler `aria-controls` | Giv `<nav>` i `NavDrawer` et `id`, og referér til det |
| PH-11 | PublicHeader.razor 34-41 | Afvigelse (mobil) | "Log ind" og "Opret bruger" vises også under 940 px og findes desuden i `NavDrawer`. Risiko for pladsmangel på smalle skærme (ikke verificeret visuelt) | Test ved 360 px. Skjul evt. under 940 px |

## Åbne punkter
* Skal "Log ind" og "Opret bruger" vises for en bruger, der er logget ind? Komponenten har intet adgangstjek.
* Drawer lukkes ikke af komponenten, hvis vinduet udvides til over 940 px, mens den er åben (ikke testet).
