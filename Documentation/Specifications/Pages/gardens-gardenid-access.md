# Dokumentation: GardenAccessManagementPage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/gardens/{GardenId:guid}/access` |
| Filer | `Components\Pages\Gardens\GardenAccessManagementPage.razor`, `.razor.cs`, `.razor.css` |
| Layout | Ingen `@layout`. Standardlayout fra `Routes.razor`: `MyGardenPlanner2026.Components.Layout.MainLayout` |
| Render mode | `InteractiveServer` (`@rendermode`, med prerendering som standard) |
| Adgang | `[Authorize]` + ressourcebaseret policy `RequireGardenMember` (`IAuthorizationService.AuthorizeAsync(user, GardenId, policy)` i `OnInitializedAsync`). Handleren `GardenMemberAuthorizationHandler` godkender, hvis `IGardenAccessQueryService.GetMembershipAsync(gardenId, userId)` returnerer et medlemskab for den aktuelle bruger. Der tjekkes ikke på rolle, niveau, arkivering eller `UserEntitlement`. ||

## Funktionalitet
Administrerer adgang til én have: viser medlemmer og invitationer, opretter nye invitationer (med link og QR-kode til deling) og tilbagekalder afventende invitationer. Viser skeleton under indlæsning og "Ingen adgang" (inline, ingen redirect) for en logget ind bruger, der ikke er medlem. Titel: "Haveadgang – MyGardenPlanner". Siden har én `h1` pr. tilstand: "Ingen adgang" eller "Haveadgang – <havenavn>". Under indlæsning vises ingen `h1`. Ukendt GardenId giver også "Ingen adgang", da der ikke findes et medlemskab.

## Primære filer
GardenAccessManagementPage.razor / .razor.cs / .razor.css

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `GardenInvitationForm` (`Components\Domain\Gardens`) | `GardenId: Guid` (`[EditorRequired]`), `RequesterMembership: GardenMembershipDto` (`[EditorRequired]`, sendes som `currentMembership!`), `FreeQuota: FreeInvitationQuotaDto` (`[EditorRequired]`), `OnInvitationCreated: EventCallback<(CreateInvitationResultDto Result, string Email)>` | Ingen (næste iteration) |
| `InvitationLinkCard` (`Components\Domain\Gardens`) | `Result: CreateInvitationResultDto` (`[EditorRequired]`), `GardenName: string` (`[EditorRequired]`), `InvitedEmail: string?`. Vises kun, når `lastResult` er sat. | Ingen (næste iteration) |
| `GardenMemberList` (`Components\Domain\Gardens`) | `Members: IReadOnlyList<GardenMembershipDto>` (`[EditorRequired]`) | Ingen (næste iteration) |
| `GardenInvitationList` (`Components\Domain\Gardens`) | `Invitations: IReadOnlyList<GardenInvitationDto>` (`[EditorRequired]`), `CanManageAll: bool`, `CurrentUserId: string` (`[EditorRequired]`), `OnRevoke: EventCallback<Guid>` | Ingen (næste iteration) |
| `MainLayout` (via standardlayout) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |
| Indirekte (ikke læst): `FormSection`, `Badge`, `Button`, `RoleBadge`, `InvitationStatusCard`, `ConfirmDialog` | Ikke læst | Ingen (næste iteration) |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IGardenAccessQueryService` | Service | `GetGardenSummaryAsync(gardenId)`, `GetMembershipAsync(gardenId, userId)`, `GetMembersAsync(gardenId)`, `GetInvitationsAsync(gardenId)` |
| `IOnboardingService` | Service | `GetFreeInvitationQuotaAsync(gardenId, userId)`, `RevokeInvitationAsync(invitationId, revokedByUserId)`. `CreateInvitationAsync` kaldes af `GardenInvitationForm`, ikke af siden. |
| `IAuthorizationService` | Service (framework) | `AuthorizeAsync(ClaimsPrincipal, object, string)` |
| `AuthorizationServicesExtensions` | Konstant | `RequireGardenMemberPolicy` |
| `AuthenticationState` | Cascading parameter (framework) | `Task<AuthenticationState>? AuthenticationStateTask` (`User`) |
| `GardenSummaryDto` | DTO | `Name` |
| `GardenMembershipDto` | DTO | `Layer`, `Category` (til `CanManageAllInvitations`). Hele DTO'en sendes til `GardenInvitationForm`, og `Members` sendes til `GardenMemberList`. |
| `GardenInvitationDto` | DTO | Ingen felter bruges direkte. Listen sendes til `GardenInvitationList`. |
| `FreeInvitationQuotaDto` | DTO | Ingen felter bruges direkte. Sendes til `GardenInvitationForm`. |
| `CreateInvitationResultDto` | DTO | Ingen felter bruges direkte. Gemmes i `lastResult` og sendes til `InvitationLinkCard`. |
| `GardenAccessLevel` / `AccessCategory` | Enum | `GardenAccessLevel.HaveArkitekt`, `AccessCategory.Administrator` |
| `GardenMemberAuthorizationHandler` | Autorisationshandler (`AuthorizationHandler<GardenMemberRequirement, Guid>`) | Kaldes via `AuthorizeAsync`. Læser `NameIdentifier`-claim og kalder `IGardenAccessQueryService.GetMembershipAsync`. Gør intet ved manglende claim eller medlemskab. |
| `GardenMemberRequirement` | Autorisationskrav (`IAuthorizationRequirement`) | Markørkrav uden data |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `CurrentUserIdResolver.ResolveAsync` (`Components\Account\Shared`) | Intern | `authenticationStateTask: Task<AuthenticationState>?` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

Siden har ingen udgående links. Indgående: `PaymentMockPage` navigerer hertil efter checkout (jf. E2E-PageIndex 4.5). `InvitationLinkCard` viser og kopierer `/invite?token=…` som tekst, ikke som link.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Mangler for afvist adgang (se 1240) |
| 1102 | `OnboardingService.InvitationCreated` | Information | Findes (service, kaldt via formularen) |
| 1103 | `OnboardingService.InvitationCreationRejected` | Information | Findes (service) |
| 1104 | `OnboardingService.InvitationRevoked` | Information | Findes (service, kaldt fra `HandleRevokeAsync`) |
| 1240 | `GardenAccessManagementPage.GardenAccessDenied` | Information | Foreslået (mangler). Ingen dubletter fundet. |
| – | `GardenMemberAuthorizationHandler` | – | Logger ikke afvisninger. Dermed er 1240 ikke en dublet. |

## XML-dokumentation
* Opdaterede medlemmer: `GardenAccessManagementPage` (klasse), `GardenId`, `OnInitializedAsync`, `ReloadDataAsync`, `HandleInvitationCreatedAsync`, `HandleRevokeAsync`
* Udeladt (private): injicerede services, `AuthenticationStateTask`, tilstandsfelter og `CanManageAllInvitations`. Ikke bedt om.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `GardenAccessManagementPage.razor` l. 10 (`container-fluid px-3 px-md-4`) og `.razor.css` l. 2-3 | Hardkodning | Vandret indrykning er Bootstrap-utilities (1rem/1.5rem) i stedet for `--mgp-page-x`. `MainLayout` har ingen `<main>`, så `main`-paddingen fra `reset.css` ikke gælder. Når `AppShell` indføres, lægges `main`-padding og sidens egen padding oven på hinanden. | Fjern utilities. Brug `padding-inline: var(--mgp-page-x)` i `.garden-access-page` nu. Fjern sidens padding, når `AppShell` giver den. |
| D2 | `.razor` l. 13-15 (`skeleton-card`, `skeleton-line`) | Manglende komponent | Skeleton er skrevet som rå markup. Appendiks A lister `SkeletonCard` (Foundation). Findes den i koden, er den ikke verificeret. | Brug `SkeletonCard`. Ellers opret den (Appendiks A, sektion 3.1). |
| D3 | `.razor` l. 20-28 (`empty-state empty-restricted` + `empty-icon` + `empty-content`) | Manglende komponent | `EmptyState` (variant `restricted`) er rå markup. Komponenten findes ikke i koden (jf. tidligere sider). `h1` i `.empty-content` får global `h1`-størrelse (`--font-size-xxl`). `feedback.css` nulstiller kun `h2`/`h3`. | Opret `EmptyState` med parametrene `Variant`, `Icon`, `Title`, `ChildContent`. Eller tilføj `.empty-content h1` i `feedback.css`. |
| D4 | `.razor` l. 36-39 (`status-message status-success status-page`) | Manglende komponent | Statusbeskeden er håndskrevet. `StatusMessage` findes og følger "Error"-præfiks-konventionen (E2E-PageIndex afsnit 3). | Brug `StatusMessage` med `statusMessage`. Brug "Error: "-præfikset for fejl. |
| D5 | `.razor` l. 53 og 56 (`h2 class="h4"`) | Hardkodning | `.h4` er Bootstraps egen størrelse og ikke en token. `reset.css` definerer kun `.h1`-`.h3` via tokens. | Brug `h2` uden klasse (`--font-size-xl`) eller `.h3` (`--font-size-md`). |
| D6 | `.razor` l. 52 (`section stack-lg`) + `.razor.css` l. 5 (`gap: var(--mgp-space-lg)`) | Dublet | `.section` (`margin-top: --mgp-space-xl`) lægges oven på forælderens grid-gap, så afstanden over sektionen bliver 24px + 32px. Gap bruger `--mgp-space-lg` direkte i stedet for sektionstokenen. | Fjern klassen `section`. Brug `gap: var(--mgp-section-gap)` (respekterer `data-density`). |

## Åbne punkter
* Handlerens doc-kommentar siger "aktivt GardenMembership", men koden tjekker kun, at et medlemskab findes. Om soft-slettede medlemskaber er udelukket (global query filter), er ikke verificeret her.
* Medlemskab slås op to gange pr. indlæsning: i handleren og i `OnInitializedAsync` (`GetMembershipAsync`). Siden kunne genbruge handlerens resultat.
* `currentMembership!` sendes til `GardenInvitationForm`. Efter en godkendt policy er værdien normalt ikke null. Slettes medlemskabet imellem de to opslag, opstår der `NullReferenceException` ved rendering.
* `RevokeInvitationAsync` tjekker hverken afsenderens rettigheder (egne vs. alle, jf. Adgangsrettigheder.md) eller at invitationen hører til `GardenId`. Kun UI'et begrænser (`AllowRevoke`, `VisibleInvitations`). `GetInvitationsAsync` leverer alle havens invitationer til alle medlemmer, og filtreringen sker i UI.
* `HandleRevokeAsync` har ingen `try/catch`. Er invitationen accepteret eller slettet siden sidste indlæsning, kaster servicen `InvalidOperationException`, og kredsløbet fejler.
* Statusbeskeden "Invitation sendt til <e-mail>." er misvisende. Der sendes ingen mail (`InvitationLinkCard`: manuel kopiering, `IdentityNoOpEmailSender`).
* `lastResult` (inkl. `RawToken`) findes kun i kredsløbet. Efter genindlæsning kan linket ikke vises igen.
* `@rendermode InteractiveServer` prerendrer som standard, så `OnInitializedAsync` kører to gange med dobbelte databaseopslag. Ikke verificeret, om prerendering bevidst er slået til.
* `GardenMemberList` viser rå `UserId` (kendt antagelse #12 i koden).
* Siden bruger `MainLayout` uden `<main>`-landemærke og skip-link, indtil `AppShell` (PR4) kommer.
* E2E: kun landing efter checkout er verificeret (C7). Siden har ingen egne tests.