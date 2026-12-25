# Dokumentation: StatusMessage

| Felt | Værdi |
| ---- | ---- |
| Bruges af | **Account:** ConfirmEmail, ConfirmEmailChange, ExternalLogin, InvalidUser, Login, LoginWith2fa, LoginWithRecoveryCode, Register, ResendEmailConfirmation, ResetPassword<br>**Account/Manage:** ChangePassword, DeletePersonalData, Disable2fa, Email, EnableAuthenticator, ExternalLogins, Index, Passkeys, PersonalData, ResetAuthenticator, SetPassword, TwoFactorAuthentication<br>**Komponent:** ShowRecoveryCodes |
| Filer | `Components\Account\Shared\StatusMessage.razor` |
| Namespace | `MyGardenPlanner2026.Components.Account.Shared` |
| Render mode | Arvet. Kræver statisk SSR, da komponenten bruger `HttpContext` |
| Adgang | Arves fra forælder |

## Funktionalitet
Viser en statusbesked (success eller danger) fra parameteren `Message` eller fra status-cookien `Identity.StatusMessage`. Cookien slettes, når den er læst.

## Primære filer
`StatusMessage.razor` / `StatusMessage.razor.cs`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| StatusMessage | Ingen |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `[Parameter]` | `Message`, `string?`, `null`, nej. Beskeden, der vises. Har forrang for cookien. |
| `[CascadingParameter]` (private) | `HttpContext`, `HttpContext`, `default!`, nej. Bruges til at læse og slette status-cookien. |

Sådan bruges `Message`:

* **Med `Message`:** ConfirmEmail, ConfirmEmailChange, ExternalLogin, Login, LoginWith2fa, LoginWithRecoveryCode, Register, ResendEmailConfirmation, ResetPassword, ChangePassword, DeletePersonalData, Email, EnableAuthenticator, SetPassword, ShowRecoveryCodes.
* **Kun cookie:** InvalidUser, Disable2fa, ExternalLogins, Index, Passkeys, PersonalData, ResetAuthenticator, TwoFactorAuthentication.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | - |

## Tilstande

| Tilstande | Betingelse og visning |
| ---- | ---- |
| Skjult | Den viste besked er `null` eller tom. Intet renderes. |
| success | Beskeden starter ikke med `Error`. `status-success`, `role="status"`, `aria-live="polite"`. |
| danger | Beskeden starter med `Error`. `status-danger`, `role="alert"`. |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | - | - |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `IdentityRedirectManager.StatusCookieName` | Ekstern (konstant) | - |
| `IRequestCookieCollection` (indekser) | Ekstern (ASP.NET Core) | key: `string` |
| `IResponseCookies.Delete` | Ekstern (ASP.NET Core) | key: `string` |

Cookien skrives af `IdentityRedirectManager.RedirectToWithStatus` med `SameSite=Strict`, `HttpOnly`, `IsEssential` og `MaxAge` på 5 sekunder.

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | - | - | - |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Ingen logging. Komponenten viser kun beskeder. | - | - |

## XML-dokumentation
* Opdaterede medlemmer: `StatusMessage` (klasse), `Message`, `StatusVariant`, `OnInitialized`
* Udeladt (internal/protected/private): `messageFromCookie`, `HttpContext`, `DisplayMessage` (private, ikke bestilt; adfærden er beskrevet på klassen)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| SM-01 | `StatusMessage.razor`, linje 3-17 | Dublet | De to grene har næsten ens markup. Kun klasse, `role` og `aria-live` er forskellige. | Ét `<div>` med beregnet klasse, `role` og `aria-live`. |
| SM-02 | `feedback.css`, linje 42-43 (`.status-dot`) | Hardkodning | `width` og `height` er `0.75rem`. | `var(--mgp-space-sm)` eller et komponent-token `--mgp-status-dot-size`. |
| SM-03 | `feedback.css`, linje 45 (`.status-dot`) | Hardkodning | `margin-top: 0.35rem` uden token. | Komponent-token `--mgp-status-dot-offset`. |
| SM-04 | `feedback.css`, linje 26 (`.status-message-text`) | Hardkodning | `gap: 0.125rem` uden token. | `var(--mgp-space-2xs)` (ændrer 2px til 4px) eller et nyt token. |
| SM-05 | `StatusMessage.razor.cs`, `StatusVariant` | Afvigelse (Appendiks A) | Kun `success` og `danger`. `info`, `warning`, `processing` og `restricted` mangler, selv om CSS-klasserne findes. | `[Parameter]` med en variant-enum. Kræver samtidig afklaring af `Error`-præfikset. |
| SM-06 | `StatusMessage.razor`, linje 5 og 12 | Afvigelse (Appendiks A) | Scope er altid `status-page`. `section`, `object` og `form` kan ikke vælges. | `[Parameter]` for scope med `page` som default. |
| SM-07 | `Components\Account\Shared\` | Afvigelse (Appendiks A) | Ordbogen placerer `StatusMessage` blandt Feedback-komponenterne. Den ligger under Account og er bundet til status-cookien. | Delt visningskomponent i Feedback og en tynd Account-wrapper til cookien. |

## Åbne punkter
* En tom streng i `Message` (`""`) skjuler komponenten, og en eventuel cookiebesked går tabt. Bekræft, at det er ønsket.
* Cookien slettes også, når `Message` har forrang. Cookiebeskeden bliver så aldrig vist.
* `StartsWith("Error")` er kulturafhængig. Overvej `StringComparison.Ordinal` (kodeændring, uden for scope).
* `Error`-præfikset skal forblive engelsk, så længe det styrer varianten.
* Interaktiv rendering giver `NullReferenceException`, da `HttpContext` er `null`.
* Skabelonen har ingen kategori for afvigelser fra Appendiks A. SM-05 til SM-07 bruger derfor "Afvigelse (Appendiks A)".
