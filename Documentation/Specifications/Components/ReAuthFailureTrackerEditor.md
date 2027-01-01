# Dokumentation: ReAuthFailureTrackerEditor

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `AdminSecurityPolicyPage` (`/admin/security-policies`, fanen "Fejl-tracker") |
| Filer | `Components\Domain\Admin\ReAuthFailureTrackerEditor.razor`, `.razor.cs`, `.razor.css`. Basisklasse: `PolicyEditorBase.cs` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Admin` |
| Render mode | Arvet (`InteractiveServer` fra siden) |
| Adgang | Ingen egne tjek ved visning. Arves fra forælder (`RequirePolicyAdmin`). Gem kræver step-up (`RequireRecentAuthentication`) og er underlagt admin-rate limit |

## Funktionalitet
Viser og redigerer policyen for fejlede MFA/re-auth-forsøg: tærskel (antal fejl) og tidsvindue (dage).
Gem sker efter step-up og rate limit-tjek. Derefter genindlæses policyen, og en statusbesked sendes til siden.

Det fælles gem-flow og basisklassens medlemmer er beskrevet i [JitElevationPolicyEditor.md](JitElevationPolicyEditor.md).

### Validering (i servicen)

| Regel | Fejlbesked |
| ---- | ---- |
| `Threshold` ≥ 1 | Threshold skal være positiv. |
| `WindowDays` ≥ 1 | WindowDays skal være positiv. |

Tomt felt eller ikke-heltal bliver til `0` (`ParseInt`) og afvises. Der er ingen øvre grænse.

## Primære filer
ReAuthFailureTrackerEditor.razor / .razor.cs / .razor.css, PolicyEditorBase.cs

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `ReAuthFailureTrackerEditor` | `StepUpReAuthModal` (egen .md): `IsOpen`, `OnReAuthenticated`, `OnCancel` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `[Parameter]` (arvet) | `OnStatusMessage`, `EventCallback<string>`, tom, nej. Modtager succesbeskeden efter gem |
| `[CascadingParameter]` (arvet) | `AuthenticationStateTask`, `Task<AuthenticationState>?`, `null`, nej. Bruges til step-up og bruger-id |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnStatusMessage`, `EventCallback<string>`. Udløses, når gemningen lykkes, også hvis den efterfølgende genindlæsning fejler. Udløses ikke ved fejl i gemningen eller annullering |
| RenderFragment | Ingen |

## Tilstande

| Tilstand | Visning |
| ---- | ---- |
| loading | `.skeleton-card`, mens `settings` er `null` og der ingen fejl er |
| klar | To talfelter og "Gem" |
| saving | Gem har klassen `disabled` og `aria-disabled="true"`. Ingen spinner |
| step-up åben | `StepUpReAuthModal` vises. Gem er deaktiveret |
| empty | Findes ikke. Manglende seed vises som fejl ved indlæsning |
| fejl ved indlæsning | "Error: Policyen kunne ikke indlæses. Genindlæs siden og prøv igen." Ingen skeleton eller formular |
| fejl ved genindlæsning efter gem | Samme besked. Formularen bliver stående, og succesbeskeden sendes også |
| afvist værdi | Danger-besked (`role="alert"`) med servicens fejltekst |
| uventet fejl ved gem | "Error: Der opstod en fejl under gem. Genindlæs siden for at se, om ændringen er gemt." |
| rate limited | `AdminActionGuard.RateLimitedMessage` |
| ukendt bruger | `AdminActionGuard.UserUnknownMessage` |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IReAuthFailureTrackerPolicyAdminService` | Service | `GetAsync`, `UpdateAsync` |
| `ReAuthFailureTrackerPolicyDto` | DTO | `Threshold`, `WindowDays` |
| `ILogger<ReAuthFailureTrackerEditor>` | Service | Tre `[LoggerMessage]`-metoder, se Logging |
| `IAuthorizationService` | Service (basisklasse) | `AuthorizeAsync` via `StepUpGuard` |
| `IAdminActionRateLimiter` | Service (basisklasse) | `TryAcquireAsync` via `AdminActionGuard` |
| `IServiceProvider` | Service (basisklasse) | `GetService<TimeProvider>()`, fallback `TimeProvider.System` |

Servicen gemmer, udløser derefter `TriggerChange<ReAuthFailureTrackerOptions>()` og til sidst `AlertPolicyChangedAsync(userId, "ReAuthFailureTrackerPolicy")`.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `LoadAsync` | Intern (protected override) | ingen |
| `UpdateAsync` | Intern (protected override) | `userId: string` |
| `LogSaveRejected` | Intern (protected override) | `reason: string` |
| `LogLoadFailed`, `LogSaveFailed` | Intern (protected override) | `exception: Exception` |
| `OnInitializedAsync`, `SaveAsync`, `ParseInt` | Intern (basisklasse) | se JitElevationPolicyEditor.md |
| `StepUpGuard`, `AdminActionGuard`, `CurrentUserIdResolver` | Ekstern (`Components\Account\Shared`) | se JitElevationPolicyEditor.md |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1075 | `ReAuthFailureTrackerPolicySaveFailed` | Information | findes |
| 1262 | `ReAuthFailureTrackerPolicyLoadFailed` | Error | findes |
| 1263 | `ReAuthFailureTrackerPolicySaveUnexpectedFailure` | Error | findes |
| 1039 | `AdminActionRateLimited` (`AdminActionRateLimiter`) | Warning | findes |
| 2003 | `SecurityPolicyChanged` (`SecurityAlertService`) | Warning | findes i koden, mangler i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: `SavedMessage`, `LogSaveRejected`, `LoadAsync`, `UpdateAsync`
* Udeladt: private felter, `[Inject]`-properties og private `[LoggerMessage]`-metoder (ikke bedt om). `LogLoadFailed` og `LogSaveFailed` har allerede `<inheritdoc />`

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ReAuthFailureTrackerEditor.razor.css` l. 2-5 | Dublet | `.security-policy-editor` (grid med `gap: var(--mgp-space-md)`) svarer til den globale `.stack-md` | Brug `class="card stack-md"`, fjern `card-entity` og slet `.razor.css` |
| D2 | `.razor` l. 9-12 | Manglende komponent | Fejlbeskeden er håndskrevet `.status-message`-markup | Brug `StatusMessage` (parametre ikke kontrolleret) |
| D3 | `.razor` l. 19-22 | Manglende komponent | Håndskrevet skeleton. Skærmlæsere får ingen besked om indlæsning | `SkeletonCard` (Appendiks A, implementering ikke verificeret) og en `.sr-only`-tekst |
| D4 | `.razor` l. 28-39 | Manglende komponent | To håndskrevne felter. Hjælpeteksten er ikke koblet til input med `aria-describedby` | `FormField` (implementering ikke verificeret), ellers `id` på hjælpetekst og `aria-describedby` på input |
| D5 | `.razor` l. 43-46 | Manglende komponent | Håndskrevet Gem-knap uden loading-state (spinner og bydeformstekst, jf. Appendiks A) | `Button` med loading (parametre ikke kontrolleret) |
| D6 | `.razor` l. 30 og 36 | Hardkodning | `min="1"` dublerer servicens grænse og håndhæves ikke ved Gem | Saml grænsen som konstant i kontraktlaget (Core) |
| D7 | `PolicyEditorBase.cs`, `LoadFailedMessage`, `SaveFailedMessage` og `SaveCoreAsync` | Hardkodning | Brugeren ser det engelske præfiks "Error: " (Appendiks A 1.1 kræver dansk) | Behold præfikset i koden, hvis `StatusMessage` bruger det til styling, og fjern det ved visning |

## Åbne punkter
Punkt 1-3 og 5-6 ligger i `PolicyEditorBase` eller fælles kode og gælder sandsynligvis alle seks editors.

1. Fejler genindlæsningen efter et gem, vises indlæsningsfejlen samtidig med succesbeskeden. Udledt af koden, ikke testet.
2. Servicen gemmer, før alarmen sendes. Fejler alarmen (fx `FormatException` ved ugyldig e-mailadresse i SMTP-opsætningen), vises gem-fejl, selvom ændringen er gemt.
3. Exceptions fra step-up-autorisation og rate limiter fanges ikke.
4. Afvisningsteksten bliver "Error: Threshold skal være positiv. (Parameter 'update')": engelske feltnavne og teknisk tekst.
5. En tidligere succesbesked på siden ryddes ikke, når et nyt gem fejler. Udledt af koden, ikke testet.
6. EventId 2001-2004 (`SecurityAlertService`) mangler i Logging Event Ids.md.
7. D7 i JitElevationPolicyEditor.md foreslår at fjerne eller oversætte "Error: ". Projektkonventionen er, at præfikset forbliver engelsk pga. stylingen i `StatusMessage.razor.cs`. Ikke kontrolleret mod filen.
