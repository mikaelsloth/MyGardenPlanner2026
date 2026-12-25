# Dokumentation: ManageLayout

| Felt | Værdi |
| ---- | ---- |
| Bruges af | Alle sider i `Components\Account\Pages\Manage` via `_Imports.razor` (`@layout ManageLayout`), se listen nedenfor |
| Filer | `Components\Account\Shared\ManageLayout.razor` |
| Namespace | `MyGardenPlanner2026.Components.Account.Shared` |
| Render mode | Arvet. Ingen egen `@rendermode`; `<Routes />` i `App.razor` har heller ingen (statisk SSR) |
| Adgang | Ingen egne tjek. Siderne er beskyttet af `[Authorize]` i `Pages\Manage\_Imports.razor` |

**Sider** (udledt af sidedokumentationens filnavne under `Documentation\Specifications\Pages`):
`account-manage`, `-changepassword`, `-deletepersonaldata`, `-disable2fa`, `-email`, `-enableauthenticator`, `-externallogins`, `-generaterecoverycodes`, `-passkeys`, `-personaldata`, `-renamepasskey-id`, `-resetauthenticator`, `-setpassword`, `-twofactorauthentication`.

## Funktionalitet
Indlejret layout under `MainLayout` for kontosiderne. Viser en fast overskrift, `ManageNavMenu` i venstre kolonne og sidens indhold i højre.

## Primære filer
`ManageLayout.razor`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| ManageLayout | `ManageNavMenu` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Ingen egne | `Body` er arvet, se næste tabel |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| RenderFragment | `Body`, `RenderFragment?`, arvet fra `LayoutComponentBase`. Sidens indhold vises i højre kolonne |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| Ingen | Layoutet har ingen egne tilstande |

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
| Ingen direkte | - | - | Links ligger i `ManageNavMenu` |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Ingen logging (ingen code-behind eller logik) | - | Ikke relevant |

## XML-dokumentation
* Opdaterede medlemmer: ingen (komponenten har ingen code-behind)
* Udeladt (internal/protected/private): ingen

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| ML-01 | `ManageLayout.razor`, `<h1>` og `<h2>` | Manglende komponent | Overskrift og undertitel er rå HTML. `PageHeader` findes til titel og intro, men er i Appendiks A beskrevet til offentlige sider. | Brug `PageHeader` med "Administrer din konto" som titel og "Skift dine kontoindstillinger" som intro. Udvid komponentordbogens anvendelsesområde. |
| ML-02 | `ManageLayout.razor`, `<h1>` | Manglende komponent | Alle kontosider får samme `<h1>` fra layoutet. `FocusOnNavigate` (`Selector="h1"`) i `Routes.razor` fokuserer den første `h1`, som derfor ikke fortæller, hvilken side man er på. | Lad hver side eje sin `<h1>` (`PageHeader` eller `DetailHeader`), og vis "Administrer din konto" som almindelig tekst i layoutet. |
| ML-03 | `ManageLayout.razor`, `<h2>` | Manglende komponent | `<h2>` bruges til en undertitel, ikke til en sektion. Det giver et misvisende overskriftshierarki. | Vis teksten som intro (`PageHeader` eller `.form-intro`). |
| ML-04 | `ManageLayout.razor`, `<hr />` | Dublet | Skillelinjen bruger Bootstraps standardstil, selv om samme adskillelse findes globalt med tokens. | Fjern `<hr />`, og brug `.detail-header` (`border-bottom: 1px solid var(--mgp-border)`). |
| ML-05 | `ManageLayout.razor`, `.row` / `.col-lg-3` / `.col-lg-9` | Dublet | Bootstrap-grid skifter ved 992px, mens `AppShell` og `.detail-layout-grid` skifter ved 940px. Spacing følger ikke `--mgp-*`-tokens. | Ny klasse i global CSS, fx `.manage-layout-grid` med `gap: var(--mgp-section-gap)` og én kolonne under 940px. |
| ML-06 | `ManageLayout.razor`, menukolonnen | Dublet | Appendiks A kræver, at navigation skjules ved print. `print.css` skjuler ikke `.nav` eller denne kolonne, så menuen udskrives. | Sæt `screen-only` på menukolonnen. Klassen skjules allerede i `print.css`. |

## Åbne punkter
* Listen over sider er ikke verificeret mod sidernes `.razor`-filer. En side med egen `@layout` vil afvige.
* `ManageNavMenu`: roden er en `<ul>` uden `<nav>`, og den bruger `nav-pills` i stedet for `.nav-link-item`. Hører til i `ManageNavMenu.md`.
* `App.razor` har `<html lang="en">`, selv om UI er på dansk. Uden for scope, men bør rettes (tilgængelighed).
