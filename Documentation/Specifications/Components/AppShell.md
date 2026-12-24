# Dokumentation: AppShell

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `/demo-dashboard` (`DemoDashboardPage`, via `@layout`) |
| Filer | `MyGardenPlanner2026/MyGardenPlanner2026/Components/Layout/AppShell.razor` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Arvet. Ingen egen `@rendermode`; `<Routes />` har heller ingen, så layoutet renderes statisk (SSR). Sidens `@rendermode` gælder kun `@Body`. |
| Adgang | Ingen egne tjek. Login kræves af sidens `[Authorize]`. `OnboardingGate` viser kun `@Body` ved aktiv haveadgang. `AuthorizeView` viser bruger og "Log ud" for indloggede. |

## Funktionalitet
Layout til app-sider med desktop-sidebar, mobil topbar, "Spring til hovedindhold"-link og off-canvas menu.
Sidens indhold vises i `<main id="main-content">` gennem `OnboardingGate`.

## Primære filer
`AppShell.razor` / `AppShell.razor.cs` / `AppShell.razor.css`

Global CSS: `wwwroot/03-components/layout-shell.css` (`.app-shell`, `.desktop-sidebar`, `.mobile-header`).

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `OnboardingGate` | Omslutter `@Body` |
| `AppNavDrawer` | Mobil off-canvas menu |
| `AuthorizeView` | Framework. Viser e-mail og logout-formular |
| `AntiforgeryToken` | Framework. Token i logout-formularen |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `Body` | `RenderFragment?`, default `null`, ikke `EditorRequired`. Arvet fra `LayoutComponentBase`: sidens indhold. |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `Body` | `RenderFragment?`. Vises i `<main>`, når `OnboardingGate` giver adgang. |

Ingen egne events. `AppShell` giver `CloseMobileMenu` til `AppNavDrawer.OnClose`.

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| Menu lukket (default) | `isMobileMenuOpen = false` |
| Menu åben | `isMobileMenuOpen = true`. Kræver interaktiv rendering, se D01. |
| Desktop (≥ 940 px) | Sidebar vises, mobil topbar skjult |
| Mobil (< 940 px) | Sidebar skjult, mobil topbar vises |
| Anonym | Bruger og "Log ud" vises ikke |
| Loading / ingen adgang | Håndteres af `OnboardingGate` |
| Print | Sidebar, topbar og drawer skjules (`print.css`) |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | – | – |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `ToggleMobileMenu` | Intern | – |
| `CloseMobileMenu` | Intern | – |
| `AriaExtensions.ToAriaValue` | Ekstern | `value: bool` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `#main-content` (se D02) | href | Altid | – |
| `/` | href | Kun synlig på desktop (sidebar) | – |

Logout er en formular (`POST Account/Logout`, `returnUrl=/`), ikke et link. Kun for indloggede.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i komponenten | – | – |

## XML-dokumentation
* Opdaterede medlemmer: `AppShell` (klasse)
* Udeladt (internal/protected/private): `isMobileMenuOpen`, `ToggleMobileMenu`, `CloseMobileMenu` (private, ikke ønsket dokumenteret)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D01 | `AppShell.razor` l. 30-34 og sidste linje | Afvigelse (states) | Layoutet renderes statisk, så `@onclick` udføres ikke. Menuknappen kan ikke åbne `AppNavDrawer`, og mobilbrugere kan ikke nå "Log ud". | Flyt topbar og drawer til en selvstændig komponent med `@rendermode InteractiveServer`. |
| D02 | `AppShell.razor` l. 4 | Afvigelse (accessibility) | Med `<base href="/">` peger `#main-content` på `/#main-content` og ikke på den aktuelle side. | Byg href ud fra den aktuelle URI (`NavigationManager.Uri` uden fragment + `#main-content`). |
| D03 | `AppShell.razor` l. 4 | Afvigelse (accessibility) | `.sr-only` skjuler også ved fokus (`accessibility.css`), og `sr-only-focusable` findes ikke i Bootstrap 5. Linket bliver aldrig synligt. | Erstat `sr-only sr-only-focusable` med `visually-hidden-focusable`. Giv linket `z-index` over `.mobile-header` (1020). |
| D04 | `AppShell.razor` l. 30-31 | Afvigelse (accessibility) | Menuknappen har `p-2` om et 24 px ikon, dvs. ca. 40 px bred. Kravet er 44×44 px. | `class="btn btn-ghost icon-button"` |
| D05 | `AppShell.razor` l. 35-37 | Manglende komponent | Inline SVG, selv om Bootstrap Icons er indlæst. | `<i class="bi bi-list" aria-hidden="true"></i>` |
| D06 | `AppShell.razor` l. 14-25; `AppNavDrawer.razor` | Dublet | E-mail og logout-formular er gentaget i begge komponenter. | Fælles komponent, fx `LogoutForm`. |
| D07 | `AppShell.razor.css` (`.app-sidebar-user-email`, `.app-sidebar-logout-btn`, brand-klasser); `AppNavDrawer.razor.css` | Dublet | Næsten identiske regler for brand, e-mail og logout-knap. | Saml i den fælles komponent eller i `navigation.css`. |
| D08 | `AppShell.razor` l. 29-40 | Manglende komponent | Mobil topbar er inline. Appendiks A definerer `MobileHeader`. | Udskil `MobileHeader` (kan løses sammen med D01). |
| D09 | `layout-shell.css`, `.mobile-header` | Hardkodning | `rgba(250, 248, 242, 0.92)` er `--mgp-bg` skrevet som rå værdi. | `color-mix(in srgb, var(--mgp-bg) 92%, transparent)` |

## Åbne punkter
* D01-D03 er udledt af koden og ikke afprøvet i browser.
* Appendiks A's variant `sidebar-collapsed` er ikke implementeret, selv om CSS og token findes.
* Sidebaren har ingen navigation. Appendiks A beskriver `NavMenu` delt mellem sidebar og drawer.
* `GardenAccessManagementPage` nævner kun `AppShell` i en kommentar og bruger den ikke.
