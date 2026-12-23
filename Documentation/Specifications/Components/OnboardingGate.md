# Dokumentation: OnboardingGate

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `AppShell` (`Components\Layout\AppShell.razor`, linje 43, omkring `@Body`) |
| Filer | `Components\Layout\OnboardingGate.razor`, `OnboardingGate.razor.cs` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Arvet. Ingen egen `@rendermode`. `App.razor` sætter ingen på `Routes`, så layoutet (og dermed komponenten) renderes statisk (SSR) |
| Adgang | Eget tjek: brugeren skal have mindst ét `GardenMembership` og mindst ét ikke-udløbet `UserEntitlement` (`HasAnyGardenAccessAsync`) |

## Funktionalitet
Viser kun `ChildContent`, hvis brugeren har aktiv haveadgang. En kendt bruger uden adgang sendes til `/onboarding/welcome`. Kan bruger-id ikke findes, vises intet.

## Primære filer
`OnboardingGate.razor` / `.razor.cs`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | - |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Parameter | `ChildContent`, `RenderFragment?`, `null`, nej. Indholdet, der beskyttes |
| CascadingParameter | `AuthenticationStateTask`, `Task<AuthenticationState>?`, `null`, nej. Kilde til bruger-id (privat) |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| RenderFragment | `ChildContent`, vises når tjekket er færdigt, og brugeren har adgang |

## Tilstande

| Tilstand | Beskrivelse |
| ---- | ---- |
| loading | `isChecking`: skeleton-kort (`aria-hidden="true"`) |
| adgang | `ChildContent` vises |
| ingen adgang | Intet vises, og der navigeres til onboarding |
| ukendt bruger | Intet vises, ingen navigation |
| error | Ingen egen håndtering. Fejl fra servicen bobler op |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IGardenAccessQueryService` (implementeret af `GardenAccessQueryService`) | Kontrakt / Service | `HasAnyGardenAccessAsync(userId)` |
| `NavigationManager` | Service (framework) | `NavigateTo` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `CurrentUserIdResolver.ResolveAsync` (`Components\Account\Shared`) | Ekstern (dokumenteres her) | `authenticationStateTask: Task<AuthenticationState>?`. Returnerer `NameIdentifier`-claim eller `null` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/onboarding/welcome` | NavigateTo | Bruger-id findes, og `HasAnyGardenAccessAsync` er `false` | Ingen |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1242 | `RedirectedToOnboarding` | Information | mangler |
| 1243 | `OnboardingGateUserNotResolved` | Warning | mangler |

## XML-dokumentation
* Opdaterede medlemmer: `OnboardingGate` (klasse), `ChildContent`, `OnParametersSetAsync`, `CurrentUserIdResolver.ResolveAsync`
* Udeladt (internal/protected/private): `QueryService`, `NavigationManager`, `AuthenticationStateTask`, `isChecking`, `hasAccess` (private, ikke ønsket dokumenteret)

## Designfund

Linjenumre gælder koden før ændringerne i denne opgave.

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| OG-01 | `OnboardingGate.razor` 5-8 | Manglende komponent | Skeleton-markup er skrevet direkte. Appendiks A beskriver `SkeletonCard`, men den står ikke i Komponent-Index | Opret `Components\Foundation\SkeletonCard.razor` og brug den her |
| OG-02 | `OnboardingGate.razor.cs` 45 | Hardkodning | Ruten `/onboarding/welcome` er en tekststreng | Saml ruten i en konstant |
| OG-03 | `wwwroot\03-components\feedback.css` (`.skeleton-card`, `.skeleton-line`, `.skeleton-title`) | Hardkodning | `11rem`, `0.875rem` og `1.125rem` uden token. Klasserne bruges af komponenten | Indfør skeleton-tokens, fx `--mgp-skeleton-card-min-height` |
| OG-04 | Appendiks A, afsnit 1.3 | Afvigelse fra komponentordbogen | `OnboardingGate` findes ikke i ordbogen | Tilføj den under Domain eller Architecture ved siden af `PermissionGate` |

Print og reduced motion er dækket globalt (`print.css`, `accessibility.css`).

## Åbne punkter
* Skeleton ses efter al sandsynlighed aldrig: ved statisk SSR uden `[StreamRendering]` sendes svaret først, når `OnParametersSetAsync` er færdig.
* `AppShell` (uden for scope): `@onclick` på menuknappen virker ikke i et statisk layout. Skal verificeres og tages med i `AppShell`-dokumentationen.
* `AuthorizeRouteView` viser `NotAuthorized` inde i layoutet. Kommer en anonym bruger så langt, skjuler gaten `RedirectToLogin`. Ved almindelige HTTP-kald til `[Authorize]`-sider stopper endpoint-autorisationen dem før rendering. Sider under `AppShell` uden `[Authorize]` vises tomme for anonyme.
* `/onboarding/welcome` må ikke bruge `AppShell`, da det giver en redirect-løkke. Ikke kontrolleret.
