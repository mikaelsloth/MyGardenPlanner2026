# Dokumentation: AddOnEditor

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `AdminSubscriptionManagementPage` (`/admin/subscriptions`, fanen "Tilkøbsmoduler") |
| Filer | `Components\Domain\Admin\AddOnEditor.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Admin` |
| Render mode | Arvet (`InteractiveServer` fra siden) |
| Adgang | Arves fra forælder (`RequireGlobalAdmin`). Egne tjek pr. mutation: step-up re-autentificering (`StepUpGuard`) og derefter rate limit (`AdminActionGuard`). |

## Funktionalitet
Redigerer, opretter, sletter og nulstiller tilkøbsmoduler og deres priser (årlig, månedlig, perpetual).
Succes meldes til forælderen via `OnStatusMessage`; fejl vises i komponenten.

## Primære filer
AddOnEditor.razor / .razor.cs / .razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `StepUpReAuthModal` (`Components\Account\Shared`) | `IsOpen`, `OnReAuthenticated`, `OnCancel`, bundet til `stepUpGuard` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `OnStatusMessage` | `EventCallback<string>`, tom som default, ikke `EditorRequired`. Modtager succesbeskeden. |
| `AuthenticationStateTask` | `[CascadingParameter]` (private), `Task<AuthenticationState>?`, `null`. Ved `null` åbnes step-up-modalen. |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `OnStatusMessage` | `EventCallback<string>`. Udløses efter vellykket opdatering, oprettelse, sletning og nulstilling. |

## Tilstande

| Tilstand | Visning |
| ---- | ---- |
| loading | Ingen indikator. Tabellen er tom, mens data hentes. |
| empty | Ingen empty state. Kun tabelhovedet vises. |
| error | `errorMessage` i `.status-danger` øverst (`role="alert"`). |
| disabled | Ingen. Knapperne er aktive, mens en handling kører. |
| bekræft nulstilling | `showResetConfirm` viser `.inline-confirm`. |
| step-up | `StepUpReAuthModal` åbnes. Handlingen udføres efter godkendelse og kasseres ved annullering. |

## Services, kontrakter og DTO'er

| Navn | Type | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `ISubscriptionAddOnAdminService` | Service | `GetAllAsync`, `SaveAsync`, `DeleteAsync`, `ResetToDefaultAsync` |
| `IAuthorizationService` | Service | Bruges via `StepUpGuard` (`RequireRecentAuthenticationPolicy`) |
| `IAdminActionRateLimiter` | Service | Bruges via `AdminActionGuard` (`TryAcquireAsync`) |
| `ILogger<AddOnEditor>` | Service | EventId 1066-1068 |
| `SubscriptionAddOnDto` | DTO | `Id`, `Type`, `Name`, `UnitDescription`, `AnnualPrice`, `MonthlyPrice`, `PerpetualPrice` |
| `SubscriptionAddOnUpsertDto` | DTO | Samme felter; `Id = null` ved oprettelse |
| `AddOnType` | Enum | `BedforslagNiveau2`, `BedeINiveau2`, `PlanlagteBedeNiveau3`, `ArtefaktpakkeA`, `ArtefaktpakkeB` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `LoadAsync` | Intern | Ingen |
| `SaveExistingAsync` / `SaveExistingCoreAsync` | Intern | `addOnId: Guid` |
| `AddNewAsync` / `AddNewCoreAsync` | Intern | Ingen |
| `DeleteAsync` / `DeleteCoreAsync` | Intern | `id: Guid` |
| `ConfirmResetAsync` / `ConfirmResetCoreAsync` | Intern | Ingen |
| `RequestReset` / `CancelReset` | Intern | Ingen |
| `ParseDecimal` | Intern | `value: object?` |
| `StepUpGuard.RunAsync` | Ekstern | `authenticationStateTask: Task<AuthenticationState>?`, `action: Func<Task>` |
| `AdminActionGuard.RunAsync` | Ekstern | `authenticationStateTask`, `action: Func<Task>`, `onRejected: Action<string>?` |

## Links

| Målroute | Linktype | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | - | - | - |

## Logging

| EventId | Navn / metode | Niveau | Status |
| ---- | ---- | ---- | ---- |
| 1066 | `AddOnUpdateFailed` | Information | findes |
| 1067 | `AddOnCreateFailed` | Information | findes |
| 1068 | `AddOnDeleteFailed` | Information | findes |
| 1257 | `AddOnOperationFailed` (uventet fejl ved gem, opret, slet, nulstil) | Error | mangler (forslag) |

Servicen logger selv 1060-1064. Dublet typenavn og manglende tilkøb logges derfor både i service (1061/1062) og komponent (1066-1068). EventIds er ikke dubletter.

## XML-dokumentation
* Opdaterede medlemmer: `AddOnEditor`, `OnStatusMessage`, `OnInitializedAsync`, `LoadAsync`, `SaveExistingAsync`, `AddNewAsync`, `DeleteAsync`, `ConfirmResetAsync`, `SaveExistingCoreAsync`, `AddNewCoreAsync`, `DeleteCoreAsync`, `RequestReset`, `CancelReset`, `ConfirmResetCoreAsync`, `ParseDecimal`
* Udeladt (private): `[Inject]`-properties, `AuthenticationStateTask`, felter og `[LoggerMessage]`-metoder (ikke bedt om)

## Designfund

| ID | Fil / linje | Kategori | Beskrivelse | Forslag |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `AddOnEditor.razor.css` l. 2-5 | Dublet | `.add-on-editor` (grid, gap `--mgp-space-lg`) svarer til `.stack-lg`. | Brug `stack-lg` og slet CSS-filen. |
| D2 | `.razor` l. 6 | Dublet | `data-density="default"` svarer til `:root`-værdierne, medmindre en forælder sætter en anden tæthed. | Fjern attributten. |
| D3 | l. 7-13 | Manglende komponent | Håndskrevet fejlbesked. `Account\Shared\StatusMessage` kan ikke bruges her: den kræver statisk SSR (`HttpContext`). | Interaktiv feedback-`StatusMessage` jf. Appendiks A (variant `danger`, scope `section`). |
| D4 | l. 15-71 | Manglende komponent (Appendiks A) | Tabellen mangler `data-table-responsive-stacked` og `data-label`, så den stables ikke på mobil. | Tilføj klassen og `data-label` pr. `td`. |
| D5 | l. 32, 81 | Manglende komponent (Appendiks A) | Enum-navne (`BedforslagNiveau2`) vises til brugeren. | `ToDisplayName()`-extension for `AddOnType` med danske navne. |
| D6 | l. 34-59 | Manglende komponent (accessibility) | Skærmlæser-labels er ens i alle rækker ("Navn", "Enhed" osv.). | Medtag tilkøbets navn, fx "Navn for Artefaktpakke A". |
| D7 | l. 63 | Dublet | `.btn-row` sætter `display: flex` direkte på `td` og bryder cellelayoutet. | Læg en `div.btn-row` inde i `td`. |
| D8 | l. 64-65, 113, 127-133 | Manglende komponent | Rå `<button>` i stedet for `Button`. Ingen loading-tilstand, så dobbeltklik er muligt. | `<Button Variant Size Loading OnClick>`. |
| D9 | l. 65 | Manglende komponent | "Slet" udføres uden bekræftelse (kun step-up, hvis re-auth er udløbet). | `ConfirmDialog` med tilkøbets navn i `Message`. |
| D10 | l. 123-129 | Manglende komponent | Håndskrevet `.inline-confirm` til en handling, der fjerner hele kataloget. | `ConfirmDialog` med `ImpactNote`. |
| D11 | l. 73-74, 117-118 | Manglende komponent (accessibility) | `h4.h6` springer overskriftsniveauer over. Danger zone-titlen er en `div`. `FormSection` bruges ikke (parametre ikke læst). | Brug `h2.h6` eller `FormSection`, og gør danger-titlen til en overskrift. |
| D12 | l. 119-121 | Hardkodning | `.card-description` bruges uden for et kort, og teksten henviser brugeren til den interne fil `Prismatrix.md`. | Brug `.form-intro` og fjern filnavnet. |

## Åbne punkter
Observationer i koden. Ikke ændret og ikke testet.

* **Tavs nulpris:** `ParseDecimal` giver `0` for tomt eller ugyldigt input, og værdien kan gemmes.
* **Manglende validering:** `min="0"` håndhæves ikke i C# eller i servicen, så negative priser og tomt navn kan gemmes. Inputs har ingen `maxlength` (databasen: 150/200).
* **Tab af ændringer:** `LoadAsync` efter en handling overskriver ikke-gemte ændringer i andre rækker.
* **Nulstilling er ikke atomar:** `ResetToDefaultAsync` kalder `SaveChangesAsync` to gange. Fejler nummer to, står kataloget tomt. Ret i servicen (én transaktion).
* **Ufangede fejl:** Kun `InvalidOperationException` fanges (slet ikke i nulstilling). Andre fejl rammer circuit'en.
* **Typevalg:** `newType` nulstilles ikke efter oprettelse, og standardvalget kan allerede være i brug.
* **Testdækning:** `AddOnEditorTests` dækker visning, gem, opret, step-up og rate limit. Vellykket sletning/nulstilling, `OnStatusMessage` og servicefejl er ikke dækket.
* `Logging Event Ids.md` (vedhæftet) slutter ved 1252. 1253-1256 er antaget brugt i umergede branches.