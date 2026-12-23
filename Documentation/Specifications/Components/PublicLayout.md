# Dokumentation: PublicLayout

| Felt | Værdi |
| ---- | ---- |
| Bruges af | **Offentlige sider** (`Components/Pages`): `LandingPage`, `AboutPage`, `PricingPage`, `PrivacyPage`, `TermsPage`, `InviteAcceptancePage`, `OnboardingWelcomePage`, `OnboardingCheckoutPage`, `NotFound`, `Error`<br>**Account-sider** (`Components/Account/Pages`): via `_Imports.razor`; `Login` og `Register` angiver også selv `@layout` |
| Filer | `MyGardenPlanner2026/MyGardenPlanner2026/Components/Layout/PublicLayout.razor` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Arvet, ingen egen `@rendermode`. Layoutet renderes statisk (SSR). `PublicHeader` er en `InteractiveServer`-ø |
| Adgang | Ingen egne tjek. Arves fra den side, der bruger layoutet |

## Funktionalitet
Layout for offentlige sider og Account-sider med spring-link, header, hovedindhold og footer.
Arver `LayoutComponentBase` og viser sidens indhold i `<main id="main-content">`.

## Primære filer
`PublicLayout.razor` / `PublicLayout.razor.css`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| PublicHeader | Topnavigation. Ejer selv `NavDrawer` til mobil (se PublicHeader.md) |
| PublicFooter | Sidefod med links og systemstatus (se PublicFooter.md) |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Body (arvet) | `RenderFragment?`, default `null`, ikke `EditorRequired`. Sidens indhold, sættes af Blazor. Arvet fra `LayoutComponentBase` |

Ingen egne parametre.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| RenderFragment | `Body`: vises i `<main id="main-content">` |

Ingen events.

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| Ingen | Komponenten har ingen egne tilstande |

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
| `#main-content` (opløses til `/#main-content`, se PL-01) | href | Altid | - |

Links i header og footer er dokumenteret i børnekomponenterne.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Ingen logging (ingen code-behind) | - | Intet mangler |

Næste ledige EventId er fortsat 1242.

## XML-dokumentation
* Opdaterede medlemmer: ingen. Komponenten har ingen code-behind.
* Udeladt (internal/protected/private): ingen.

## Designfund

| ID | Fil / linje | Kategori | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| PL-01 | PublicLayout.razor, linje 6 | Afvigelse (accessibility) | `App.razor` har `<base href="/">`. `href="#main-content"` opløses derfor til `/#main-content`. På andre sider end `/` fører spring-linket til forsiden | Byg `href` ud fra aktuel URL via `NavigationManager` (uden eksisterende fragment) efterfulgt af `#main-content` |
| PL-02 | PublicLayout.razor.css, linje 27-36; accessibility.css (`.sr-only`) | Afvigelse (accessibility) | Global `.sr-only` bruger `!important`. Den lokale `.sr-only-focusable:focus` gør ikke. Spring-linket forbliver skjult ved tastaturfokus | Erstat `sr-only sr-only-focusable` med `visually-hidden-focusable`. Tilføj klassen `skip-link` med `top: 0; left: 0` og `z-index` over `.sticky-top` (1020) |
| PL-03 | PublicLayout.razor.css, linje 15-25 | Dublet | `.sr-only` findes allerede i `02-base/accessibility.css` | Slet den lokale regel |
| PL-04 | PublicLayout.razor.css, linje 2-5 | Dublet | `background-color` og `color` er allerede sat på `body` i `02-base/reset.css` | Slet reglen `.public-layout-shell` |
| PL-05 | PublicLayout.razor.css, linje 7-12 | Dublet | Padding gentager den globale `main`-regel i `reset.css`. Kun bundpadding afviger (`--mgp-page-y` mod `--mgp-space-2xl`) | Slet reglen og brug den globale. Skal nuværende bundafstand bevares, så behold kun `padding-bottom` |
| PL-06 | PublicLayout.razor.css, linje 35 | Hardkodning | `z-index: 9999` uden token | Indfør fx `--mgp-z-skip-link` |
| PL-07 | PublicLayout.razor, linje 11 og 19; print.css | Afvigelse (print) | Appendiks A kræver, at navigation skjules ved print. `.public-header` og `.public-footer`-navigationen er ikke omfattet af `print.css` | Tilføj `.public-header` til skjul-listen i `print.css`. Skjul footerens navigationskolonner med `.screen-only` |
| PL-08 | PublicLayout.razor | Afvigelse (variants) | Appendiks A angiver `standard` og `centered-auth`. Komponenten har ingen variant | Afklar: ret Appendiks A (`AuthPageShell` dækker login/register) eller tilføj variant |

## Åbne punkter
* `Login.razor` og `Register.razor` har `@layout PublicLayout`, selvom `Account/Pages/_Imports.razor` allerede sætter det. Afklar, om linjerne kan fjernes.
* PL-01 og PL-02 er udledt af koden. Verificér i browser: åbn `/about`, tryk Tab og derefter Enter.
* Uden for scope: `App.razor` har `<html lang="en">`, men UI-teksten er dansk. Bør være `lang="da"`.