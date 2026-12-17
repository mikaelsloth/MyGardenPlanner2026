# Dokumentation: ResetPassword

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/ResetPassword` (kræver query-parameteren `code`) |
| Filer | `Components\Account\Pages\ResetPassword.razor`, `Components\Account\Pages\ResetPassword.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` via `Components\Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` via `Components\Account\Pages\_Imports.razor`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Lader en bruger vælge en ny adgangskode med e-mail, ny adgangskode, bekræftelse og et nulstillingstoken fra query-parameteren `code` (Base64Url-kodet). Titel: "Nulstil adgangskode – MyGardenPlanner". Sidens `h1` ("Nulstil adgangskode") ligger i `AuthPageShell`. Mangler `code`, sendes brugeren til `/Account/InvalidPasswordReset`. Ukendt e-mail og succes ender begge på `/Account/ResetPasswordConfirmation`. Identity-fejl vises som "Error: ..." i `StatusMessage` (danger).

## Primære filer
ResetPassword.razor / ResetPassword.razor.cs (ingen .razor.css, ingen .js)

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Subtitle: string?`, `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (derudover privat `[CascadingParameter] HttpContext`) | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `EditForm` (framework) | `Model: object`, `FormName: string`, `OnValidSubmit: EventCallback<EditContext>`, `method="post"` | n/a |
| `DataAnnotationsValidator`, `ValidationSummary`, `ValidationMessage`, `InputText` (framework) | `ValidationSummary`: `class`, `role`. `ValidationMessage`: `For`, `class`. `InputText`: `@bind-Value`, `id`, `class`, `autocomplete`, `type`, `placeholder`, `aria-required` | n/a |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IdentityRedirectManager` (internal) | Service | `RedirectTo(string?)` |
| `UserManager<ApplicationUser>` | Service (Identity) | `FindByEmailAsync`, `ResetPasswordAsync` |
| `ApplicationUser` | Entitet | Sendes til `ResetPasswordAsync` |
| `IdentityError` | Identity-type | `Description` (vises i `Message`) |
| `AccountMessages` (internal) | Konstanter | `FieldRequired`, `InvalidEmail`, `PasswordsLength`, `PasswordsDoNotMatch` |
| `InputModel` (privat) | DTO (formularmodel `reset-password`) | `Email`, `Password`, `ConfirmPassword`, `Code` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `Message` (privat computed property, "Error: "-præfiks + `Description` kommasepareret) | Intern | Ingen (læser `identityErrors`) |
| `WebEncoders.Base64UrlDecode` | Ekstern (`Microsoft.AspNetCore.WebUtilities`) | `input: string` |
| `Encoding.UTF8.GetString` | Ekstern | `bytes: byte[]` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/InvalidPasswordReset` | NavigateTo (via `RedirectManager.RedirectTo`) | Betinget: query-parameteren `code` er `null` | Ingen |
| `Account/ResetPasswordConfirmation` | NavigateTo (via `RedirectManager.RedirectTo`) | Betinget: e-mailen findes ikke | Ingen |
| `Account/ResetPasswordConfirmation` | NavigateTo (via `RedirectManager.RedirectTo`) | Betinget: `ResetPasswordAsync` lykkes | Ingen |

Ingen `href` eller `NavLink` i siden. Links i `PublicLayout`, `PublicHeader` og `PublicFooter` hører til layoutet.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1230 | `PasswordReset` | Information | mangler (forslag) |
| 1231 | `PasswordResetFailed` | Warning | mangler (forslag) |
| 1232 | `PasswordResetUserNotFound` | Warning | mangler (forslag) |

Siden logger i dag ingenting. Ingen poster for ResetPassword i Logging Event Ids.md, og ingen dubletter. Se PR 2.

## XML-dokumentation
* Opdaterede medlemmer: `ResetPassword` (klasse), `OnInitialized`, `OnValidSubmitAsync`, `InputModel` (inkl. `Email`, `Password`, `ConfirmPassword`, `Code`)
* Udeladt (private): `identityErrors`, `Input`, `Code`, `Message`. De er ikke bedt om. Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ResetPassword.razor` l. 19-35 (3 × `div.field` med `label.field-label` + `InputText` + `ValidationMessage`) | Manglende komponent | Feltmarkup er gentaget 3 gange. Appendiks A har `FormField` (tre-lags wrapper med label, required/optional og `aria-describedby` til fejltekst). Inputfelterne har ingen `aria-describedby` mod `ValidationMessage`. Ikke verificeret, at `FormField.razor` er implementeret. | Brug `FormField` (`Components\Interaction`), når den findes, ellers indfør den. |
| D2 | `ResetPassword.razor` l. 15 (`ValidationSummary class="text-danger"`) | Hardkodning | `.text-danger` er Bootstraps egen farve (`--bs-danger`). `bootstrap-overrides.css` overstyrer kun `.text-primary`, så farven afviger fra `--mgp-danger` (#9F3A38). | Erstat med `status-message status-danger status-form`, eller indfør `.validation-summary` med `color: var(--mgp-danger)`. |
| D3 | `ResetPassword.razor` l. 38 (`btn btn-primary w-100`) | Hardkodning | Bootstrap-utility `w-100` til fuld bredde. Findes `.btn-mobile-full` kun under 640 px. Appendiks A har `Button`/`LoadingButton`. | Fælles klasse (fx `.btn-block`) eller `Button`-komponent. |
| D4 | `ResetPassword.razor` l. 13-40 (`EditForm` uden spacing-container) | Manglende komponent | Felterne ligger direkte i `<form>`. `.field` har kun intern gap, og `ValidationMessage` reserverer ikke højde. Gap fra `.auth-form-panel-inner` gælder kun `<form>` som helhed. Ikke verificeret visuelt. | Wrap felterne i `<div class="stack-md">` eller `.form` (`--mgp-section-gap`). |

## Åbne punkter
* `OnInitialized` kalder `WebEncoders.Base64UrlDecode(Code)` uden try/catch. Et ugyldigt format i `code` kaster formentlig `FormatException` (500). Samme mønster blev rettet i `ConfirmEmailChange` (R2.3). Ikke testet.
* Tom `?code=` giver formentlig tom streng, ikke `null`. Så udebliver redirect til `InvalidPasswordReset`, og valideringsfejlen "Feltet 'Nulstillingskode' er påkrævet." vises uden synligt felt. Ikke verificeret.
* Det skjulte felt `Input.Code` (l. 17) overskrives i `OnInitialized` fra query-parameteren, så det virker overflødigt. Forudsætter, at POST bevarer query-strengen. Ikke verificeret.
* Respons afslører forskel: ukendt e-mail giver redirect til bekræftelse, kendt e-mail med ugyldigt token giver fejlbesked. Ikke vurderet.
* Ikke verificeret, om POST til siden dækkes af `ReloadableLoginRateLimiter` (`AdminAuthPathMatcher`).
* `/Account/ResetPassword` findes ikke i E2E-PageIndex og er ikke dækket af E2E. `ForgotPassword` og `ResetPasswordConfirmation` er "Ikke startet".
* Brugerens redirect efter succes er `Account/ResetPasswordConfirmation` (relativ sti). Siden indeholder selv login-linket.