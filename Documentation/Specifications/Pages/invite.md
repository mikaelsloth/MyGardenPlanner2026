# Dokumentation: InviteAcceptancePage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/invite` (query: `?token=<rå invitations-token>`) |
| Filer | `Components\Pages\InviteAcceptancePage.razor`, `.razor.cs`, `.razor.css` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout`) |
| Render mode | `InteractiveServer` (sat på siden) |
| Adgang | Offentlig (ingen `[Authorize]`). Siden aflæser selv loginstatus. Accept kræver login og sender ellers brugeren til Login/Register. |

## Funktionalitet
Validerer et invitations-token og viser invitationen (have, rolle, niveau, udløb). Den inviterede kan acceptere som tilbudt eller, hvis `AllowSelfUpgrade`, selv betale for et højere niveau via `PricingCalculator` og `PaymentMockPage`.
Ikke-loggede brugere sendes til Login/Register med `ReturnUrl` tilbage til `/invite?token=…`. Ved succes navigeres til havens adgangsside.
Tilstande: `isLoading` (skeleton) → ugyldigt token (`EmptyState` Error) eller trinene `Details` / `ChooseAuthentication` / `Payment`.

## Primære filer
InviteAcceptancePage.razor / .razor.cs / .razor.css

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `EmptyState` (`Components\Foundation`) | Brugt: `Variant: EmptyStateVariant`, `IconClass: string`, `Title: string`, `Description: string?`. Ubrugt: `Inline: bool`, `HeadingLevel: int`, `ChildContent`, `Actions` | Ingen (næste iteration) |
| `RoleBadge` (`Components\Domain\Gardens`) | `Category: AccessCategory`, `IsOwner: bool` | Ingen (næste iteration) |
| `Button` (`Components\Foundation`) | Brugt: `Variant: ButtonVariant`, `Loading: bool`, `OnClick: EventCallback`, `ChildContent`. Ubrugt: `Size`, `Type`, `Disabled`, `AriaLabel`, `CssClass`, `AdditionalAttributes` | Ingen (næste iteration) |
| `FormSection` (`Components\Layout`) | Brugt: `Title: string?`, `Intro: string?`. Ubrugt: `HasError`, `Columns`, `ChildContent` | Ingen (næste iteration) |
| `PricingCalculator` (`Components\Domain\Subscriptions`) | `AllowedLevels: IReadOnlyList<GardenAccessLevel>?`, `AllowedCategories: IReadOnlyList<AccessCategory>?`, `InitialLevel: GardenAccessLevel?`, `InitialCategory: AccessCategory?`, `FixedActiveGardens: int?` (= 1), `FixedArchivedGardens: int?` (= 0), `ContinueButtonLabel: string?`, `OnContinue: EventCallback<PricingSelectionDto>`. Ubrugt: `InitialBillingCycle` | Ingen (næste iteration) |
| `PaymentMockPage` (`Components\Domain\Subscriptions`) | `GardenName: string`, `PriceResult: PricingCalculationResultDto`, `BillingCycle: BillingCycle`, `IsProcessing: bool`, `ErrorMessage: string?`, `OnConfirmPayment: EventCallback`. Ubrugt: `ConfirmButtonLabel` (se Åbne punkter) | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

Inline markup (ikke komponenter): skeleton-kort (`.skeleton-card`), `.status-message.status-danger.status-form` og rå `<button class="btn btn-ghost btn-sm">` (se Designfund).

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IOnboardingService` | Service | `ValidateInvitationTokenAsync(rawToken)`, `AcceptInvitationAsync(request)` |
| `IGardenAccessQueryService` | Service | `GetGardenSummaryAsync(gardenId)` |
| `NavigationManager` | Service (framework) | `ToAbsoluteUri`, `NavigateTo` |
| `AuthenticationState` (cascading `Task<AuthenticationState>?`) | Framework | `User.Identity.IsAuthenticated` |
| `InvitationValidationResultDto` | DTO | `IsValid`, `Invitation` |
| `GardenInvitationDto` | DTO | `GardenId`, `TargetLayer`, `TargetCategory`, `MaxAllowedLayer`, `MaxAllowedCategory`, `AllowSelfUpgrade`, `ExpiresUtc` |
| `GardenSummaryDto` | DTO | `Name` |
| `PricingSelectionDto` | DTO | `Level`, `Category`, `BillingCycle`, `AddOnQuantities`, `PriceResult` |
| `AcceptInvitationRequestDto` | DTO | Oprettes med `RawToken`, `UserId`, `GrantedLayer`, `GrantedCategory`, `UpgradeBillingCycle`, `AddOnQuantities` |
| `AcceptInvitationResultDto` | DTO | `GardenId` |
| `GardenAccessLevel`, `AccessCategory`, `BillingCycle` | Enums | Filtrering af tilladte niveauer/kategorier; `BillingCycle?` (null = ingen opgradering) |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `CurrentUserIdResolver.ResolveAsync` (`Components\Account\Shared`) | Ekstern | `authenticationStateTask: Task<AuthenticationState>?` |
| `GardenAccessLevelExtensions.ToDisplayName` | Ekstern | `level: GardenAccessLevel` |
| `QueryHelpers.AddQueryString` (`Microsoft.AspNetCore.WebUtilities`) | Ekstern (framework) | `uri: string`, `name: string`, `value: string?` |
| `AcceptBaselineAsync` | Intern (private) | Ingen |
| `HandleUpgradeContinueAsync` | Intern (private) | `selection: PricingSelectionDto` |
| `BackToDetails` | Intern (private) | Ingen |
| `ContinueToRegisterAsync` / `ContinueToLoginAsync` | Intern (private) | Ingen |
| `RedirectToAuthenticationAsync` | Intern (private) | `authPath: string` |
| `ConfirmUpgradePaymentAsync` | Intern (private) | Ingen |
| `AcceptAsync` | Intern (private) | `grantedLayer: GardenAccessLevel`, `grantedCategory: AccessCategory`, `upgradeBillingCycle: BillingCycle?`, `addOnQuantities: IReadOnlyDictionary<Guid, int>` |
| `DanishCulture` | Intern (private static) | `CultureInfo("da-DK")`, bruges til udløbsdato |
| `ILogger<InviteAcceptancePage>` | Service (framework) | `InvitationAcceptFailed` (EventId 1241) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/Account/Register` | NavigateTo (`forceLoad: true`) | Trin `ChooseAuthentication`, klik "Opret ny konto" | `ReturnUrl` = absolut `/invite?token=<token>` |
| `/Account/Login` | NavigateTo (`forceLoad: true`) | Trin `ChooseAuthentication`, klik "Jeg har allerede en konto — Log ind" | `ReturnUrl` = absolut `/invite?token=<token>` |
| `/gardens/{GardenId}/access` | NavigateTo | Efter vellykket `AcceptInvitationAsync` (uden `forceLoad`) | `GardenId` fra `AcceptInvitationResultDto` |

Ingen `href` eller `NavLink` på siden. Links i layoutet dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1241 | `InvitationAcceptFailed` (`AcceptAsync`, catch af `InvalidOperationException`) | Warning | Findes. Delvist overlap med 1109 `InvitationAcceptanceRejected` i `OnboardingService` (samme afvisninger, andet niveau og kilde). |

## XML-dokumentation
* Opdaterede medlemmer: `InviteAcceptancePage` (klasse, summary omskrevet), `Token`, `OnInitializedAsync`, `AcceptBaselineAsync`, `HandleUpgradeContinueAsync`, `BackToDetails`, `RedirectToAuthenticationAsync`, `ConfirmUpgradePaymentAsync`, `AcceptAsync`
* Udeladt (internal/protected/private): `ContinueToRegisterAsync` og `ContinueToLoginAsync` (tynde wrappers, ikke bedt om), `InviteStep` (enum), `DanishCulture`, felter, `OnboardingService`/`QueryService`/`NavigationManager`/`AuthenticationStateTask` (`[Inject]`/`[CascadingParameter]`, private)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `InviteAcceptancePage.razor` l. 9 (`container-fluid px-3 px-md-4`) | Hardkodning | Bootstrap-container med hardkodet horisontal padding. `.public-main-content` giver allerede indrykning via `--mgp-page-x`, så indrykningen lægges to gange (samme mønster som D1 i terms.md). | Fjern `container-fluid px-3 px-md-4`; lad `--mgp-page-x` styre indrykningen. |
| D2 | `InviteAcceptancePage.razor.css` l. 2-3 (`padding-top/bottom: var(--mgp-page-y)`) | Dublet | `.public-main-content` (PublicLayout.razor.css) giver allerede `--mgp-page-y` top og bund. Lokalt gentaget, så vertikal padding fordobles. | Fjern de to padding-linjer. |
| D3 | `InviteAcceptancePage.razor.css` l. 4-5 (`display: grid; gap: var(--mgp-space-lg)`) | Dublet | Identisk med den globale `.stack-lg` (layout-shell.css). | Brug klassen `stack-lg` på containeren, fjern de to linjer. |
| D4 | `InviteAcceptancePage.razor.css` l. 6 (`max-width: 720px`) | Hardkodning | Magic value i px uden token. | Token, fx `--mgp-content-narrow-max-width: 720px` i `spacing.css`. |
| D5 | `InviteAcceptancePage.razor` l. 12 (`<p class="compact-row-title">@gardenName</p>`) | Hardkodning | `.compact-row-title` hører til `CompactEntityRow` (`--font-size-sm`), så havenavnet vises i lille skrift uden for sin komponent. | Dedikeret klasse (fx `.invite-garden-name`) med `--font-size-md`/`--font-size-lg`, eller en overskrift. |
| D6 | `InviteAcceptancePage.razor` (klasserne `invite-details-card`, `invite-auth-choice`) | Hardkodning | Klasserne er ikke defineret i `InviteAcceptancePage.razor.css` eller i de læste globale CSS-filer (main.css-lagene). Der er enten manglende eller overflødige klassenavne. | Definér stilen eller fjern klassen. |
| D7 | `InviteAcceptancePage.razor` l. 10-14 (inline `.skeleton-card`) | Manglende komponent | Appendiks A beskriver `SkeletonCard`. Inline markup gentages pr. side. Ikke verificeret, at `SkeletonCard.razor` findes i koden. | Brug `SkeletonCard`, eller opret den. |
| D8 | `InviteAcceptancePage.razor` l. 11-14 og 24-28 (`EmptyState` uden `HeadingLevel`) | Manglende komponent | `EmptyState` har `HeadingLevel` (default 2). I tilstandene loading og ugyldigt token findes ingen `h1` på siden (kun i gyldig tilstand: "Du er inviteret"). E2E-konventionen er præcis én h1 pr. side. | `HeadingLevel="1"` på fejl-`EmptyState`; ægte `h1` (evt. skjult) under loading. |
| D9 | `InviteAcceptancePage.razor` ("← Tilbage") | Manglende komponent | Rå `<button class="btn btn-ghost btn-sm">` i stedet for `Button`. | `<Button Variant="Button.ButtonVariant.Ghost" Size="Button.ButtonSize.Small" OnClick="BackToDetails">` |
| D10 | `InviteAcceptancePage.razor` (blok `status-message status-danger status-form`) | Dublet / Manglende komponent | Samme fejlblok er kopieret i `PaymentMockPage.razor` og `PricingCalculator.razor`. Appendiks A har `StatusMessage`. | Fælles komponent (fx `InlineStatusMessage` med `Variant` og `Message`). Ikke verificeret, om en generel `StatusMessage` findes (Account har en med "Error"-præfiks). |
| D11 | `InviteAcceptancePage.razor.cs` l. 24 (`new("da-DK")`) | Dublet | `DanishCulture` er også defineret i `PaymentMockPage.razor.cs` og `PricingCalculator.razor.cs`. Formatstrengen `"d. MMM yyyy"` er hardkodet i markup. | Delt statisk hjælper (fx `AppCulture.Danish`) og evt. fælles datoformat-hjælper. |

## Åbne punkter
* `PaymentMockPage` bruges uden `ConfirmButtonLabel`, så knappen hedder "Gennemfør betaling og opret have", selvom brugeren accepterer en invitation. Forslag: sæt fx `ConfirmButtonLabel="Gennemfør betaling og accepter invitation"`.
* `ExpiresUtc.ToLocalTime()` i InteractiveServer bruger serverens tidszone, ikke brugerens (jf. R5.1 for AuditLog).
* `ReturnUrl` er en absolut URL (`ToAbsoluteUri`). Det er ikke verificeret, at Login/Register accepterer en absolut `ReturnUrl` (jf. R7.7: middleware bruger relativ, `RedirectToLogin` absolut).
* `AcceptInvitationAsync` sammenligner ikke den loggede brugers e-mail med `GardenInvitationDto.Email`. Enhver loggede bruger med tokenet kan acceptere. Observation, ikke undersøgt som tilsigtet adfærd.
* `AcceptAsync` fanger kun `InvalidOperationException`. `ArgumentException` og EF-fejl (fx `DbUpdateException`) propageres til kredsløbet.
* `AcceptAsync` returnerer lydløst, hvis `currentUserId` eller `Token` er null. Via UI er det kun muligt, hvis tilstanden er ændret uden om siden.
* En igangværende opgraderingskonfiguration overlever ikke Login/Register (kun tokenet bæres videre). Dokumenteret i klassens XML-kommentar, men brugeren informeres ikke i UI.
* `isAuthenticated`/`currentUserId` aflæses kun i `OnInitializedAsync` (ingen reaktion på ændret loginstatus). `OnInitializedAsync` kører formentlig både ved prerender og ved kredsløbsstart (dobbelt token-validering). Ikke verificeret.
* `/invite` er ikke indekseret i E2E-PageIndex.md (afsnit 4.6). Dækning med E2E/bUnit er ikke verificeret.
* `IsFreeSlot` på invitationen bruges ikke af siden.