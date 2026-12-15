# Dokumentation: ChangePassword

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/ChangePassword` |
| Filer | `Components\Account\Pages\Manage\ChangePassword.razor`, `Components\Account\Pages\Manage\ChangePassword.razor.cs` |
| Layout | `ManageLayout` (`@layout` i `Pages\Manage\_Imports.razor`; overstyrer `PublicLayout` fra `Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` fra `Pages\_Imports.razor`, intet `@rendermode`) |
| Adgang | `[Authorize]` (fra `Pages\Manage\_Imports.razor`), ingen policy eller rolle |

## Funktionalitet
Lader en logget ind bruger skifte sin lokale adgangskode (nuværende, ny, bekræft ny). Brugere uden lokal adgangskode omdirigeres til `Account/Manage/SetPassword`. Succes redirecter til samme side med statusbeskeden "Din adgangskode er ændret.", og brugeren forbliver logget ind.

## Primære filer
ChangePassword.razor / ChangePassword.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (sættes til `message`) | Ingen (næste iteration) |
| `ManageLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `EditForm`, `DataAnnotationsValidator`, `ValidationSummary`, `InputText`, `ValidationMessage`, `PageTitle` (framework) | n/a | n/a |

Titel: "Skift adgangskode – MyGardenPlanner". Sidens overskrift er `h3`. Sidens `h1` ("Administrer din konto") ligger i `ManageLayout`.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserAsync`, `HasPasswordAsync`, `ChangePasswordAsync`, `GetUserIdAsync` (og `GetUserId` indirekte via `RedirectToInvalidUser`) |
| `SignInManager<ApplicationUser>` | Service (Identity) | `RefreshSignInAsync` |
| `IdentityRedirectManager` | Service (intern) | `RedirectToInvalidUser`, `RedirectTo(string)`, `RedirectToCurrentPageWithStatus` |
| `ILogger<ChangePassword>` | Service (framework) | `PasswordChanged` (EventId 1018) |
| `AccountMessages` | Konstanter (intern) | `FieldRequired`, `PasswordsLength`, `PasswordsDoNotMatch`, `PasswordsWasChanged`, `UserNotLoaded` (indirekte) |
| `DanishIdentityErrorDescriber` | Service (Identity) | Leverer `Description` til de fejl, der vises i `message` (fx `PasswordMismatch`, `PasswordTooShort`) |
| `ApplicationUser` | Entitet | Brugeren, der skifter adgangskode |
| `InputModel` | DTO (privat, formularmodel) | `OldPassword`, `NewPassword`, `ConfirmPassword` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `OnInitializedAsync` | Intern | Ingen |
| `OnValidSubmitAsync` | Intern | Ingen |
| `PasswordChanged` (`[LoggerMessage]`) | Intern | `logger: ILogger`, `UserId: string` |
| `IdentityRedirectManager.RedirectToInvalidUser` | Ekstern | `userManager: UserManager<ApplicationUser>`, `context: HttpContext` |
| `IdentityRedirectManager.RedirectTo` | Ekstern | `uri: string?` |
| `IdentityRedirectManager.RedirectToCurrentPageWithStatus` | Ekstern | `message: string`, `context: HttpContext` |

## Links
Siden har ingen `href` eller `NavLink` i markup. Links i `ManageLayout`/`ManageNavMenu` dokumenteres dér.

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/InvalidUser` | NavigateTo (`RedirectToInvalidUser`) | Brugeren kan ikke indlæses (i `OnInitializedAsync` og `OnValidSubmitAsync`) | Statuscookie "Error: Brugeren med ID '…' kunne ikke indlæses." |
| `Account/Manage/SetPassword` | NavigateTo (`RedirectTo`) | Brugeren har ingen lokal adgangskode | Ingen |
| `/Account/Manage/ChangePassword` (samme side) | NavigateTo (`RedirectToCurrentPageWithStatus`) | Adgangskoden er skiftet | Statuscookie "Din adgangskode er ændret." |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1018 | `PasswordChanged` | Information | Findes. Logging Event Ids.md angiver filen som `ChangePassword.razor`; skal være `ChangePassword.razor.cs` |
| 1206 | `PasswordChangeFailed` | Warning | Mangler (foreslået i PR 2). Fejlstien fra `ChangePasswordAsync` logges ikke i dag |

## XML-dokumentation
* Opdaterede medlemmer: `ChangePassword` (klasse), `OnInitializedAsync`, `OnValidSubmitAsync`, `InputModel` (+ `OldPassword`, `NewPassword`, `ConfirmPassword`)
* Udeladt (internal/protected/private): `message`, `user`, `hasPassword` (felter), `HttpContext` og `Input` (private properties), `PasswordChanged` (`[LoggerMessage]`). Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ChangePassword.razor` l. 20-34 (3 × `form-floating mb-3` + `InputText` + `label.form-label` + `ValidationMessage`) | Manglende komponent | Samme feltmarkup er gentaget 3 gange med Bootstraps floating labels. Appendiks A har `FormField` (label over felt, required/optional, reserveret hjælpe-/fejlplads) og `.field`, `.field-label`, `.field-message` i `forms.css`. Siden bruger ingen af dem. | `FormField` med label, felt og fejlslot. Fjern `form-floating` og `form-label`. |
| D2 | `ChangePassword.razor` l. 20, 25, 30 (`mb-3`) | Hardkodning | Lodret afstand er Bootstrap-utility (1rem) i stedet for spacing-token. | `.form` / `.form-grid` (gap = `--mgp-section-gap` / `--mgp-space-md`). Forsvinder med D1. |
| D3 | `ChangePassword.razor` l. 19, 23, 28, 33 (`text-danger`) | Dublet | Valideringstekster bruger Bootstraps røde farve i stedet for tokenet `--mgp-danger` (#9F3A38). `.field-message` findes i `forms.css`. Opsummeringen kunne bruge `.status-message.status-danger.status-form`. | Felter: `.field-message` (via `FormField`). Opsummering: StatusMessage med scope `form`. |
| D4 | `ChangePassword.razor` l. 15-16 (`row`, `col-xl-6`) | Hardkodning | Formularbredden styres af Bootstraps grid (`col-xl-6`) og ikke af en designtoken eller layoutkomponent. | `FormSection` / `.form` og en token til formularbredde (findes ikke i dag, fx `--mgp-form-max-width`). |
| D5 | `ChangePassword.razor` l. 35 (`w-100 btn btn-lg btn-primary`) | Hardkodning | `w-100` giver fuld bredde på alle skærme. Designet bruger fuld bredde kun på mobil (`.btn-mobile-full`) og placerer knapper i `.form-actions`. | `.form-actions` + `.btn-mobile-full`, eller `Button` fra Appendiks A. |
| D6 | `ChangePassword.razor` l. 22, 27, 32 vs. `ChangePassword.razor.cs` l. 68, 74, 78 | Dublet | Labeltekster står både i markup og i `[Display(Name = …)]`. E2E-PageIndex skriver, at de skal være ens. Ændres den ene, glider de fra hinanden. | Én kilde: `FormField` med `For`-udtryk, der henter `Display`-navnet. |
| D7 | `ChangePassword.razor.cs` l. 72 (`StringLength(100, MinimumLength = 6)`) | Hardkodning | Min. 6 og maks. 100 er magic values. Samme beskedtekst (`PasswordsLength`) bruges på Register. Ikke verificeret, at Register har samme attribut og Identity `RequiredLength`. | Konstanter (fx `PasswordMinLength`/`PasswordMaxLength` i `AccountMessages` eller en fælles klasse), delt med Register. Se også password-politikken (R11). |

## Åbne punkter
* `DanishIdentityErrorDescriber` er gennemlæst: alle koder, siden kan returnere, er oversat. `PasswordMismatch` giver "Adgangskoden er forkert." og matcher E2E ("Error: Adgangskoden er forkert."). Ikke verificeret, at describeren er registreret i Identity (`AddErrorDescriber<DanishIdentityErrorDescriber>()`). `IdentityServicesExtensions` er ikke læst.
* `message` bygges med `string.Join(",", …)` (uden mellemrum). Flere Identity-fejl vises som "a,b". Overvej ", ". Det er en adfærdsændring: opdatér E2E (C2) og E2E-PageIndex afsnit 4.3.
* Fejlede forsøg på `ChangePasswordAsync` tælles ikke i `ReAuthFailureTracker` (det gør login, LoginWith2fa, LoginWithRecoveryCode og step-up). Ikke verificeret, om det er bevidst.
* `hasPassword` er kun brugt i `OnInitializedAsync` og kunne være en lokal variabel.
* `OnInitializedAsync` og `OnValidSubmitAsync` logger ikke "bruger kunne ikke indlæses" og "ingen lokal adgangskode" (redirect). Ikke foreslået i PR 2.
* `ConfirmPassword` har ingen `[Required]`. Tom bekræftelse afvises af `[Compare]`, når ny adgangskode er udfyldt (ikke verificeret med test).
* `ManageLayout` og `ManageNavMenu` er ikke læst. Om layoutet stiller yderligere krav (fx 2FA) er ikke verificeret. `[Authorize]` er kun login-krav.
* Logging Event Ids.md: linjen med 1004 er ødelagt (1008 står på samme linje som 1004). Rettes samtidig med PR 2.
* E2E-dækning: C2 (`SkiftPasswordTests`) dækker siden. Titel og tekster stemmer med koden.