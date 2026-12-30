# Dokumentation: VolumeDiscountEditor

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `AdminSubscriptionManagementPage` (`/admin/subscriptions`, fanen "Volumen-rabatter") |
| Filer | `Components\Domain\Admin\VolumeDiscountEditor.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Admin` |
| Render mode | Arvet (`InteractiveServer` fra siden) |
| Adgang | Intet eget `[Authorize]`; adgang arves fra siden (`RequireGlobalAdmin`). Alle mutationer kræver desuden step-up re-autentificering og rate limit-kvote. Læsning kræver ingen af delene. |

## Funktionalitet
Viser og redigerer volumenrabat-trapperne (min./max. haver og pris-multiplikator).
Brugeren kan gemme, slette og tilføje trin samt nulstille til standardkataloget.

## Primære filer
VolumeDiscountEditor.razor / .razor.cs / .razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `VolumeDiscountEditor` | `StepUpReAuthModal` (`Components\Account\Shared`) |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| Parameter | `OnStatusMessage`: `EventCallback<string>`, ingen default, ikke `EditorRequired`. Modtager succesbeskeder. |
| CascadingParameter | `AuthenticationStateTask`: `Task<AuthenticationState>?` (private). Bruges af step-up og rate limiting. Er den `null`, kræves altid step-up. |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnStatusMessage`, `EventCallback<string>`. Udløses efter gennemført gem, tilføj, slet og nulstil. |
| RenderFragment | Ingen |

## Tilstande

| Tilstande | Beskrivelse |
| ---- | ---- |
| loading | Ingen indikator. Tabellen er tom, mens data hentes. |
| empty | Ingen tom-tilstand. Kun tabeloverskrifter vises. |
| error | `errorMessage` vises øverst (`status-danger`, `role="alert"`): afvisning fra servicen, rate limit eller ukendt bruger. |
| confirm | `showResetConfirm` viser inline-bekræftelse i danger zone. |
| step-up | `StepUpReAuthModal` vises, når re-autentificeringen ikke er gyldig. |
| disabled | Ingen. Knapperne er aktive under igangværende kald. |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IGardenVolumeDiscountAdminService` | Service | `GetAllAsync`, `SaveAsync`, `DeleteAsync`, `ResetToDefaultAsync` |
| `IAuthorizationService` | Service | Via `StepUpGuard` (`AuthorizeAsync`) |
| `IAdminActionRateLimiter` | Service | Via `AdminActionGuard` (`TryAcquireAsync`) |
| `ILogger<VolumeDiscountEditor>` | Service | EventId 1070-1072 |
| `GardenVolumeDiscountTierDto` | DTO | `Id`, `MinGardens`, `MaxGardens`, `PriceMultiplier` |
| `GardenVolumeDiscountTierUpsertDto` | DTO | `Id` (`null` = nyt trin), `MinGardens`, `MaxGardens`, `PriceMultiplier` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `StepUpGuard` | Ekstern | `authorizationService: IAuthorizationService`, `policyName: string` |
| `AdminActionGuard` | Ekstern | `rateLimiter: IAdminActionRateLimiter` |
| `ParseDecimal` | Intern | `value: object?` |
| `ParseInt` | Intern | `value: object?` |
| `ParseNullableInt` | Intern | `value: object?` |

Rækkefølge ved mutation: `StepUpGuard.RunAsync` → `AdminActionGuard.RunAsync` → `...CoreAsync`.

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | - | - | - |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1070 | `VolumeDiscountUpdateFailed` | Information | findes |
| 1071 | `VolumeDiscountCreateFailed` | Information | findes |
| 1072 | `VolumeDiscountDeleteFailed` | Information | findes |
| 1255 | `VolumeDiscountLoadFailed` | Error | mangler (leveres i logging-PR): `LoadAsync` har ingen fejlhåndtering |
| 1256 | `VolumeDiscountResetFailed` | Error | mangler (leveres i logging-PR): `ConfirmResetCoreAsync` har ingen fejlhåndtering |

Ingen dubletter for 1070-1072. Rate limit-afvisning logges af `AdminActionRateLimiter` (1039).

## XML-dokumentation
* Opdaterede medlemmer: klassen, `OnStatusMessage`, `OnInitializedAsync`, `LoadAsync`, `SaveExistingAsync`, `AddNewAsync`, `DeleteAsync`, `ConfirmResetAsync`, `SaveExistingCoreAsync`, `AddNewCoreAsync`, `DeleteCoreAsync`, `RequestReset`, `CancelReset`, `ConfirmResetCoreAsync`, `ParseDecimal`, `ParseInt`, `ParseNullableInt`
* Udeladt (private): `[Inject]`-properties, `AuthenticationStateTask`, felter og `[LoggerMessage]`-metoder. Ikke bedt om.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `.razor.css` l. 2-5 | Dublet | `.volume-discount-editor` (grid + `--mgp-space-lg`) svarer til `.stack-lg`. | Brug `stack-lg` og slet CSS-filen. |
| D2 | `.razor` l. 48-49, 83, 97-98, 103 | Manglende komponent | Knapper er rå `<button>`. | `Button` med `Variant`, `Size`, `OnClick`. Behold `id="add-tier"` og klasserne, da testene bruger dem. |
| D3 | `.razor` l. 9-12 | Manglende komponent | Fejlbeskeden er håndskrevet. | `StatusMessage` (parametre ikke læst). |
| D4 | `.razor` l. 47 | Dublet (forkert brug) | `.btn-row` sætter `display:flex` på en `<td>`, så cellen ikke længere er en tabelcelle. | Læg en `<div class="btn-row">` inde i `<td>`. |
| D5 | `.razor` l. 15-55 | Manglende komponent | Afvigelse fra Appendiks A (`DataTable`, mobil): ingen stacked rows; cellerne mangler `data-label`. | `data-table-responsive-stacked` og `data-label`. |
| D6 | `.razor` l. 49 | Manglende komponent | "Slet" udføres uden bekræftelse (med gyldig step-up). | `InlineConfirm`-mønster eller `ConfirmDialog`. |
| D7 | `.razor` l. 30-49 | Accessibility | Alle rækker har samme labels og knaptekster. | Tilføj trinnet i label/`aria-label`, fx "Slet trin fra 11 haver". |
| D8 | `.razor` l. 58 | Accessibility | `<h4 class="h6">` springer overskriftsniveauer over (sidens `h1`). | `<h2 class="h6">`. |
| D9 | `.razor` l. 87-105 | Afvigelse | `DangerZone` kan ikke foldes sammen, og `card-description` bruges uden for et kort. | Sammenfoldelig variant; brug `form-intro`. |

## Åbne punkter
Fejl udledt af koden (ikke afprøvet; kun rapport):

1. **Ugyldige værdier kan gemmes.** Tomt felt giver `0` i `ParseInt`/`ParseDecimal`. `SaveAsync` validerer hverken `MinGardens >= 1` eller multiplikator 0-1. Databasekonfigurationen (`GardenVolumeDiscountTierConfig`) har kun nøgle og filtreret unikt indeks på `MinGardens`, ingen check constraints (migrationer ikke læst). En multiplikator på 0 giver dermed gratis pris.
2. **Ubehandlet exception.** `ParseNullableInt` bruger `int.Parse`. Input som `1.5` eller `1e3` i et max-felt giver `FormatException`.
3. **Max-feltet nulstilles ikke visuelt.** `#new-max` har ingen `value`-binding. Efter "Tilføj trappe" kan feltet vise den gamle værdi, mens `newMaxGardens` er `null`.
4. **Nulstil er ikke atomisk.** `ResetToDefaultAsync` gemmer to gange. Fejler anden gemning, er tabellen tom.
5. `ConfirmResetCoreAsync` rydder ikke `errorMessage`, så en gammel fejl kan stå efter en vellykket nulstilling.
6. Guard-beskeder vises med præfikset "Error:" i UI'et.
7. `LoadAsync` efter en mutation overskriver ikke-gemte ændringer i andre rækker.
