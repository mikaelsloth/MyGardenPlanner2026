# Dokumentation: EnableAuthenticator

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/EnableAuthenticator` |
| Filer | `Components\Account\Pages\Manage\EnableAuthenticator.razor`, `Components\Account\Pages\Manage\EnableAuthenticator.razor.cs` |
| Layout | `ManageLayout` (`@layout` i `Manage\_Imports.razor`; den nærmeste `_Imports` gælder, så `PublicLayout` fra `Pages\_Imports.razor` tilsidesættes) |
| Render mode | Statisk SSR (ingen `@rendermode` på siden, `Routes` eller `App.razor`; desuden `[ExcludeFromInteractiveRouting]` via `Pages\_Imports.razor`) |
| Adgang | `[Authorize]` uden policy eller rolle (via `Manage\_Imports.razor`). Anonyme sendes til login via `Routes.razor`. |

## Funktionalitet
Opsætter en authenticator-app til totrinsbekræftelse (2FA): viser den delte nøgle, verificerer en indtastet bekræftelseskode og aktiverer 2FA.
Har brugeren ingen gendannelseskoder, genereres 10 og vises på samme URL via `ShowRecoveryCodes`. Ellers redirectes til `TwoFactorAuthentication` med statusbesked. QR-kode er ikke aktiveret.

## Primære filer
EnableAuthenticator.razor / EnableAuthenticator.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `ShowRecoveryCodes` (`Components\Account\Shared`) | `RecoveryCodes: string[]`, `StatusMessage: string?` | Ingen (næste iteration) |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (plus privat kaskaderende `HttpContext`) | Ingen (næste iteration) |
| `ManageLayout` (via `@layout`) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |
| `EditForm` (framework) | `Model: object` (`Input`), `FormName: string` (`"send-code"`), `OnValidSubmit: EventCallback<EditContext>` (`OnValidSubmitAsync`), attribut `method="post"` | n/a |
| `DataAnnotationsValidator` (framework) | Ingen | n/a |
| `InputText` (framework) | `@bind-Value: string` (`Input.Code`), attributterne `id`, `class`, `autocomplete`, `placeholder` | n/a |
| `ValidationMessage` (framework) | `For: Expression<Func<string>>` (`() => Input.Code`), attributten `class` | n/a |
| `ValidationSummary` (framework) | Attributterne `class`, `role` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserAsync`, `VerifyTwoFactorTokenAsync`, `Options.Tokens.AuthenticatorTokenProvider`, `SetTwoFactorEnabledAsync`, `GetUserIdAsync`, `CountRecoveryCodesAsync`, `GenerateNewTwoFactorRecoveryCodesAsync` (10 koder), `GetAuthenticatorKeyAsync`, `ResetAuthenticatorKeyAsync`, `GetEmailAsync`; `GetUserId` indirekte via `RedirectToInvalidUser` |
| `UrlEncoder` | Service (framework) | `Encode(string)` |
| `IdentityRedirectManager` | Service (internal sealed) | `RedirectToInvalidUser`, `RedirectToWithStatus` |
| `ILogger<EnableAuthenticator>` | Service (framework) | Via source-genereret `TwoFactorEnabled` (EventId 1015) |
| `AccountMessages` | Konstanter (internal static) | `InvalidVerificationCode`, `AuthenticatorVerified`, `FieldRequired`, `FieldLengthBetween` |
| `ApplicationUser` | Entitet (`Core.Entities`) | Bruges som type; ingen felter læses direkte |
| `InputModel` | DTO (privat, sealed) | `Code: string` |
| `HttpContext` | Kaskaderende parameter (framework) | `User` (til `GetUserAsync`); cookies via `IdentityRedirectManager` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `LoadSharedKeyAndQrCodeUriAsync` | Intern (private, `ValueTask`) | `user: ApplicationUser` |
| `FormatKey` | Intern (private static) | `unformattedKey: string` |
| `GenerateQrCodeUri` | Intern (private) | `email: string`, `unformattedKey: string` |
| `AuthenticatorUriFormat` | Intern (private static readonly `CompositeFormat`) | n/a (skabelon: `otpauth://totp/{issuer}:{email}?secret={key}&issuer={issuer}&digits=6`) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Manage/TwoFactorAuthentication` | NavigateTo (via `IdentityRedirectManager.RedirectToWithStatus`) | Gyldig kode og brugeren har allerede gendannelseskoder (`CountRecoveryCodesAsync` ≠ 0) | Statusbesked "Din authenticator-app er bekræftet." i cookie `Identity.StatusMessage` |
| `Account/InvalidUser` | NavigateTo (via `RedirectToInvalidUser`) | `GetUserAsync` returnerer null (i `OnInitializedAsync` og `OnValidSubmitAsync`) | Statusbesked "Error: Brugeren med ID '…' kunne ikke indlæses." i cookie |
| `https://go.microsoft.com/fwlink/?Linkid=825072` | href | Kun opsætningsvisning (`recoveryCodes` er null) | Ingen |
| `https://go.microsoft.com/fwlink/?Linkid=825073` | href | Kun opsætningsvisning | Ingen |
| `https://play.google.com/store/apps/details?id=com.google.android.apps.authenticator2&hl=da` | href | Kun opsætningsvisning | `id`, `hl=da` |
| `https://itunes.apple.com/us/app/google-authenticator/id388497605?mt=8` | href | Kun opsætningsvisning | `mt=8` |
| `https://go.microsoft.com/fwlink/?Linkid=852423` | href | Kun opsætningsvisning | Ingen |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1015 | `TwoFactorEnabled` | Information | Findes. Indekset angiver filen som `EnableAuthenticator.razor`, men metoden ligger i `.razor.cs`. |
| (forslag 1194) | `InvalidVerificationCodeEntered` | Warning | Mangler (forkert bekræftelseskode logges ikke) |
| (forslag 1195) | `InitialRecoveryCodesGenerated` | Information | Mangler (førstegangsgenerering af 10 koder logges ikke; 1017 gælder `GenerateRecoveryCodes.razor`) |

## XML-dokumentation
* Opdaterede medlemmer: `EnableAuthenticator` (klasse), `OnInitializedAsync` (protected), `OnValidSubmitAsync`, `LoadSharedKeyAndQrCodeUriAsync`, `FormatKey`, `GenerateQrCodeUri`, `InputModel` (klasse) og `InputModel.Code`.
* Udeladt (internal/protected/private): felterne `message`, `user`, `sharedKey`, `authenticatorUri`, `recoveryCodes` og `AuthenticatorUriFormat`, samt `HttpContext`, `Input` og `TwoFactorEnabled`. De er private data eller infrastruktur uden egen logik.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `EnableAuthenticator.razor` l. 37 (`alert alert-info`) | Manglende komponent | Bootstrap-alert i stedet for projektets status-mønster. Farverne kommer fra Bootstrap, ikke fra tokens. `ShowRecoveryCodes.razor` bruger allerede `.status-message`-markup. | `<div class="status-message status-info status-section" role="status">` med `.status-dot` og `.status-message-text` (`.status-info` findes i `feedback.css`). Eller fjern boksen, se Åbne punkter. |
| D2 | `EnableAuthenticator.razor` l. 50-54 (`form-floating mb-3`, `control-label form-label`) | Manglende komponent | Bootstrap floating-label i stedet for 3-lags feltstrukturen (`.field`, `.field-label`, `.help`, `.field-message` i `forms.css` / `FormField` i Appendiks A). `mb-3` er hardkodet spacing uden token. | `.field` + `.field-label` + `.form-control`. Brug `FormField`, hvis komponenten findes (ikke verificeret). Fjern `mb-3`. |
| D3 | `EnableAuthenticator.razor` l. 53 og 56 (`class="text-danger"`) | Hardkodning | Bootstraps `.text-danger` giver Bootstraps røde farve, ikke `--mgp-danger`. Klassen er ikke overstyret i `bootstrap-overrides.css`. Dublet af `.field-message` (token-baseret). | `.field-message` (+ `.field-error` på feltet) til `ValidationMessage`. `ValidationSummary` i `.status-message.status-danger.status-form`. |
| D4 | `EnableAuthenticator.razor` l. 55 (`w-100 btn btn-lg btn-primary`) | Manglende komponent | Bootstrap-utility `w-100` i stedet for projektets knaprække-mønster. | `<div class="form-actions">` med `class="btn btn-primary btn-mobile-full"` (`forms.css`). |
| D5 | `EnableAuthenticator.razor` l. 46-47 (`row`, `col-xl-6`) | Hardkodning | Bootstrap-grid med breakpoint 1200 px passer ikke til projektets breakpoints (640/940 px) og er ikke token-styret. | `.form` (`forms.css`) med en smal containerklasse. Ingen eksisterende klasse til smal formularkolonne fundet. |
| D6 | `EnableAuthenticator.razor` l. 36 (`<kbd>`) | Hardkodning | Bootstraps standard-`kbd`-stil (hardkodede farver) uden tokens. Projektet bruger `.mono` til kode (`ShowRecoveryCodes`). | `class="mono"` eller dedikeret klasse med `--mgp-surface-muted`, `--mgp-border`, `--mgp-font-mono`. Behold `<kbd>`-elementet: E2E-hjælperen `TwoFactorSetup.ReadSharedKeyAsync` læser det. |

## Åbne punkter
* QR-kode er ikke aktiveret (bekræftet af ejer): `<div data-url="@authenticatorUri">` (l. 39) er tom og usynlig. `App.razor` indlæser `qrcode.min.js`, men intet script kobler den til denne side. `cards.css` har `.invitation-qr-canvas`, så biblioteket bruges formentlig til invitationer (ikke verificeret).
* Teksten "Scan QR-koden…" (l. 36) og linket "aktiverer generering af QR-koder" (l. 37) er misvisende, så længe QR ikke vises. Det er kun rapport, og intet er ændret.
* `<ol class="list">` (l. 24) og det tomme `<div></div>` (l. 38) ser ud som rester fra skabelonen. Klassen `.list` findes ikke i de læste CSS-filer, og Bootstrap har ingen `.list`.
* GET-sideeffekt: `LoadSharedKeyAndQrCodeUriAsync` kalder `ResetAuthenticatorKeyAsync` ved første sidevisning, hvis brugeren ingen nøgle har. Det er idempotent efter første kald.
* Returværdien fra `SetTwoFactorEnabledAsync` (`IdentityResult`) ignoreres. Returnerer `GenerateNewTwoFactorRecoveryCodesAsync` null, forbliver `recoveryCodes` null, og siden vises igen med besked "Din authenticator-app er bekræftet.".
* Forkert bekræftelseskode registreres ikke i `ReAuthFailureTracker` (det gør `LoginWith2fa`). Afklar, om det er tilsigtet.
* Issuer i otpauth-URI'en er "Microsoft.AspNetCore.Identity.UI" (se Backlog B1 i E2E-PageIndex).
* E2E-PageIndex afsnit 2.2 skriver, at `TwoFactorSetup.VerifyAsync` klikker "Verify". Siden har knappen "Bekræft". Teksten er formentlig forældet (ikke verificeret mod testkoden).
* E2E-dækning: B3 (`TofaktorTests`). Titel, `<kbd>`-format, fejltekst og gendannelseskoder i E2E-PageIndex afsnit 4.3 stemmer med koden.
* Implicitte exceptions i XML-doc bygger på kendt Identity-adfærd og er ikke verificeret mod frameworkets kildekode.
* `ManageLayout` er ikke læst og dokumenteres i næste iteration.