# Dokumentation: AccessDenied

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/AccessDenied` |
| Filer | `Components\Account\Pages\AccessDenied.razor`, `Components\Account\Pages\AccessDenied.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Components\Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`@attribute [ExcludeFromInteractiveRouting]` i `_Imports.razor`; `App.razor` har ingen global `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`). Siden nås via redirect fra `RedirectToAccessDenied` (`Routes.razor`) og cookie-opsætningens `AccessDeniedPath` |

## Funktionalitet
Viser beskeden "Du har ikke adgang til denne ressource." i `AuthPageShell`. Er den aktuelle bruger logget ind uden totrinsbekræftelse (2FA), redirectes brugeren i stedet til `Account/Manage/EnableAuthenticator` med en statusbesked i cookien `Identity.StatusMessage`. Titel: "Adgang nægtet – MyGardenPlanner". Sidens eneste `h1` ligger i `AuthPageShell` (`Title`).

## Primære filer
AccessDenied.razor / AccessDenied.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`, her "Adgang nægtet"), `Subtitle: string?` (ubrugt her), `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

Sidens statusboks er rå markup (`div.status-message.status-danger.status-page`), ikke komponenten `StatusMessage`. Se D1.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (ASP.NET Core Identity, `@inject`) | `GetUserAsync(ClaimsPrincipal)`, `GetTwoFactorEnabledAsync(ApplicationUser)` |
| `IdentityRedirectManager` (`Components\Account`, `internal sealed`) | Service (`@inject`, projektintern hjælperklasse) | `RedirectToWithStatus(string, string, HttpContext)` |
| `ApplicationUser` (`Core.Entities`) | Entitet | Kun som typeparameter og som returværdi fra `GetUserAsync` |
| `HttpContext` | Framework (`[CascadingParameter]`, privat) | `User` (til opslag), `Response.Cookies` (indirekte via `RedirectToWithStatus`) |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `IdentityRedirectManager.RedirectToWithStatus` | Intern | `uri: string`, `message: string`, `context: HttpContext` (skriver cookien `Identity.StatusMessage`: SameSite=Strict, HttpOnly, IsEssential, MaxAge 5 sek.) |
| `IdentityRedirectManager.RedirectTo` (kaldes af `RedirectToWithStatus`) | Intern | `uri: string?` (relativ sti; ikke-relative URI'er gøres relative via `ToBaseRelativePath`, hvorefter `NavigationManager.NavigateTo` kaldes) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Manage/EnableAuthenticator` (relativ) | NavigateTo (via `IdentityRedirectManager.RedirectToWithStatus` → `RedirectTo`) | Brugeren er fundet (logget ind), og `GetTwoFactorEnabledAsync` er `false` | Ingen querystring. Statusbesked i cookien `Identity.StatusMessage`: "Adgang til denne funktion kræver, at du har totrinsbekræftelse aktiveret på din konto." |

Siden har ingen `href`- eller `NavLink`-links i egen markup. Links i `PublicLayout`, `PublicHeader` og `PublicFooter` hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov. Ingen poster for AccessDenied i Logging Event Ids.md; ingen dubletter |

## XML-dokumentation
* Opdaterede medlemmer: `AccessDenied` (klasse), `AccessDenied.OnInitializedAsync` (`protected override`, medtaget efter aftale)
* Udeladt (internal/protected/private): `requiresTwoFactorSetup` (private felt, kun brugt lokalt i `OnInitializedAsync`), `HttpContext` (private `[CascadingParameter]`, sættes af frameworket, ikke af kalder). Siden har ingen `[Parameter]`-medlemmer eller events.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `AccessDenied.razor` l. 9-14 (`div.status-message.status-danger.status-page` + `.status-dot` + `.status-message-text`) | Manglende komponent / Dublet | Siden bygger statusboksen i rå markup. `Components\Account\Shared\StatusMessage.razor` renderer samme struktur for varianten danger, men kan ikke bruges direkte: den vælger variant på præfikset "Error" i teksten (præfikset vises også for brugeren), og den læser og sletter cookien `Identity.StatusMessage`. Appendiks A beskriver en `StatusMessage` med `Variants` og `Scopes`; et `Components\Feedback`-namespace importeres ikke i `Components\_Imports.razor`, og det er ikke verificeret, om komponenten findes. E2E-PageIndex beskriver identisk markup for `/Account/Lockout`; ikke verificeret, om flere sider har samme mønster. | Én fælles komponent med eksplicitte parametre `Variant` (danger/success/info/warning) og `Scope` (page/section/form), uafhængig af tekstpræfiks og cookie, jf. Appendiks A. Siden bruger den med `Variant="danger"`, `Scope="page"`. |

Siden har ingen egen CSS. Der er ingen hardkodede farver, px-værdier eller spacing i sidens markup; alle klasser er globale (`feedback.css`). `AuthPageShell.razor.css` er ikke vurderet her (underkomponent, næste iteration).

## Åbne punkter
* Redirecten til `EnableAuthenticator` udløses for enhver logget ind bruger uden 2FA, uanset hvorfor adgangen blev nægtet. En bruger, der mangler en rolle, får dermed besked om, at funktionen kræver 2FA. Ikke verificeret, om E2E dækker en bruger uden både rolle og 2FA (persona Plain); `Requester` har 2FA.
* Statusbeskeden i redirecten har ikke præfikset "Error" og vises derfor som success (grøn) i `StatusMessage`. Det er allerede noteret som B2 i E2E-PageIndex afsnit 6.
* Anonym bruger (`GetUserAsync` giver `null`): ingen redirect, siden viser blot beskeden. `Routes.razor` sender normalt anonyme til login, så tilfældet nås kun ved direkte URL. `AccessDeniedPath` er ifølge E2E-PageIndex sat i `IdentityServicesExtensions` (ikke læst).
* `RedirectToWithStatus` afbryder ikke metoden efter redirect (`BlazorDisableThrowNavigationException` er sat i csproj). Der kører ingen kode efter kaldet, så det er uskadeligt. Adfærden i statisk SSR er ikke verificeret ved kørsel.
* `requiresTwoFactorSetup` er et felt, men bruges kun inde i `OnInitializedAsync` og kan være en lokal variabel.
* Den danske besked og stien `Account/Manage/EnableAuthenticator` er hardkodet i `AccessDenied.razor.cs`. `IdentityRedirectManager` henter sin tekst fra `AccountMessages`. Overvej en konstant dér. `AccountMessages.cs` er ikke læst.
* `[ExcludeFromInteractiveRouting]` har ingen effekt i dag, da `App.razor` ikke har en global `@rendermode`.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1), som også noteret i terms.md.
* Titel, `h1` og besked stemmer med E2E-PageIndex afsnit 4.2 og `AccessAssertions.ExpectAccessDeniedAsync`. E2E-dækning: D1 (`StepUp_AccessDenied_<bredde>`) og I2 (`Adgangskontrol_I2_AccessDenied_*`).
* `AuthPageShell`, `PublicLayout` og `StatusMessage` dokumenteres i næste iteration.
