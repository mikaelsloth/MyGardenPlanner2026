# Dokumentation: AppNavDrawer

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `AppShell` (indirekte: `/demo-dashboard`) |
| Filer | `Components\Layout\AppNavDrawer.razor` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Ingen egen `@rendermode`. Arves fra `AppShell`, som er et layout og i dag renderes statisk (se Åbne punkter) |
| Adgang | Ingen egne `[Authorize]`-tjek. Adgang arves fra siden. `AuthorizeView` viser kun e-mail og "Log ud" for indloggede |

## Funktionalitet
Mobil off-canvas menu til `AppShell` med brandnavn, brugerens navn (`User.Identity.Name`) og "Log ud" (POST til `Account/Logout`, `returnUrl=/`).
Lukkes med Esc eller klik på baggrunden og fanger tastaturfokus, når den er åben.

## Primære filer
`AppNavDrawer.razor` / `.razor.cs` / `.razor.css`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Projektkomponenter | Ingen |
| Framework | `AuthorizeView`, `AntiforgeryToken` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `IsOpen` | `bool`, default `false`, ikke `EditorRequired`. Om skuffen er åben. Lukket skuffe er `inert` |
| `OnClose` | `EventCallback`, ingen default, ikke `EditorRequired`. Beder forælderen om at lukke skuffen |
| `[CascadingParameter]` | Ingen egne. `AuthorizeView` kræver cascading authentication state |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `OnClose` | `EventCallback`. Udløses ved klik på `.drawer-backdrop` og ved Esc i skuffen |
| RenderFragments | Ingen parametre |

## Tilstande

| Tilstande | Beskrivelse |
| ---- | ---- |
| Lukket | Ingen backdrop, `inert`, placeret uden for skærmen |
| Åben | Backdrop, klassen `open`, aktivt fokus-trap |
| Indlogget | Brand, brugernavn og "Log ud" |
| Ikke indlogget | Kun brand. Fokus sættes på selve `<nav>` |
| Loading / empty / error / disabled | Ingen |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IFocusTrapService` | Service | Injiceres og gives til `FocusTrapScope`, som kalder `ActivateAsync` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `FocusTrap` (lazy property) | Intern | Ingen |
| `HandleCloseAsync` | Intern | Ingen |
| `HandleKeyDownAsync` | Intern | `e: KeyboardEventArgs` |
| `FocusTrapScope.SyncAsync` | Ekstern | `shouldBeActive: bool`, `container: ElementReference` |
| `FocusTrapScope.DisposeAsync` | Ekstern | Ingen |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | - | - | - |

`Account/Logout` er en form-POST og ikke et link.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Komponenten logger ikke | - | Ingen forslag |

## XML-dokumentation
* Opdaterede medlemmer: `IsOpen`, `OnClose`, `OnAfterRenderAsync`, `HandleKeyDownAsync`, `DisposeAsync`
* Udeladt (internal/protected/private):
  * `drawerElement`, `focusTrapScope`, `FocusTrapService`, `HandleCloseAsync`: ikke ønsket dokumenteret
  * `FocusTrap`: ikke ønsket dokumenteret (den tilsvarende i `NavDrawer` har XML-doc)
* Klassens eksisterende summary er uændret

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| AND-01 | `AppNavDrawer.razor` 3-13 og `.razor.cs`; `NavDrawer.razor` / `.razor.cs` | Dublet | Backdrop, `<nav>`-skal, parametre, fokus-trap, Esc-håndtering og dispose er ens i de to drawers | Fælles `Drawer`-komponent med `IsOpen`, `OnClose`, `AriaLabel` og `ChildContent` |
| AND-02 | `AppNavDrawer.razor` 20-24; `AppShell.razor` 18-22 | Dublet | Samme logout-form to steder | Ny `LogoutForm`-komponent |
| AND-03 | `AppNavDrawer.razor.css` 15-21; `AppShell.razor.css` 22-28 | Dublet | `.app-nav-drawer-logout-btn` og `.app-sidebar-logout-btn` har identiske regler | Flyt til `LogoutForm.razor.css` (se AND-02) |
| AND-04 | `AppNavDrawer.razor.css` 9-13; `AppShell.razor.css` 15-20 | Dublet | E-mail-stilen er gentaget. Drawer-varianten mangler `margin: 0`, så den globale `p`-margin lægges oven i `stack-md`-afstanden | Fælles global klasse (fx `.app-user-email`) med `margin: 0` |
| AND-05 | `AppNavDrawer.razor.css` 2-7; `AppShell.razor.css` 2-6 og 36-39 | Dublet | Brand-stilen (farve og vægt) findes tre gange | Fælles global klasse (fx `.app-brand`) |
| AND-06 | `wwwroot/03-components/dialogs-drawers.css` 93, 97, 100, 110, 111 | Hardkodning | Bredde `min(86vw, 340px)`, z-index `1050`/`1040`, transition `0.25s` og backdrop-farve `rgba(36, 49, 40, 0.4)` uden tokens | `--mgp-drawer-width`, `--mgp-z-drawer`, `--mgp-z-backdrop`, `--mgp-drawer-transition`, `--mgp-overlay-bg` |
| AND-07 | `AppNavDrawer.razor` 14-26; `AppShell.razor` aside | Manglende komponent | Appendiks A angiver `NavMenu`, delt mellem desktop-sidebar og drawer. Den findes ikke her, og skuffen har ingen navigationslinks | Indfør `NavMenu` (`<nav>` med `<ul>`), når `AppShell` får navigation |

## Åbne punkter
* **Fejl: mobilmenuen kan ikke åbnes.** `AppShell` er et layout uden interaktiv render mode. `@rendermode InteractiveServer` på `DemoDashboardPage` gælder ikke layoutet, og `App.razor` sætter ingen render mode på `Routes`. `@onclick="ToggleMobileMenu"` virker derfor ikke, og "Log ud" kan ikke nås under 940px. Fundet ved kodegennemgang, ikke afprøvet i browser. Forslag: saml menuknap og `AppNavDrawer` i én interaktiv komponent (samme mønster som `NavDrawer` i `PublicHeader`), og kontrollér at `AuthorizeView` og `AntiforgeryToken` virker i den.
* En åben skuffe lukkes ikke, hvis vinduet udvides til 940px eller mere. Appendiks A angiver, at den kun hører til mobil/tablet.
* `demo-dashboard.md` er ikke sammenholdt med dette dokument.
* `Logging Event Ids.md` slutter ved 1241. Næste ledige er oplyst som 1244.
