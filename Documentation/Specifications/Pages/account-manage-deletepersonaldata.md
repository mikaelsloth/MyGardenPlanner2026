# Dokumentation: DeletePersonalData

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/DeletePersonalData` |
| Filer | `Components\Account\Pages\Manage\DeletePersonalData.razor`, `Components\Account\Pages\Manage\DeletePersonalData.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Account.Shared.ManageLayout` (via `Manage\_Imports.razor`; overstyrer `PublicLayout` fra `Pages\_Imports.razor`). `ManageLayout` bruger selv `MainLayout`. |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` via `Pages\_Imports.razor`; hverken `Routes`, `HeadOutlet` eller siden har `@rendermode`) |
| Adgang | `[Authorize]` (via `Manage\_Imports.razor`, ingen policy eller rolle). Anonym: `RedirectToLogin`. |

## Funktionalitet
Lader en logget ind bruger slette sin konto og sine personlige data: først en backup-sektion (gendannelseskode og download), derefter et valg pr. have, hvor brugeren er eneste ejer og haven deles (overdrag ejerskab eller slet for alle), og til sidst sletning efter adgangskodebekræftelse. Ved succes slettes data og Identity-bruger, brugeren logges ud og sendes til forsiden.
Siden har to POST-formularer: backup-formularen (almindelig HTML-form til endpointet `DownloadAccountBackup`) og sletteformularen (`EditForm`, `FormName="delete-user"`). Titel: "Slet personlige data – MyGardenPlanner". Sidens `h1` ligger i `ManageLayout`; siden har selv en `h3`.

## Primære filer
DeletePersonalData.razor / DeletePersonalData.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` | Ingen (næste iteration) |
| `CopyButton` (`Components\Account\Shared`) | `TargetId: string` (`[EditorRequired]`), `Text: string` (standard "Kopiér"; her "Kopiér kode"), `CopiedText: string` (standard "Kopieret"), `FailedText: string` (standard "Kunne ikke kopiere") | Ingen (næste iteration) |
| `ManageLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `ManageNavMenu`, `MainLayout` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| Framework: `PageTitle`, `EditForm` (`Model`, `FormName`, `OnValidSubmit`, `method`, `id`), `DataAnnotationsValidator`, `ValidationSummary`, `ValidationMessage` (`For`), `InputSelect`, `InputText`, `AntiforgeryToken` | n/a | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IAccountDeletionService` (impl. `AccountDeletionService`, Infrastructure) | Kontrakt | `GetBlockingGardensAsync(userId, ct)` (via `LoadBlockingGardensAsync`), `DeleteUserDataAsync(userId, email, resolutions, ct)` (overload med valg) |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserAsync`, `HasPasswordAsync`, `CheckPasswordAsync`, `GetUserIdAsync`, `GetEmailAsync`, `FindByIdAsync`, `DeleteAsync`, `GetUserId` (via `RedirectToInvalidUser`) |
| `SignInManager<ApplicationUser>` | Service (Identity) | `SignOutAsync` |
| `IdentityRedirectManager` (`internal sealed`) | Service | `RedirectToInvalidUser`, `RedirectTo(uri)` |
| `IOptionsMonitor<GardenRestoreOptions>` (`Core\Contracts\Account`, sektion `GardenRestore`) | Options | `CurrentValue.RetentionDays` (standard 30, gyldigt 1-365; vises som `RestoreDays`). `SweepIntervalMinutes` bruges ikke af siden. |
| `ILogger<DeletePersonalData>` | Logger | `UserSelfDeleted` (1019), `UserDeleteFailed` (1083) |
| `BlockingGardenDto` | DTO | `GardenId`, `Name`, `Candidates` |
| `GardenTransferCandidateDto` | DTO | `UserId`, `Layer`, `Category` |
| `AccountDeletionResult` | DTO | `IsBlocked`, `BlockingGardenNames` |
| `GardenOwnershipResolution` | DTO | `TransferTo(newOwnerUserId)`, `DeleteForAll()` |
| `AccountMessages` (`internal static`) | Konstanter | `IncorrectPasswords`, `AccountDeletionBlocked(names)`, `AccountNotDeleted`, `GardenChoiceMissing(name)`, `GardenDeleteNameMismatch(name)` |
| `ApplicationUser` | Entitet | Kun som type |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `BackupRecoveryCode.TryNormalize` | Ekstern (Core) | `input: string?`, `normalized: out string?` |
| `BackupRecoveryCode.Generate` | Ekstern (Core) | Ingen |
| `GardenAccessLevelExtensions.ToDisplayName` (`Core\Entities\Common`) | Ekstern | `this level: GardenAccessLevel`. Giver "Have Arkitekt", "Bed Designer" eller "Planlægger". Ukendt værdi giver enum-navnet. |
| `AccessCategoryExtensions.ToDisplayName` (`Core\Entities\Common`) | Ekstern | `this category: AccessCategory`. Giver "Administrator", "Redaktør", "Læser+" eller "Læser". Ukendt værdi giver enum-navnet. |
| `LoadBlockingGardensAsync` | Intern | Ingen |
| `CandidateLabel` | Intern | `candidate: GardenTransferCandidateDto` |
| `TryBuildResolutions` | Intern | `resolutions: out Dictionary<Guid, GardenOwnershipResolution>` |
| `TransferPrefix` (`"transfer:"`), `DeleteChoice` (`"delete"`) | Intern (`private const`) | Ingen |
| `CopyButton.razor.js` (eventdelegering på `[data-copy-target]`) | Ekstern (egen komponent) | `data-copy-target`, `data-copied-text`, `data-failed-text` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Manage/DownloadAccountBackup` | Formular-action (`<form method="post">`, ingen `href`) | Altid synlig | Skjult felt `recoveryCode`; antiforgery-token. Afkrydsningsfeltet `#backup-code-saved` (`required`) har intet `name` og valideres kun i browseren. |
| Siden selv (`/Account/Manage/DeletePersonalData`) | Formular-post (`EditForm`, ingen action) | Altid | `Input.BackupRecoveryCode`, `Input.Password`, `Input.Gardens[n].GardenId/Choice/ConfirmName` |
| `Account/InvalidUser` (med statuscookie) | NavigateTo (`RedirectManager.RedirectToInvalidUser`) | Brugeren kan ikke indlæses (`OnInitializedAsync` og `OnValidSubmitAsync`) | Statusbesked `AccountMessages.UserNotLoaded` i cookie |
| `` (forsiden `/`) | NavigateTo (`RedirectManager.RedirectTo("")`) | Efter vellykket sletning og logud | Ingen |

Ingen `href` eller `NavLink` i selve siden. Links i `ManageLayout` og `ManageNavMenu` hører til layoutet.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1019 | `UserSelfDeleted` | Information | Findes. Logging Event Ids.md angiver filen som `.razor`; skal være `.razor.cs`. |
| 1083 | `UserDeleteFailed` | Warning | Findes |
| 1081, 1082, 1160–1162, 1169, 1175, 1176 | `AccountDeletionService` (kaldes fra siden) | Se servicen | Findes. Spærret/blokeret sletning logges allerede som 1082, så siden logger det ikke igen. |
| 1207 | `IncorrectPasswordEntered` (forkert adgangskode ved sletning) | Warning | Mangler (forslag, PR 2) |
| 1208 | `GardenChoiceRejected` (manglende valg eller navnebekræftelse passer ikke) | Information | Mangler (forslag, PR 2) |

## XML-dokumentation
* Opdaterede medlemmer: `DeletePersonalData` (klasse), `OnInitializedAsync` (protected), `OnValidSubmitAsync`, `LoadBlockingGardensAsync`, `CandidateLabel`, `TryBuildResolutions`, `InputModel` (+ `Password`, `BackupRecoveryCode`, `Gardens`), `GardenChoiceInput` (+ `GardenId`, `Choice`, `ConfirmName`)
* Udeladt (private): felterne `candidateEmails`, `message`, `user`, `requirePassword`, `blockingGardens`; konstanterne `TransferPrefix`, `DeleteChoice`; egenskaberne `HttpContext`, `Input`, `RestoreDays`; LoggerMessage-metoderne `UserSelfDeleted` og `UserDeleteFailed`. Kun de private medlemmer, du bad om, er medtaget.
* `CandidateLabel`: ingen exceptions dokumenteret (`ToDisplayName` kaster ikke; ukendt enum-værdi giver enum-navnet).

## Designfund
Linjenumre er talt i den uploadede `DeletePersonalData.razor` (inkl. tomme linjer).

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `DeletePersonalData.razor` l. 22-29 (`alert alert-warning`) | Manglende komponent | Advarselsboksen er Bootstraps `.alert-warning` med Bootstrap-farver, ikke projektets tokens. Appendiks A har `StatusMessage` med variant `warning`. Account-`StatusMessage` understøtter kun danger og success. | Brug `status-message status-warning status-section` (feedback.css) eller udvid Account-`StatusMessage` med en warning-variant. Klassen har i dag kun prik-farve; baggrund kan hentes fra `--mgp-warning-bg`. |
| D2 | l. 31 (`mb-4`), l. 33/38/42/49 (`mb-2`), l. 75 (`mb-4`), l. 79 (`mb-2`), l. 91 (`mb-1`), l. 104 (`mb-3`) | Hardkodning | Afstand sættes med Bootstrap-utilities i stedet for spacing-tokens. Kortet har `stack-xs` (grid-gap), og afsnittene har egen `margin-bottom` fra `reset.css` plus `mb-2`, så afstanden lægges dobbelt. | Pak sektionerne i `stack-lg` (layout-shell.css) og fjern `mb-*`. Tilføj en token-baseret regel, fx `.stack-xs > p { margin-bottom: 0 }`. |
| D3 | l. 42 (`d-flex flex-wrap align-items-center gap-2`) | Dublet | Samme layout som `.btn-row` (forms.css: flex, wrap, center, `--mgp-space-sm`). `gap-2` er hardcodet 0,5 rem. | Brug `btn-row`. |
| D4 | l. 43 (`fs-5`) | Hardkodning | Bootstraps responsive `fs-5` (`!important`) i stedet for `--font-size-lg`. Kolliderer med den globale `code`-regel (`font-size: 0.92em`). | Dedikeret klasse, fx `.recovery-code` (`font-family: var(--mgp-font-mono)`, `font-size: var(--font-size-lg)`). |
| D5 | l. 49-52 (`form-check mb-2`) | Dublet | Afkrydsningsrække med Bootstrap-klasser, mens `.check-row` (forms.css) findes. | Brug `check-row`. |
| D6 | l. 60 (`ValidationSummary class="text-danger"`), l. 107 (`ValidationMessage class="text-danger"`) | Hardkodning | `text-danger` er Bootstraps røde (#dc3545), ikke `--mgp-danger` (#9F3A38). `.text-primary` er overstyret i bootstrap-overrides.css, men `.text-danger` er det ikke. | `field-message` (forms.css, bruger `--mgp-danger`). |
| D7 | l. 32 (`h4 class="h5"`), l. 75-76 (`fieldset mb-4`, `legend class="h6"`) | Manglende komponent | `.h5` og `.h6` er Bootstrap-størrelser (`reset.css` definerer kun `h1-h3`). Havevalget pr. have er et afgrænset panel, som `FormSection` dækker. | `FormSection` (`.form-section`, `.form-section-header`) pr. have, og token-baserede overskriftsklasser. |
| D8 | l. 79-97, 104-108 (`form-floating`, `form-control`, `form-select`, `form-text`) | Manglende komponent | Felterne bruger Bootstrap-floating labels i stedet for 3-lags `FormField` (`.field`, `.field-label`, `.help`, `.field-message`). `.form-text` (l. 95) dubleres af `.help`, som også reserverer højde. `.form-control`-overstyringen i bootstrap-overrides.css sætter padding og min-height. Om det kolliderer med floating labels er ikke verificeret visuelt. | `FormField` og `.help`. |
| D9 | l. 110 (`w-100 btn btn-lg btn-danger`) | Hardkodning | `w-100` er en Bootstrap-utility. Designsystemet har `.btn-mobile-full` (mobil) og `.form-actions`. | `form-actions` og `btn-mobile-full`, hvis fuld bredde kun ønskes på mobil. |
| D10 | l. 31-111 (hele sletningen) | Manglende komponent | Destruktiv, uigenkaldelig handling uden `DangerZone` (`.danger-zone`, dialogs-drawers.css; Appendiks A B.7) og uden `ConfirmDialog` med `strong-confirmation` (Appendiks A E.1). Navnebekræftelse ved "slet for alle" er bygget manuelt. Om `ConfirmDialog` kan bruges i statisk SSR er ikke verificeret (komponenten bruger fokus-trap via JS). | Indpak sletteformularen i `DangerZone`. Vurdér `ConfirmDialog`, hvis siden bliver interaktiv. |

## Åbne punkter
* `RetentionDays` valideres ikke på siden (intervallet 1-365 er kun angivet i kommentaren i `GardenRestoreOptions`). Siden viser værdien, som den er.
* `@using MyGardenPlanner2026.Infrastructure.Services.Account;` (l. 7) ser ubrugt ud: siden bruger kun typer fra Core (`GardenRestoreOptions`, `IAccountDeletionService`) og `IdentityRedirectManager`. Ikke verificeret ved build. Hvis den kan fjernes, har siden ingen reference til Infrastructure. Linje 5-7 har desuden afsluttende `;`, og `MyGardenPlanner2026.Core.Entities` er allerede importeret i `Components\_Imports.razor`.
* Forkert adgangskode registreres ikke i `ReAuthFailureTracker` (modsat Login, LoginWith2fa, LoginWithRecoveryCode og step-up). Ikke verificeret, om POST'en dækkes af login-limiteren.
* Brugere uden adgangskode (`requirePassword = false`) kan slette kontoen uden nogen re-autentificering.
* `InputModel` har ingen valideringsattributter, så `DataAnnotationsValidator`, `ValidationSummary` (l. 60) og `ValidationMessage` (l. 107) viser aldrig noget. Tom adgangskode giver "Error: Adgangskoden er forkert." Markup'et har `aria-required="true"`, men ingen `required`.
* Fejler `UserManager.DeleteAsync` efter `DeleteUserDataAsync`, er brugerdata (og evt. ejerskabsoverdragelser) allerede committet. Brugeren får "Din konto kunne ikke slettes. Prøv igen." Kompenserende logik er ikke verificeret.
* `LoadBlockingGardensAsync` kalder `FindByIdAsync` pr. distinkt kandidat ved hver forespørgsel (GET og POST).
* `Input.BackupRecoveryCode` sendes med sletteformularen kun for at koden er stabil ved en afvist sletning. Serveren bruger den ikke ved sletning.
* Logging Event Ids.md: linjen med 1004 og 1008 er slået sammen på én linje (`... UserLoggedIn |1008 | ...`).
* E2E-PageIndex 4.3 (titel, `h3`, selektorer `#garden-choice-<n>`, `#garden-confirm-<n>`, `#backup-recovery-code`, `#backup-code-saved`, beskeder) stemmer med koden.