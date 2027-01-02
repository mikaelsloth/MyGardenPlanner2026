# Dokumentation: LoginRateLimitEditor

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `AdminSecurityPolicyPage` (`/admin/security-policies`, fanen "Login rate limit") |
| Filer | `Components\Domain\Admin\LoginRateLimitEditor.razor`, `.razor.cs`, `.razor.css`. Basisklasse: `Components\Domain\Admin\PolicyEditorBase.cs` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Admin` |
| Render mode | Arvet (`InteractiveServer` fra siden) |
| Adgang | Ingen egne tjek ved visning. Arves fra forælder (`RequirePolicyAdmin`). Gem kræver step-up (`RequireRecentAuthentication`) og er underlagt admin-rate limit |

## Funktionalitet
Viser og redigerer login rate limit-policyen (tilladte loginforsøg og vindue i sekunder).
Gem sker efter step-up og rate limit-tjek. Derefter genindlæses policyen, og en statusbesked sendes til siden.

### Gem-flow
Flowet ligger i `PolicyEditorBase`, se [JitElevationPolicyEditor.md](JitElevationPolicyEditor.md).
`UpdateAsync(userId)` kalder `ILoginRateLimitPolicyAdminService.UpdateAsync`.

### Validering (i servicen)

| Regel | Fejlbesked |
| ---- | ---- |
| `PermitLimit` ≥ 1 og `WindowSeconds` ≥ 1 | PermitLimit og WindowSeconds skal være positive. |

* Tomt felt eller ikke-heltal bliver til `0` (`ParseInt`) og afvises.
* `min="1"` på inputfelterne håndhæves ikke ved Gem.
* Der er ingen øvre grænser.

### Virkning af policyen (`ReloadableLoginRateLimiter`)
* Fast tidsvindue (`FixedWindowRateLimiter`), partitioneret pr. IP-adresse. Requests uden IP deler partitionen `unknown`.
* Ingen kø (`QueueLimit = 0`).
* Gælder kun requests, som `AdminAuthPathMatcher.IsProtectedAuthRequest` matcher (ikke læst).
* Ved ændring bygges en ny limiter via `IOptionsMonitor.OnChange`. Alle igangværende tællere nulstilles derved.

## Primære filer
LoginRateLimitEditor.razor / .razor.cs / .razor.css, PolicyEditorBase.cs

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `LoginRateLimitEditor` | `StepUpReAuthModal` (egen .md): `IsOpen`, `OnReAuthenticated`, `OnCancel` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `[Parameter]` (arvet) | `OnStatusMessage`, `EventCallback<string>`, tom, nej. Modtager succesbeskeden efter gem |
| `[CascadingParameter]` (arvet) | `AuthenticationStateTask`, `Task<AuthenticationState>?`, `null`, nej. Bruges til step-up og bruger-id |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnStatusMessage`, `EventCallback<string>`. Udløses efter vellykket gem, også hvis genindlæsningen derefter fejler. Udløses ikke ved gem-fejl eller annullering |
| RenderFragment | Ingen |

## Tilstande

| Tilstand | Visning |
| ---- | ---- |
| loading | `.skeleton-card`, mens `settings` er `null` og der ingen fejl er. Ingen Gem-knap |
| klar | To talfelter og "Gem" |
| saving | Gem har klassen `disabled` og `aria-disabled="true"`. Ingen spinner |
| step-up åben | `StepUpReAuthModal` vises. Gem er deaktiveret |
| afvist værdi | Danger-besked (`role="alert"`) med servicens fejltekst. De indtastede værdier bliver stående |
| rate limited | Danger-besked: `AdminActionGuard.RateLimitedMessage` |
| ukendt bruger | Danger-besked: `AdminActionGuard.UserUnknownMessage` |
| uventet gem-fejl | Danger-besked: "Der opstod en fejl under gem. …" |
| fejl ved indlæsning | Danger-besked. Ingen skeleton eller formular |
| empty | Findes ikke. Manglende seed giver fejl ved indlæsning |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `ILoginRateLimitPolicyAdminService` | Service | `GetAsync`, `UpdateAsync` |
| `LoginRateLimitPolicyDto` | DTO | `PermitLimit`, `WindowSeconds` |
| `IAuthorizationService` | Service (basisklasse) | `AuthorizeAsync` via `StepUpGuard` |
| `IAdminActionRateLimiter` | Service (basisklasse) | `TryAcquireAsync` via `AdminActionGuard` |
| `IServiceProvider` | Service (basisklasse) | `GetService<TimeProvider>()`, fallback `TimeProvider.System` |
| `ILogger<LoginRateLimitEditor>` | Service | LoggerMessage 1077, 1266, 1267 |

Servicen gemmer, udløser `ISecurityPolicyChangeSignal.TriggerChange<LoginRateLimitOptions>()` og kalder derefter `ISecurityAlertService.AlertPolicyChangedAsync`.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `LoadAsync` | Intern (protected override) | ingen |
| `UpdateAsync` | Intern (protected override) | `userId: string` |
| `LogSaveRejected` | Intern (protected override) | `reason: string` |
| `LogLoadFailed` | Intern (protected override) | `exception: Exception` |
| `LogSaveFailed` | Intern (protected override) | `exception: Exception` |
| `OnInitializedAsync`, `SaveAsync`, `ParseInt` | Intern (basisklasse) | se `PolicyEditorBase` |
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
| 1077 | `LoginRateLimitPolicySaveFailed` | Information | findes |
| 1266 | `LoginRateLimitPolicyLoadFailed` | Error | findes |
| 1267 | `LoginRateLimitPolicySaveUnexpectedFailure` | Error | findes |
| 1039 | `AdminActionRateLimited` (`AdminActionRateLimiter`) | Warning | findes |
| 1041 | `RateLimiterRebuilt` (`ReloadableLoginRateLimiter`) | Information | findes |

Ingen tilføjelser. Næste ledige EventId er fortsat 1270.

## XML-dokumentation
* Opdaterede medlemmer: `SavedMessage`, `LogSaveRejected`, `LoadAsync`, `UpdateAsync`
* Uændrede: klassen (har summary), `LogLoadFailed` og `LogSaveFailed` (har `inheritdoc`). Arvede medlemmer er dokumenteret i `PolicyEditorBase`
* Udeladt (private, ikke bedt om): `[Inject]`-properties, `settings`, `permitEdit`, `windowEdit`, LoggerMessage-metoderne

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `LoginRateLimitEditor.razor.css` l. 2-5 | Dublet | `.security-policy-editor` (`display: grid; gap: var(--mgp-space-md)`) svarer til den globale `.stack-md`. Den overstyrer også `gap` fra `.card-entity` på samme element | Brug `class="card stack-md"` og slet `.razor.css`. Fjern `card-entity`, da `cards.css` indlæses efter `layout-shell.css` og ellers vinder med `gap: sm` |
| D2 | `LoginRateLimitEditor.razor`, `ErrorMessage`-blokken | Manglende komponent | Fejlbeskeden er håndskrevet `.status-message`-markup | Brug `StatusMessage`. Dens parametre er ikke kontrolleret her |
| D3 | `LoginRateLimitEditor.razor`, `.skeleton-card` | Manglende komponent | Håndskrevet skeleton. Skærmlæsere får ingen besked om indlæsning (`aria-hidden`) | `SkeletonCard` (Appendiks A, står ikke i Komponent-Index) og en `.sr-only`-tekst |
| D4 | `LoginRateLimitEditor.razor`, de to `.field` | Manglende komponent | Håndskrevne felter. Hjælpeteksten er ikke koblet til input med `aria-describedby` | `FormField` (Appendiks A, står ikke i Komponent-Index). Ellers tilføj `id` og `aria-describedby` |
| D5 | `LoginRateLimitEditor.razor`, "Gem" | Manglende komponent | Håndskrevet knap uden loading-state (Appendiks A, Button) | `<Button Loading="IsSaving" Disabled="SaveDisabled" OnClick="SaveAsync">`. Testenes tjek af deaktiveret Gem skal kontrolleres, da `Button` bruger `disabled` i stedet for klassen `disabled` |
| D6 | `LoginRateLimitEditor.razor`, `min="1"` | Hardkodning | Grænsen dublerer servicens validering | Flyt grænsen til kontraktlaget (Core) og bind til den |
| D7 | `PolicyEditorBase.cs` / `AdminActionGuard.cs` | Hardkodning | Fejltekster vises med det engelske præfiks "Error: ". Appendiks A 1.1 kræver dansk brugertekst | Brug "Fejl: " eller fjern præfikset. Testene skal rettes samtidig |

## Åbne punkter
* Label og hjælpetekst siger "loginforsøg". Limiteren tæller alle requests, der matcher `AdminAuthPathMatcher`. Hvilke det er, er ikke verificeret.
* XML-summary på `LoginRateLimitPolicyAdminService` ("hardkodet indtil PR3") ser forældet ud, da limiteren læser `LoginRateLimitOptions`. Registreringen som `GlobalLimiter` er ikke verificeret.
* `ex.Message` fra `ArgumentOutOfRangeException` får ` (Parameter 'update')` tilføjet. Brugeren ser derfor teknisk tekst.
* Servicen gemmer, før sikkerhedsalarmen sendes. Fejler alarmen, vises en gem-fejl, selvom ændringen er gemt.
* Fejler genindlæsningen efter et gem, vises både indlæsningsfejl og succesbesked. Udledt af koden, ikke testet.
* EventId 2003 (`SecurityPolicyChanged` i `SecurityAlertService`) står ikke i Logging Event Ids.md. Det gælder også 2001, 2002 og 2004.
