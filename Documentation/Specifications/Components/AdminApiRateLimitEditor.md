# Dokumentation: AdminApiRateLimitEditor

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `AdminSecurityPolicyPage` (`/admin/security-policies`, fanen "Admin-API rate limit") |
| Filer | `Components\Domain\Admin\AdminApiRateLimitEditor.razor`, `.razor.cs`, `.razor.css`. Basisklasse: `Components\Domain\Admin\PolicyEditorBase.cs` (dokumenteret i JitElevationPolicyEditor.md) |
| Namespace | `MyGardenPlanner2026.Components.Domain.Admin` |
| Render mode | Arvet (`InteractiveServer` fra siden) |
| Adgang | Ingen egne tjek ved visning. Arves fra forælder (`RequirePolicyAdmin`). Gem kræver step-up (`RequireRecentAuthentication`) og er underlagt admin-rate limit |

## Funktionalitet
Viser og redigerer rate limit-policyen for admin-handlinger: tilladte forespørgsler, vindue i sekunder og segmenter pr. vindue.
Gem sker efter step-up og rate limit-tjek. Derefter genindlæses policyen, og en statusbesked sendes til siden.

Gem-flowet er fælles og beskrevet i JitElevationPolicyEditor.md. `UpdateAsync` kalder her `IAdminApiRateLimitPolicyAdminService.UpdateAsync`.

### Effekt af et gem
* Servicen gemmer, udløser `TriggerChange<AdminApiRateLimitOptions>()` og sender derefter en sikkerhedsalarm.
* `AdminActionRateLimiter` bygger en ny limiter. Alle brugeres forbrugte kvote nulstilles, også når værdierne er uændrede (udledt af koden, ikke testet).
* Policyen styrer også denne editors eget Gem.

### Validering (i servicen)

| Regel | Fejlbesked, som den vises |
| ---- | ---- |
| `PermitLimit`, `WindowSeconds` og `SegmentsPerWindow` ≥ 1 | Error: PermitLimit, WindowSeconds og SegmentsPerWindow skal være positive. (Parameter 'update') |

Der er ingen øvre grænser. Tomt felt eller ikke-heltal bliver til `0` (`ParseInt`) og afvises. `min="1"` håndhæves ikke ved Gem.

## Primære filer
AdminApiRateLimitEditor.razor / .razor.cs / .razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `AdminApiRateLimitEditor` | `StepUpReAuthModal` (egen .md): `IsOpen`, `OnReAuthenticated`, `OnCancel` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `[Parameter]` (arvet) | `OnStatusMessage`, `EventCallback<string>`, tom, nej. Modtager succesbeskeden efter gem |
| `[CascadingParameter]` (arvet) | `AuthenticationStateTask`, `Task<AuthenticationState>?`, `null`, nej. Bruges til step-up og bruger-id |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnStatusMessage`, `EventCallback<string>`. Udløses efter et gennemført `UpdateAsync`, også hvis genindlæsningen derefter fejler. Udløses ikke ved fejl i gem eller annullering |
| RenderFragment | Ingen |

Besked: "Admin-API rate limit-policyen er opdateret og trådt i kraft. Gemt kl. HH:mm:ss UTC."

## Tilstande

| Tilstand | Visning |
| ---- | ---- |
| loading | `.skeleton-card`, mens `settings` og `ErrorMessage` er `null`. Ingen Gem-knap |
| klar | Tre talfelter og "Gem" |
| saving | Gem har klassen `disabled` og `aria-disabled="true"`. Ingen spinner |
| step-up åben | `StepUpReAuthModal` vises. Gem er deaktiveret |
| afvist værdi | Danger-besked (`role="alert"`) med servicens fejltekst |
| rate limited | Danger-besked: `AdminActionGuard.RateLimitedMessage` |
| ukendt bruger | Danger-besked: `AdminActionGuard.UserUnknownMessage` |
| uventet fejl ved gem | Danger-besked: "Der opstod en fejl under gem …" |
| fejl ved indlæsning | Danger-besked. Ingen skeleton eller formular. Gælder også manglende seed |
| fejl ved genindlæsning efter gem | Danger-besked over formularen. Succesbeskeden sendes stadig |
| empty | Findes ikke |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IAdminApiRateLimitPolicyAdminService` | Service | `GetAsync`, `UpdateAsync` |
| `AdminApiRateLimitPolicyDto` | DTO | `PermitLimit`, `WindowSeconds`, `SegmentsPerWindow` |
| `IAuthorizationService` | Service (basisklasse) | `AuthorizeAsync` via `StepUpGuard` |
| `IAdminActionRateLimiter` | Service (basisklasse) | `TryAcquireAsync` via `AdminActionGuard` |
| `IServiceProvider` | Service (basisklasse) | `GetService<TimeProvider>()`, fallback `TimeProvider.System` |
| `ILogger<AdminApiRateLimitEditor>` | Service | De tre LoggerMessage-metoder |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `LoadAsync` | Intern (protected override) | ingen |
| `UpdateAsync` | Intern (protected override) | `userId: string` |
| `LogSaveRejected` | Intern (protected override) | `reason: string` |
| `LogLoadFailed`, `LogSaveFailed` | Intern (protected override) | `exception: Exception` |
| `SaveAsync`, `ParseInt`, `OnInitializedAsync` | Intern (basisklasse) | `ParseInt(value: object?)`, øvrige ingen |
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
| 1076 | `AdminApiRateLimitPolicySaveFailed` | Information | findes |
| 1264 | `AdminApiRateLimitPolicyLoadFailed` | Error | findes |
| 1265 | `AdminApiRateLimitPolicySaveUnexpectedFailure` | Error | findes |
| 1039 | `AdminActionRateLimited` (`AdminActionRateLimiter`) | Warning | findes |
| 1040 | `RateLimiterRebuilt` (`AdminActionRateLimiter`, efter gem) | Information | findes |

Ingen nye EventIds. Næste ledige er fortsat 1270.

## XML-dokumentation
* Opdaterede medlemmer: `SavedMessage`, `LogSaveRejected`, `LoadAsync`, `UpdateAsync`
* Uændrede: klassen (har summary), `LogLoadFailed` og `LogSaveFailed` (`inheritdoc`)
* Udeladt: private felter, `[Inject]`-properties og LoggerMessage-metoder (private, ikke bedt om)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `.razor.css` l. 2-5 | Dublet | `.security-policy-editor` (`display: grid; gap: var(--mgp-space-md)`) svarer til den globale `.stack-md` | Brug `class="card stack-md"` og slet `.razor.css`. Fjern `card-entity`: `cards.css` indlæses efter `layout-shell.css`, så dens `gap: sm` ellers vinder |
| D2 | `.razor` l. 9-12 | Manglende komponent | Fejlbeskeden er håndskrevet `.status-message`-markup | Brug `StatusMessage` (parametre ikke kontrolleret). Bevar præfikset "Error:", som styrer stilen i `StatusMessage` (projektkonvention) |
| D3 | `.razor` l. 19-22 | Manglende komponent | Håndskrevet skeleton. `aria-hidden` følger Appendiks A, men indlæsningen annonceres ikke til skærmlæsere | Fælles `SkeletonCard` (står ikke i Komponent-Index.md) plus en `.sr-only`-tekst |
| D4 | `.razor` l. 28-45 | Manglende komponent | Tre håndskrevne felter. Hjælpeteksterne er ikke koblet til input med `aria-describedby` | Fælles `FormField` (står ikke i Komponent-Index.md). Ellers tilføj `id` på hjælpeteksten og `aria-describedby` på input |
| D5 | `.razor` l. 49-52 | Manglende komponent | Håndskrevet Gem-knap uden loading-state. Appendiks A kræver `.btn-spinner` og bydeformstekst | `Button` med loading-state (parametre ikke kontrolleret) |
| D6 | `.razor` l. 30, 36, 42 | Hardkodning | `min="1"` dublerer servicens grænse | Definér grænsen i kontraktlaget (Core), og bind til den |

## Åbne punkter
* Ingen øvre grænser. En meget lav kvote kombineret med et langt vindue kan blokere admin-handlinger, også en senere rettelse, når kvoten er brugt (udledt, ikke testet). Overvej maksimumværdier i servicen.
* Fejlteksten ved afvist værdi indeholder kodenavne og "(Parameter 'update')". Appendiks A kræver dansk brugertekst.
* Servicen gemmer, før alarmen sendes. Fejler alarmen med en anden fejl end dem, mailsenderen fanger, vises en gem-fejl, selvom ændringen er gemt.
* `AdminActionRateLimiter` disposer den gamle limiter ved genopbygning. Et samtidigt `TryAcquireAsync` kan give `ObjectDisposedException`, som editoren ikke fanger (udledt, ikke testet).
* En tidligere succesbesked på siden ryddes ikke, når et nyt gem fejler (udledt).
* Felterne ligger ikke i en formular, så Enter gemmer ikke.
* `SecurityAlertService` bruger EventId 2001-2004. De står ikke i Logging Event Ids.md. Gem her udløser 2003.
* `AdminApiRateLimitEditorTests` dækker ikke afvist værdi, indlæsningsfejl eller uventet gem-fejl. Andre testfiler er ikke kontrolleret.
