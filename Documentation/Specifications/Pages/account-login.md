
# Dokumentation: Login

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Login` |
| Filer | `Components\Account\Pages\Login.razor`, `Components\Account\Pages\Login.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i siden og i `Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` fra `Account\Pages\_Imports.razor`; ingen `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`). POST til `/account/login` er underlagt login-rate-limiten (fixed window pr. IP) |

## Funktionalitet
Loginside med e-mail/adgangskode, "Husk mig" og passkey. Efter login omdirigeres til `ReturnUrl` (eller forsiden), til `Account/LoginWith2fa` hvis 2FA kræves, eller til `Account/Lockout`. Forkerte forsøg registreres i `IReAuthFailureTracker`, og et korrekt login rydder tælleren. Siden indeholder også links til glemt adgangskode, registrering og gensendelse af bekræftelsesmail samt eksterne logins.

## Primære filer
Login.razor / Login.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Subtitle: string?`, `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (får `errorMessage`; falder tilbage til cookien `Identity.StatusMessage`). Beskeder med præfikset "Error" vises som danger | Ingen (næste iteration) |
| `PasskeySubmit` (`Components\Account\Shared`) | `Operation: PasskeyOperation` (`[EditorRequired]`, her `Request`), `Name: string` (`[EditorRequired]`, her `Input.Passkey`), `EmailName: string?` (her `Input.Email`), `ChildContent: RenderFragment?`, `AdditionalAttributes: IDictionary<string, object>?` (her `class`, `formnovalidate`) | Ingen (næste iteration) |
| `ExternalLoginPicker` (`Components\Account\Shared`) | Ingen. Har egen `ReturnUrl` (`[SupplyParameterFromQuery]`) | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `EditForm` (framework) | `EditContext: EditContext`, `method`, `OnSubmit: EventCallback<EditContext>`, `FormName: string` | n/a |
| `DataAnnotationsValidator`, `ValidationSummary`, `ValidationMessage`, `InputText`, `InputCheckbox`, `PageTitle` (framework) | Se `Login.razor` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `SignInManager<ApplicationUser>` | Service (Identity) | `PasskeySignInAsync(credentialJson)`, `PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: false)`; resultat: `Succeeded`, `RequiresTwoFactor`, `IsLockedOut` |
| `UserManager<ApplicationUser>` | Service (Identity) | `FindByEmailAsync(email)` (kun i `TrackReAuthOutcomeAsync`) |
| `IdentityRedirectManager` | Service (intern) | `RedirectTo(string?)`, `RedirectTo(string, Dictionary<string, object?>)` |
| `IReAuthenticationService` | Kontrakt | `MarkReAuthenticated()`. Siden er statisk SSR, så Scoped-tilstanden lever kun i request-scope og påvirker ikke en senere circuit (E2E-PageIndex afsnit 3) |
| `IReAuthFailureTracker` | Kontrakt | `RecordFailureAsync(userId, ipAddress, ct)`, `ClearFailuresAsync(userId, ct)` |
| `ICurrentUserAccessor` | Kontrakt | `GetCurrent()` (kun `IpAddress` bruges) |
| `CurrentUserInfo` | DTO (record) | `IpAddress` (`UserId` og `UserEmail` bruges ikke her) |
| `NavigationManager` | Framework | `GetUriWithQueryParameters(...)` (Register-linket) |
| `ILogger<Login>` | Framework | Via `[LoggerMessage]`: 1002, 1008 |
| `AccountMessages` | Hjælper (internal static) | `FieldRequired`, `InvalidEmail`, `InvalidLoginAttempt` |
| `InputModel` (privat) | DTO | `Email`, `Password`, `RememberMe`, `Passkey` |
| `PasskeyInputModel` | DTO | `CredentialJson`, `Error` |
| `PasskeyOperation` | Enum | `Request` (`Create` bruges ikke her) |
| `ApplicationUser` | Entitet | `Id` (via `UserManager.FindByEmailAsync`) |
| `HttpContext` (cascading) | Framework | `Request.Method` (`HttpMethods.IsGet`), `SignOutAsync(IdentityConstants.ExternalScheme)`, `RequestAborted` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `LoginUserAsync` | Intern | Ingen |
| `TrackReAuthOutcomeAsync` | Intern (privat) | `succeeded: bool` |
| `HttpContext.SignOutAsync` | Ekstern (framework) | `scheme: string` (`IdentityConstants.ExternalScheme`) |
| `IdentityRedirectManager.RedirectTo` | Ekstern (intern klasse) | `uri: string?` eller `uri: string, queryParameters: Dictionary<string, object?>` |
| `AccountMessages` | Ekstern (internal static) | Konstanter |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/ForgotPassword` | href | Ingen | Ingen |
| `Account/Register` | href (bygget med `NavigationManager.GetUriWithQueryParameters`) | Ingen | `ReturnUrl` (udelades, hvis den er null) |
| `Account/ResendEmailConfirmation` | href | Ingen | Ingen |
| `Account/PerformExternalLogin` | form action (POST, i `ExternalLoginPicker`) | Kun hvis eksterne udbydere er konfigureret | `ReturnUrl` (skjult felt), `provider` |
| `ReturnUrl` (eller forsiden, hvis tom) | NavigateTo (via `IdentityRedirectManager.RedirectTo`) | `result.Succeeded` | `ReturnUrl` |
| `Account/LoginWith2fa` | NavigateTo (via `IdentityRedirectManager.RedirectTo`) | `result.RequiresTwoFactor` | `returnUrl`: `ReturnUrl`, `rememberMe`: `Input.RememberMe` |
| `Account/Lockout` | NavigateTo (via `IdentityRedirectManager.RedirectTo`) | `result.IsLockedOut` | Ingen |
| `/Account/PasskeyRequestOptions` | `fetch` POST fra `PasskeySubmit.razor.js` | Klik på passkey-knappen, eller autofill (conditional mediation) ved sideindlæsning | `username` (værdien af e-mailfeltet) |

Links i `PublicLayout`, `PublicHeader` og `PublicFooter` (fx skip-linket `#main-content`) hører til layoutet.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1002 | `PasswordLoginSucceeded` | Information | Findes (også kaldt ved passkey-login) |
| 1008 | `PasswordLoginAccountLockedOut` | Warning | Findes |

Ingen dubletter. Se åbne punkter om manglende log af forkerte forsøg.

## XML-dokumentation
* Opdaterede medlemmer: `Login` (klasse), `LoginUserAsync`, `OnInitializedAsync` (protected), `TrackReAuthOutcomeAsync` (private), `InputModel` (privat klasse) inkl. properties
* Udeladt (internal/protected/private): `errorMessage`, `editContext`, `HttpContext`, `Input`, `ReturnUrl` (private felter/properties) og de to `[LoggerMessage]`-metoder. Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `Login.razor` l. 2 og `Account\Pages\_Imports.razor` l. 3 | Dublet | `@layout PublicLayout` er sat to steder. Ikke verificeret, om øvrige konto-sider gentager det. | Fjern `@layout` fra `Login.razor` og lad `_Imports.razor` styre layoutet. |
| D2 | `Login.razor` l. 22 vs. l. 27 og 33 | Dublet | `ValidationSummary` og `ValidationMessage` viser samme valideringsfejl to gange. | Fjern `ValidationSummary`, eller fjern feltbeskederne. Feltbeskederne bruger allerede `.field-message` (token `--mgp-danger`). |
| D3 | `Login.razor` l. 22 (`class="text-danger"`) | Hardkodning | Bootstraps `.text-danger` giver Bootstraps røde farve, ikke `--mgp-danger`. `bootstrap-overrides.css` overstyrer kun `.text-primary`. | Tilføj `.text-danger { color: var(--mgp-danger) !important; }` i `bootstrap-overrides.css`, eller brug `.field-message` hvis D2 fjerner summary. |
| D4 | `Login.razor` l. 46 (`class="text-secondary"`) | Hardkodning | Bootstraps grå (`.text-secondary`) i stedet for tokenet `--mgp-text-muted`. | Brug den eksisterende `.meta`-klasse (muted + `--font-size-sm`). |
| D5 | `Login.razor` l. 45 (`d-flex flex-column align-items-center stack-xs`) | Dublet | To layoutsystemer på samme element: `.stack-xs` sætter `display: grid`, men Bootstraps `.d-flex` (`!important`) overstyrer det, så kun `gap` fra stack-klassen virker. | Ny klasse (fx `.stack-center`) med `display: grid; justify-items: center; gap: var(--mgp-space-xs)` i `layout-shell.css`. |
| D6 | `Login.razor` l. 42 (`class="btn btn-primary w-100"`) | Hardkodning | Bootstraps `.w-100` giver fuld bredde. `forms.css` sætter kun `.form-actions .btn { width: 100% }` under 640 px. | Modifier `.btn-full` i `bootstrap-overrides.css`, eller udvid `.form-actions`-reglen. |
| D7 | `Login.razor` l. 51-53 (`<br />` i `.stack-2xs`) | Dublet | `.stack-2xs` er `display: grid` og giver allerede afstand. `<br />` har ingen funktion i et grid og kan give ekstra afstand afhængigt af browser. Ikke verificeret visuelt. | Fjern `<br />`. Brug eventuelt `<ul class="list-unstyled stack-2xs">` som i `AuthPageShell.razor.css`. |
| D8 | `Login.razor` l. 24-34 | Manglende komponent | To felter er bygget manuelt (`.field`, `.field-label`, `InputText`, `ValidationMessage`). Appendiks A har `FormField` (Interaction). Ikke verificeret, om `FormField.razor` findes. Valideringsbeskeden er desuden ikke koblet til inputtet med `aria-describedby`, som appendikset kræver. | Brug `FormField` (label, input-slot, fejltekst med `aria-describedby`). |
| D9 | `Login.razor` l. 59 (`<h2 class="h6">`) | Hardkodning | `.h6` er Bootstraps størrelse. `reset.css` definerer kun `.h1`-`.h3` via tokens. | Brug `.h3` (`--font-size-md`) eller en ny `.section-title`-klasse. |

## Åbne punkter
* Navngivning: PageIndex siger `Account-Login.md`, men eksisterende filer i `.slnx` er med små bogstaver. Jeg har brugt `account-login.md`.
* Passkey-stien kalder også `TrackReAuthOutcomeAsync`. Er `Input.Email` udfyldt, ryddes eller tælles fejl for den indtastede e-mail, ikke nødvendigvis for passkeyens ejer. Ikke verificeret, om `PasskeyRequestOptions` begrænser credentials til den e-mail.
* `RequiresTwoFactor` registrerer hverken succes eller fejl her. Tælleren ryddes først i `LoginWith2fa` (ikke læst).
* `RedirectManager.RedirectTo(ReturnUrl)`: en absolut `ReturnUrl` uden for appens base-URI kan formentlig give `ArgumentException` fra `NavigationManager.ToBaseRelativePath` (ikke verificeret mod runtime).
* Forkerte login-forsøg logges ikke (kun succes og lockout). Overvej et nyt EventId, hvis det ønskes.
* Event 1002 hedder `PasswordLoginSucceeded` og har teksten "User logged in.", men bruges også ved passkey-login.
* Rate limit på POST: logikken ligger i `AdminAuthPathMatcher` og `ReloadableLoginRateLimiter`. `OnRejected` (429-svaret) ligger i `RateLimitingServicesExtensions` (ikke læst).
* `Account\Shared\StatusMessage` har samme navn som `StatusMessage` i Appendiks A (Feedback). Vurderes i næste iteration.
* Mailfejl fra sikkerhedsalarmen håndteres i `ISecurityAlertService` (ikke læst). Jeg har ikke angivet dem som exception.
* Krydstjek mod E2E-PageIndex afsnit 4.2: titel, labels, valideringsbeskeder og lockout-adfærd stemmer med koden.