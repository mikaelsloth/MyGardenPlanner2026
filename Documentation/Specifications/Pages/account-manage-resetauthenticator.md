# Dokumentation: ResetAuthenticator

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/ResetAuthenticator` |
| Filer | `Components\Account\Pages\Manage\ResetAuthenticator.razor`, `Components\Account\Pages\Manage\ResetAuthenticator.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Account.Shared.ManageLayout` (`@layout` i `Manage\_Imports.razor`; ManageLayout er selv lagt i `MainLayout`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` i `Pages\_Imports.razor`; formularen er en almindelig POST) |
| Adgang | `[Authorize]` (via `@attribute` i `Manage\_Imports.razor`), ingen rolle eller policy |

## Funktionalitet
Viser en advarsel og en knap, der nulstiller brugerens authenticator-nøgle. Ved POST deaktiveres 2FA, nøglen nulstilles, login opdateres, og brugeren sendes til `/Account/Manage/EnableAuthenticator` med en statusbesked. Titel: "Nulstil authenticator-nøgle – MyGardenPlanner". Sidens overskrift er en `h3`; `h1` ligger i `ManageLayout`.

## Primære filer
ResetAuthenticator.razor / ResetAuthenticator.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (ubrugt her; læser i stedet statuscookien) | Ingen (næste iteration) |
| `AntiforgeryToken` (framework) | Ingen | n/a |
| `PageTitle` (framework) | `ChildContent` | n/a |
| `ManageLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `ManageNavMenu` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserAsync`, `SetTwoFactorEnabledAsync`, `ResetAuthenticatorKeyAsync`, `GetUserIdAsync` |
| `SignInManager<ApplicationUser>` | Service (Identity) | `RefreshSignInAsync` |
| `IdentityRedirectManager` | Service (intern) | `RedirectToInvalidUser`, `RedirectToWithStatus` |
| `ILogger<ResetAuthenticator>` | Service (logging) | Via `AuthenticatorKeyReset` (LoggerMessage) |
| `AccountMessages` | Konstanter | `AuthenticatorKeyWasReset` |
| `ApplicationUser` | Entitet | Kun som typeparameter |
| `HttpContext` | Cascading parameter | `User` (til `GetUserAsync`), videregives til redirect-manageren |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `IdentityRedirectManager.RedirectToInvalidUser` | Intern | `userManager: UserManager<ApplicationUser>`, `context: HttpContext` |
| `IdentityRedirectManager.RedirectToWithStatus` | Intern | `uri: string`, `message: string`, `context: HttpContext` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Manage/EnableAuthenticator` | NavigateTo (via `RedirectToWithStatus`) | Efter vellykket POST (brugeren fundet) | Statuscookie `Identity.StatusMessage` = `AccountMessages.AuthenticatorKeyWasReset` |
| `Account/InvalidUser` | NavigateTo (via `RedirectToInvalidUser`) | Kun hvis `GetUserAsync` returnerer `null` | Statuscookie med `AccountMessages.UserNotLoaded(userId)` |

Links i `ManageLayout`/`ManageNavMenu` hører til layoutet. Hvilke sider der linker til denne side, er ikke verificeret.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1014 | `AuthenticatorKeyReset` | Information | Findes. Logging Event Ids.md angiver filen som `ResetAuthenticator.razor`, men metoden ligger i `ResetAuthenticator.razor.cs` (rettes i PR 2) |
| 1212 | `ResetAuthenticatorPageUserNotLoaded` | Warning | Mangler (forslag i PR 2; ingen log, når brugeren ikke kan indlæses) |

## XML-dokumentation
* Opdaterede medlemmer: `ResetAuthenticator` (klasse), `OnSubmitAsync` (private, efter ønske)
* Udeladt (internal/protected/private): `HttpContext` (private `[CascadingParameter]`), `AuthenticatorKeyReset` (private static partial, genereret LoggerMessage). Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ResetAuthenticator.razor` (`<span class="glyphicon glyphicon-warning-sign">` i advarselsboksen) | Hardkodning | `glyphicon` er Bootstrap 3. Bootstrap 5.3.8 og Bootstrap Icons (`App.razor`) indeholder ikke klassen, så spanen renderer intet. Døde klasser fra Identity-skabelonen. | Fjern spanen, eller brug `<i class="bi bi-exclamation-triangle" aria-hidden="true"></i>` |
| D2 | `ResetAuthenticator.razor` (`<div class="alert alert-warning" role="alert">`) | Manglende komponent | Advarslen er en Bootstrap-`alert` med Bootstrap-standardfarver i stedet for designets statusbesked. Appendiks A har `StatusMessage` med variant `warning` og scope `section`. `feedback.css` har `.status-message`, `.status-warning` og `.status-section`. Den eksisterende `Account\Shared\StatusMessage` understøtter kun `danger` og `success`. | Brug klasserne `.status-message.status-warning.status-section` (markup som i `Account\Shared\StatusMessage`). Alternativt udvid komponenten med en `warning`-variant, så den kan genbruges |
| D3 | `ResetAuthenticator.razor` (`<button class="btn btn-danger" type="submit">`) | Manglende komponent | Destruktiv handling uden `ConfirmDialog` eller `DangerZone`. Siden fungerer selv som bekræftelsestrin, så det er ikke nødvendigvis en fejl. `ConfirmDialog` kræver interaktiv rendermode (fokus-trap), og siden er statisk SSR. | Afklar, om bekræftelsessiden er tilstrækkelig. Ellers `ConfirmDialog` med `strong-confirmation` |

## Åbne punkter
* `OnSubmitAsync` tjekker ikke `IdentityResult` fra `SetTwoFactorEnabledAsync` og `ResetAuthenticatorKeyAsync`. Fejler et af kaldene, vises stadig succesbeskeden. Ikke verificeret, om det kan ske i praksis.
* `@using MyGardenPlanner2026.Core.Entities;` i `.razor` dublerer importen i `Components\_Imports.razor` (har desuden afsluttende semikolon). Ikke et designfund.
* Statuscookien indeholder en besked uden "Error"-præfiks og vises derfor som success (grøn). Det er tilsigtet jf. `StatusMessage`-konventionen.
* Siden er ikke omtalt i E2E-PageIndex.md afsnit 4.3, og der er ikke fundet E2E-dækning. Ikke verificeret mod testprojektet (springes over jf. scope).
* `Logging Event Ids.md`: også række 1015 (`EnableAuthenticator.razor`) kan have samme filnavnsfejl som 1014. Ikke verificeret.
* Konsekvens for admin-sider (kræver 2FA) efter nulstilling er ikke verificeret.