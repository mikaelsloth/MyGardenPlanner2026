# Dokumentation: Disable2fa

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/Disable2fa` |
| Filer | `Components\Account\Pages\Manage\Disable2fa.razor`, `Components\Account\Pages\Manage\Disable2fa.razor.cs` |
| Layout | `ManageLayout` (`@layout` i `Manage\_Imports.razor`; tilsidesætter `PublicLayout` fra `Pages\_Imports.razor`). `ManageLayout` bruger selv `MainLayout`. |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` via `Pages\_Imports.razor`; intet `@rendermode`) |
| Adgang | `[Authorize]` (via `Manage\_Imports.razor`, ingen policy eller rolle) |

## Funktionalitet
Bekræftelsesside, hvor en indlogget bruger deaktiverer totrinsbekræftelse (2FA) på sin egen konto. Siden advarer om, at authenticator-nøgler ikke ændres. Formularen `disable-2fa` (POST) sætter `TwoFactorEnabled = false`, logger handlingen og omdirigerer til `Account/Manage/TwoFactorAuthentication` med statusbeskeden "2FA er deaktiveret. …". Ved GET kastes `InvalidOperationException`, hvis 2FA ikke er aktiveret. Titel: "Deaktivér totrinsbekræftelse (2FA) – MyGardenPlanner". Sidens overskrift er `h3`; `h1` ("Administrer din konto") ligger i `ManageLayout`.

## Primære filer
Disable2fa.razor / Disable2fa.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (ikke angivet her; komponenten læser statuscookien) | Ingen (næste iteration) |
| `ManageLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `ManageNavMenu` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |
| `AntiforgeryToken` (framework) | Ingen | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (ASP.NET Core Identity) | `GetUserAsync(ClaimsPrincipal)`, `GetTwoFactorEnabledAsync(user)`, `SetTwoFactorEnabledAsync(user, false)`, `GetUserIdAsync(user)`, `GetUserId(ClaimsPrincipal)` (indirekte via `RedirectToInvalidUser`) |
| `IdentityRedirectManager` | Service (`internal sealed`, `Components\Account`) | `RedirectToInvalidUser(UserManager, HttpContext)`, `RedirectToWithStatus(uri, message, HttpContext)` |
| `ILogger<Disable2fa>` | Service (framework) | Via `TwoFactorDisabled` (LoggerMessage) |
| `ApplicationUser` (`Core.Entities`) | Entitet (bruges kun som type) | Ingen felter |
| `AccountMessages` | Konstantklasse (`internal static`) | `TwoFactorHasBeenDisabled`; `UserNotLoaded(string?)` (indirekte via `RedirectToInvalidUser`) |
| `HttpContext` | Cascading parameter (framework) | `User`, `Request.Method` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `TwoFactorDisabled` (LoggerMessage-genereret, `static partial void`) | Intern | `logger: ILogger`, `UserId: string` |
| `IdentityRedirectManager.RedirectToInvalidUser` | Intern | `userManager: UserManager<ApplicationUser>`, `context: HttpContext` |
| `IdentityRedirectManager.RedirectToWithStatus` | Intern | `uri: string`, `message: string`, `context: HttpContext` |
| `HttpMethods.IsGet` | Ekstern (`Microsoft.AspNetCore.Http`) | `method: string` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Manage/ResetAuthenticator` | href | Ingen | Ingen. Relativ href (afhænger af `<base href="/">`). |
| `Account/Manage/TwoFactorAuthentication` | NavigateTo (via `IdentityRedirectManager.RedirectToWithStatus`) | Kun efter vellykket deaktivering (POST) | Statusbesked i cookien `Identity.StatusMessage`: `AccountMessages.TwoFactorHasBeenDisabled` |
| `Account/InvalidUser` | NavigateTo (via `IdentityRedirectManager.RedirectToInvalidUser`) | Kun hvis brugeren ikke kan indlæses (i `OnInitializedAsync` og `OnSubmitAsync`) | Statusbesked i cookien: `AccountMessages.UserNotLoaded(userId)` |

Links i `ManageLayout` og `ManageNavMenu` hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1016 | `TwoFactorDisabled` (`OnSubmitAsync`) | Information | Findes. Logging Event Ids.md angiver filen som `Disable2fa.razor`, men metoden ligger i `Disable2fa.razor.cs` (rettes i PR). |
| 1209 (forslag) | `Disable2faPageUserNotLoaded` (bruger ikke fundet, begge metoder) | Warning | Mangler |
| 1210 (forslag) | `Disable2faNotEnabled` (GET uden aktiv 2FA, før `InvalidOperationException`) | Warning | Mangler |
| 1211 (forslag) | `Disable2faFailed` (`SetTwoFactorEnabledAsync` fejler, før `InvalidOperationException`) | Error | Mangler |

Ingen dubletter fundet i Logging Event Ids.md. De tre forslag afventer godkendelse.

## XML-dokumentation
* Opdaterede medlemmer: `Disable2fa` (klasse), `OnInitializedAsync` (protected), `OnSubmitAsync` (private)
* Udeladt (private): `user` (felt), `HttpContext` (cascading parameter), `TwoFactorDisabled` (LoggerMessage). Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `Disable2fa.razor` l. 16-24 (`<div class="alert alert-warning" role="alert">`) | Manglende komponent | Advarslen bruger Bootstraps `.alert-warning`, som får Bootstraps egne farver og ikke projektets tokens. Appendiks A definerer `StatusMessage` med variant `warning` og scope `section`, og `feedback.css` har `.status-message`/`.status-warning`. `Account\Shared\StatusMessage` understøtter kun `danger` og `success` og læser fra cookie, så den kan ikke genbruges til en statisk advarsel. Ikke verificeret, om andre Manage-sider har samme mønster. | Brug markup med `status-message status-warning status-section` (`.status-dot` + `.status-message-text`), eller indfør en statisk komponent med parametrene `Variant` og `Scope`. |
| D2 | `Disable2fa.razor` l. 28 (`<button class="btn btn-danger" type="submit">`) | Manglende komponent | Knappen ligger direkte i `<form>` uden `.form-actions` og uden `.btn-mobile-full`. Appendiks A kræver full-width knap i mobilformularer. `forms.css` giver `width: 100%` på `.form-actions .btn` og `.btn-mobile-full` under 640 px. | Pak knappen i `<div class="form-actions">`, eller tilføj `btn-mobile-full`. |

## Åbne punkter
* `Account/Manage/ResetAuthenticator` (linkmålet) står som "Ikke startet" i PageIndex og dokumenteres senere.
* Siden er ikke indekseret i E2E-PageIndex 4.3, og der er ingen verificeret E2E-dækning. Hvordan brugeren når siden, er ikke verificeret (`TwoFactorAuthentication.razor` er ikke læst).
* POST-grenen tjekker ikke, at 2FA er aktiveret. Kun GET-kaldet i `OnInitializedAsync` gør det.
* Deaktivering kræver hverken step-up eller password. Admin-sider kræver 2FA (`MfaRequirement`), så deaktivering fjerner en admins adgang. Ikke afklaret, om det er tilsigtet.
* `role="alert"` på en statisk advarsel annoncerer teksten ved sideindlæsning. Ikke vurderet som designfund, men afviger fra Appendiks A (`role="alert"` til kritiske fejl).