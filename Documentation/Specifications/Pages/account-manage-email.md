# Dokumentation: Email

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/Email` |
| Filer | `Components\Account\Pages\Manage\Email.razor`, `Components\Account\Pages\Manage\Email.razor.cs` |
| Layout | `ManageLayout` (`@layout` i `Manage\_Imports.razor`, tilsidesætter `PublicLayout` fra `Pages\_Imports.razor`) |
| Render mode | Statisk SSR (ingen `@rendermode`; `[ExcludeFromInteractiveRouting]` via `Pages\_Imports.razor`) |
| Adgang | `[Authorize]` via `Manage\_Imports.razor` (kun krav om login, ingen rolle/policy) |

## Funktionalitet
Viser brugerens nuværende e-mail og om den er bekræftet. Brugeren kan skifte e-mail (sender bekræftelseslink til den nye adresse) og, hvis e-mailen er ubekræftet, få sendt et nyt bekræftelseslink. Titel: "Administrer e-mail – MyGardenPlanner". Overskrift: `h3` "Administrer e-mail" (sidens `h1` ligger i `ManageLayout`).

## Primære filer
Email.razor / Email.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` | Ingen (næste iteration) |
| `ManageLayout` (via `@layout`) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |
| `EditForm` (framework) | `Model: object`, `FormName: string`, `OnValidSubmit: EventCallback<EditContext>`, `method="post"` | n/a |
| `DataAnnotationsValidator`, `AntiforgeryToken` (framework) | Ingen | n/a |
| `ValidationSummary` (framework) | `class` (`text-danger`), `role` (`alert`) | n/a |
| `InputText` (framework) | `@bind-Value`, `id`, `class`, `autocomplete`, `placeholder` | n/a |
| `ValidationMessage` (framework) | `For: Expression<Func<string?>>`, `class` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserAsync`, `GetEmailAsync`, `IsEmailConfirmedAsync`, `GetUserIdAsync`, `GenerateChangeEmailTokenAsync`, `GenerateEmailConfirmationTokenAsync` |
| `IEmailSender<ApplicationUser>` | Kontrakt (Identity) | `SendConfirmationLinkAsync(user, email, confirmationLink)`. Implementering vælges af `Email:Provider` (jf. doc-kommentarerne; registreringen er ikke læst): `IdentityEmailSender` (Smtp) eller `IdentityNoOpEmailSender` (NoOp). |
| `IdentityEmailSender` (internal) | Service (adapter) | `SendConfirmationLinkAsync` → `IUserEmailSender.SendAsync(email, EmailTemplates.ConfirmEmail(link))`. Linket er allerede HTML-encodet af `Email.razor.cs`. |
| `IdentityNoOpEmailSender` (internal) | Service (NoOp) | `SendConfirmationLinkAsync` → `NoOpEmailSender.SendEmailAsync(...)`. Sender ingen mail. |
| `IdentityRedirectManager` (internal) | Service | `RedirectToInvalidUser(UserManager, HttpContext)` |
| `NavigationManager` | Service (framework) | `ToAbsoluteUri`, `GetUriWithQueryParameters` |
| `AccountMessages` (internal static) | Konstanter | `EmailUnchanged`, `EmailChangeConfirmationSent`, `EmailVerificationSent`, `FieldRequired`, `InvalidEmail` (+ `UserNotLoaded` via `RedirectToInvalidUser`) |
| `ApplicationUser` (`Core.Entities`) | Entitet | Bruges som type og som argument til UserManager/EmailSender |
| `InputModel` (private, nested) | DTO (formularmodel) | `NewEmail: string?` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `WebEncoders.Base64UrlEncode` | Ekstern (`Microsoft.AspNetCore.WebUtilities`) | `input: byte[]` |
| `Encoding.UTF8.GetBytes` | Ekstern (`System.Text`) | `s: string` |
| `HtmlEncoder.Default.Encode` | Ekstern (`System.Text.Encodings.Web`) | `value: string` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/Account/ConfirmEmailChange` | Link i mail (`GetUriWithQueryParameters`), ikke vist på siden | Gyldig formular med ny e-mail forskellig fra nuværende | `userId`, `email` (ny e-mail), `code` (Base64Url) |
| `/Account/ConfirmEmail` | Link i mail (`GetUriWithQueryParameters`), ikke vist på siden | Klik på "Send bekræftelses-e-mail" (kun ubekræftet e-mail) | `userId`, `code` (Base64Url) |
| `Account/InvalidUser` | NavigateTo (via `IdentityRedirectManager.RedirectToInvalidUser`) | Brugeren kan ikke indlæses (`GetUserAsync` giver `null`) | Statuscookie `Identity.StatusMessage` med `AccountMessages.UserNotLoaded(...)` |

Siden har ingen `href` eller `NavLink` i markup. Begge formularer poster til siden selv. Links i `ManageLayout`/`ManageNavMenu` dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1203 | `EmailChangeConfirmationSent` (`OnValidSubmitAsync`) | Information | Findes |
| 1204 | `EmailVerificationSent` (`OnSendEmailVerificationAsync`) | Information | Findes |
| 1205 | `EmailPageUserNotLoaded` (`OnInitializedAsync`, begge handlers) | Warning | Findes |

## XML-dokumentation
* Opdaterede medlemmer: `Email` (klasse), `OnInitializedAsync` (protected), `OnValidSubmitAsync` (private), `OnSendEmailVerificationAsync` (private), `InputModel` (private) inkl. `NewEmail`.
* Udeladt (internal/protected/private): felterne `message`, `user`, `email`, `isEmailConfirmed` og de private properties `HttpContext` og `Input` (ikke bedt om; dækkes i klasse- og metodebeskrivelserne).

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `Email.razor` l. 26–32 (`input-group`, `input-group-append`, `font-weight-bold`, `text-success`, tegnet ✓) | Hardkodning | `input-group-append` og `font-weight-bold` er Bootstrap 4-klasser og har ingen effekt i Bootstrap 5.3.8 (`App.razor`). `text-success` er Bootstrap-grøn og ikke et projekttoken. ✓ står uden tekst eller `aria-label`, så "bekræftet" formidles kun visuelt (Appendiks A: farve/ikon står aldrig alene). | Erstat med bekræftet-markering med tekst (fx "Bekræftet"), som bruger `.badge-role badge-primary`/`--mgp-primary-soft` og `--mgp-primary-dark`. Alternativt `Badge`-komponenten fra Appendiks A. |
| D2 | `Email.razor` l. 26–32 og l. 36–40 (deaktiveret `<input class="form-control" disabled>` med nuværende e-mail) | Manglende komponent | Skrivebeskyttet værdi vises som deaktiveret inputfelt. Appendiks A: `ReadOnlySection` "erstatter deaktiverede inputfelter". | `ReadOnlySection` (`.read-only-field`, `.read-only-label`, `.read-only-value`). |
| D3 | `Email.razor` l. 26, 36, 42 (`<div class="form-floating mb-3">` ×3 med label + input/validering) | Manglende komponent | Samme felt-markup gentages tre gange. Appendiks A har `FormField` (tre lag: label, control, reserveret plads til fejl/hjælp). `mb-3` er hardkodet spacing i stedet for token. | `FormField` med `.field`, `.field-label`, `.field-message` og spacing via `--mgp-space-md` (eller `.stack-md`). |
| D4 | `Email.razor` l. 23 (`ValidationSummary class="text-danger"`) og l. 45 (`ValidationMessage class="text-danger"`) | Hardkodning | `text-danger` er Bootstrap-rød og ikke `--mgp-danger`. `forms.css` har `.field-message` til netop denne funktion. | Brug `.field-message` (`--mgp-danger`) i stedet for `text-danger`. |
| D5 | `Email.razor` l. 39 (`btn btn-link` inde i `.form-floating`) | Hardkodning | `btn-link` findes ikke i knapvarianterne i Appendiks A (`primary`, `secondary`, `accent`, `danger`, `ghost`, `icon`). Knappen ligger inde i floating-label-containeren. Visuelt resultat er ikke verificeret. | `btn btn-ghost` placeret under det skrivebeskyttede felt (fx i `ReadOnlySection`), uden for `.form-floating`. |
| D6 | `Email.razor` l. 47 (`w-100 btn btn-lg btn-primary`) | Hardkodning | Bootstrap-utilities til bredde og størrelse. Appendiks A: knapper i formularer samles i `.form-actions`, og `.btn-mobile-full` giver full-width på mobil. | `<div class="form-actions"><button class="btn btn-primary btn-mobile-full">…` |
| D7 | `Email.razor` l. 16–17 (`row`/`col-xl-6`) | Hardkodning | Bootstrap-gitter til at begrænse formularbredde i stedet for layout-klasser og tokens. | `.form`/`.form-section` (`forms.css`) kombineret med en bredde-begrænsning via token. |

## Åbne punkter
* `ManageLayout` er ikke læst. Antagelse (fra E2E-PageIndex 4.3): den leverer sidens `h1` "Administrer din konto".
* Exceptions fra `SendConfirmationLinkAsync`: `IdentityNoOpEmailSender` kaster forventeligt intet, da `NoOpEmailSender` ikke sender noget. `IdentityEmailSender` sender eventuelle exceptions fra `IUserEmailSender.SendAsync` videre. Om `SmtpUserEmailSender` kaster eller sluger fejl (EventId 1173/1174), er ikke verificeret (filen ikke læst).
* E2E-PageIndex 4.3 nævner linket "Klik her for at bekræfte din e-mail" ved ubekræftet e-mail. Det findes ikke i den nuværende `Email.razor`. Afsnittet bør rettes, når PageIndex opdateres.
* Kommentaren over feltet `user` i `Email.razor.cs` ("Kun sat når IdentityNoOpEmailSender bruges") er forældet: feltet sættes altid i `OnInitializedAsync`.
* `BlazorDisableThrowNavigationException=true` (web-csproj) betyder, at `RedirectToInvalidUser` ikke afbryder metoden. Derfor står `return` efter kaldet i `OnInitializedAsync`.
* Ubekræftet e-mail er ikke dækket af E2E (brugere med ubekræftet e-mail kan ikke logge ind), kun af bUnit.
* `@using MyGardenPlanner2026.Core.Entities;` har et overflødigt semikolon (kosmetisk).