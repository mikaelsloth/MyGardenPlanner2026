# Dokumentation: ManageNavMenu

| Felt | Værdi |
| ---- | ---- |
| Bruges af | ManageLayout (`Components\Account\Shared\ManageLayout.razor`, linje 11) |
| Filer | `Components\Account\Shared\ManageNavMenu.razor` |
| Namespace | `MyGardenPlanner2026.Components.Account.Shared` |
| Render mode | Arvet (statisk SSR; hverken `App.razor` eller `Routes.razor` angiver `@rendermode`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Lodret menu til kontosiderne. Linket "Eksterne logins" vises kun, når mindst én ekstern loginudbyder er konfigureret. `NavLink` markerer det aktive link med klassen `active` og `aria-current="page"`.

## Primære filer
`ManageNavMenu.razor` / `ManageNavMenu.razor.cs`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen egne | Kun frameworkets `NavLink` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Ingen | - |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | - |

## Tilstande

| Tilstand | Beskrivelse |
| ---- | ---- |
| Uden eksterne logins | 6 links. "Eksterne logins" er skjult. |
| Med eksterne logins | 7 links. |
| Aktivt link | Klassen `active` på det matchende link. |

Komponenten har ingen egne loading-, empty-, error- eller disabled-tilstande.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `SignInManager<ApplicationUser>` | Service (ASP.NET Core Identity) | `GetExternalAuthenticationSchemesAsync()` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | - | - |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Manage` | NavLink (`Match="NavLinkMatch.All"`) | - | - |
| `Account/Manage/Email` | NavLink | - | - |
| `Account/Manage/ChangePassword` | NavLink | - | - |
| `Account/Manage/ExternalLogins` | NavLink | `hasExternalLogins` | - |
| `Account/Manage/TwoFactorAuthentication` | NavLink | - | - |
| `Account/Manage/Passkeys` | NavLink | - | - |
| `Account/Manage/PersonalData` | NavLink | - | - |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Ingen. Komponenten udfører ingen handlinger, der bør logges. | - | - |

## XML-dokumentation
* Opdaterede medlemmer: `ManageNavMenu` (klasse), `OnInitializedAsync` (protected)
* Udeladt (internal/protected/private): `hasExternalLogins` og den injicerede `SignInManager` (private, ikke ønsket dokumenteret)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| DF-01 | `ManageNavMenu.razor`, linje 6-30 | Manglende komponent | Menuen bruger Bootstraps `nav nav-pills` / `nav-link` i stedet for den globale `.nav-link-item` (`navigation.css`). `bootstrap-overrides.css` tilpasser ikke `nav-pills`, så farverne er Bootstraps standard og ikke MGP-tokens (`--mgp-primary-soft`, `--mgp-primary-dark`, `--mgp-text-muted`). | Brug `class="nav-link-item"` på hver `NavLink`. `.nav-link-item.active` virker med `NavLink`s standardklasse. |
| DF-02 | `ManageNavMenu.razor`, linje 8-29 | Hardkodning (Bootstrap-standard) | `.nav-link` er ikke omfattet af touch target-reglen i `accessibility.css`. Beregnet højde er ca. 41 px, under `--mgp-touch-target-min` (44 px). Ikke målt i browser. | Løses af DF-01, da `.nav-link-item` har `min-height: var(--mgp-touch-target-min, 44px)`. |
| DF-03 | `ManageNavMenu.razor`, linje 6 og 31 | Manglende komponent | Afviger fra Appendiks A (NavMenu): listen er ikke omsluttet af et semantisk `<nav>`. | Omslut `<ul>` med `<nav aria-label="Kontomenu">`. |
| DF-04 | `ManageNavMenu.razor`, linje 6 | Manglende komponent | Appendiks A: navigation skjules ved print. `print.css` rammer ikke `.nav` eller `.nav-pills`, så menuen udskrives. | Tilføj den eksisterende klasse `screen-only` på `<nav>`. |

## Åbne punkter
* Undersider markerer intet menupunkt, da deres route ikke ligger under menulinkets route: EnableAuthenticator, Disable2fa, GenerateRecoveryCodes, ResetAuthenticator, RenamePasskey, SetPassword og DeletePersonalData. Vurderingen bygger på standardroutes udledt af sidedokumentationens filnavne.
* `ManageNavMenu.razor`, linje 2: `@using MyGardenPlanner2026.Core.Entities;` er allerede i `Components\_Imports.razor`.
* `Logging Event Ids.md` slutter ved 1241, men næste ledige er oplyst som 1244. Kontrollér, at 1242-1243 bliver registreret.
