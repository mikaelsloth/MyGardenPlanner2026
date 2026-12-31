# Dokumentation: JitElevationPolicyEditor

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `AdminSecurityPolicyPage` (`/admin/security-policies`, fanen "JIT-eskalering") |
| Filer | `Components\Domain\Admin\JitElevationPolicyEditor.razor`, `.razor.cs`, `.razor.css`. Basisklasse: `Components\Domain\Admin\PolicyEditorBase.cs` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Admin` |
| Render mode | Arvet (`InteractiveServer` fra siden) |
| Adgang | Ingen egne tjek ved visning. Arves fra forælder (`RequirePolicyAdmin`). Gem kræver step-up (`RequireRecentAuthentication`) og er underlagt admin-rate limit |

## Funktionalitet
Viser og redigerer JIT-eskaleringspolicyen (min./maks. minutter, sweep-interval, udløb af ventende anmodninger).
Gem sker efter step-up og rate limit-tjek. Derefter genindlæses policyen, og en statusbesked sendes til siden.

### Gem-flow (`PolicyEditorBase`)
1. `SaveAsync` afbryder, hvis `SaveDisabled`.
2. `StepUpGuard.RunAsync`: ved nylig re-auth fortsættes straks. Ellers gemmes handlingen, og modalen åbnes.
3. `AdminActionGuard.RunAsync`: bruger-id findes, og rate limit tjekkes. Permit forbruges først her.
4. `UpdateAsync(userId)` → `IJitElevationPolicyAdminService.UpdateAsync`.
5. `LoadAsync` og derefter `OnStatusMessage` med "… Gemt kl. HH:mm:ss UTC."

### Validering (i servicen)

| Regel | Fejlbesked |
| ---- | ---- |
| Min. og maks. minutter ≥ 1 | Minutter skal være positive. |
| Min. ≤ maks. | MinRequestedMinutes kan ikke være større end MaxRequestedMinutes. |
| Sweep-interval ≥ 1 | SweepIntervalMinutes skal være positiv. |
| Udløb 1-720 timer | Udløb af ventende anmodninger skal være mellem 1 og 720 timer. |

Tomt felt eller ikke-heltal bliver til `0` (`ParseInt`) og afvises af servicen. `min`/`max` på inputfelterne håndhæves ikke ved Gem.

## Primære filer
JitElevationPolicyEditor.razor / .razor.cs / .razor.css, PolicyEditorBase.cs

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `JitElevationPolicyEditor` | `StepUpReAuthModal` (egen .md): `IsOpen`, `OnReAuthenticated`, `OnCancel` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `[Parameter]` (arvet) | `OnStatusMessage`, `EventCallback<string>`, tom, nej. Modtager succesbeskeden efter gem |
| `[CascadingParameter]` (arvet) | `AuthenticationStateTask`, `Task<AuthenticationState>?`, `null`, nej. Bruges til step-up og bruger-id |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnStatusMessage`, `EventCallback<string>`. Udløses efter vellykket gem og genindlæsning. Udløses ikke ved fejl eller annullering |
| RenderFragment | Ingen |

## Tilstande

| Tilstand | Visning |
| ---- | ---- |
| loading | `.skeleton-card`, mens `settings` er `null`. Ingen Gem-knap |
| klar | Fire talfelter og "Gem" |
| saving | Gem har klassen `disabled` og `aria-disabled="true"`. Ingen spinner |
| step-up åben | `StepUpReAuthModal` vises. Gem er deaktiveret |
| afvist værdi | Danger-besked (`role="alert"`) med servicens fejltekst |
| rate limited | Danger-besked: `AdminActionGuard.RateLimitedMessage` |
| ukendt bruger | Danger-besked: `AdminActionGuard.UserUnknownMessage` |
| empty | Findes ikke. Manglende seed giver `InvalidOperationException` |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IJitElevationPolicyAdminService` | Service | `GetAsync`, `UpdateAsync` |
| `JitElevationPolicyDto` | DTO | `MinRequestedMinutes`, `MaxRequestedMinutes`, `SweepIntervalMinutes`, `PendingExpiryHours` |
| `IAuthorizationService` | Service (basisklasse) | `AuthorizeAsync` via `StepUpGuard` |
| `IAdminActionRateLimiter` | Service (basisklasse) | `TryAcquireAsync` via `AdminActionGuard` |
| `IServiceProvider` | Service (basisklasse) | `GetService<TimeProvider>()`, fallback `TimeProvider.System` |
| `ILogger<JitElevationPolicyEditor>` | Service | `JitPolicySaveFailed` |

Servicen udløser efter gem `ISecurityPolicyChangeSignal.TriggerChange<JitElevationPolicyOptions>()` og `ISecurityAlertService.AlertPolicyChangedAsync`.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `LoadAsync` | Intern (protected override) | ingen |
| `UpdateAsync` | Intern (protected override) | `userId: string` |
| `LogSaveRejected` | Intern (protected override) | `reason: string` |
| `JitPolicySaveFailed` | Intern (private, LoggerMessage) | `logger: ILogger`, `Reason: string` |
| `OnInitializedAsync` | Intern (basisklasse) | ingen |
| `SaveAsync` | Intern (basisklasse) | ingen |
| `ParseInt` | Intern (basisklasse) | `value: object?` |
| `SaveGuardedAsync`, `SaveCoreAsync`, `BuildStatusMessage` | Intern (private, basisklasse) | ingen |
| `StepUpGuard` | Ekstern (`Components\Account\Shared`) | `RunAsync`, `ExecutePendingActionAsync`, `Cancel`, `ShowModal` |
| `AdminActionGuard` | Ekstern | `RunAsync(authenticationStateTask, action, onRejected)` |
| `CurrentUserIdResolver` | Ekstern | `ResolveAsync(authenticationStateTask)` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1073 | `JitPolicySaveFailed` | Information | findes |
| 1039 | `AdminActionRateLimited` (`AdminActionRateLimiter`) | Warning | findes |
| 1258 | `JitPolicyLoadFailed` | Error | mangler (separat logging-PR) |
| 1259 | `JitPolicySaveUnexpectedFailure` | Error | mangler (separat logging-PR) |

Logging-PR'en retter `PolicyEditorBase` for alle seks editors. Planlagte EventIds: 1260-1261 (ReAuthentication), 1262-1263 (ReAuthFailureTracker), 1264-1265 (AdminApiRateLimit), 1266-1267 (LoginRateLimit), 1268-1269 (AuditLogExportJob).

## XML-dokumentation
* Opdaterede medlemmer, `PolicyEditorBase`: `OnStatusMessage`, `SaveDisabled`, `SavedMessage`, `LoadAsync`, `UpdateAsync`, `LogSaveRejected`, `OnInitializedAsync`, `SaveAsync`, `ParseInt`
* Opdaterede medlemmer, `JitElevationPolicyEditor`: `SavedMessage`, `LoadAsync`, `UpdateAsync`, `LogSaveRejected`
* Udeladt: private felter, `[Inject]`-properties, `AuthenticationStateTask`, `IsSaving`, `ErrorMessage`, `StepUpGuard` og private metoder (ikke bedt om)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `.razor.css` l. 2-5 | Dublet | `.security-policy-editor` (`display: grid; gap: var(--mgp-space-md)`) svarer til den globale `.stack-md`. Den overstyrer også `gap` fra `.card-entity` på samme element | Brug `class="card stack-md"` og slet `.razor.css`. Fjern `card-entity`, da `cards.css` indlæses efter `layout-shell.css` og ellers vinder med `gap: sm` |
| D2 | `.razor` l. 9-12 | Manglende komponent | Fejlbeskeden er håndskrevet `.status-message`-markup | Brug `StatusMessage`. Dens parametre er ikke kontrolleret |
| D3 | `.razor` l. 17-20 | Manglende komponent | Håndskrevet skeleton. Skærmlæsere får ingen besked om indlæsning (`aria-hidden`) | `SkeletonCard` (Appendiks A, ikke verificeret implementeret) og en `.sr-only`-tekst |
| D4 | `.razor` l. 25-48 | Manglende komponent | Fire håndskrevne felter. Hjælpeteksten er ikke koblet til input med `aria-describedby` | `FormField` (Appendiks A, ikke verificeret implementeret). Ellers tilføj `id` og `aria-describedby` |
| D5 | `.razor` l. 52-55 | Manglende komponent | Gem er en håndskrevet knap uden loading-state (spinner og bydeformstekst, jf. Appendiks A) | `Button` med loading. Komponentens parametre er ikke kontrolleret |
| D6 | `.razor` l. 45 | Hardkodning | `max="720"` (og `min="1"`) dublerer servicens grænser | Flyt grænserne til kontraktlaget (Core) og bind til dem |
| D7 | `PolicyEditorBase.cs` / `AdminActionGuard.cs` | Hardkodning | Fejltekster vises med det engelske præfiks "Error: ". Appendiks A 1.1 kræver dansk brugertekst | Fjern præfikset eller brug "Fejl: ". Testene skal rettes samtidig |

## Åbne punkter
* `ex.Message` fra `ArgumentOutOfRangeException` får automatisk ` (Parameter 'update')` tilføjet. Brugeren ser derfor engelsk teknisk tekst.
* Servicen gemmer, før sikkerhedsalarmen sendes. Fejler alarmen, er ændringen gemt, men editoren genindlæser ikke og sender ingen statusbesked.
* `OnInitializedAsync` fanger ikke fejl fra `LoadAsync`.
* `catch (ArgumentOutOfRangeException)` dækker også `LoadAsync` og `OnStatusMessage`. En sådan fejl efter gem vises og logges som "afvist".
* En tidligere succesbesked på siden ryddes ikke, når et nyt gem fejler. Udledt af koden, ikke testet.
* Fire felter i `.form-grid-3` giver 3 + 1. Overvej `.form-grid-2`.
* Logging-PR: `admin-security-policies.md` nævner, at 1130 (`AuditLogExportJobPolicyEditor`) mangler i Logging Event Ids.md. Afklares i samme PR.
