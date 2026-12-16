# Dokumentation: PersonalData

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/PersonalData` |
| Filer | `Components\Account\Pages\Manage\PersonalData.razor`, `Components\Account\Pages\Manage\PersonalData.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Account.Shared.ManageLayout` (`@layout` i `Manage\_Imports.razor`; overstyrer `PublicLayout` fra `Pages\_Imports.razor`). `ManageLayout` bruger selv `MyGardenPlanner2026.Components.Layout.MainLayout`. |
| Render mode | Statisk SSR (arvet: hverken siden, `Routes` eller `HeadOutlet` i `App.razor` har `@rendermode`; `[ExcludeFromInteractiveRouting]` i `Pages\_Imports.razor`) |
| Adgang | `[Authorize]` uden policy eller rolle (`Manage\_Imports.razor`). Anonym: `RedirectToLogin` via `Routes.razor`. |

## Funktionalitet
Forklarer, at brugeren kan downloade eller slette sine personlige data, med knappen "Download" (POST-formular til `Account/Manage/DownloadPersonalData`) og linket "Slet" (til `Account/Manage/DeletePersonalData`). Kodebaggen slår kun brugeren op: findes brugeren ikke (fx slettet, mens login-cookien stadig er gyldig), omdirigeres til `Account/InvalidUser` med en statusbesked.
Titel: "Personlige data – MyGardenPlanner". Siden har ingen `h1`; den ligger i `ManageLayout` ("Administrer din konto"), og sidens egen overskrift er `h3` "Personlige data".

## Primære filer
PersonalData.razor / PersonalData.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (ikke angivet her; læser og sletter cookien `Identity.StatusMessage`) | Ingen (næste iteration) |
| `ManageLayout` (via `@layout`) | Ingen egne (arver `LayoutComponentBase.Body`) | Ingen (næste iteration) |
| `ManageNavMenu`, `MainLayout` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `AntiforgeryToken` (framework) | Ingen | n/a |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (ASP.NET Core Identity, `@inject`) | `GetUserAsync(ClaimsPrincipal)` (kaldt med `HttpContext.User`); `GetUserId(ClaimsPrincipal)` (indirekte, i `IdentityRedirectManager.RedirectToInvalidUser`) |
| `IdentityRedirectManager` | Service (`internal sealed`, `Components\Account`, `@inject`) | `RedirectToInvalidUser(UserManager<ApplicationUser>, HttpContext)` → `RedirectToWithStatus` → `RedirectTo` → `NavigationManager.NavigateTo` |
| `AccountMessages` | Konstantklasse (`internal static`) | `UserNotLoaded(string?)` (indirekte, via `IdentityRedirectManager`) |
| `ApplicationUser` | Entitet (`Core.Entities`) | Kun som typeparameter til `UserManager` |
| `HttpContext` | Framework (`[CascadingParameter]`) | `User`; sendes videre til `IdentityRedirectManager` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Manage/DownloadPersonalData` | form action (POST, `<form action=… method="post">`; ikke enhanced) | Ingen | Antiforgery-token (`<AntiforgeryToken />`) |
| `Account/Manage/DeletePersonalData` | href (`<a class="btn btn-danger">Slet</a>`) | Ingen | Ingen |
| `Account/InvalidUser` | NavigateTo (indirekte via `IdentityRedirectManager.RedirectToInvalidUser`) | Kun hvis `UserManager.GetUserAsync` returnerer `null` | Statuscookie `Identity.StatusMessage` = `Error: Brugeren med ID '<id>' kunne ikke indlæses.` (`MaxAge` 5 sek., `SameSite=Strict`) |

Begge href/action er relative (uden foranstillet `/`) og afhænger af `<base href="/" />` i `App.razor`. Links i `ManageLayout`/`ManageNavMenu` hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i `PersonalData.razor.cs` | – | Ingen poster for siden i Logging Event Ids.md |
| 1020 | `PersonalDataDownloadRequested` (`IdentityComponentsEndpointRouteBuilderExtensions.cs`) | Ikke læst | Findes, men hører til download-endpointet, ikke til siden |

## XML-dokumentation
* Opdaterede medlemmer: `PersonalData` (klasse), `OnInitializedAsync` (protected override, efter ønske)
* Udeladt (internal/protected/private): `HttpContext` (`private`, `[CascadingParameter]`, ikke bedt dokumenteret).

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `PersonalData.razor` l. 14-15 (`row` / `col-md-6`); `ManageLayout.razor` l. 9-14 (`row` / `col-lg-3` / `col-lg-9`) | Hardkodning | Siden lægger endnu et Bootstrap-`row`/`col-md-6` inde i layoutets `col-lg-9`. Indholdet begrænses til halvdelen af kolonnen fra 768 px, og afstanden styres af Bootstraps gutter i stedet for spacing-tokens. Tekstbredden er allerede begrænset af `p { max-width: 68ch }` i `reset.css`. Ikke verificeret, om øvrige Manage-sider har samme mønster. | Fjern `row`/`col-md-6`. Brug `stack-md` (`layout-shell.css`, `--mgp-space-md`) til lodret rytme. |
| D2 | `PersonalData.razor` l. 17-19 (`<p><strong>` med advarsel) og l. 24-26 (`<p><a class="btn btn-danger">Slet</a></p>`) | Manglende komponent | Advarslen om permanent sletning og "Slet" er almindelige afsnit uden afgrænsning. Appendiks A (`DangerZone`) kræver, at destruktive handlinger isoleres med eksplicit advarselstekst. `.danger-zone` og `.danger-zone-header` findes i `dialogs-drawers.css`. Om en `DangerZone.razor` findes, er ikke verificeret. | Saml advarsel og "Slet" i `DangerZone` (eller markup med `.danger-zone` / `.danger-zone-header`, tekst i `--mgp-danger`). |
| D3 | `PersonalData.razor` l. 20-26 (`<form>` + `<p>` med knapper) | Manglende komponent | "Download" og "Slet" ligger i hver sit element uden fælles knaprække. Under 640 px bliver knapperne ikke fuld bredde, da hverken `.btn-mobile-full` eller `.form-actions` (`forms.css`) bruges. Knapperne er rå `btn`-markup; om en `Button.razor` findes, er ikke verificeret. | `.btn-row` (`forms.css`) til "Download"; `.btn-mobile-full` på begge knapper eller `Button`-komponenten (Appendiks A, Foundation), hvis den findes. |

## Åbne punkter
* `/Account/Manage/DownloadPersonalData` og `PersonalDataExporter` er ikke læst. Beskrivelsen af endpointet (kræver login, 404 ved ukendt bruger, filindhold) stammer fra E2E-PageIndex afsnit 4.3, ikke fra kode.
* `ManageNavMenu` og `MainLayout` er ikke læst.
* Namespacet for `ManageLayout` er udledt af filstien (`Components\Account\Shared`) og `@using …Account.Shared` i `Pages\_Imports.razor`. Filen har intet `@namespace`.
* `@using MyGardenPlanner2026.Core.Entities;` (l. 4) er overflødig (findes i `Components\_Imports.razor`) og har et afsluttende semikolon.
* `NavigateTo` i `RedirectToInvalidUser` kaster ikke `NavigationException`, fordi `BlazorDisableThrowNavigationException` er `true` i `MyGardenPlanner2026.csproj`.
* Ingen logning, når brugeren ikke findes. Eneste forgrening er omdirigeringen til `Account/InvalidUser`.
* E2E-dækning: C3 (`PersonligeDataTests`) loader siden. Titel, `h3` og `h1` i E2E-PageIndex stemmer med koden.
