# Dokumentation: ReAuthenticationPolicyEditor

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `AdminSecurityPolicyPage` (`/admin/security-policies`, fanen "Step-up re-auth") |
| Filer | `Components\Domain\Admin\ReAuthenticationPolicyEditor.razor`, `.razor.cs`, `.razor.css`. Basisklasse: `PolicyEditorBase.cs` (se [JitElevationPolicyEditor.md](JitElevationPolicyEditor.md)) |
| Namespace | `MyGardenPlanner2026.Components.Domain.Admin` |
| Render mode | Arvet (`InteractiveServer` fra siden) |
| Adgang | Ingen egne tjek ved visning. Arves fra forælder (`RequirePolicyAdmin`). Gem kræver step-up (`RequireRecentAuthentication`) og er underlagt admin-rate limit |

## Funktionalitet
Viser og redigerer, hvor mange minutter en step-up re-autentificering er gyldig (1-60).
Gem følger det fælles flow i `PolicyEditorBase`. Ændringen træder i kraft uden genstart.

### Validering (i `ReAuthenticationPolicyAdminService`)

| Regel | Fejlbesked |
| ---- | ---- |
| `MaxAgeMinutes` mellem 1 og `MaxAllowedAgeMinutes` (60) | MaxAgeMinutes skal være mellem 1 og 60. |

Tomt felt eller ikke-heltal bliver til `0` (`ParseInt`) og afvises. `min`/`max` på inputfeltet håndhæves ikke ved Gem.

## Primære filer
ReAuthenticationPolicyEditor.razor / .razor.cs / .razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `ReAuthenticationPolicyEditor` | `StepUpReAuthModal` (egen .md): `IsOpen`, `OnReAuthenticated`, `OnCancel` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `[Parameter]` (arvet) | `OnStatusMessage`, `EventCallback<string>`, tom, nej. Modtager succesbeskeden efter gem |
| `[CascadingParameter]` (arvet) | `AuthenticationStateTask`, `Task<AuthenticationState>?`, `null`, nej. Bruges til step-up og bruger-id |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnStatusMessage`, `EventCallback<string>`. Udløses, når `UpdateAsync` er lykkedes, også hvis genindlæsningen bagefter fejler. Udløses ikke ved afvisning, gem-fejl eller annullering |
| RenderFragment | Ingen |

## Tilstande

| Tilstand | Visning |
| ---- | ---- |
| loading | `.skeleton-card`, mens `settings` er `null` og der ingen fejl er |
| klar | Ét talfelt og "Gem" |
| saving | Gem har klassen `disabled` og `aria-disabled="true"`. Ingen spinner |
| step-up åben | `StepUpReAuthModal` vises. Gem er deaktiveret |
| fejl ved indlæsning | "Error: Policyen kunne ikke indlæses. …". Ingen skeleton eller formular |
| afvist værdi | Danger-besked (`role="alert"`) med servicens fejltekst |
| uventet fejl ved gem | "Error: Der opstod en fejl under gem. …" |
| rate limited | `AdminActionGuard.RateLimitedMessage` |
| ukendt bruger | `AdminActionGuard.UserUnknownMessage` |
| empty | Findes ikke. Manglende seed vises som fejl ved indlæsning |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IReAuthenticationPolicyAdminService` | Service | `GetAsync`, `UpdateAsync`, `MaxAllowedAgeMinutes` |
| `ReAuthenticationPolicyDto` | DTO | `MaxAgeMinutes` |
| `ILogger<ReAuthenticationPolicyEditor>` | Service | EventId 1074, 1260, 1261 |

Basisklassens services fremgår af JitElevationPolicyEditor.md.

Servicen gemmer først. Derefter kalder den `TriggerChange<ReAuthenticationPolicyOptions>()` og `AlertPolicyChangedAsync`.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `LoadAsync` | Intern (protected override) | ingen |
| `UpdateAsync` | Intern (protected override) | `userId: string` |
| `LogSaveRejected` | Intern (protected override) | `reason: string` |
| `LogLoadFailed`, `LogSaveFailed` | Intern (protected override) | `exception: Exception` |
| `ReAuthPolicySaveFailed` | Intern (private, LoggerMessage) | `logger: ILogger`, `Reason: string` |
| `ReAuthPolicyLoadFailed`, `ReAuthPolicySaveUnexpectedFailure` | Intern (private, LoggerMessage) | `logger: ILogger`, `exception: Exception` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1074 | `ReAuthPolicySaveFailed` | Information | findes |
| 1260 | `ReAuthPolicyLoadFailed` | Error | findes |
| 1261 | `ReAuthPolicySaveUnexpectedFailure` | Error | findes |
| 1039 | `AdminActionRateLimited` (`AdminActionRateLimiter`) | Warning | findes |
| 2003 | `SecurityPolicyChanged` (`SecurityAlertService`) | Warning | findes i koden, mangler i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: `SavedMessage`, `LoadAsync`, `UpdateAsync`, `LogSaveRejected`
* Udeladt: private felter, konstanter, `[Inject]`-properties og LoggerMessage-metoder
* Allerede dokumenteret: klassen, `LogLoadFailed`, `LogSaveFailed` (`inheritdoc`)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `.razor` l. 32 | Dublet | To `<p class="help">` efter hinanden med næsten samme tekst. Brugeren ser begge | Slet den anden (uden intervallet). `ReAuthenticationPolicyEditor_HelpText_StatesAllowedRange` tester den første og påvirkes ikke |
| D2 | `.razor.css` l. 2-5 | Dublet | `.security-policy-editor` svarer til den globale `.stack-md` | Brug `class="card stack-md"` og slet `.razor.css`, eller brug `Card`-komponenten (parametre ikke kontrolleret) |
| D3 | `.razor` l. 9-12 | Manglende komponent | Håndskrevet `.status-message`-markup | Brug `StatusMessage` (parametre ikke kontrolleret) |
| D4 | `.razor` l. 19-22 | Manglende komponent | Håndskrevet skeleton med `aria-hidden`. Skærmlæsere får ingen besked om indlæsning | `SkeletonCard` (Appendiks A, ikke i Komponent-Index) og en `.sr-only`-tekst |
| D5 | `.razor` l. 28-33 | Manglende komponent | Håndskrevet felt. Hjælpeteksten er ikke koblet med `aria-describedby` | `FormField` (Appendiks A, ikke i Komponent-Index). Ellers tilføj `id` og `aria-describedby` |
| D6 | `.razor` l. 37-40 | Manglende komponent | Håndskrevet knap uden loading-state | `Button` (parametre ikke kontrolleret) |
| D7 | `.razor` l. 30 | Hardkodning | `min="1"` er en literal, mens `max` kommer fra kontrakten | Tilføj `MinAllowedAgeMinutes` i `IReAuthenticationPolicyAdminService` og brug den i editor og service |
| D8 | `PolicyEditorBase.cs`, `AdminActionGuard.cs` | Hardkodning | Engelsk præfiks "Error: " i dansk brugertekst (Appendiks A 1.1) | Fjern præfikset eller brug "Fejl: ". Testene rettes samtidig |

## Åbne punkter
* Policyen gemmes før options-genindlæsning og sikkerhedsalarm. Fejler de, vises "fejl under gem", selvom ændringen er gemt.
* SMTP-transportfejl og timeout kastes ikke videre. Forkert konfiguration (fx ugyldig afsenderadresse) kan derimod kaste.
* Negativ SMTP-port giver `ArgumentOutOfRangeException` efter gem. Den vises og logges (1074) som en afvist værdi. Udledt af koden, ikke testet.
* Fejler genindlæsningen efter et gem, vises indlæsningsfejlen sammen med succesbeskeden.
* `ex.Message` fra `ArgumentOutOfRangeException` får ` (Parameter 'update')` tilføjet, som brugeren ser.
* Ukendt bruger ved gem logges ikke. Gælder alle seks editors.
