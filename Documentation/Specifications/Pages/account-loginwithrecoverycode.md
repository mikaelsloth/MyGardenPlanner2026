# Dokumentation: LoginWithRecoveryCode

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/LoginWithRecoveryCode` (valgfri query: `ReturnUrl`) |
| Filer | `Components\Account\Pages\LoginWithRecoveryCode.razor`, `Components\Account\Pages\LoginWithRecoveryCode.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Components\Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` via `_Imports.razor`; ingen `@rendermode`). Formularen er `method="post"` med `[SupplyParameterFromForm]`. |
| Adgang | Offentlig (ingen `[Authorize]`). Kræver dog en igangværende 2FA-login-session (password er bekræftet i `Login`). Uden den kastes `InvalidOperationException` i `OnInitializedAsync`. |

## Funktionalitet
Lader en bruger med aktiveret 2FA logge ind med en gendannelseskode i stedet for en godkendelseskode. Forkerte forsøg registreres i `ReAuthFailureTracker` (sikkerhedsalarm ved multipla af tærsklen). En allerede låst bruger sendes til `/Account/Lockout`.

## Primære filer
LoginWithRecoveryCode.razor / LoginWithRecoveryCode.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Subtitle: string?`, `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (sat til `message`). Læser desuden statuscookie via cascading `HttpContext` (privat). "Error"-præfiks giver danger/role=alert, ellers success. | Ingen (næste iteration) |
| `EditForm` (framework) | `Model: object` (`Input`), `FormName: string` (`login-with-recovery-code`), `OnValidSubmit: EventCallback<EditContext>` (`OnValidSubmitAsync`), `method="post"` (attribut) | n/a |
| `DataAnnotationsValidator`, `ValidationSummary`, `ValidationMessage`, `InputText` (framework) | `ValidationMessage.For`: `() => Input.RecoveryCode`, `InputText.@bind-Value`: `Input.RecoveryCode` | n/a |
| `PageTitle` (framework) | `ChildContent` ("Gendannelseskode – MyGardenPlanner") | n/a |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `SignInManager<ApplicationUser>` | Service (Identity) | `GetTwoFactorAuthenticationUserAsync()`, `TwoFactorRecoveryCodeSignInAsync(string)` (resultat: `Succeeded`, `IsLockedOut`) |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserIdAsync(user)` |
| `IdentityRedirectManager` | Service (internal, scoped) | `RedirectTo(string?)` |
| `IReAuthenticationService` | Kontrakt (`Core.Contracts.Admin`) | `MarkReAuthenticated()` |
| `IReAuthFailureTracker` | Kontrakt (`Core.Contracts.Admin`) | `RecordFailureAsync(userId, ipAddress)`, `ClearFailuresAsync(userId)` |
| `ICurrentUserAccessor` | Kontrakt (`Core.Contracts.Common`) | `GetCurrent()` (bruges til `IpAddress`) |
| `CurrentUserInfo` | DTO (`Core.Contracts.Common`) | `IpAddress` |
| `ILogger<LoginWithRecoveryCode>` | Framework | Source-genererede `[LoggerMessage]`-metoder (se Logging) |
| `ApplicationUser` | Entitet (`Core.Entities`) | Feltet `user` (resultat af `GetTwoFactorAuthenticationUserAsync`) |
| `AccountMessages` | Konstanter (internal static) | `FieldRequired` (valideringsbesked på `RecoveryCode`) |

Indirekte: `POST /account/loginwithrecoverycode` er beskyttet af login-rate limiteren (`AdminAuthPathMatcher` → `ReloadableLoginRateLimiter`, fixed window pr. IP). Overskridelse giver 429 før siden nås.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `RecordFailureAsync` (privat metode i siden) | Intern | `userId: string` |
| `InputModel` (privat sealed klasse, én property `RecoveryCode: string`) | Intern | n/a |
| `AccountMessages.FieldRequired` | Intern (fælles for kontosider) | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `ReturnUrl` (tom/null → forsiden `/`) | NavigateTo (via `IdentityRedirectManager.RedirectTo`) | Gyldig kode (`result.Succeeded`) | `ReturnUrl` (query) |
| `Account/Lockout` | NavigateTo (via `IdentityRedirectManager.RedirectTo`) | Brugeren er låst (`result.IsLockedOut`) | Ingen |

Siden har ingen `href` eller `NavLink`. Links i layoutet (skip-link, header, footer) hører til `PublicLayout`.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1005 | `UserLoggedIn` | Information | Mangler i Logging Event Ids.md. Dublet mod anden fil ikke verificeret (se Åbne punkter). |
| 1011 | `RecoveryCodeLoginAccountLockedOut` | Warning | Findes (LoginWithRecoveryCode.razor.cs) |
| 1013 | `InvalidRecoveryCodeEntered` | Warning | Findes (LoginWithRecoveryCode.razor.cs) |

## XML-dokumentation
* Opdaterede medlemmer: `LoginWithRecoveryCode` (klasse), `OnInitializedAsync` (protected), `OnValidSubmitAsync` (private), `RecordFailureAsync` (private), `InputModel` (private) inkl. `RecoveryCode`.
* Udeladt (internal/protected/private): felterne `message` og `user`, properties `Input` og `ReturnUrl`, samt `[LoggerMessage]`-metoderne `UserLoggedIn`, `RecoveryCodeLoginAccountLockedOut` og `InvalidRecoveryCodeEntered`. De er ikke bedt dokumenteret. Siden har ingen `[Parameter]`, `EventCallback` eller events.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `LoginWithRecoveryCode.razor` l. 20 (`<ValidationSummary class="text-danger" …>`) | Hardkodning | `text-danger` er Bootstraps egen farve (ikke projektets palette). `bootstrap-overrides.css` overstyrer `.text-primary`, men ikke `.text-danger`, så fejlfarven bryder `--mgp-danger` (`#9F3A38`). | Egen klasse (fx `.validation-summary`) i `forms.css` med `color: var(--mgp-danger)`. Alternativt overstyr `.text-danger` i `bootstrap-overrides.css`. |
| D2 | `LoginWithRecoveryCode.razor` l. 22-26 (`<div class="field"><label class="field-label">…`) | Manglende komponent | Tre-lags feltstrukturen (label, kontrol, fejltekst) er bygget manuelt. Appendiks A beskriver `FormField` (Interaction) til netop dette. Ikke verificeret, at `FormField.razor` findes i koden (kun i Appendiks A). | Brug `FormField`, hvis den findes, ellers opret den. Samme mønster findes sandsynligvis i Login og LoginWith2fa (ikke verificeret). |
| D3 | `LoginWithRecoveryCode.razor` l. 29 (`class="btn btn-primary w-100"`) | Hardkodning | Bootstrap-utility `w-100` giver fuld bredde på alle skærmstørrelser. `forms.css` har `.btn-mobile-full` og `.form-actions .btn { width: 100% }` kun til ≤ 640 px, så adfærden er ikke styret af en projektklasse. | Fjern `w-100` og lad `.form-actions` styre bredden på mobil. Eller indfør en dedikeret modifier (fx `.btn-full`) i `bootstrap-overrides.css`. |
| D4 | `LoginWithRecoveryCode.razor.cs` l. 62 (`"Error: Ugyldig gendannelseskode indtastet."`) | Hardkodning | Fejlteksten er skrevet direkte i siden. De øvrige kontotekster samles i `AccountMessages` (fx `InvalidLoginAttempt`). | Ny konstant `AccountMessages.InvalidRecoveryCode = "Error: Ugyldig gendannelseskode indtastet."` (præfikset "Error" skal bevares for `StatusMessage`). |

## Åbne punkter
* EventId 1005 er ikke verificeret mod `Login.razor.cs` og `LoginWith2fa.razor.cs`, og kun de nye ID'er står i Logging Event Ids.md. Hvis 1005 bruges et andet sted, er det en dublet.
* `OnInitializedAsync` kaster `InvalidOperationException` med engelsk tekst (`"Unable to load two-factor authentication user."`, l. 34), hvis siden åbnes uden 2FA-session. Brugeren ser en fejlside (500), ikke en redirect til login.
* `MarkReAuthenticated()` kaldes i request-scope (statisk SSR) og har ingen effekt på en senere Blazor-circuit (jf. E2E-PageIndex afsnit 3). Step-up-modalen vises derfor stadig ved første beskyttede handling.
* Lockout-grenen logger uden bruger-ID (1011 har ingen `{UserId}`), mens 1013 og 1005 har det.
* `Replace(" ", "")` fjerner kun mellemrum, ikke bindestreger. Hvis koder vises med bindestreg, afhænger gyldighed af Identity.
* `RecordFailureAsync` ligner formentlig tilsvarende metoder i `LoginWith2fa` og `Login` (ikke verificeret). Kandidat til fælles hjælper.
* `.razor` l. 4 (`@using MyGardenPlanner2026.Core.Entities;`) er overflødig, da `Components\_Imports.razor` allerede importerer namespacet, og har et overflødigt semikolon.
* Undertekstens formulering ("Dette login huskes ikke, før du bruger en godkendelseskode ved login, eller deaktiverer totrinsbekræftelse og logger ind igen.") er svær at forstå. Overvej en tekstgennemgang.
* E2E: B4 (`GendannelseskodeTests`) dækker siden. Titel og `h1` stemmer med E2E-PageIndex.