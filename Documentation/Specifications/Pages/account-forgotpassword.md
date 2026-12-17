# Dokumentation: ForgotPassword

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/ForgotPassword` |
| Filer | `Components\Account\Pages\ForgotPassword.razor`, `Components\Account\Pages\ForgotPassword.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Components\Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` via `_Imports.razor`; hverken siden eller `Routes` har `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Lader en bruger indtaste sin e-mail og få sendt et link til nulstilling af adgangskoden. Siden afslører ikke, om e-mailen findes: ukendt eller ubekræftet e-mail og vellykket afsendelse ender begge på samme bekræftelsesside. Titel: "Glemt adgangskode – MyGardenPlanner". Sidens eneste `h1` ("Glemt adgangskode?") ligger i `AuthPageShell`.
Bekræftelsessiden `/Account/ForgotPasswordConfirmation` (titel "Tjek din e-mail – MyGardenPlanner") viser `<p role="alert">` "Tjek venligst din e-mail for at nulstille din adgangskode." i en `AuthPageShell`. Den har ingen link tilbage til login.

## Primære filer
ForgotPassword.razor / ForgotPassword.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Subtitle: string?`, `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `EditForm` (framework) | `Model`, `FormName` ("forgot-password"), `OnValidSubmit`, `method` ("post") | n/a |
| `DataAnnotationsValidator`, `ValidationSummary`, `InputText`, `ValidationMessage` (framework) | `ValidationSummary`: `class`, `role`. `InputText`: `@bind-Value`, `id`, `class`, `autocomplete`, `aria-required`, `placeholder`. `ValidationMessage`: `For`, `class` | n/a |
| `PageTitle` (framework) | `ChildContent` | n/a |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `FindByEmailAsync`, `IsEmailConfirmedAsync`, `GeneratePasswordResetTokenAsync` |
| `IEmailSender<ApplicationUser>` | Kontrakt (Identity). `Email:Provider = Smtp`: `IdentityEmailSender` → `IUserEmailSender.SendAsync(EmailTemplates.ResetPassword(link))` (`SmtpUserEmailSender`). `NoOp`: `IdentityNoOpEmailSender` (sender intet) | `SendPasswordResetLinkAsync` (returnerer `Task`; udfaldet af `SendAsync` (`bool`) kasseres) |
| `NavigationManager` | Service (framework) | `ToAbsoluteUri`, `GetUriWithQueryParameters` |
| `IdentityRedirectManager` | Service (internal) | `RedirectTo(string)` |
| `ApplicationUser` | Entitet | (kun som typeparameter) |
| `AccountMessages` | Statisk klasse med tekster | `FieldRequired`, `InvalidEmail` |
| `InputModel` | DTO (privat formularmodel) | `Email` |
| `EmailTemplates.ResetPassword` | Hjælper (Infrastructure, statisk) | Emne "Nulstil din adgangskode – MyGardenPlanner", knap "Nulstil adgangskode". Kræver et allerede HTML-encodet link, hvilket siden leverer via `HtmlEncoder.Default.Encode`. |
| `SmtpUserEmailSender` | Service (Infrastructure) | `SendAsync`. Fejler blødt (se Logging). |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `WebEncoders.Base64UrlEncode` | Ekstern (`Microsoft.AspNetCore.WebUtilities`) | `input: byte[]` |
| `Encoding.UTF8.GetBytes` | Ekstern (.NET) | `s: string` |
| `NavigationManager.GetUriWithQueryParameters` | Ekstern (framework) | `uri: string`, `parameters: IReadOnlyDictionary<string, object?>` |
| `HtmlEncoder.Default.Encode` | Ekstern (.NET) | `value: string` |

Ingen interne hjælpere.

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/ForgotPasswordConfirmation` | NavigateTo (via `RedirectManager.RedirectTo`) | Brugeren findes ikke, eller e-mailen er ikke bekræftet | Ingen |
| `Account/ForgotPasswordConfirmation` | NavigateTo (via `RedirectManager.RedirectTo`) | Efter at nulstillingsmailen er afsendt | Ingen |
| `Account/ResetPassword?code=<token>` | Link i mail (ikke i sidens markup) | Kun når brugeren findes og e-mailen er bekræftet. Sendes via `SendPasswordResetLinkAsync` | `code`: Base64Url-kodet token |

Siden har ingen `href` eller `NavLink`. Links i `PublicLayout`, `PublicHeader` og `PublicFooter` hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1229 | `ForgotPassword.razor.cs` / `PasswordResetLinkRequested` | Information | Mangler (tilføjes i denne PR). Ingen dublet |
| 1171-1174 | `SmtpUserEmailSender.cs` / `SmtpHostNotConfigured`, `InvalidRecipient`, `SendFailed`, `SendTimedOut` | Warning | Findes. Logger mislykket afsendelse af nulstillingsmailen (kun ved `Email:Provider = Smtp`) |

## XML-dokumentation
* Opdaterede medlemmer: `ForgotPassword` (klasse), `OnValidSubmitAsync` (private), `InputModel` (private) med `Email`
* Udeladt (internal/protected/private): `Input` (private property med `[SupplyParameterFromForm]`) og `OnInitialized` (protected override, én linje). Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ForgotPassword.razor` l. 14-15 (`<ValidationSummary class="text-danger">`) | Hardkodning | `text-danger` er Bootstraps egen røde farve og følger ikke `--mgp-danger`. Feltfejlen under inputtet bruger `.field-message` (token-baseret), så fejlene får to forskellige røde nuancer. | Brug en token-baseret klasse (fx `field-message`) på `ValidationSummary`, eller en lokal klasse med `var(--mgp-danger)`. |
| D2 | `ForgotPassword.razor` l. 25 (`btn btn-primary w-100`) | Hardkodning | Bredden sættes med Bootstrap-utility `w-100` på alle skærmstørrelser. Appendiks A definerer `.btn-mobile-full` (kun mobil) til formularknapper. | Brug `.btn-mobile-full` eller indfør en fælles klasse til fuldbredde knapper i auth-formularer. |
| D3 | `ForgotPassword.razor` l. 17-21 (`<div class="field">` + `label.field-label` + `InputText` + `ValidationMessage`) | Manglende komponent | Appendiks A har komponenten `FormField` (tre-lags wrapper med label, kontrol og reserveret fejl/hjælpetekst, `aria-describedby`). Siden bygger feltet manuelt: ingen reserveret fejlhøjde (`.help`/`.field-message`), og `aria-describedby` til valideringsbeskeden mangler. Ikke verificeret, om `FormField.razor` er implementeret. | Brug `FormField` (variant `standard`/`error`), når den findes. Ellers tilføj `aria-describedby` og et `.help-empty`-element. |
| D4 | `ForgotPassword.razor` l. 16 (`<EditForm ...>` uden `.form`) | Manglende komponent | `forms.css` har `.form` (grid + `--mgp-section-gap`), som siden ikke bruger. Afstand mellem felt og knap kommer i stedet fra `.form-actions` (`margin-top`). | Tilføj `class="form"` på `EditForm`, eller dokumentér, at auth-formularer bevidst er uden. |

## Åbne punkter
* `SmtpUserEmailSender` kaster ikke ved manglende Host, ugyldig modtager, `SmtpException` eller timeout (logges som 1171-1174, returnerer `false`). Siden kasserer returværdien, så brugeren får altid bekræftelsessiden, også når mailen ikke blev sendt. Andre exceptions end `SmtpException` (fx `InvalidOperationException` fra `SmtpClient`) fanges ikke og vil give 500. Ikke verificeret, om de kan opstå.
* Mailen sendes kun for en fundet, bekræftet bruger, og afsendelsen kan vare op til `Smtp:TimeoutSeconds` (standard 10 sek.). Svartiden kan dermed afvige mellem de to grene (konto-enumeration via timing). Ikke målt.
* Brugere med ubekræftet e-mail får ingen mail og ingen besked (bevidst mod konto-enumeration).
* `ForgotPasswordConfirmation.razor` bruger `role="alert"` på en neutral informationsbesked (ikke en fejl). Samme mønster som `RegisterConfirmation`. Overvej `role="status"`. Siden dokumenteres selv i en senere iteration.
* `ForgotPasswordConfirmation` har ingen `.razor.cs`, `.css` eller `.js`.
* Mailens link peger på `Account/ResetPassword`, som er "Ikke startet" i PageIndex.
* Ikke verificeret, om POST'en til siden er omfattet af `ReloadableLoginRateLimiter` (`AdminAuthPathMatcher` er ikke læst). Ellers er der ingen throttling af nulstillingsanmodninger.
* Siden har intet "Tilbage til log ind"-link. Brugeren er henvist til headerens navigation.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1, kendt fra Terms).
* Siden er ikke nævnt i E2E-PageIndex afsnit 4.2 og ikke i `E2ERoutes`. Om en bUnit-test findes, er ikke verificeret.
* Antagelse: `Logger` kan injiceres som i `ChangePassword`. Ikke verificeret.