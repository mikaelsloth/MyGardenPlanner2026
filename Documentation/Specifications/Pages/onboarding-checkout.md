# Dokumentation: OnboardingCheckoutPage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/onboarding/checkout` (query: `draft`, `level`, `category`, `cycle`) |
| Filer | `Components\Pages\OnboardingCheckoutPage.razor`, `.razor.cs`, `.razor.css` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout`) |
| Render mode | `InteractiveServer` (eksplicit `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`). Logget-ind-tilstand læses fra cascading `AuthenticationState` |

## Funktionalitet
Tretrins-checkout til en betalt have: 1. Konfiguration (havenavn, beskrivelse, prisberegner), 2. Konto (opret/log ind, kun for anonyme), 3. Betaling (mock). Betalingstrinnet tilbyder gendannelse af en gemt have eller en backup-fil i stedet for en ny have. Trin 2 kræver en rigtig HTTP-navigation (static SSR), så konfigurationen gemmes som `CheckoutDraft` og genindlæses via `?draft=`. Titel: "Opret betalt have – MyGardenPlanner". Sidens `h1` ("Opret betalt have") vises kun i den almindelige tilstand (ikke under indlæsning, ved fejl eller ved udløbet kladde).

## Primære filer
OnboardingCheckoutPage.razor / .razor.cs / .razor.css (ingen .js)

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `EmptyState` (`Components\Foundation`) | `Variant: EmptyStateVariant`, `IconClass: string` (`[EditorRequired]`), `Title: string` (`[EditorRequired]`), `Description: string?`, `Inline: bool`, `HeadingLevel: int` (default 2), `ChildContent: RenderFragment?`, `Actions: RenderFragment?` | Ingen (næste iteration) |
| `StatusBanner` (`Components\Foundation`) | `Variant: StatusBannerVariant`, `IconClass: string?`, `Dismissible: bool`, `OnDismiss: EventCallback`, `ChildContent: RenderFragment?` | Ingen (næste iteration) |
| `FormSection` (`Components\Layout`) | `Title: string?`, `Intro: string?`, `HasError: bool`, `Columns: int` (default 1), `ChildContent: RenderFragment?` | Ingen (næste iteration) |
| `PricingCalculator` (`Components\Domain\Subscriptions`) | `FixedActiveGardens: int?`, `FixedArchivedGardens: int?`, `AllowedLevels: IReadOnlyList<GardenAccessLevel>?`, `AllowedCategories: IReadOnlyList<AccessCategory>?`, `InitialLevel: GardenAccessLevel?`, `InitialCategory: AccessCategory?`, `InitialBillingCycle: BillingCycle?`, `ContinueButtonLabel: string?`, `OnContinue: EventCallback<PricingSelectionDto>` | Ingen (næste iteration) |
| `Button` (`Components\Foundation`) | `Variant: ButtonVariant`, `Size: ButtonSize`, `Type: string`, `Disabled: bool`, `Loading: bool`, `AriaLabel: string?`, `CssClass: string?`, `OnClick: EventCallback`, `ChildContent: RenderFragment?`, `AdditionalAttributes` (unmatched) | Ingen (næste iteration) |
| `RestoreGardenChoice` (`Components\Domain\Subscriptions`) | `Gardens: IReadOnlyList<RestorableGardenDto>` (`[EditorRequired]`), `SelectedLayer: GardenAccessLevel` (`[EditorRequired]`), `SelectedCategory: AccessCategory` (`[EditorRequired]`), `SelectedPendingRestoreId: Guid?`, `SelectedPendingRestoreIdChanged: EventCallback<Guid?>`, `OnChangeSubscription: EventCallback`, `OtherChoiceActive: bool` | Ingen (næste iteration) |
| `RestoreFromBackupChoice` (`Components\Domain\Subscriptions`) | `Session: BackupImportSession` (`[EditorRequired]`), `UserId: string` (`[EditorRequired]`), `Email: string` (`[EditorRequired]`), `SelectedLayer: GardenAccessLevel` (`[EditorRequired]`), `SelectedCategory: AccessCategory` (`[EditorRequired]`), `OnSelectionChanged: EventCallback`, `OnChangeSubscription: EventCallback` | Ingen (næste iteration) |
| `PaymentMockPage` (`Components\Domain\Subscriptions`) | `GardenName: string` (`[EditorRequired]`), `PriceResult: PricingCalculationResultDto` (`[EditorRequired]`), `BillingCycle: BillingCycle` (`[EditorRequired]`), `ConfirmButtonLabel: string`, `IsProcessing: bool`, `ErrorMessage: string?`, `OnConfirmPayment: EventCallback` | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

Siden bruger kun en delmængde af parametrene: `EmptyState` (Variant, IconClass, Title, Description, Actions), `StatusBanner` (Variant, IconClass, ChildContent), `FormSection` (Title, Columns), `PricingCalculator` (Fixed*, Initial*, ContinueButtonLabel, OnContinue), `Button` (Variant, OnClick, ChildContent).

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IOnboardingService` | Service (kontrakt) | `GetCheckoutDraftAsync`, `SaveCheckoutDraftAsync`, `ProvisionPaidGardenAsync`, `ProvisionPaidGardenFromDraftAsync`, `ProvisionRestoredGardenAsync`, `ProvisionRestoredGardenFromDraftAsync` |
| `IGardenAccessQueryService` | Service (kontrakt) | `GetOwnedGardenCountsAsync` |
| `IGardenRestoreService` | Service (kontrakt) | `GetRestorableGardensAsync` |
| `IBackupImportService` | Service (kontrakt) | `ImportGardenAsync` |
| `IPricingCalculatorService` | Service (kontrakt) | `CalculateAsync` |
| `NavigationManager` | Framework-service | `GetUriWithQueryParameters`, `ToAbsoluteUri`, `NavigateTo` |
| `AuthenticationState` (cascading `Task<AuthenticationState>`) | Framework | `User.Identity.IsAuthenticated` |
| `BackupImportSession` | Tilstandsklasse (ejes af siden) | `File`, `Proof`, `SelectedGarden`, `SelectedGardenId`, `ClearSelection()`, `Reset()` |
| `CheckoutDraftDto` | DTO | `GardenName`, `Description`, `Layer`, `Category`, `BillingCycle`, `AddOnQuantities` |
| `SaveCheckoutDraftRequestDto` | DTO | Alle felter (`UserId` = null, `GardenName`, `Description`, `Layer`, `Category`, `BillingCycle`, `AddOnQuantities`) |
| `PricingCalculationRequestDto` | DTO | Alle felter (`Level`, `AccessCategory`, `BillingCycle`, `ActiveGardens`, `ArchivedGardens`, `AddOnQuantities`) |
| `PricingCalculationResultDto` | DTO | Videregives som `PriceResult` (bruges af `PaymentMockPage`) |
| `PricingSelectionDto` | DTO | `Level`, `Category`, `BillingCycle`, `AddOnQuantities`, `PriceResult` |
| `OwnedGardenCountsDto` | DTO | `ActiveCount`, `ArchivedCount` |
| `RestorableGardenDto` | DTO | `PendingRestoreId`, `Name` |
| `BackupImportProof` / `BackupImportGardenItem` (`BackupImportModels.cs`) | DTO | Via `BackupImportSession`: `Proof`; `SelectedGarden.GardenId`, `SelectedGarden.Name` |
| `PaidGardenProvisionRequestDto` | DTO | Alle felter |
| `PaidGardenRestoreRequestDto` | DTO | Alle felter |
| `BackupGardenImportRequestDto` | DTO | Alle felter (`CheckoutDraftId` = `loadedDraftId`) |
| `PaidGardenProvisionResultDto` | DTO | `GardenId` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `CurrentUserIdResolver.ResolveAsync` | Intern (`Components\Account\Shared`) | `authenticationStateTask: Task<AuthenticationState>?` |
| `CurrentUserEmailResolver.ResolveAsync` | Intern (`Components\Account\Shared`) | `authenticationStateTask: Task<AuthenticationState>?` |
| `Enum.TryParse<T>` | Ekstern (BCL) | `value: string?`, `out result: T` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/onboarding/checkout` | href (`<a class="btn btn-primary">Start forfra</a>`) | Kun når `draftNotFound` (kladden findes ikke eller er udløbet) | Ingen |
| `/Account/Register` | NavigateTo (`forceLoad: true`) | Trin 2, klik på "Opret ny konto" | `ReturnUrl` = absolut `/onboarding/checkout?draft=<draftId>` |
| `/Account/Login` | NavigateTo (`forceLoad: true`) | Trin 2, klik på "Jeg har allerede en konto — Log ind" | `ReturnUrl` = som ovenfor |
| `/Account/Login` | NavigateTo (`forceLoad: true`) | `?draft=` er sat, men brugeren er ikke logget ind (sikkerhedsnet i `LoadDraftAsync`) | `ReturnUrl` = som ovenfor |
| `/gardens/{GardenId}/access` | NavigateTo | Efter gennemført betaling | `GardenId` fra `PaidGardenProvisionResultDto` |

Ingen `NavLink`. Links i `PublicLayout`, `PublicHeader` og `PublicFooter` hører til layoutet.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen `ILogger` i siden | – | mangler |
| 1238 (foreslået) | `DraftPriceRecalculationFailed` | Warning | mangler (kladdens pris kunne ikke genberegnes i `LoadDraftAsync`) |
| 1239 (foreslået) | `PaymentProvisioningRejected` | Information | mangler (afvist provisionering i `ConfirmPaymentAsync`; overlapper delvist med servicenes egne afvisningslogs) |
| 1105 / 1106 / 1107 | `CheckoutDraftSaved` / `CheckoutDraftProvisioned` / `CheckoutDraftProvisionFailed` | Information | findes (i `OnboardingService`) |
| 1101 / 1163 / 1164 | `PaidGardenProvisioned` / `GardenRestored` / `GardenRestoreRejected` | Information | findes (i `OnboardingService`) |
| 1186 / 1188 / 1189 | `GardenImportedFromBackup` / `ImportRejected` / `ImportProofRejected` | Information / Warning | findes (i `BackupImportService`) |

## XML-dokumentation
* Opdaterede medlemmer: `DraftId`, `PreselectedLevel`, `PreselectedCategory`, `PreselectedCycle` (public properties) samt de private metoder `OnInitializedAsync`, `LoadDraftAsync`, `HandleConfigurationContinueAsync`, `HandleRestoreSelectionChanged`, `HandleBackupSelectionChanged`, `BackToConfiguration`, `SaveDraftAndRedirectAsync`, `RedirectToAuthentication`, `RefreshRestorableGardensAsync`, `ConfirmPaymentAsync`, `ProvisionAsync`.
* Udeladt (internal/protected/private): `InitialLevel`/`InitialCategory`/`InitialCycle`, `AuthenticationStateTask`, injicerede services, felter, `CheckoutStep`, `SelectedRestore`, `PaymentGardenName`, `ConfirmButtonLabel`. De er ikke bedt om. Klassens eksisterende `<summary>` er uændret.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `OnboardingCheckoutPage.razor` l. 8 (`container-fluid px-3 px-md-4`) | Hardkodning | Bootstrap-padding (1rem/1.5rem) hardkodet ovenpå `.public-main-content` (`--mgp-page-x/-y`). Samme mønster som D1 i terms.md. | Fjern `container-fluid px-3 px-md-4`. Lad `--mgp-page-x` styre indrykningen, eller indfør én fælles indholdsklasse. |
| D2 | `OnboardingCheckoutPage.razor.css` l. 3-4 (`padding-top/-bottom: var(--mgp-page-y)`) og l. 7 (`max-width: 720px`) | Dublet / Hardkodning | Lodret padding dobbelttælles med `.public-main-content` og `main` (reset.css), og `<section class="section">` giver desuden `margin-top`. `720px` er en magic value uden token. | Fjern padding-reglerne. Indfør token fx `--mgp-content-max-width-narrow: 720px` i `spacing.css`. |
| D3 | `OnboardingCheckoutPage.razor.css` l. 5-6 (`display: grid; gap: var(--mgp-space-lg)`) | Dublet | Identisk med den globale utility `.stack-lg` (layout-shell.css). | Tilføj `stack-lg` på containeren og fjern de to deklarationer. |
| D4 | `OnboardingCheckoutPage.razor` l. 11-14 (`<div class="skeleton-card" …>`) | Manglende komponent | Skeleton-markup skrevet inline i stedet for `SkeletonCard` (Appendiks A, Foundation). Ikke verificeret, om komponenten er implementeret. | Brug `SkeletonCard`, hvis den findes. Ellers opret den. |
| D5 | `OnboardingCheckoutPage.razor` l. 67-70 (`div.status-message.status-danger.status-form[role=alert]`) | Manglende komponent | Samme fejlmarkup er gentaget her og i `PricingCalculator`, `PaymentMockPage` og `RestoreFromBackupChoice` (to steder). Appendiks A og E2E-PageIndex nævner `StatusMessage`. Ikke verificeret, om den er implementeret. | Brug `StatusMessage` (variant danger, scope form), hvis den findes. |
| D6 | `OnboardingCheckoutPage.razor` l. 97-105 (`<div class="card stack-md onboarding-auth-choice">`) | Manglende komponent | Rå `.card` i stedet for `Card`. `Card` renderer titlen som `h3`, men her står `h2.h4` (overskriftshierarki). | Brug `Card` med et nyt `HeadingLevel`-parameter, eller behold den rå markup bevidst. |
| D7 | `OnboardingCheckoutPage.razor` l. 104 (`<button class="btn btn-ghost btn-sm">`) og l. 23 (`<a class="btn btn-primary">`) | Manglende komponent | `Button`-komponenten bruges til de to andre knapper i samme blok, men "Tilbage til konfiguration" er en rå `<button>`. "Start forfra" er et link, og `Button` kan ikke rendere `<a>`. | `<Button Variant="Ghost" Size="Small">` til tilbageknappen. Ny linkvariant (fx `ButtonLink`) til "Start forfra". |
| D8 | `OnboardingCheckoutPage.razor` l. 38-42 (`.context-tabs.onboarding-steps` med `.context-tab`-spans) | Manglende komponent | `ContextTabs` er i Appendiks A defineret som URL-bundet fanenavigation. Her genbruges kun CSS-klasserne til et ikke-interaktivt trinindikator, neutraliseret med `pointer-events: none` og `aria-hidden`. | Ny komponent `StepIndicator` med parametrene `Steps` og `CurrentStep`, evt. med `aria-current="step"` i stedet for `aria-hidden`. |

## Åbne punkter
* Trinindikatoren har `aria-hidden="true"`, så skærmlæsere ikke får at vide, hvilket trin brugeren er på (se D8).
* `draftNotFound`, `loadErrorMessage` og indlæsningstilstanden har ingen `h1`: `EmptyState` bruger default `HeadingLevel` 2. `FocusOnNavigate Selector="h1"` har da intet mål, og siden bryder reglen om præcis én `h1`. Forslag: `HeadingLevel="1"` på de to `EmptyState`.
* `ConfirmPaymentAsync` fanger kun `InvalidOperationException`. `ArgumentException`, `DbUpdateException` og lignende når circuit-fejlhåndteringen.
* Kommentaren i `ConfirmPaymentAsync` ("/dashboard findes endnu ikke") kan være forældet, da `/demo-dashboard` findes i PageIndex.
* `onboarding-auth-choice` har ingen CSS-regel. Ikke verificeret, om klassen bruges som test- eller stylingkrog.
* Query-parametrene `level`, `category` og `cycle` læses kun ved initialisering. Skift af parametre inden for samme circuit genindlæser ikke siden (redirects bruger `forceLoad`).
* `ProvisionPaidGardenFromDraftAsync` og `ProvisionRestoredGardenFromDraftAsync` kontrollerer ikke `draft.UserId` mod den aktuelle bruger. Kladden er beskyttet af et ugætteligt Guid. Ikke verificeret, om det er tilsigtet.
* Hardkodede ruter i `.razor.cs` (`/Account/Login`, `/Account/Register`, `/onboarding/checkout`, `/gardens/{id}/access`). Ikke et designfund, men værd at samle.
* E2E-PageIndex afsnit 4.5 nævner ikke query-parametrene `level`, `category` og `cycle` under routen. Ellers stemmer titel, `h1`, trin, selektorer og flow med koden.
* `<html lang="en">` i `App.razor`, mens indholdet er dansk (WCAG 3.1.1).