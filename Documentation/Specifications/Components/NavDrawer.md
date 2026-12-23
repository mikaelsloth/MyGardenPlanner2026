# Dokumentation: NavDrawer

| Felt | Værdi |
| ---- | ---- |
| Bruges af | PublicHeader (`Components\Layout\PublicHeader.razor`, linje 46) |
| Filer | `Components\Layout\NavDrawer.razor` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Arvet. I praksis `InteractiveServer` fra PublicHeader |
| Adgang | Ingen egne tjek. Arves fra forælder |

## Funktionalitet
Off-canvas navigationsskuffe til mobil og tablet med offentlige links.
Den fanger tastaturfokus, når den er åben, og er `inert`, når den er lukket.

## Primære filer
`NavDrawer.razor` / `NavDrawer.razor.cs` / `NavDrawer.razor.css`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Projektkomponenter | Ingen |
| Rammeværk | `NavLink` (Forside, Priser & Abonnement) |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `IsOpen` | `bool`, default `false`, ikke `EditorRequired`. Styrer om skuffen er åben |
| `OnClose` | `EventCallback`, default tom, ikke `EditorRequired`. Beder forælderen om at lukke skuffen |
| `[CascadingParameter]` | Ingen |

NavDrawer ændrer ikke selv `IsOpen`. Forælderen skal sætte den til `false` i `OnClose`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnClose` (`EventCallback`): klik på baggrunden, Esc i skuffen eller klik på et af de fire links |
| RenderFragments | Ingen |

## Tilstande

| Tilstand | Beskrivelse |
| ---- | ---- |
| Lukket | `nav` uden klassen `open`, med `inert`. Ingen baggrund |
| Åben | Klassen `open`, baggrund (`.drawer-backdrop`) og aktivt fokus-trap. Fokus sættes på første link |
| loading / empty / error / disabled | Findes ikke |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IFocusTrapService` | Service (injiceret) | `ActivateAsync(ElementReference)`, kaldt via `FocusTrapScope` |
| `FocusTrapService` | Service (implementering, scoped) | `ActivateAsync`, `DisposeAsync` |

## Hjælpere

Fokus-trap-hjælperne har ingen egen side og dokumenteres her som første komponent, der bruger dem.

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `FocusTrap` (property) | Intern | Ingen. Opretter `FocusTrapScope` ved første brug |
| `HandleCloseAsync` | Intern | Ingen |
| `HandleKeyDownAsync` | Intern | `e: KeyboardEventArgs` |
| `FocusTrapScope.SyncAsync` | Ekstern | `shouldBeActive: bool`, `container: ElementReference` |
| `FocusTrapScope.DisposeAsync` | Ekstern | Ingen |
| `focus-trap.js`: `activate` | Ekstern | `container: HTMLElement`. Returnerer trap-id |
| `focus-trap.js`: `deactivate` | Ekstern | `id: number`. Returnerer fokus, hvis trap'et var øverst |

### Fokus-trap, forløb
1. `OnAfterRenderAsync` kalder `SyncAsync(IsOpen, drawerElement)`.
2. Ved åbning importeres `./js/focus-trap.js` (én gang), og `activate` kaldes.
3. `Tab` og `Shift+Tab` holdes i øverste trap i stakken.
4. Ved lukning kaldes `deactivate`, og fokus går tilbage til udløseren.
5. Esc håndteres i Blazor, ikke i JavaScript.

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/` | NavLink (`Match="NavLinkMatch.All"`) | Ingen. Kan kun nås, når skuffen er åben | Ingen |
| `/pricing` | NavLink | Samme | Ingen |
| `/account/login` | href | Samme | Ingen |
| `/account/register` | href | Samme | Ingen |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | - | - | Ingen logging i komponent eller hjælpere. Intet tilføjes. Næste ledige er fortsat 1242 |

## XML-dokumentation
* Opdaterede medlemmer:
  * `NavDrawer`: klasse, `IsOpen`, `OnClose`, `DisposeAsync`, `FocusTrap`, `OnAfterRenderAsync`, `HandleKeyDownAsync`
  * `FocusTrapScope`: klasse, `SyncAsync`, `DisposeAsync`, `ReleaseAsync`
  * `IFocusTrapService`: `ActivateAsync`
  * `FocusTrapService`: klasse, `ActivateAsync`, `GetModuleAsync`, `DisposeAsync`
  * `FocusTrapService.Handle`: klasse, `DisposeAsync`
* Udeladt (internal/protected/private):
  * `drawerElement`, `focusTrapScope`, `FocusTrapService` (injiceret property), `HandleCloseAsync`: private og ikke ønsket dokumenteret
  * Private felter og konstanter i `FocusTrapScope`, `FocusTrapService` og `Handle`: ikke ønsket dokumenteret

## Designfund

Linjenumre i CSS- og Razor-filer er talt ud fra de modtagne filer.

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| ND-01 | `NavDrawer.razor.css` 7-11 | Dublet | `.nav-drawer .nav-link-item` gentager `display: flex` og `align-items: center` fra `navigation.css` og `min-height` fra `accessibility.css`. Pga. CSS-isolation rammer reglen desuden kun de to `<a>`, ikke de to `NavLink` | Slet reglen |
| ND-02 | `NavDrawer.razor.css` 13-15 | Dublet (virkningsløs CSS) | `.nav-drawer:focus-visible { outline: none; }` overstyres af den globale `:focus-visible`, som bruger `!important` | Slet reglen og behold global fokusmarkering |
| ND-03 | `NavDrawer.razor.css` 2-5 | Dublet | `.nav-drawer-list` sætter margin og padding til 0. `list-unstyled` fjerner allerede venstre padding | Brug `m-0 p-0` og slet klassen |
| ND-04 | `NavDrawer.razor` 14 | Manglende komponent | `d-flex flex-column gap-2` bruger Bootstrap-spacing i stedet for projektets stack-klasse | Brug `stack-xs` (`--mgp-space-xs`) |
| ND-05 | `NavDrawer.razor` 15-34 | Manglende komponent | Linklisten er skrevet direkte og gentaget i `PublicHeader.razor`. Appendiks A foreskriver en delt `NavMenu` | Fælles komponent med offentlige links til header og skuffe |
| ND-06 | `dialogs-drawers.css` 110 | Hardkodning | Baggrunden bruger `rgba(36, 49, 40, 0.4)` | Ny token, fx `--mgp-backdrop` |
| ND-07 | `dialogs-drawers.css` 93, 97, 100, 111 | Hardkodning | Bredde `340px`/`86vw`, `z-index` 1050/1040 og `0.25s` uden tokens | Tokens, fx `--mgp-drawer-width`, `--mgp-z-drawer`, `--mgp-z-backdrop`, `--mgp-transition-drawer` |
| ND-08 | `NavDrawer.razor.css` 8 | Hardkodning | Fallback `44px` gentager `--mgp-touch-target-min`. Løses af ND-01 | Slet sammen med reglen |
| ND-09 | `NavDrawer.razor` 8-36 | Appendiks A-afvigelse (accessibility) | Ingen synlig lukkeknap. Lukning kræver Esc, klik på baggrunden (en `div` uden rolle) eller navigation. Svært for skærmlæser på touch | Tilføj `button.icon-button` med `aria-label="Luk menu"` |
| ND-10 | `dialogs-drawers.css` 89-112 | Appendiks A-afvigelse (mobil) | Skuffen er kun til under 940 px, men intet skjuler eller lukker den derover. Udvides vinduet, mens den er åben, forbliver den åben med aktivt fokus-trap, og menuknappen er skjult | Luk skuffen, når 940 px passeres (fx `matchMedia`-lytter, der kalder `OnClose`). CSS alene frigiver ikke trap'et |

Opfyldt: tokens `--mgp-surface`, `--mgp-border` og `--shadow-lg`, fokus-trap med fokusretur, `aria-expanded` på menuknappen, skjult ved print og reduced motion.

## Åbne punkter
* **Fejl ved aktivering:** `FocusTrapScope.SyncAsync` sætter `isActive`, før aktiveringen lykkes. Kaster `ActivateAsync`, forsøges der ikke igen, før skuffen har været lukket. Overvej rettelse i separat PR med test.
* **Loggede brugere:** Skuffen viser altid "Log ind" og "Opret bruger". Er det tilsigtet?
* **Placering:** Appendiks A lægger `NavDrawer` under `Interaction\`. Filen ligger i `Layout\`.
* **Sidedokumentation:** `Documentation\Specifications\Pages` er ikke læst.