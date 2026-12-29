# Dokumentation: StepUpReAuthModal

| Felt | Værdi |
| ---- | ---- |
| Bruges af | AdminSubscriptionManagementPage (`/admin/subscriptions`): BasePriceMatrixEditor, VolumeDiscountEditor, AddOnEditor<br>AdminSecurityPolicyPage (`/admin/security-policies`): JitElevationPolicyEditor, ReAuthenticationPolicyEditor, ReAuthFailureTrackerEditor, AdminApiRateLimitEditor, LoginRateLimitEditor, AuditLogExportJobPolicyEditor<br>AdminJitRequestsPage (`/admin/jit-requests`): JitElevationApprovalQueue<br>AdminAuditLogPage (`/admin/audit-log`): AuditLogExportPanel |
| Filer | `Components\Account\Shared\StepUpReAuthModal.razor`, `.razor.cs` |
| Namespace | `MyGardenPlanner2026.Components.Account.Shared` |
| Render mode | Arvet (ingen egen `@rendermode`; forudsætter InteractiveServer) |
| Adgang | Arves fra forælder. Komponenten har ingen egne adgangstjek; den verificerer adgangskode og evt. TOTP for den aktuelle bruger. |

## Funktionalitet
Modal til step-up re-autentificering før følsomme handlinger. Brugeren bekræfter adgangskode og, hvis 2FA er slået til, en kode fra godkender-appen.

## Primære filer
StepUpReAuthModal.razor / .razor.cs

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| StepUpReAuthModal | Kun framework: `EditForm`, `DataAnnotationsValidator`, `InputText`, `ValidationMessage` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Parameter | `IsOpen`: `bool`, `false`, nej. Viser modalen. |
| Parameter | `OnCancel`: `EventCallback`, tom, nej. Annullering. |
| Parameter | `OnReAuthenticated`: `EventCallback`, tom, nej. Gennemført verifikation. |
| CascadingParameter (private) | `AuthenticationStateTask`: `Task<AuthenticationState>?`. Bruges til at finde den aktuelle bruger. |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnReAuthenticated`: efter korrekt adgangskode (og TOTP), når re-auth er markeret og fejltælleren ryddet. |
| Event | `OnCancel`: ved "Annullér" eller Esc (Esc ignoreres under verifikation). Klik på baggrunden gør intet. |

## Tilstande

| Tilstand | Visning |
| ---- | ---- |
| Lukket | Intet renderes. |
| Åben | Adgangskodefelt med initialt fokus. Fokus-trap aktiv. |
| Åben med 2FA | Feltet "Godkendelseskode" vises også. |
| Verificerer (`isVerifying`) | Begge knapper disabled, spinner på "Bekræft". |
| Valideringsfejl | "Adgangskode er påkrævet." |
| Fejl (`errorMessage`) | Ukendt bruger, forkert adgangskode, manglende kode eller ugyldig kode. |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IFocusTrapService` | Service | Via `FocusTrapScope` |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserAsync`, `GetTwoFactorEnabledAsync`, `CheckPasswordAsync`, `VerifyTwoFactorTokenAsync`, `Options.Tokens.AuthenticatorTokenProvider` |
| `IReAuthenticationService` | Service | `MarkReAuthenticated` |
| `IReAuthFailureTracker` | Service | `RecordFailureAsync`, `ClearFailuresAsync` |
| `ICurrentUserAccessor` | Kontrakt | `GetCurrent().IpAddress` |
| `ILogger<StepUpReAuthModal>` | Service | Se Logging |
| `ApplicationUser` | Entitet | `Id` |
| `InputModel` | Intern formularmodel (private) | `Password`, `TwoFactorCode` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `FocusTrapScope.SyncAsync` / `DisposeAsync` | Ekstern (`Components\Foundation`) | `shouldBeActive: bool`, `container: ElementReference` |
| `LoadCurrentUserStateAsync` | Intern | – |
| `RecordFailureAsync` | Intern | – |
| `ResetForm` | Intern | – |

`StepUpGuard` styrer komponenten hos forælderen (`ShowModal`, `ExecutePendingActionAsync`, `Cancel`), men bruges ikke af komponenten selv. Den dokumenteres med BasePriceMatrixEditor.

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | – | – | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1035 | `WrongPasswordAttempt` | Warning | findes |
| 1036 | `InvalidTwoFactorCodeAttempt` | Warning | findes |
| 1037 | `ReAuthenticationSucceeded` | Information | findes |
| 1038 | `CurrentUserCouldNotBeResolved` | Warning | findes |

Ingen mangler vurderet nødvendige og ingen dubletter. Ingen logging-PR. 1253 er fortsat ledig.

## XML-dokumentation
* Opdaterede medlemmer: `IsOpen`, `OnCancel`, `OnReAuthenticated`, `OnParametersSetAsync`, `LoadCurrentUserStateAsync`, `VerifyAsync`, `RecordFailureAsync`, `CancelAsync`, `ResetForm`, `OnAfterRenderAsync`, `DisposeAsync`, `HandleKeyDownAsync`, `InputModel` (+ `Password`, `TwoFactorCode`)
* Udeladt (internal/protected/private): injicerede services, `AuthenticationStateTask`, felter, `FocusTrap` og `[LoggerMessage]`-metoder (ikke bedt om). Klassens eksisterende summary er uændret.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `StepUpReAuthModal.razor` l. 39-45 | Manglende komponent | Begge knapper og spinneren er håndskrevet. `Button` har `Loading` og `Disabled`. | `<Button Variant="Button.ButtonVariant.Secondary" OnClick="CancelAsync" Disabled="isVerifying">` og `<Button Type="submit" Loading="isVerifying">`. |
| D2 | `StepUpReAuthModal.razor` l. 32-35 | Manglende komponent | Fejlbeskeden er håndskrevet, selv om `StatusMessage` findes. Komponentens parametre er ikke sammenholdt her. | Brug `StatusMessage` (danger, scope form) og bevar `role="alert"`. |
| D3 | `StepUpReAuthModal.razor` l. 13-47 | Manglende komponent | `EditForm` er ét grid-element i `.confirm-dialog`, så felter, fejl og knapper får ikke dialogens `gap`. Ikke verificeret visuelt. | `class="stack-md"` på `EditForm`. |
| D4 | `StepUpReAuthModal.razor` l. 16-28 | Manglende komponent | Felterne mangler `aria-describedby` til fejltekst (krav for `FormField` i Appendiks A). `FormField` står ikke i Komponent-Index. | Tilføj `aria-describedby` nu; brug `FormField`, når den findes. |
| D5 | `wwwroot/03-components/dialogs-drawers.css` l. 9, 12, 21, 43 | Hardkodning | `rgba(0,0,0,0.4)`, `z-index: 1060`, `max-width: 480px`, `line-height: 1.5`. `.drawer-backdrop` bruger en anden backdrop-farve. | Tokens til backdrop, z-index og dialogbredde; `var(--mgp-line-height-base)` (1.55). |
| D6 | `wwwroot/02-base/bootstrap-overrides.css` (`.btn-spinner`) | Dublet | `.btn` har `gap`, og `.btn-spinner` har `margin-right`, begge `--mgp-space-xs`. Afstanden bliver dobbelt. | Fjern `margin-right` på `.btn-spinner` efter tjek af brug uden for `.btn`. |
| D7 | `wwwroot/03-components/print.css` | Manglende komponent (afvigelse fra Appendiks A) | Dialoger skal skjules på print, men `.confirm-dialog-backdrop` er ikke i listen. | Tilføj `.confirm-dialog-backdrop` til `display: none`-reglen. |

## Åbne punkter
Udledt af koden, ikke testet.

* **Sikkerhed, mulig omgåelse af TOTP:** `currentUser` sættes, før `GetTwoFactorEnabledAsync` er færdig. Indsendes formularen i det vindue, er `requiresTwoFactor` stadig `false`. Forslag: hent begge værdier i lokale variabler og tildel dem samlet. Bør have en bUnit-test.
* **Sikkerhed, ingen lockout:** `CheckPasswordAsync` tæller ikke Identitys lockout op. `IReAuthFailureTracker` udsender kun alarm og blokerer ikke.
* Brugere uden lokal adgangskode (kun eksternt login/passkey) kan ikke gennemføre step-up.
* `wasOpen` sættes efter `await`. En ny render fra forælderen imens kan starte endnu en indlæsning.
* Fejler `ClearFailuresAsync`, er re-auth allerede markeret, men `OnReAuthenticated` udløses ikke.
* Fejlteksterne starter med "Error: " i en dansk brugerflade.
* Sprog i dialogen: "sidst logget ind" bør være "sidst loggede ind".
