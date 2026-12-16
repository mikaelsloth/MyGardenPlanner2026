# Dokumentation: ExternalLogins

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/ExternalLogins` (callback: `?Action=LinkLoginCallback`) |
| Filer | `Components\Account\Pages\Manage\ExternalLogins.razor`, `Components\Account\Pages\Manage\ExternalLogins.razor.cs` |
| Layout | `ManageLayout` (`@layout` i `Manage\_Imports.razor`, tilsidesætter `PublicLayout` fra `Pages\_Imports.razor`; `ManageLayout` ligger selv i `MainLayout`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` fra `Pages\_Imports.razor`; ingen `@rendermode`) |
| Adgang | `[Authorize]` (fra `Manage\_Imports.razor`), ingen rolle eller policy |

## Funktionalitet
Viser brugerens tilknyttede eksterne logins (med "Fjern") og de konfigurerede udbydere, som endnu ikke er knyttet (én knap pr. udbyder). Siden håndterer også returkaldet fra udbyderen, når et nyt eksternt login knyttes til kontoen. Titel: "Administrer dine eksterne logins – MyGardenPlanner". Siden har ingen `h1`; den ligger i `ManageLayout` ("Administrer din konto").

## Primære filer
ExternalLogins.razor / ExternalLogins.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (bruges ikke her; beskeden læses fra cookien `Identity.StatusMessage`) | Ingen (næste iteration) |
| `ManageLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `ManageNavMenu` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `PageTitle`, `AntiforgeryToken` (framework) | `ChildContent` / ingen | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserAsync`, `GetLoginsAsync`, `RemoveLoginAsync`, `GetUserIdAsync` |
| `SignInManager<ApplicationUser>` | Service (Identity) | `GetExternalAuthenticationSchemesAsync`, `RefreshSignInAsync`, `GetExternalLoginInfoAsync(userId)`; `UserManager.AddLoginAsync(user, info)` |
| `IUserStore<ApplicationUser>` | Kontrakt (Identity) | Castes til `IUserPasswordStore<ApplicationUser>`: `GetPasswordHashAsync` |
| `IdentityRedirectManager` | Service (intern) | `RedirectToInvalidUser`, `RedirectToCurrentPageWithStatus` |
| `AccountMessages` | Intern konstantklasse | `ExternalLoginRemoved`, `ExternalLoginRemoveFailed`, `ExternalLoginAdded`, `ExternalLoginNotAdded`, `ExternalLoginInfoNotLoaded` |
| `ApplicationUser` | Entitet | Brugeren, der fjerner/knytter logins |
| `UserLoginInfo`, `AuthenticationScheme`, `ExternalLoginInfo` | Identity/ASP.NET-typer (DTO) | `ProviderDisplayName`, `LoginProvider`, `ProviderKey` / `Name`, `DisplayName` / `info` til `AddLoginAsync` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `IdentityRedirectManager.RedirectToCurrentPageWithStatus` | Intern | `message: string`, `context: HttpContext` |
| `IdentityRedirectManager.RedirectToInvalidUser` | Intern | `userManager: UserManager<ApplicationUser>`, `context: HttpContext` |
| `HttpContext.SignOutAsync` (`IdentityConstants.ExternalScheme`) | Ekstern (ASP.NET Core) | `scheme: string` |
| `LinkExternalLogin`-endpointet (`IdentityComponentsEndpointRouteBuilderExtensions.cs`) | Intern | `provider: string` (formularfelt `Provider`) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Manage/LinkExternalLogin` | Formular-action (POST) | Kun hvis der findes udbydere, som brugeren endnu ikke har knyttet (`otherLogins.Count > 0`) | `Provider` (knappens `name`/`value`), antiforgery-token |
| `Account/Manage/ExternalLogins` (denne side) | NavigateTo (`RedirectToCurrentPageWithStatus`) | Efter alle udfald i `OnSubmitAsync` og `OnGetLinkLoginCallbackAsync` | Statusbesked i cookie |
| `Account/InvalidUser` | NavigateTo (`RedirectToInvalidUser`) | Hvis brugeren ikke kan indlæses (`user is null`) | Statusbesked `AccountMessages.UserNotLoaded(userId)` |

Indgående: `LinkExternalLogin`-endpointet (kræver login, logger først `ExternalScheme` ud) udfører et `Challenge` mod udbyderen og returnerer til `/Account/Manage/ExternalLogins?Action=LinkLoginCallback` (`ExternalLogins.LinkLoginCallbackAction`). Remove-formularerne poster til samme side (ingen `action`).

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1218 | ExternalLoginsPageUserNotLoaded | Warning | Mangler (foreslået i PR 2) |
| 1219 | ExternalLoginRemoved | Information | Mangler (foreslået i PR 2) |
| 1220 | ExternalLoginRemoveFailed | Warning | Mangler (foreslået i PR 2) |
| 1221 | ExternalLoginAdded | Information | Mangler (foreslået i PR 2) |
| 1222 | ExternalLoginAddFailed | Warning | Mangler (foreslået i PR 2) |
| 1223 | ExternalLoginInfoNotLoaded | Warning | Mangler (foreslået i PR 2) |

Siden logger i dag intet, og ingen poster for `ExternalLogins` findes i Logging Event Ids.md. Ingen dubletter.

## XML-dokumentation
* Opdaterede medlemmer: `ExternalLogins` (klasse), `LinkLoginCallbackAction` (public const), `OnInitializedAsync` (protected), `OnSubmitAsync` (private), `OnGetLinkLoginCallbackAsync` (private)
* Udeladt (internal/protected/private): `user`, `currentLogins`, `otherLogins`, `showRemoveButton` (private felter), `HttpContext`, `LoginProvider`, `ProviderKey`, `Action` (private `[CascadingParameter]`/`[SupplyParameterFrom…]`-properties). Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ExternalLogins.razor`, `<table class="table">` | Manglende komponent | Registrerede logins vises i en Bootstrap-tabel uden `thead`/`th`. Appendiks A har `DataTable` (semantisk tabel med `th`), og klassen `.data-table` findes i `tables-lists.css`. `DataTable.razor` er ikke verificeret i koden. | `.data-table` (+ `.data-table-compact`) med `thead`, eller `CompactEntityRow`, hvis komponenten findes. |
| D2 | `ExternalLogins.razor`, "Fjern"-knappen (`btn btn-primary`) | Manglende komponent | Fjernelse af et login er destruktivt, men bruger primær knapvariant og har ingen bekræftelse. Appendiks A: destruktive handlinger bruger `btn-danger` og `InlineConfirm`/`ConfirmDialog`. | `btn btn-danger btn-sm` + `InlineConfirm` (kompakt popover i tabelrækken). |
| D3 | `ExternalLogins.razor`, udbyderknapper (`btn btn-primary` i `<p>`) | Manglende komponent | Flere ligestillede primærknapper ligger i et afsnit uden spacing-token. Appendiks A: kun én primær handling pr. område. `.btn-row` (`forms.css`, gap `--mgp-space-sm`) findes. | `<div class="btn-row">` med `btn btn-secondary`. |
| D4 | `ExternalLogins.razor`, `<form class="form-horizontal">` | Hardkodning | `form-horizontal` er en Bootstrap 3-klasse uden effekt i Bootstrap 5 og er ikke defineret i `wwwroot`. | Fjern klassen. |
| D5 | `ExternalLogins.razor`, `@: &nbsp;` når `showRemoveButton` er false | Manglende komponent | Hardkodet `&nbsp;` som udfyldning. Brugeren får ingen forklaring på, hvorfor "Fjern" mangler. Appendiks A: `PermissionHint` forklarer begrænsninger. | Tom `<td>` eller `<p class="permission-hint">` med forklarende tekst (tekst skal aftales). |
| D6 | `ExternalLogins.razor` (hele siden) | Manglende komponent | Er brugeren uden logins og uden udbydere, vises en tom side (kun `StatusMessage`). Appendiks A: `EmptyState` besvarer "hvad er tomt, hvorfor, næste skridt". Sektionerne bruger rå `h3`/`h4` + `<hr />` i stedet for sektionskomponenter. | `EmptyState` (variant `first-use` eller `context`), `Stack` til lodret rytme. |

## Åbne punkter
* `OnSubmitAsync` genbruger ikke `showRemoveButton`. Skjult knap forhindrer kun UI'et; en manuelt postet formular kan fjerne sit eneste login, hvis brugeren ingen adgangskode har (ikke testet).
* `LoginProvider!`/`ProviderKey!` sendes som null videre, hvis felterne mangler i formularen. Adfærden afgøres af Identity-storen (ikke verificeret).
* Ved `AddLoginAsync`-fejl ryddes `ExternalScheme`-cookien ikke (kun ved succes). Kun `LinkExternalLogin` rydder den før næste forsøg.
* Callbacken er en GET med sideeffekt (`AddLoginAsync`), udløst af query-parameteren `Action`. Beskyttelsen er XSRF-bindingen i `GetExternalLoginInfoAsync(userId)` (ikke verificeret).
* "Fjern"-knapperne har identisk tekst; kun `title` skelner dem. Overvej `aria-label` pr. udbyder.
* Overskriftshierarki: `h4` ("Tilføj en anden tjeneste…") vises uden forudgående `h3`, hvis brugeren ingen logins har.
* Siden er ikke omtalt i E2E-PageIndex afsnit 4.3. Linket i `ManageNavMenu` vises ifølge E2E-PageIndex kun med eksterne udbydere; `ManageNavMenu` og udbyder-opsætningen (Program.cs) er ikke læst.
* `Account\Pages\ExternalLogin.razor` (login-siden) er en anden side og dokumenteres separat.