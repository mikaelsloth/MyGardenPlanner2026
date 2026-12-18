# Dokumentation: OnboardingWelcomePage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/onboarding/welcome` |
| Filer | `Components\Pages\OnboardingWelcomePage.razor`, `Components\Pages\OnboardingWelcomePage.razor.cs`, `Components\Pages\OnboardingWelcomePage.razor.css` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout`) |
| Render mode | `InteractiveServer` (eksplicit `@rendermode`). Prerendering er ikke slået fra (antagelse: standard for `InteractiveServer`). |
| Adgang | `[Authorize]` (`Microsoft.AspNetCore.Authorization.Authorize`, ingen policy eller rolle) |

## Funktionalitet
Velkomstside for en logget ind bruger uden haveadgang. Brugeren vælger mellem en gratis sandkasse-have (30 dage) og en betalt have via checkout. Findes der slettede haver, der kan gendannes (R10.1e), vises en info-banner med deres navne og nærmeste frist. Titel: "Kom i gang – MyGardenPlanner". Sidens `h1`: "Velkommen til MyGardenPlanner".

## Primære filer
OnboardingWelcomePage.razor / .razor.cs / .razor.css

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `Card` (`Components\Foundation`) | Brugt her: `Variant: Card.CardVariant` (`Entity`), `Title: string?`, `Description: string?`, `Actions: RenderFragment?`. Ubrugt her: `DataDensity: string`, `HeaderExtra: RenderFragment?`, `ChildContent: RenderFragment?` | Ingen (næste iteration) |
| `Button` (`Components\Foundation`) | Brugt her: `Variant: Button.ButtonVariant` (`Primary`, `Secondary`), `Loading: bool`, `OnClick: EventCallback`, `ChildContent: RenderFragment?`. Ubrugt her: `Size: Button.ButtonSize`, `Type: string`, `Disabled: bool`, `AriaLabel: string?`, `CssClass: string?`, `AdditionalAttributes: IDictionary<string, object>?` | Ingen (næste iteration) |
| `StatusBanner` (`Components\Foundation`) | Brugt her: `Variant: StatusBanner.StatusBannerVariant` (`Info`), `IconClass: string?` (`bi-arrow-counterclockwise`), `ChildContent: RenderFragment?`. Ubrugt her: `Dismissible: bool`, `OnDismiss: EventCallback` | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IOnboardingService` (impl. `OnboardingService`) | Kontrakt / Service | `CreateSandboxGardenAsync(userId)`. Opretter `Garden` "Min sandkasse-have", `GardenMembership` (`IsOwner`, `HaveArkitekt`, `Administrator`) og `UserEntitlement` (`IsTrial`, `Monthly`, gyldigt 30 dage). Returværdien (`SandboxGardenResultDto`) kasseres. |
| `IGardenRestoreService` (impl. `GardenRestoreService`) | Kontrakt / Service | `GetRestorableGardensAsync(email)`. Returnerer ikke-udløbne gendannelsesbilletter, hvor både have og ejerens soft-slettede medlemskab findes, sorteret efter navn. |
| `RestorableGardenDto` | DTO | Brugt: `Name`, `ExpiresUtc`. Ubrugt her: `PendingRestoreId`, `GardenId`, `DeletedAtUtc`, `Layer`, `Category` |
| `NavigationManager` | Framework | `NavigateTo(string)` |
| `Task<AuthenticationState>?` (`[CascadingParameter]`) | Framework | Videregives til hjælperne nedenfor |
| `ILogger<OnboardingWelcomePage>` | Framework | Via `LoggerMessage`-metoderne i tabellen "Logging" |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `CurrentUserEmailResolver.ResolveAsync` (`Components\Account\Shared`) | Intern | `authenticationStateTask: Task<AuthenticationState>?` |
| `CurrentUserIdResolver.ResolveAsync` (`Components\Account\Shared`) | Intern | `authenticationStateTask: Task<AuthenticationState>?` |
| `RestorableNames` (private property i siden) | Intern | Ingen. Navne sammenkædet med ", " |
| `NearestExpiryLabel` (private property i siden) | Intern | Ingen. `dd.MM.yyyy` (InvariantCulture) + " (UTC)". Kaster `InvalidOperationException` ved tom liste, men læses kun inde i `@if (restorableGardens.Count > 0)` |
| `GoToCheckout` (private metode i siden) | Intern | Ingen |
| `string.Join`, `Enumerable.Min`, `DateTimeOffset.UtcDateTime.ToString` | Ekstern | n/a |
| `RestorableGardensLoadFailed`, `SandboxCreationFailed`, `SandboxUserNotResolved` (private `LoggerMessage`-metoder) | Intern | Se tabellen "Logging" |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/onboarding/checkout` | href (`<a class="btn btn-outline-primary btn-sm ms-3">`, "Vælg abonnement og gendan") | `restorableGardens.Count > 0` | Ingen |
| `/onboarding/checkout` | NavigateTo (`GoToCheckout`, knappen "Vælg abonnement og opret have") | Ingen | Ingen |
| `/demo-dashboard` | NavigateTo (`CreateSandboxAsync`, efter oprettet sandkasse-have) | Kun hvis bruger-ID kunne bestemmes og `CreateSandboxGardenAsync` lykkes | Ingen |

Links i `PublicLayout`, `PublicHeader` og `PublicFooter` hører til layoutet.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1235 | `RestorableGardensLoadFailed` (`OnInitializedAsync`) | Warning | Findes |
| 1236 | `SandboxCreationFailed` (`CreateSandboxAsync`, parameter `UserId`) | Error | Findes |
| 1237 | `SandboxUserNotResolved` (`CreateSandboxAsync`) | Warning | Findes |
| 1100 | `OnboardingService.SandboxGardenCreated` (kaldes fra `CreateSandboxAsync`) | Information | Findes i koden. Tilføjet i Logging Event Ids.md |
| – | `GardenRestoreService` | – | Ingen logging i servicen |

## XML-dokumentation
* Opdaterede medlemmer: `OnboardingWelcomePage` (klasse), `OnInitializedAsync` (protected), `CreateSandboxAsync` (private). `LoggerMessage`-metoderne har ingen XML-doc.
* Udeladt (private): `isCreatingSandbox`, `errorMessage`, `restorableGardens`, `RestorableNames`, `NearestExpiryLabel`, `GoToCheckout` og de injicerede properties. Kun de to metoder blev bedt om.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `OnboardingWelcomePage.razor` l. 9 (`container-fluid px-3 px-md-4`) | Hardkodning | Bootstrap-container med hardkodet horisontal padding (1rem/1.5rem). `.public-main-content` giver allerede indrykning via `--mgp-page-x`, så den lægges to gange (samme mønster som TermsPage D1). | Fjern `container-fluid px-3 px-md-4`, og lad `--mgp-page-x` styre indrykningen. |
| D2 | `OnboardingWelcomePage.razor.css` l. 2-6 og `.razor` l. 8-9 (`section.section`) | Dublet | `.onboarding-welcome-page` sætter `padding-top/bottom: var(--mgp-page-y)`. `.public-main-content` (PublicLayout.razor.css) gør allerede det samme, og `.section` (reset.css) tilføjer `margin-top: var(--mgp-space-xl)`. Lodret afstand lægges tre gange. `display: grid` + `gap: var(--mgp-space-lg)` findes som `.stack-lg` (layout-shell.css). | Brug `stack-lg` i stedet for den lokale klasse, fjern padding, og slet `.razor.css`. Overvej at fjerne `.section`-margin her. |
| D3 | `OnboardingWelcomePage.razor` l. 10-11 (`<h1>` + `<p class="card-description">`) | Manglende komponent | Sideoverskrift og intro er håndskrevet. `.card-description` er en kort-klasse (cards.css) brugt på en sideintro. `PageHeader` (Appendiks A, Layout; parametre `Title`, `Intro`) findes. | Brug `<PageHeader Title="Velkommen til MyGardenPlanner" Intro="…" />` (parametre iflg. terms.md; komponenten ikke læst her). |
| D4 | `OnboardingWelcomePage.razor` l. 15-18 (`div.status-message.status-danger.status-page`) | Manglende komponent | Fejlbesked er håndskrevet `status-message`-markup. Appendiks A har `StatusMessage`, og E2E-PageIndex omtaler en bUnit-testet "Error"-præfikskonvention i den. `errorMessage` indeholder præfikset "Error: ", men markup'et bruger det ikke. | Brug `StatusMessage` med `errorMessage` (komponentens parametre ikke læst). |
| D5 | `OnboardingWelcomePage.razor` l. 23-27 (`StatusBanner` inde i padded indhold) | Manglende komponent (vurdering) | Appendiks A definerer `StatusBanner` som tværgående linje øverst på siden eller under headeren (kun `border-bottom`, ingen radius, `padding-inline: --mgp-space-lg`). Her bruges den som kontekstuel notits midt i indholdet. `StatusMessage` (variant `info`, scope `page`) er den kontekstuelle komponent. | Skift til `StatusMessage` med `info`-variant, eller flyt banneret til layoutets bannerzone. |
| D6 | `OnboardingWelcomePage.razor` l. 26 (`btn btn-outline-primary btn-sm ms-3`) | Hardkodning | `btn-outline-primary` er ikke defineret i `bootstrap-overrides.css` (kun primary, secondary, accent, danger, ghost), så linket får Bootstraps standardblå uden for paletten. `ms-3` er hardkodet spacing. `Button` kan ikke rendere et `<a>`. | Brug `btn btn-secondary btn-sm` og en token-baseret margin-klasse (`--mgp-space-md`), eller tilføj en `Href`-variant/`LinkButton` til `Button`. |
| D7 | `OnboardingWelcomePage.razor` l. 30, 31, 42 (`row g-4`, `col-md-6`) | Hardkodning | Bootstrap-grid med fast gutter og breakpoint 768 px. Designets breakpoints er 640 og 940 px. Appendiks A har ingen grid til to handlingskort (`SummaryGrid` er til nøgletal). | Ny `.card-grid` (fx `grid-template-columns: repeat(auto-fit, minmax(min(100%, 20rem), 1fr))`, `gap: var(--mgp-space-lg)`) i cards.css. |
| D8 | `OnboardingWelcomePage.razor` l. 34 (tekstenes "30 dage") | Hardkodning | Prøveperioden er hardkodet i teksten og som `TrialDuration = TimeSpan.FromDays(30)` i `OnboardingService`. De kan komme ud af trit. | Fælles konstant i Core (fx `OnboardingDefaults.TrialDuration`), brugt af både service og side. |
| D9 | `OnboardingWelcomePage.razor.cs` l. 24-25 (`"dd.MM.yyyy"`, `InvariantCulture`, `" (UTC)"`) | Hardkodning / Dublet | Datoformat og UTC-suffiks er skrevet direkte. `AuditLogTimeFormatter` (da-DK, " UTC") findes til auditloggen. E2E-PageIndex viser samme format i `RestoreGardenChoice` ("Kan gendannes til <dd.MM.yyyy> (UTC)"), men koden for den er ikke læst. | Fælles helper (fx `UtcDateFormatter.FormatDate(DateTimeOffset)`) brugt af begge komponenter. |

## Åbne punkter
* `CreateSandboxGardenAsync` tjekker ikke, om brugeren allerede har en sandkasse. Hvert klik, og hver gang siden besøges igen, opretter en ny have med medlemskab og entitlement. Ikke verificeret, om andre sider forhindrer, at brugere med adgang når siden. Teksten "Du har endnu ikke adgang til nogen have" kontrolleres ikke i siden.
* `OnInitializedAsync` og `CreateSandboxAsync` fanger alle exceptions undtagen `OperationCanceledException` og viser en `Error:`-besked (EventId 1235/1236). Dækket af bUnit (`OnboardingWelcomePageLoggingTests`).
* Antagelse: `@rendermode InteractiveServer` uden `prerender: false` får `OnInitializedAsync` til at køre to gange (prerender + interaktiv), og dermed to databaseopslag i `GetRestorableGardensAsync`. Ikke verificeret.
* `RestoreEmailHasher.Hash` er ikke læst. Eventuelle exceptions derfra er ikke medtaget i XML-doc.
* Sandkassens "begrænsede adgang" ligger i `IsTrial` og `ValidToUtc` (30 dage). `CreateSandboxGardenAsync` sætter selv `HaveArkitekt`/`Administrator`. Kvotehåndhævelsen er ikke verificeret.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1, samme som i terms.md).
* `/demo-dashboard` er ikke læst. Ruten findes i Documentation-PageIndex.
* E2E-dækning: GemteHaverTests (tjekliste C6) dækker banneret. Titel, `h1` og kortenes tekster i E2E-PageIndex 4.5 stemmer med koden.