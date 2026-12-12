# Dokumentation: Register

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Register` |
| Filer | `Components\Account\Pages\Register.razor`, `Components\Account\Pages\Register.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Register.razor` og i `Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` via `Account\Pages\_Imports.razor`, ingen `@rendermode`; `EditForm method="post"` med `FormName="register"` og `[SupplyParameterFromForm]`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Opretter en bruger med e-mail og adgangskode via ASP.NET Core Identity og sender et bekræftelseslink pr. e-mail. Videresender derefter til `Account/RegisterConfirmation` (hvis `RequireConfirmedAccount`) eller logger brugeren ind og sender til `ReturnUrl`. Tilbyder også oprettelse via eksterne login-tjenester (`ExternalLoginPicker`). Titel: "Opret bruger – MyGardenPlanner". Sidens `h1` ligger i `AuthPageShell`.

## Primære filer
Register.razor / Register.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Subtitle: string?`, `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` | Ingen (næste iteration) |
| `ExternalLoginPicker` (`Components\Account\Shared`) | Ingen (`ReturnUrl` er en privat `[SupplyParameterFromQuery]` i komponenten) | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `EditForm` (framework) | `Model: object`, `method: string`, `OnValidSubmit: EventCallback<EditContext>`, `FormName: string` | n/a |
| `DataAnnotationsValidator`, `ValidationSummary` (`class`, `role`), `ValidationMessage` (`For`, `class`), `InputText` (`@bind-Value`, `id`, `class`, `type`, `autocomplete`, `placeholder`), `PageTitle` (framework) | Se markup | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `CreateAsync(user, password)`, `GetUserIdAsync(user)`, `GenerateEmailConfirmationTokenAsync(user)`, `SupportsUserEmail`, `Options.SignIn.RequireConfirmedAccount` |
| `IUserStore<ApplicationUser>` | Service (Identity) | `SetUserNameAsync(user, email, ct)`; castes til `IUserEmailStore<ApplicationUser>` → `SetEmailAsync(user, email, ct)` |
| `SignInManager<ApplicationUser>` | Service (Identity) | `SignInAsync(user, isPersistent: false)` (kun når `RequireConfirmedAccount` er falsk) |
| `IEmailSender<ApplicationUser>` | Service (Identity) | `SendConfirmationLinkAsync(user, email, link)` (implementering ikke læst) |
| `ILogger<Register>` | Service | via `[LoggerMessage]` `UserCreatedAccountWithPassword` |
| `NavigationManager` | Service (framework) | `ToAbsoluteUri`, `GetUriWithQueryParameters` |
| `IdentityRedirectManager` | Service (internal sealed) | `RedirectTo(uri, queryParameters)`, `RedirectTo(uri)` |
| `ApplicationUser` | Entitet (Core) | Oprettes med `Activator.CreateInstance<T>()` |
| `InputModel` | DTO (privat) | `Email` (`[Required]`, `[EmailAddress]`), `Password` (`[Required]`, `[StringLength(100, MinimumLength = 6)]`), `ConfirmPassword` (`[Compare]`) |
| `AccountMessages` | Konstanter (internal static) | `FieldRequired`, `InvalidEmail`, `PasswordsLength`, `PasswordsDoNotMatch` |
| `IdentityError` | DTO (Identity) | `Description` (samles i `Message` som `"Error: …"`) |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `CreateUser()` | Intern (privat) | Ingen |
| `GetEmailStore()` | Intern (privat) | Ingen |
| `IdentityRedirectManager.RedirectTo` | Intern | `uri: string?` / `uri: string, queryParameters: Dictionary<string, object?>` |
| `WebEncoders.Base64UrlEncode` | Ekstern | `input: byte[]` |
| `Encoding.UTF8.GetBytes` | Ekstern | `s: string` |
| `HtmlEncoder.Default.Encode` | Ekstern | `value: string` |
| `Activator.CreateInstance<T>()` | Ekstern | Ingen |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/RegisterConfirmation` | NavigateTo (via `IdentityRedirectManager.RedirectTo`) | `UserManager.Options.SignIn.RequireConfirmedAccount` er sand | `email`, `returnUrl` (udelades hvis tom) |
| `ReturnUrl` (tom → forsiden) | NavigateTo (via `RedirectTo`) | `RequireConfirmedAccount` er falsk, efter `SignInAsync` | Ingen |
| `Account/ConfirmEmail` | URL i bekræftelsesmailen (ikke et link på siden), bygget med `GetUriWithQueryParameters` | Altid efter vellykket oprettelse | `userId`, `code` (Base64Url), `returnUrl` |
| `Account/PerformExternalLogin` | Formular-`action` (POST, i `ExternalLoginPicker`) | Kun hvis der er konfigureret eksterne login-tjenester | `ReturnUrl` (skjult felt), `provider` |

Skip-linket `#main-content` hører til `PublicLayout` og dokumenteres dér. Siden har ingen egne `href` eller `NavLink`.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1026 | `UserCreatedAccountWithPassword` (`Register.razor.cs`, `[LoggerMessage]`) | Information | Findes i Logging Event Ids.md. Ingen dublet. |

Ingen log ved afvist oprettelse (Identity-fejl) eller mislykket udsendelse af bekræftelsesmail. Se åbne punkter.

## XML-dokumentation
* Opdaterede medlemmer: `Register` (klasse), `RegisterUserAsync`, `CreateUser`, `GetEmailStore`, `InputModel` (inkl. `Email`, `Password`, `ConfirmPassword`)
* Udeladt (internal/protected/private): `identityErrors`, `Input`, `ReturnUrl`, `Message` (private), `UserCreatedAccountWithPassword` (privat, kildegenereret `[LoggerMessage]`). `OnInitialized` (protected override) afventer svar på, om den skal dokumenteres.
* `AuthPageShell`, `StatusMessage` og `ExternalLoginPicker` dokumenteres i næste iteration (underkomponenter).

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `Register.razor` l. 23-39 (3 × `div.field > label.field-label + InputText + ValidationMessage`) | Manglende komponent | Samme tre-lags feltmarkup er gentaget tre gange. Appendiks A beskriver `FormField` (Interaction): label, krævet/valgfri-indikator, control-slot og reserveret plads til hjælp/fejl. Felterne har kun `aria-required` og ingen `.required-label`. Ikke verificeret, at `FormField.razor` findes i koden. | Brug `FormField` (eller opret den) med fx `Label`, `For` og `ChildContent`. |
| D2 | `Register.razor` l. 21 (`ValidationSummary class="text-danger"`) | Hardkodning | `.text-danger` er Bootstraps røde (#dc3545), ikke `--mgp-danger` (#9F3A38). `.field-message` i `forms.css` bruger allerede tokenet. | Klasse i `forms.css`/`feedback.css` (fx `.validation-summary`) med `color: var(--mgp-danger)`. Alternativt `.status-message.status-danger.status-form`. |
| D3 | `Register.razor` l. 42 (`btn btn-primary w-100`) | Hardkodning | Fuld bredde via Bootstrap-utility. `forms.css` har kun `.btn-mobile-full` (≤ 640 px). | Klasse (fx `.btn-full`) i `bootstrap-overrides.css`, eller brug `Button`-komponenten fra Appendiks A. |
| D4 | `Register.razor` l. 46-48 (`<hr />`, `<h2 class="h6">`) | Hardkodning | Bootstraps `.h6` og standard-`hr` bruges i stedet for tokens. `typography.css` og `reset.css` definerer ingen h6-størrelse. | Klasse (fx `.form-section-title` med `--font-size-md`) og separator med `border-top: 1px solid var(--mgp-border)`. Alternativt `FormSection`. |
| D5 | `AuthPageShell.razor.css` l. 24-27, 50-55, 74-79, 81-84 | Dublet | `display: grid` + `gap` er identisk med `.stack-md` og `.stack-sm` i `layout-shell.css`. `.auth-form-header` er identisk med `.form-header` i `forms.css`. | Brug `stack-md`, `stack-sm` og `form-header` i `AuthPageShell.razor`, og fjern de lokale regler. |
| D6 | `AuthPageShell.razor.css` l. 90-93 og l. 45-48 | Dublet | `.auth-form-subtitle` (`color: var(--mgp-text-muted)`, `margin: 0`) svarer til `.form-intro` i `forms.css` (68ch kommer fra `p` i `reset.css`). `.auth-brand-subtitle` har samme deklarationer. | `.form-intro` på begge, eller én fælles klasse. |
| D7 | `AuthPageShell.razor.css` l. 39-43 (`.auth-brand-title`) | Dublet | `font-size: var(--font-size-xl)` og `color: var(--mgp-text)` er allerede sat for `h2` i `reset.css`. Kun `margin: 0` er nødvendig. | Fjern `font-size` og `color`. |
| D8 | `AuthPageShell.razor.css` l. 11 (`max-width: 960px`) | Hardkodning | Pixelbredde uden token. `spacing.css` har ingen indholdsbredde-token. | Token `--mgp-auth-shell-max-width: 960px` i `spacing.css`. |
| D9 | `AuthPageShell.razor.css` l. 35 (`letter-spacing: 0.05em`) | Hardkodning | Versal-label-mønstret findes også i `.read-only-label` og `.data-table th` (0.03em) og `.summary-card-label` (uden). Der er ingen token, og værdierne afviger. | Token `--mgp-letter-spacing-label` i `typography.css`, brugt alle steder. |
| D10 | `AuthPageShell.razor.css` l. 66 (`margin-top: 0.2rem`) | Hardkodning | Magisk værdi uden token. Nærmeste token er `--mgp-space-2xs` (0.25rem). | `margin-top: var(--mgp-space-2xs)`. |
| D11 | `PublicLayout.razor.css` l. 8-11 og `AuthPageShell.razor.css` l. 3 og 13 | Dublet | `.public-main-content` giver `--mgp-page-x`/`--mgp-page-y`, og `.auth-shell-grid` lægger `padding: 0 var(--mgp-page-x)` oven på. Samme mønster som terms.md D1. Den lodrette `padding` på `.auth-shell` kan være tilsigtet. | Fjern `padding: 0 var(--mgp-page-x)` fra `.auth-shell-grid`. Afklar den lodrette. |
| D12 | `AuthPageShell.razor.css` l. 74-79 (`.auth-form-panel-inner`, klassen `card` i markup) | Hardkodning | `padding: var(--mgp-space-xl)` overstyrer `.card`s `--mgp-card-padding`, så density-tokenet ignoreres. Kan være tilsigtet. | Brug `--mgp-card-padding` eller indfør et dedikeret token. |
| D13 | `Components\Account\Shared\StatusMessage.razor` | Manglende komponent | Appendiks A beskriver `StatusMessage` i `Components/Feedback` (varianter og scopes). Account-versionen er en lokal komponent med samme navn og `status-page` hardkodet. `Components/_Imports.razor` importerer ikke `Components.Feedback`. Underkomponent, uddybes i næste iteration. | Afklar, om `Feedback/StatusMessage` skal oprettes, og lad Account-versionen genbruge den. Bevar "Error"-præfikskonventionen (StatusMessageTests). |
| D14 | `Components\Account\Shared\ExternalLoginPicker.razor` l. 3 (`class="card-description"`) | Dublet | `.card-description` (`cards.css`) bruges til tekst uden for et kort. | `.form-intro` eller `.meta`. |
| D15 | `PublicLayout.razor.css` l. 14-35 (`.sr-only`, `.sr-only-focusable:focus`) | Dublet | `.sr-only` er allerede defineret globalt i `accessibility.css`. `z-index: 9999` er hardkodet uden token. Samme som terms.md D4. | Fjern lokal `.sr-only`. Flyt `.sr-only-focusable:focus` til `accessibility.css` med z-index-token. |
| D16 | `PublicLayout.razor` l. 6 (`position-absolute p-2 m-2`) | Hardkodning | Bootstrap-utilities til skip-linkets spacing i stedet for spacing-tokens. Samme som terms.md D5. | Klasse `.skip-link` med `--mgp-space-xs`. |

## Åbne punkter
* `RegisterUserAsync(EditContext editContext)`: parameteren bruges ikke. Kandidat til oprydning.
* `[StringLength(100, MinimumLength = 6)]` hardkoder længden i `InputModel` uafhængigt af Identitys `PasswordOptions`. Ændres politikken, skal begge steder rettes.
* Valideringsfejl vises to gange: samlet i `ValidationSummary` (l. 21) og pr. felt i `ValidationMessage`.
* Overskriften "Brug en anden tjeneste til at oprette bruger" (l. 46-50) vises også, når der ikke er konfigureret eksterne logins.
* `RedirectManager.RedirectTo(ReturnUrl)` formentlig kaster `ArgumentException`, hvis `ReturnUrl` peger uden for appens base-URI (via `ToBaseRelativePath`). Ikke verificeret og ikke testet.
* Identity-fejl (fx dublet-e-mail via `DanishIdentityErrorDescriber`) vises direkte på siden. Det kan afsløre, om en e-mail findes. Afklar, om det er bevidst (jf. R2.1 for `RegisterConfirmation`).
* `IEmailSender<ApplicationUser>`-implementeringen er ikke læst, så dens undtagelser er ikke dokumenteret.
* Ingen log ved afvist oprettelse eller mislykket mailudsendelse. Næste frie EventId er 1190, hvis det ønskes.
* `CreateUser` kaster `InvalidOperationException` uden `InnerException`.
* `PublicHeader` og `PublicFooter` er ikke læst.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1).
* E2E: B1 (`OpretBrugerTests`) dækker siden. Titel, h1, labels, valideringsbeskeder og redirect i E2E-PageIndex 4.2 stemmer med koden.