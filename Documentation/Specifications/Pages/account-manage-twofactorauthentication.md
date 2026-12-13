# Dokumentation: TwoFactorAuthentication

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/TwoFactorAuthentication` |
| Filer | `Components\Account\Pages\Manage\TwoFactorAuthentication.razor`, `Components\Account\Pages\Manage\TwoFactorAuthentication.razor.cs` |
| Layout | `ManageLayout` (`@layout` i `Manage\_Imports.razor`) |
| Render mode | Statisk SSR (`@attribute [ExcludeFromInteractiveRouting]` i `Account\Pages\_Imports.razor`; ingen `@rendermode`) |
| Adgang | `[Authorize]` (fra `Manage\_Imports.razor`), ingen policy eller rolle |

## Funktionalitet
Viser brugerens status for totrinsbekræftelse (2FA): advarsler ved få gendannelseskoder, knapper til at deaktivere 2FA, nulstille gendannelseskoder og konfigurere eller nulstille authenticator-app. Brugeren kan også glemme den husket browser (POST-formular). Hvis sporingssamtykke ikke er givet, vises en fejlbesked i stedet for indholdet. Titel: "Totrinsbekræftelse (2FA) – MyGardenPlanner". Sidens `h1` ligger i `ManageLayout`; siden har selv en `h3`.

## Primære filer
TwoFactorAuthentication.razor / TwoFactorAuthentication.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (ubrugt her; beskeden læses fra statuscookien) | Ingen (næste iteration) |
| `ManageLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration; ikke læst) |
| `PageTitle` (framework) | `ChildContent` | n/a |
| `AntiforgeryToken` (framework) | Ingen | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserAsync`, `GetAuthenticatorKeyAsync`, `GetTwoFactorEnabledAsync`, `CountRecoveryCodesAsync`, `GetUserId` (indirekte via `RedirectToInvalidUser`) |
| `SignInManager<ApplicationUser>` | Service (Identity) | `IsTwoFactorClientRememberedAsync`, `ForgetTwoFactorClientAsync` |
| `IdentityRedirectManager` | Service (intern, scoped) | `RedirectToInvalidUser`, `RedirectToCurrentPageWithStatus` |
| `AccountMessages` | Konstanter (intern) | `BrowserWasForgotten`, `UserNotLoaded` (indirekte) |
| `ApplicationUser` | Entitet | Brugerobjekt |
| `ITrackingConsentFeature` | Framework-feature (`HttpContext.Features`) | `CanTrack` |
| `HttpContext` | Cascading parameter | `User`, `Features` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `IdentityRedirectManager.RedirectToInvalidUser` | Intern | `userManager: UserManager<ApplicationUser>`, `context: HttpContext` |
| `IdentityRedirectManager.RedirectToCurrentPageWithStatus` | Intern | `message: string`, `context: HttpContext` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Manage/GenerateRecoveryCodes` | href (i advarsel) | `canTrack` og `is2faEnabled` og `recoveryCodesLeft == 0` | Ingen |
| `Account/Manage/GenerateRecoveryCodes` | href (i advarsel) | `canTrack` og `is2faEnabled` og `recoveryCodesLeft == 1` | Ingen |
| `Account/Manage/GenerateRecoveryCodes` | href (i advarsel) | `canTrack` og `is2faEnabled` og `recoveryCodesLeft` 2–3 | Ingen |
| `Account/Manage/Disable2fa` | href (`btn btn-primary`) | `canTrack` og `is2faEnabled` | Ingen |
| `Account/Manage/GenerateRecoveryCodes` | href (`btn btn-primary`, "Nulstil gendannelseskoder") | `canTrack` og `is2faEnabled` | Ingen |
| `Account/Manage/EnableAuthenticator` | href (`btn btn-primary`, "Tilføj authenticator-app") | `canTrack` og `!hasAuthenticator` | Ingen |
| `Account/Manage/EnableAuthenticator` | href (`btn btn-primary`, "Konfigurer authenticator-app") | `canTrack` og `hasAuthenticator` | Ingen |
| `Account/Manage/ResetAuthenticator` | href (`btn btn-primary`) | `canTrack` og `hasAuthenticator` | Ingen |
| `Account/InvalidUser` | NavigateTo (via `RedirectToInvalidUser`) | Brugeren kan ikke indlæses i `OnInitializedAsync` | Statuscookie `Identity.StatusMessage` ("Error: Brugeren med ID '…' kunne ikke indlæses.") |
| Samme side (`/Account/Manage/TwoFactorAuthentication`) | NavigateTo (via `RedirectToCurrentPageWithStatus`) | Efter POST af formularen `forget-browser` (kun når `isMachineRemembered`) | Statuscookie ("Denne browser er glemt. Næste gang du logger ind fra den, bliver du bedt om din 2FA-kode.") |

Alle `href` er relative uden foranstillet `/` og afhænger af `<base href="/" />` i `App.razor`. Links i `ManageLayout` dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Mangler (valgfrit): "glem browser" logges ikke, men søstersiderne logger tilsvarende handlinger (1014–1017). Ingen dublet i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: `TwoFactorAuthentication` (klasse), `OnInitializedAsync` (protected), `OnSubmitForgetBrowserAsync` (private)
* Udeladt (private): felterne `canTrack`, `hasAuthenticator`, `recoveryCodesLeft`, `is2faEnabled`, `isMachineRemembered` og `[CascadingParameter] HttpContext`. Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `TwoFactorAuthentication.razor` ca. l. 42 (`style="display: inline-block"`) | Hardkodning | Inline style på formularen til "Glem denne browser". Knapperne (formular + to links) står kun adskilt af whitespace, uden spacing-token. | Pak knapperne i `.btn-row` (`forms.css`, bruger `--mgp-space-sm`), og fjern inline style. |
| D2 | `TwoFactorAuthentication.razor` ca. l. 20, 27, 34, 65 (`alert alert-danger` / `alert alert-warning`) | Manglende komponent | Advarsler bruger Bootstraps `.alert` i stedet for `StatusMessage`-mønstret (`.status-message.status-danger/.status-warning`, scope `section`) fra Appendiks A. Bootstraps farver følger ikke MGP-tokens (`--mgp-danger`, `--mgp-accent`). | Brug `.status-message status-danger/status-warning status-section` med `.status-dot` og `.status-message-text`. Alternativt en genbrugelig sektionsvariant af `StatusMessage` (kun `Components\Account\Shared`-varianten findes i dag). |
| D3 | `TwoFactorAuthentication.razor` ca. l. 18-38 (tre næsten ens alert-blokke) | Dublet | Tre blokke med samme struktur (`strong` + `p` + link), kun tekst og niveau varierer. | Beregn niveau og tekst i code-behind (fx en lille property) og render én blok, evt. i den komponent fra D2. |
| D4 | `TwoFactorAuthentication.razor` ca. l. 44, 48-49, 55, 59-60 (`btn btn-primary`) | Manglende komponent | Alle handlinger er `btn-primary`, også destruktive ("Deaktivér 2FA", "Nulstil authenticator-app", "Nulstil gendannelseskoder"). Appendiks A har varianten `danger`, og `GenerateRecoveryCodes.razor` bruger `btn-danger` til samme handling. Rå `<a class="btn …">` bruges i stedet for `Button`. | Brug `btn-danger` til destruktive handlinger og `btn-secondary` til konfigurér. Evt. `Button`-komponenten (Appendiks A, ikke verificeret som implementeret). |
| D5 | `TwoFactorAuthentication.razor` ca. l. 65-68 (privatlivs-advarsel) | Hardkodning | Dansk tekst ligger direkte i markup, mens øvrige beskeder på kontosiderne ligger i `AccountMessages`. | Flyt teksten til `AccountMessages` (sammen med D2). |

## Åbne punkter
* Linjenumre i designfund er estimeret ud fra den leverede kildetekst og bør tjekkes i IDE'en.
* `ManageLayout` og `ManageNavMenu` er ikke læst. At layoutet er `ManageLayout` bygger på, at den dybeste `_Imports` vinder.
* `ITrackingConsentFeature` er kun tilgængelig, hvis cookie-politik-middleware er sat op (ikke verificeret i `Program.cs`). Uden den er `canTrack` altid `true`, og privatlivs-advarslen vises aldrig.
* E2E-PageIndex 4.3 siger "Uden 2FA: link 'Tilføj authenticator-app'". Koden styres af `hasAuthenticator`, ikke `is2faEnabled`. En bruger med nøgle, men uden aktiveret 2FA, får "Konfigurer" og "Nulstil authenticator-app". Teksten i E2E-PageIndex bør præciseres.
* Siden kaster ikke selv undtagelser. `HttpContext` er `default!` og giver `NullReferenceException`, hvis siden mod forventning renderes uden HTTP-kontekst.
* `BlazorDisableThrowNavigationException` er `true` i csproj, så `return` efter `RedirectToInvalidUser` er nødvendigt, fordi `NavigateTo` ikke afbryder metoden.
* Målsiderne `Disable2fa`, `GenerateRecoveryCodes`, `EnableAuthenticator` og `ResetAuthenticator` er ikke dokumenteret endnu (PageIndex: "Ikke startet" for tre af dem).