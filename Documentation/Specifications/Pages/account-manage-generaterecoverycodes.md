# Dokumentation: GenerateRecoveryCodes

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/GenerateRecoveryCodes` |
| Filer | `Components\Account\Pages\Manage\GenerateRecoveryCodes.razor`, `Components\Account\Pages\Manage\GenerateRecoveryCodes.razor.cs` |
| Layout | `ManageLayout` (`@layout` i `Manage\_Imports.razor`, overstyrer `PublicLayout` fra `Account\Pages\_Imports.razor`), som selv bruger `MainLayout` |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` via `Account\Pages\_Imports.razor`, ingen `@rendermode`) |
| Adgang | `[Authorize]` (via `Manage\_Imports.razor`, ingen policy eller rolle). Kræver desuden aktiveret 2FA (kontrolleres i koden) |

## Funktionalitet
Lader en indlogget bruger med 2FA generere 10 nye gendannelseskoder. Siden viser først en advarsel og en knap. Ved POST (`generate-recovery-codes`) vises de nye koder med `ShowRecoveryCodes` og statusbeskeden "Du har genereret nye gendannelseskoder." Titel: "Generér gendannelseskoder til 2FA – MyGardenPlanner". Sidens `h1` ligger i `ManageLayout`.

## Primære filer
GenerateRecoveryCodes.razor / GenerateRecoveryCodes.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `ShowRecoveryCodes` (`Components\Account\Shared`) | `RecoveryCodes: string[]` (standard `[]`), `StatusMessage: string?` | Ingen (næste iteration) |
| `StatusMessage` (`Components\Account\Shared`, indirekte via `ShowRecoveryCodes`) | `Message: string?` | Ingen (næste iteration) |
| `ManageLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PageTitle`, `AntiforgeryToken` (framework) | n/a | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserAsync(ClaimsPrincipal)`, `GetTwoFactorEnabledAsync(user)`, `GetUserIdAsync(user)`, `GenerateNewTwoFactorRecoveryCodesAsync(user, 10)` |
| `IdentityRedirectManager` | Service (intern) | `RedirectToInvalidUser(userManager, HttpContext)` |
| `AccountMessages` | Kontrakt (konstanter) | `NewRecoveryCodesGenerated`, `UserNotLoaded(string?)` (indirekte via `RedirectToInvalidUser`) |
| `ILogger<GenerateRecoveryCodes>` | Service (framework) | `RecoveryCodesGenerated` (EventId 1017) |
| `ApplicationUser` | Entitet (Core) | Bruges som typeparameter |
| `HttpContext` | `[CascadingParameter]` | `User` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `RecoveryCodesGenerated` (`[LoggerMessage]`, kildegenereret) | Intern | `logger: ILogger`, `UserId: string` |
| `IdentityRedirectManager.RedirectToInvalidUser` | Ekstern | `userManager: UserManager<ApplicationUser>`, `context: HttpContext` |
| `AccountMessages.NewRecoveryCodesGenerated` | Ekstern | Konstant (`string`) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Manage/ResetAuthenticator` | href (relativ, uden foranstillet `/`) | Kun før generering (`recoveryCodes` er null) | Ingen |
| `Account/InvalidUser` | NavigateTo (via `IdentityRedirectManager.RedirectToInvalidUser`) | Brugeren kan ikke indlæses (`OnInitializedAsync`, `OnSubmitAsync`) | Statuscookie `Identity.StatusMessage` med "Error: Brugeren med ID '…' kunne ikke indlæses." |

Formularen `generate-recovery-codes` POST'er til siden selv (med `AntiforgeryToken`) og er ikke et link. Links i `ManageLayout`/`ManageNavMenu` hører til layoutet.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1017 | `RecoveryCodesGenerated` | Information | Findes. Logging Event Ids.md angiver filen som `GenerateRecoveryCodes.razor`, men metoden ligger i `.razor.cs` |
| 1213 | `TwoFactorNotEnabled` | Warning | Mangler (foreslået): vejen, der i dag kun kaster `InvalidOperationException` |
| 1214 | `UserNotLoaded` | Warning | Mangler (foreslået, samme mønster som 1205 på Email.razor.cs) |

## XML-dokumentation
* Opdaterede medlemmer: `GenerateRecoveryCodes` (klasse), `OnInitializedAsync`, `OnSubmitAsync`
* Udeladt (internal/protected/private): `HttpContext` (private `[CascadingParameter]`), `message`, `user`, `recoveryCodes` (private felter), `RecoveryCodesGenerated`, `TwoFactorNotEnabled` og `UserNotLoaded` (private kildegenererede logmetoder). Siden har ingen public properties, `[Parameter]` eller `EventCallback`.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `GenerateRecoveryCodes.razor` l. 19-31 (`<div class="alert alert-warning" role="alert">`) | Dublet | Advarslen bruger Bootstraps `.alert`, som ikke er en del af designsystemet. `ShowRecoveryCodes.razor` viser den samme type advarsel som `.status-message.status-warning.status-section` med `.status-dot` og `.status-message-text`. Samme tekstindhold og samme intention, to forskellige udtryk. | Brug `status-message status-warning status-section` (med `status-dot` og `status-message-text`) som i `ShowRecoveryCodes`. |
| D2 | `GenerateRecoveryCodes.razor` l. 21 (`<span class="glyphicon glyphicon-warning-sign">`) | Hardkodning | `glyphicon` er en Bootstrap 3-klasse. `App.razor` indlæser Bootstrap 5.3.8 og Bootstrap Icons, så spanet renderes tomt. | Fjern spanet (`status-dot` fra D1 erstatter ikonet) eller brug `bi bi-exclamation-triangle` med `aria-hidden="true"`. |
| D3 | `GenerateRecoveryCodes.razor` l. 32-37 (`<div>` omkring formular og knap) | Manglende komponent | Knappen står i en klasseløs `<div>`. `forms.css` har `.form-actions` (flex, gap, mobil: fuld bredde for `.btn`). | `<div class="form-actions">` (eller `.btn-row`). |

## Åbne punkter
* `OnInitializedAsync` kaster `InvalidOperationException` (engelsk tekst) uden log, hvis brugeren mangler 2FA. Det giver en 500 ved direkte URL. Manage-siderne har kun `[Authorize]`, ikke `MfaRequirement`. Tilsigtet adfærd er ikke afklaret.
* Antagelse (fra Identitys kildekode, ikke verificeret mod kørende app): `GenerateNewTwoFactorRecoveryCodesAsync` returnerer `null`, hvis den interne `UpdateAsync` fejler. `OnSubmitAsync` sætter så `message`, men `recoveryCodes` er `null`, og siden viser formularen igen uden fejlbesked.
* Siden redirecter ikke efter POST. Genindlæsning (F5) i browseren kan gensende formularen og generere nye koder, hvilket gør de viste koder ugyldige.
* Ingen step-up/re-auth før generering, selvom handlingen ugyldiggør de gamle koder. Admin-siderne bruger `StepUpGuard`. Tilsigtet adfærd er ikke afklaret.
* Knappen `btn-danger` udfører en destruktiv handling uden `ConfirmDialog`. Siden er statisk SSR, så en interaktiv dialog kan ikke bruges direkte.
* Siden er ikke indekseret i E2E-PageIndex og dækkes ikke af E2E. bUnit-dækning er ikke verificeret.
* Hvilke sider der linker hertil (forventet `TwoFactorAuthentication`) er ikke verificeret.
* `Documentation-PageIndex.md` har filnavnet `Account-Manage-GenerateRecoveryCodes.md`. Løsningen bruger små bogstaver (`account-manage-…`).