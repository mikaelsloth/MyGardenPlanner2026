# Dokumentation: SetPassword

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/SetPassword` |
| Filer | `Components\Account\Pages\Manage\SetPassword.razor`, `Components\Account\Pages\Manage\SetPassword.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Account.Shared.ManageLayout` (`@layout` i `Manage\_Imports.razor`; overstyrer `PublicLayout` fra `Pages\_Imports.razor`). `ManageLayout` bruger selv `MainLayout`. |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` via `Pages\_Imports.razor`, ingen `@rendermode`). Formularen er en `EditForm` med `FormName="set-password"` og `method="post"`. |
| Adgang | `[Authorize]` (via `Manage\_Imports.razor`), ingen policy eller rolle |

## Funktionalitet
Lader en indlogget bruger uden lokal adgangskode angive en (fx en bruger, der er oprettet via eksternt login). Brugere, der allerede har en adgangskode, sendes til `Account/Manage/ChangePassword`. Titel: "Angiv adgangskode – MyGardenPlanner". Siden har selv en `h3` ("Angiv din adgangskode"); sidens `h1` ("Administrer din konto") ligger i `ManageLayout`.
Felter: "Ny adgangskode" og "Bekræft ny adgangskode"; knap: "Angiv adgangskode". Valideringsbeskeder: "Feltet 'Ny adgangskode' er påkrævet.", "Adgangskoden skal være mindst 6 og højst 100 tegn.", "Adgangskoden og bekræftelsen er ikke ens.".

## Primære filer
SetPassword.razor / SetPassword.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `StatusMessage` (`Components\Account\Shared`, ikke `Feedback\StatusMessage` fra Appendiks A) | `Message: string?` | Ingen (næste iteration) |
| `ManageLayout` (via `_Imports`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `MainLayout`, `ManageNavMenu` (indirekte via `ManageLayout`) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |
| `EditForm` (framework) | `Model: object`, `FormName: string`, `OnValidSubmit: EventCallback<EditContext>`, attribut `method` | n/a |
| `DataAnnotationsValidator` (framework) | Ingen | n/a |
| `ValidationSummary` (framework) | Attributterne `class`, `role` | n/a |
| `InputText` (framework) | `@bind-Value: string?`, attributterne `id`, `class`, `type`, `autocomplete`, `placeholder` | n/a |
| `ValidationMessage` (framework) | `For: Expression<Func<string?>>`, attributten `class` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserAsync`, `HasPasswordAsync`, `AddPasswordAsync` (`GetUserId` indirekte via `RedirectToInvalidUser`) |
| `SignInManager<ApplicationUser>` | Service (Identity) | `RefreshSignInAsync` |
| `ApplicationUser` (`Core\Entities`) | Entitet | Typeparameter; ingen egne felter anvendt |
| `HttpContext` | Cascading parameter (framework) | `User`; videregives til `IdentityRedirectManager` |
| `InputModel` (privat, i `SetPassword`) | DTO | `NewPassword: string?`, `ConfirmPassword: string?` |
| `ILogger<SetPassword>` | Service (framework) | `[LoggerMessage]`-metoderne `PasswordSet`, `PasswordSetFailed`, `SetPasswordPageUserNotLoaded` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `IdentityRedirectManager.RedirectToInvalidUser` | Intern | `userManager: UserManager<ApplicationUser>`, `context: HttpContext` |
| `IdentityRedirectManager.RedirectTo` | Intern | `uri: string?` |
| `IdentityRedirectManager.RedirectToCurrentPageWithStatus` | Intern | `message: string`, `context: HttpContext` |
| `AccountMessages` (`FieldRequired`, `PasswordsLength`, `PasswordsDoNotMatch`, `PasswordsWasSet`) | Intern | Konstanter (ingen parametre). `UserNotLoaded(userId: string?)` bruges indirekte. |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Manage/ChangePassword` | NavigateTo (via `IdentityRedirectManager.RedirectTo`) | Betinget: brugeren har allerede en adgangskode (`HasPasswordAsync`). Gælder både ved indlæsning og efter vellykket gem. | Ingen |
| `Account/InvalidUser` | NavigateTo (via `RedirectToInvalidUser`) | Betinget: brugeren kan ikke indlæses (`GetUserAsync` giver null), i `OnInitializedAsync` og `OnValidSubmitAsync` | Statuscookie `Identity.StatusMessage`: "Error: Brugeren med ID '<id>' kunne ikke indlæses." |
| `Account/Manage/SetPassword` (samme side) | NavigateTo (via `RedirectToCurrentPageWithStatus`) | Betinget: `AddPasswordAsync` lykkedes | Statuscookie: "Din adgangskode er angivet." |

Ingen `href` eller `NavLink` i siden. Links i `ManageLayout` og `ManageNavMenu` hører til layoutet.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1215 | PasswordSet | Information | findes (tilføjet i denne PR) |
| 1216 | PasswordSetFailed | Warning | findes (tilføjet i denne PR) |
| 1217 | SetPasswordPageUserNotLoaded | Warning | findes (tilføjet i denne PR) |

Ingen dubletter. Mønsteret følger ChangePassword (1018, 1206) og Email (1205).

## XML-dokumentation
* Opdaterede medlemmer: `SetPassword` (klasse), `OnInitializedAsync` (protected), `OnValidSubmitAsync` (private), `InputModel` (private) med `NewPassword` og `ConfirmPassword`.
* Udeladt (internal/protected/private): felterne `message` og `user` og properties `HttpContext` og `Input` (private, ingen logik). Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `SetPassword.razor` l. 14 (`<p class="text-info">`) | Hardkodning | Introteksten bruger Bootstraps `text-info` (cyan), som ikke er et designtoken. Teksten er information, ikke en status. | `<p class="form-intro">` (forms.css, `--mgp-text-muted`, 68ch). |
| D2 | `SetPassword.razor` l. 22, 26, 31 (`text-danger`) | Hardkodning | Valideringsfejl bruger Bootstraps `text-danger` (#dc3545), ikke `--mgp-danger` (#9F3A38). `bootstrap-overrides.css` overstyrer kun `.text-primary`. | `.field-message` (forms.css) på `ValidationMessage`. Alternativt override af `.text-danger` til `var(--mgp-danger)` i `bootstrap-overrides.css`, så alle Account-sider rettes ét sted. |
| D3 | `SetPassword.razor` l. 18-19 (`row` / `col-xl-6`) | Hardkodning | Formularbredden styres af Bootstrap-grid med breakpoint ved 1200 px. Designets breakpoints er 940 og 640 px. Under 1200 px fylder formularen hele bredden. `ManageLayout` har samme mønster (`col-lg-3` / `col-lg-9`). | Fælles formularklasse (fx `.form` med max-width-token i forms.css) i stedet for grid-klasser. |
| D4 | `SetPassword.razor` l. 23-32 (2 × `form-floating mb-3`) | Manglende komponent | Felterne er håndbygget med Bootstrap floating labels og `mb-3`. Appendiks A har `FormField` (label, control-slot, reserveret fejltekst, `aria-describedby`). Her mangler `aria-describedby` til fejlteksten, og spacing er en Bootstrap-utility i stedet for `--mgp-space-md`. Ikke verificeret, at `FormField` er implementeret. | `FormField` pr. felt inde i `.form` / `FormSection`. |
| D5 | `SetPassword.razor` l. 33 (`w-100 btn btn-lg btn-primary`) | Manglende komponent | Knappen er rå HTML med Bootstrap-utilities. Ingen aria-disabled/loading-tilstand under POST, så dobbeltklik kan sende to forespørgsler (den anden afvises af Identity). | `Button` / `LoadingButton` i `.form-actions` (forms.css). Fuld bredde på mobil via `.btn-mobile-full` i stedet for `w-100`. Siden er statisk SSR, så en loading-tilstand kræver JS (enhanced form): afklar. |

Linjenumre er talt fra den uploadede fil.

## Åbne punkter
* `ManageLayout` er læst. `MainLayout` og `ManageNavMenu` er ikke læst.
* `BlazorDisableThrowNavigationException=true` (`MyGardenPlanner2026.csproj`): `NavigateTo` kaster ikke `NavigationException`, så `OnInitializedAsync` skal selv afslutte med `return` efter `RedirectToInvalidUser`.
* Efter vellykket gem redirecter siden til sig selv, og `OnInitializedAsync` sender derefter videre til `ChangePassword`, fordi brugeren nu har en adgangskode. Ikke verificeret, om statuscookien når frem til `ChangePassword`. `StatusMessage` på `SetPassword` kan nå at slette cookien under den mellemliggende indlæsning. Kræver test.
* `SetPassword` er ikke indekseret i E2E-PageIndex og har ingen E2E-dækning. Siden nås kun af brugere uden lokal adgangskode, og `ExternalLogin` er ikke dokumenteret (status "Ikke startet").
* Fejlbesked ved afvist adgangskode: `Error: {fejl1},{fejl2}` (join med "," uden mellemrum). Teksterne antages at komme fra `DanishIdentityErrorDescriber`, ikke verificeret her.
* `ValidationSummary` og `ValidationMessage` viser samme fejl to gange.
* Længdegrænserne (6 og 100) er hardkodet i `InputModel`. Register har tilsvarende grænser (jf. E2E-PageIndex 4.2). Ikke verificeret mod `ChangePassword`.
* Ingen step-up/re-auth ved angivelse af adgangskode, kun `[Authorize]`.