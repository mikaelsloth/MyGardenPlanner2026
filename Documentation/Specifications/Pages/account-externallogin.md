# Dokumentation: ExternalLogin

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/ExternalLogin` (query: `Action`, `ReturnUrl`, `RemoteError`) |
| Filer | `Components\Account\Pages\ExternalLogin.razor`, `Components\Account\Pages\ExternalLogin.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Components\Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` via `_Imports.razor`; ingen `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`). Kræver et gyldigt midlertidigt eksternt login-cookie, ellers redirect til `Account/Login` med fejlbesked |

## Funktionalitet
Landingsside for en ekstern udbyders callback. GET med `Action=LoginCallback`: en eksisterende bruger logges ind og sendes til `ReturnUrl`. Ellers vises en formular (`FormName="confirmation"`, POST), hvor brugeren bekræfter sin e-mail og opretter en lokal konto knyttet til udbyderen.
Titel: "Opret bruger – MyGardenPlanner". Sidens `h1` ("Opret bruger") ligger i `AuthPageShell`. Siden kaldes fra `POST /Account/PerformExternalLogin` (IdentityComponentsEndpointRouteBuilderExtensions.cs), som sætter `ReturnUrl` og `Action=LoginCallback`.

## Primære filer
ExternalLogin.razor / ExternalLogin.razor.cs (ingen .razor.css eller .js)

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Subtitle: string?`, `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `EditForm` (framework) | `Model: object`, `OnValidSubmit: EventCallback<EditContext>`, `FormName: string`, `method: string` | n/a |
| `DataAnnotationsValidator` (framework) | Ingen | n/a |
| `ValidationSummary` (framework) | `class: string` | n/a |
| `InputText` (framework) | `@bind-Value: string`, `id`, `class`, `autocomplete`, `placeholder` | n/a |
| `ValidationMessage` (framework) | `For: Expression<Func<string>>`, `class: string` | n/a |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `SignInManager<ApplicationUser>` | Service (Identity) | `GetExternalLoginInfoAsync()`, `ExternalLoginSignInAsync(provider, key, isPersistent: false, bypassTwoFactor: true)`, `SignInAsync(user, isPersistent: false, loginProvider)` |
| `UserManager<ApplicationUser>` | Service (Identity) | `CreateAsync(user)`, `AddLoginAsync(user, info)`, `GetUserIdAsync(user)`, `GenerateEmailConfirmationTokenAsync(user)`, `Options.SignIn.RequireConfirmedAccount`, `SupportsUserEmail` |
| `IUserStore<ApplicationUser>` | Service (Identity) | `SetUserNameAsync`; cast til `IUserEmailStore<ApplicationUser>`: `SetEmailAsync` |
| `IEmailSender<ApplicationUser>` | Service (Identity) | `SendConfirmationLinkAsync(user, email, confirmationLink)` (implementering ikke læst) |
| `NavigationManager` | Service (framework) | `ToAbsoluteUri`, `GetUriWithQueryParameters` |
| `IdentityRedirectManager` | Service (internal sealed) | `RedirectTo(string?)`, `RedirectTo(string, Dictionary<string, object?>)`, `RedirectToWithStatus(uri, message, HttpContext)` |
| `ILogger<ExternalLogin>` | Service (framework) | via `[LoggerMessage]`: `UserCreatedAccount`, `UserLoggedIn` |
| `ExternalLoginInfo` | DTO (Identity) | `LoginProvider`, `ProviderKey`, `ProviderDisplayName`, `Principal` |
| `ApplicationUser` | Entitet (Core) | Oprettes med `Activator.CreateInstance` |
| `AccountMessages` | Kontrakt (konstanter) | `FieldRequired`, `InvalidEmail` |
| `InputModel` | DTO (privat) | `Email` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `OnLoginCallbackAsync()` | Intern | Ingen |
| `CreateUser()` | Intern | Ingen |
| `GetEmailStore()` | Intern | Ingen |
| `IdentityRedirectManager.RedirectTo / RedirectToWithStatus` | Ekstern | `uri: string?`, `queryParameters: Dictionary<string, object?>`, `message: string`, `context: HttpContext` |
| `WebEncoders.Base64UrlEncode` | Ekstern (framework) | `input: byte[]` (UTF-8 af bekræftelsestoken) |
| `HtmlEncoder.Default.Encode` | Ekstern (framework) | `value: string` (callbackUrl) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Login` | NavigateTo (`RedirectToWithStatus`) | `RemoteError` er sat | Statusbesked: "Error: Fejl fra ekstern udbyder: {RemoteError}" |
| `Account/Login` | NavigateTo (`RedirectToWithStatus`) | `GetExternalLoginInfoAsync()` giver null (GET og POST) | Statusbesked: "Error: Kunne ikke indlæse oplysninger om ekstern login." |
| `Account/Login` | NavigateTo (`RedirectTo`) | GET og `Action` ≠ `LoginCallback` | Ingen |
| `Account/Login` | NavigateTo (`RedirectToWithStatus`) | `externalLoginInfo` er null i `OnLoginCallbackAsync` (defensivt, kan ikke nås, da `OnInitializedAsync` allerede har redirectet) | Statusbesked: "Error: Kunne ikke indlæse oplysninger om ekstern login." |
| `ReturnUrl` (tom = roden) | NavigateTo (`RedirectTo`) | Callback og `ExternalLoginSignInAsync` lykkes | `ReturnUrl` |
| `Account/Lockout` | NavigateTo (`RedirectTo`) | Callback og `ExternalLoginSignInAsync` giver `IsLockedOut` | Ingen |
| `Account/Login` | NavigateTo (`RedirectToWithStatus`) | POST og `externalLoginInfo` er null | Statusbesked: "Error: Kunne ikke indlæse oplysninger om ekstern login under bekræftelse." |
| `Account/RegisterConfirmation` | NavigateTo (`RedirectTo` med query) | POST, bruger oprettet og login tilføjet, og `RequireConfirmedAccount` er sand | `email` |
| `ReturnUrl` (tom = roden) | NavigateTo (`RedirectTo`) | POST, bruger oprettet og login tilføjet, og `RequireConfirmedAccount` er falsk (efter `SignInAsync`) | `ReturnUrl` |

Ingen `href` eller `NavLink` på siden. Indgående: `POST /Account/PerformExternalLogin` redirecter hertil med `ReturnUrl` og `Action=LoginCallback`.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1001 | `UserLoggedIn` | Information | Findes i koden; mangler i Logging Event Ids.md (tilføjes i denne PR) |
| 1003 | `UserCreatedAccount` | Information | Findes i koden; mangler i Logging Event Ids.md (tilføjes i denne PR) |
| 1224 | `ExternalLoginRemoteError` | Warning | Mangler (foreslået i separat PR) |
| 1225 | `ExternalLoginInfoNotLoaded` | Warning | Mangler (foreslået) |
| 1226 | `ExternalLoginAccountLockedOut` | Warning | Mangler (foreslået) |
| 1227 | `ExternalLoginUserCreationFailed` | Warning | Mangler (foreslået) |
| 1228 | `ExternalLoginAddLoginFailed` | Warning | Mangler (foreslået) |

Ingen dubletter fundet. Metodenavnet `UserLoggedIn` genbruges i andre filer, men med andre EventIds. Kun krydstjekket mod Logging Event Ids.md.

## XML-dokumentation
* Opdaterede medlemmer: `ExternalLogin` (klasse), `LoginCallbackAction`, `OnInitializedAsync`, `OnLoginCallbackAsync`, `OnValidSubmitAsync`, `CreateUser`, `GetEmailStore`, `InputModel`, `InputModel.Email`
* Udeladt (private): felterne `message` og `externalLoginInfo`, propertyerne `HttpContext`, `Input`, `RemoteError`, `ReturnUrl`, `Action` og `ProviderDisplayName`, samt `[LoggerMessage]`-metoderne `UserCreatedAccount` og `UserLoggedIn`. Afventer svar på, om nogen af dem skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ExternalLogin.razor` l. 19-27 | Manglende komponent | Info-besked er håndskrevet markup (`status-message status-info status-section` med `status-dot` og `status-message-text`). `Account.Shared.StatusMessage` kan kun vise danger og success og læser fra cookie. Samme mønster findes med `status-warning` i `ShowRecoveryCodes.razor` l. 3-9. | Ny komponent med `Variant` (info/warning/success/danger) og `Scope` jf. Appendiks A (`StatusMessage`, Feedback). Navnet kolliderer med `Account.Shared.StatusMessage`, så navngivning skal afklares. |
| D2 | `ExternalLogin.razor` l. 31 (`ValidationSummary class="text-danger"`) | Hardkodning | `text-danger` er Bootstraps røde farve (5.3-standard, ca. #dc3545) og ikke `--mgp-danger` (#9F3A38). `.text-primary` overstyres i `bootstrap-overrides.css`, men `.text-danger` gør ikke. Feltfejl (`.field-message`) bruger tokenet, så farverne afviger inden for samme formular. | Klasse `.validation-summary { color: var(--mgp-danger); }` i `forms.css`, eller override af `.text-danger` i `bootstrap-overrides.css`. E2E-PageIndex 4.2 nævner `.text-danger` for Register/Login, så tjek selektorer ved ændring. |
| D3 | `ExternalLogin.razor` l. 33-37 | Manglende komponent | Felt opbygget manuelt med `.field`, `.field-label` og `.field-message`. Appendiks A har `FormField` (label, required/optional-markering, control-slot, reserveret fejlplads). Label mangler `.required-label`/`.optional-label`. | Brug `FormField` (Interaction), hvis den findes (ikke verificeret). Ellers oprettes den jf. Appendiks A. |
| D4 | `ExternalLogin.razor` l. 40 (`w-100` på submit-knap) | Hardkodning | Bootstrap-utility bruges til fuld bredde. `forms.css` har kun `.btn-mobile-full` og `.form-actions .btn` (kun ≤640px). Der findes ingen klasse for fuld bredde på alle skærme. | Ny modifier `.btn-full` i `bootstrap-overrides.css`, eller `Button`-komponenten fra Appendiks A. Ikke verificeret, om Login/Register bruger samme `w-100`. |
| D5 | `AuthPageShell.razor.css` l. 11 (`max-width: 960px`), l. 35 (`letter-spacing: 0.05em`), l. 66 (`margin-top: 0.2rem`) | Hardkodning | Magic values uden token. `0.05em` ligner `0.03em` i `tables-lists.css` og `forms.css`, som også er hardkodet. | Tokens `--mgp-auth-shell-max-width` (spacing.css) og `--mgp-letter-spacing-label` (typography.css). `0.2rem` ligger tæt på `--mgp-space-2xs` (0.25rem). Rapporteres her, da komponenten er sidens ramme. Dokumenteres fuldt i næste iteration. |

## Åbne punkter
* Ikke verificeret: om en ekstern udbyder er registreret (Program.cs / IdentityServicesExtensions.cs ikke læst). Siden er ikke i E2E-PageIndex og har ingen kendt E2E-dækning.
* `OnValidSubmitAsync`: hvis `AddLoginAsync` fejler, er der ingen `else`. Brugeren er oprettet uden udbyder-login, ingen besked vises, og formularen vises igen. Ved ny indsendelse fejler `CreateAsync` pga. dublet-e-mail.
* `OnLoginCallbackAsync`: `IsNotAllowed` (fx ubekræftet konto) falder igennem til formularen med forudfyldt e-mail. Næste indsendelse fejler på dublet-e-mail. Ikke testet.
* `bypassTwoFactor: true`: eksternt login springer 2FA over. Admin-sider kræver 2FA (MfaRequirement). Hvordan kravet vurderer en ekstern session er ikke verificeret (handler ikke læst).
* `RemoteError` sendes uændret videre som statusbesked på `Account/Login`. Enhver kan lave et link med vilkårlig tekst (`?RemoteError=...`). Overvej generisk dansk tekst og logning af værdien.
* Hardkodede danske beskeder i `.cs` (tre steder, inkl. "…under bekræftelse" og fejl fra udbyder) i stedet for `AccountMessages`. `AccountMessages.ExternalLoginInfoNotLoaded` findes ("eksternt"), men bruges ikke her ("ekstern"). Hører til R8-mønsteret. `"Error"`-præfikset skal bevares (StatusMessage).
* `UserLoggedIn` (1001) logger `Principal.Identity?.Name`, som typisk er e-mail. Overvej bruger-ID.
* `ReturnUrl` med absolut URL uden for appen: `IdentityRedirectManager.RedirectTo` kalder `ToBaseRelativePath`, som formentlig kaster `ArgumentException` (500) i stedet for at afvise. Ikke verificeret.
* Fejl i mailafsendelsen (`SendConfirmationLinkAsync`) er ikke håndteret, så kontoen er oprettet, når fejlen opstår. Implementeringen af `IEmailSender<ApplicationUser>` er ikke læst.
* `ValidationSummary` og `ValidationMessage` viser hver valideringsfejl to gange.
* `Input.Email` forudfyldes kun ved callback (GET). Ved POST kommer værdien fra formularen.
* PublicLayout-fundene D4 og D5 i terms.md gælder også her.