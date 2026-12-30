# Dokumentation: BasePriceMatrixEditor

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `AdminSubscriptionManagementPage` (`/admin/subscriptions`, fanen "Basispriser") |
| Filer | `Components\Domain\Admin\BasePriceMatrixEditor.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Admin` |
| Render mode | Arvet (`InteractiveServer` fra siden) |
| Adgang | Ingen `[Authorize]` i komponenten; visning arves fra forælder (`RequireGlobalAdmin`). "Gem" kræver egne tjek: step-up (`RequireRecentAuthenticationPolicy`) og derefter rate limit (`AdminActionGuard`). |

## Funktionalitet
Viser basispriser (årlig, månedlig, perpetual) pr. lag og adgangskategori i en redigerbar tabel. Hver række gemmes for sig; servicen opretter aldrig nye rækker.

## Primære filer
BasePriceMatrixEditor.razor / .razor.cs / .razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `StepUpReAuthModal` (`Components\Account\Shared`) | `IsOpen`, `OnReAuthenticated`, `OnCancel`, bundet til `StepUpGuard`. Egen `.md`. |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Parameter | `OnStatusMessage`: `EventCallback<string>`, tom som default, ikke `EditorRequired`. Modtager succesbeskeden efter gem. |
| CascadingParameter (private) | `AuthenticationStateTask`: `Task<AuthenticationState>?`, default `null`. Ved `null` anses re-auth for ikke gennemført, og modalen vises. |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnStatusMessage`: udløses efter vellykket gem og genindlæsning med "Basispris for '{Name}' er opdateret." |
| RenderFragment | Ingen |

## Tilstande

| Tilstande | Visning |
| ---- | ---- |
| loading | Ingen indikator. Tabellen har ingen rækker, indtil data er hentet. |
| empty | Kun tabelhoved, ingen tekst. |
| error | `status-danger` over tabellen (`errorMessage`): rate limit, ukendt bruger eller `InvalidOperationException`. |
| step-up | `StepUpReAuthModal` vises; gem-handlingen udføres efter godkendelse. |
| saving / disabled | Ingen. "Gem" kan klikkes igen, mens der gemmes. |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `ISubscriptionTierAdminService` | Service | `GetAllTiersAsync()`, `UpdateTierAsync(update)` |
| `IAuthorizationService` | Service (framework) | Gives til `StepUpGuard` |
| `IAdminActionRateLimiter` | Kontrakt | Gives til `AdminActionGuard` |
| `ILogger<BasePriceMatrixEditor>` | Service (framework) | `TierPriceUpdateFailed` |
| `SubscriptionTierAdminDto` | DTO | `Id`, `Level`, `AccessCategory`, `Name`, `AnnualPrice`, `MonthlyPrice`, `PerpetualPrice` |
| `SubscriptionTierUpdateDto` | DTO | `Id`, `AnnualPrice`, `MonthlyPrice`, `PerpetualPrice` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `LoadAsync` | Intern | Ingen |
| `SaveTierAsync` | Intern | `tierId: Guid` |
| `SaveTierCoreAsync` | Intern | `tierId: Guid` |
| `ParseDecimal` | Intern | `value: object?` |
| `StepUpGuard` | Ekstern | ctor: `authorizationService: IAuthorizationService`, `policyName: string`. `RunAsync(authenticationStateTask, action)`, `ExecutePendingActionAsync()`, `Cancel()`, `ShowModal` |
| `AdminActionGuard` | Ekstern | ctor: `rateLimiter: IAdminActionRateLimiter`. `RunAsync(authenticationStateTask, action, onRejected)` |
| `ToDisplayName` | Ekstern | `level: GardenAccessLevel` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1069 | `TierPriceUpdateFailed` | Information | findes |
| 1253 | `TierPriceUpdateUnexpectedFailure` | Error | mangler |
| 1254 | `TierPriceLoadFailed` | Error | mangler |

Ingen dublerede EventIds. Når rækken ikke findes, logger servicen 1054 og komponenten 1069 (to lag, samme hændelse).

## XML-dokumentation
* Opdaterede medlemmer: `OnStatusMessage`, `OnInitializedAsync`, `LoadAsync`, `SaveTierAsync`, `SaveTierCoreAsync`, `ParseDecimal`
* Udeladt (internal/protected/private): `[Inject]`-properties, `AuthenticationStateTask`, felter og `TierPriceUpdateFailed` (ikke ønsket). Klassen har allerede XML-doc.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `.razor.css` l. 2-5 | Dublet | `.base-price-matrix-editor` svarer præcist til den globale `.stack-md`. | Brug `class="stack-md"` og slet CSS-filen. |
| D2 | `.razor` l. 7-13 | Manglende komponent | Håndskrevet fejlboks. `StatusMessage` (`Account\Shared`) kan **ikke** bruges her, da den kræver `HttpContext` (statisk SSR). | Ny fælles, interaktiv-sikker statusbesked-komponent. |
| D3 | `.razor` l. 32 (`@tier.AccessCategory`) | Manglende komponent | Enum vises på engelsk (fx "ViewerPlus"). `AccessCategoryExtensions.ToDisplayName()` findes. | `@tier.AccessCategory.ToDisplayName()`. |
| D4 | `.razor` l. 52-54 | Manglende komponent | Rå `<button>` i stedet for `Button`. Ingen `saving`/`loading`-tilstand (Appendiks A). Alle knapper har samme navn, "Gem". | `<Button Size="Button.ButtonSize.Small" Loading="…" AriaLabel="@($"Gem priser for {tier.Name}")">`. |
| D5 | `.razor` l. 16 | Manglende komponent | Tabellen har hverken `.data-table-responsive-stacked` eller `data-label`. Appendiks A: tabeller stables på mobil; denne editor er "kun desktop/tablet", men intet håndhæver det. | Vælg ét: stacked-klasse + `data-label`, eller opdatér Appendiks A. |

## Åbne punkter
* **Mulig fejl:** Tomt eller ugyldigt felt bliver til `0` og kan gemmes. Negative værdier afvises hverken i komponent eller service (`min="0"` håndhæves ikke uden formularvalidering).
* Efter gem genindlæses alle rækker. Ikke-gemte ændringer i andre rækker går tabt.
* Andre exceptions end `InvalidOperationException` (fx databasefejl) fanges ikke.
* `ex.Message` fra enhver `InvalidOperationException` vises direkte til brugeren.
* Priser gemmes med præcision (18,2). Der er ingen concurrency-kontrol.
* Fejler en gem, kan en tidligere succesbesked på siden stå sammen med fejlen.
* `OnInitializedAsync` kører formentlig to gange pga. prerendering (ikke verificeret).
* `RequireRecentAuthenticationHandler` er ikke læst.
* `StepUpGuard.RunAsync` og `AdminActionGuard.RunAsync` har summary, men mangler param- og exception-tags.
* `admin-subscriptions.md` D3 foreslår `StatusMessage` i editorerne. Det bør rettes, jf. D2.
