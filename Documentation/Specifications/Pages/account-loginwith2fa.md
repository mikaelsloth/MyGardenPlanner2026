# Dokumentation: LoginWith2fa

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/LoginWith2fa` |
| Filer | `Components\Account\Pages\LoginWith2fa.razor`, `Components\Account\Pages\LoginWith2fa.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Components\Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`@attribute [ExcludeFromInteractiveRouting]` i `_Imports.razor`; ingen `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`). Kræver dog en igangværende 2FA-login (2FA-cookie fra password-trinnet), ellers kastes en exception (se Åbne punkter) |

## Funktionalitet
Andet trin i login for brugere med totrinsbekræftelse: brugeren indtaster en TOTP-kode fra sin authenticator-app og kan vælge "Husk denne enhed". Succes redirecter til `ReturnUrl`, en låst bruger sendes til `Account/Lockout`, og ellers vises "Error: Ugyldig godkendelseskode.". Fejlede forsøg (forkert kode og låst bruger) registreres i `IReAuthFailureTracker`. POST til `/account/loginwith2fa` er omfattet af login-rate-limiteren (`AdminAuthPathMatcher`). Titel: "Totrinsbekræftelse – MyGardenPlanner". Sidens eneste `h1` ligger i `AuthPageShell`.

## Primære filer
LoginWith2fa.razor / LoginWith2fa.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Subtitle: string?`, `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?`; cascading `HttpContext` (læser og sletter cookien `Identity.StatusMessage`) | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `EditForm`, `DataAnnotationsValidator`, `ValidationSummary`, `InputText`, `InputCheckbox`, `ValidationMessage`, `PageTitle` (framework) | `Model`, `FormName`, `OnValidSubmit`, `method`; `@bind-Value`, `id`, `class` m.fl. | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `SignInManager<ApplicationUser>` | Service (Identity) | `GetTwoFactorAuthenticationUserAsync()`, `TwoFactorAuthenticatorSignInAsync(code, RememberMe, RememberMachine)` (`Succeeded`, `IsLockedOut`) |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserIdAsync(user)` |
| `IdentityRedirectManager` | Service (intern) | `RedirectTo(string?)` |
| `IReAuthenticationService` | Kontrakt (impl.: `ReAuthenticationService`, Scoped) | `MarkReAuthenticated()` (kaldes i request-scope, ingen effekt på en senere circuit) |
| `IReAuthFailureTracker` | Kontrakt (impl.: `ReAuthFailureTracker`) | `RecordFailureAsync(userId, ipAddress)`, `ClearFailuresAsync(userId)` |
| `ICurrentUserAccessor` | Kontrakt (impl.: `HttpContextCurrentUserAccessor`) | `GetCurrent()` → `IpAddress` |
| `CurrentUserInfo` | DTO (record) | `IpAddress` |
| `ApplicationUser` | Entitet | Felt `user` (typen) |
| `ILogger<LoginWith2fa>` | Framework | Via `[LoggerMessage]`-metoder |
| `InputModel` | Privat formularmodel | `TwoFactorCode: string?`, `RememberMachine: bool` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `RecordFailureAsync` | Intern (privat metode i siden) | `userId: string` |
| `UserLoggedIn`, `TwoFactorLoginAccountLockedOut`, `InvalidAuthenticatorCodeEntered` (`[LoggerMessage]`) | Intern | `logger: ILogger`, `UserId: string?` / `string` |
| `AccountMessages.FieldRequired`, `AccountMessages.FieldLengthBetween` | Ekstern (konstanter) | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/LoginWithRecoveryCode` | href | Ingen | `ReturnUrl` |
| `ReturnUrl` (tom/`null` = forsiden) | NavigateTo (via `IdentityRedirectManager.RedirectTo`) | Kun ved vellykket login | Ingen |
| `Account/Lockout` | NavigateTo (via `IdentityRedirectManager.RedirectTo`) | Kun hvis `result.IsLockedOut` | Ingen |

Links i `PublicLayout`, `PublicHeader` og `PublicFooter` hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1004 | `UserLoggedIn` | Information | Findes i koden. Mangler i Logging Event Ids.md (se Åbne punkter) |
| 1009 | `TwoFactorLoginAccountLockedOut` | Warning | Findes |
| 1010 | `InvalidAuthenticatorCodeEntered` | Warning | Findes |

## XML-dokumentation
* Opdaterede medlemmer: `LoginWith2fa` (klasse), `OnInitializedAsync` (protected), `OnValidSubmitAsync` (private), `RecordFailureAsync` (private), `InputModel` (private) inkl. `TwoFactorCode` og `RememberMachine`
* Udeladt (private): `message`, `user`, `Input`, `ReturnUrl`, `RememberMe` (felter/properties) samt de tre `[LoggerMessage]`-metoder. Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `LoginWith2fa.razor` l. 36 (`btn btn-primary w-100`) | Hardkodning | Bootstrap-utility `w-100` gør knappen fuld bredde på alle skærmstørrelser. Designsystemet har `.btn-mobile-full` (forms.css), og `.form-actions .btn` er allerede fuld bredde under 640 px. | Fjern `w-100`, eller brug `.btn-mobile-full` hvis fuld bredde kun ønskes på mobil. Beslut, om fuld bredde på desktop er tilsigtet. |
| D2 | `LoginWith2fa.razor` l. 40 (`<p class="mt-3">`) | Hardkodning / Dublet | Bootstrap-spacing (1rem) i stedet for token. Indholdet er direkte børn af `.auth-form-panel-inner` (`display: grid; gap: var(--mgp-space-md)`), så afstanden lægges sandsynligvis to gange (gap + margin). Ikke verificeret visuelt. | Fjern `mt-3` og lad grid-gap (`--mgp-space-md`) styre afstanden. |
| D3 | `LoginWith2fa.razor` l. 22 (`ValidationSummary class="text-danger"`) | Hardkodning / Dublet | `text-danger` er Bootstraps røde farve, ikke `--mgp-danger`. Samme valideringsbesked vises desuden to gange (`ValidationSummary` og `ValidationMessage` l. 27). | Fjern `ValidationSummary`, eller brug en klasse baseret på `--mgp-danger` (fx `.field-message`). Et `StatusMessage` med scope `form` er et alternativ. |
| D4 | `LoginWith2fa.razor` l. 24-28 og l. 30-33 | Manglende komponent | Feltet er bygget manuelt med `.field` / `.field-label` / `.field-message`. Appendiks A (E.13) beskriver `FormField` (tre lag: label, kontrol, reserveret plads til hjælp/fejl, `aria-describedby`). Her er der hverken reserveret højde (`.help-empty`) eller `aria-describedby` mellem input og fejlbesked. Om `FormField.razor` findes i koden, er ikke verificeret. | Brug `FormField` (label, input, `ValidationMessage`) til godkendelseskoden. |
| D5 | `LoginWith2fa.razor` l. 36 (`<button type="submit" class="btn btn-primary w-100">`) | Manglende komponent | Rå `<button>`. Appendiks A (Foundation) beskriver `Button` / `LoadingButton` (loading-state). Om komponenten findes i koden og er brugbar i statisk SSR, er ikke verificeret. | Brug `Button` / `LoadingButton`, hvis den understøtter SSR-formularer. |

## Åbne punkter
* `OnInitializedAsync` kaster `InvalidOperationException("Unable to load two-factor authentication user.")` (engelsk tekst, HTTP 500), hvis siden åbnes uden igangværende 2FA-login (direkte URL, udløbet cookie). En redirect til `Account/Login` ville være mere brugervenlig. Ikke testet i E2E.
* `l. 19-20`: de skjulte felter `ReturnUrl` og `RememberMe` ser overflødige ud, da `ReturnUrl` og `RememberMe` hentes med `[SupplyParameterFromQuery]`, ikke fra formularen. Antagelse: `EditForm` poster til den aktuelle URL inkl. query. Ikke verificeret.
* Linket til `LoginWithRecoveryCode` sender kun `ReturnUrl`, ikke `RememberMe`. Antagelse: "Husk mig"-valget fra password-trinnet går tabt ved skift. `LoginWithRecoveryCode` er ikke læst.
* `autocomplete="off"` på kodefeltet. For en engangskode er `autocomplete="one-time-code"` og `inputmode="numeric"` mere tilgængeligt (WCAG 1.3.5).
* `ReAuthenticationService.MarkReAuthenticated()` kaldes i request-scope og har ingen effekt på circuiten (jf. E2E-PageIndex afsnit 3). Kaldet kan ikke fjernes uden at afklare, om det skal erstattes.
* EventId 1004 findes ikke i Logging Event Ids.md. Listen mangler også 1003, 1005-1007 og 1012. Dublet-tjek mod `Login.razor.cs` og `LoginWithRecoveryCode.razor.cs` er ikke udført (filerne er ikke læst).
* Beskyttelse: `POST /account/loginwith2fa` ligger i `AdminAuthPathMatcher.ProtectedPaths` og kan derfor give 429 fra `ReloadableLoginRateLimiter`, før siden køres.
* E2E-dækning: B3 (`TofaktorTests`, `2FA_LoginWith2fa`), B2 og B4 rammer siden. Titel og `h1` i E2E-PageIndex stemmer med koden.
* `AuthPageShell`, `StatusMessage` og `PublicLayout` dokumenteres i næste iteration.