# Dokumentation: LandingPage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/` |
| Filer | `Components\Pages\LandingPage.razor`, `LandingPage.razor.cs`, `LandingPage.razor.css` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout`) |
| Render mode | `InteractiveServer` (sat på siden) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Offentlig forside med hero-sektion, tre funktionskort, fremhævede abonnementer (årlige priser, ét pr. niveau) og en opfordring til at oprette en gratis konto.
Mens abonnementerne hentes, vises tre skeleton-kort. Titel: "MyGardenPlanner – Planlæg din drømmehave". Sidens `h1` ligger i `HeroBanner`: "Planlæg, design og dyrk din drømmehave".

## Primære filer
LandingPage.razor / LandingPage.razor.cs / LandingPage.razor.css

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `HeroBanner` (`Components\Domain\Marketing`) | Ingen | Ingen (næste iteration) |
| `FeatureCard` (`Components\Domain\Marketing`), 3 stk. | `AccessLevel: GardenAccessLevel`, `Title: string`, `Description: string` (alle `[EditorRequired]`) | Ingen (næste iteration) |
| `PricingCard` (`Components\Domain\Subscriptions`), ét pr. tier | `Tier: SubscriptionTierDto` (`[EditorRequired]`), `OnSelectPlan: EventCallback<Guid>` | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ingen | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `ISubscriptionPricingService` (impl. `SubscriptionPricingService`) | Service | `GetFeaturedTiersAsync(BillingCycle.Annual)`, uden `CancellationToken` |
| `NavigationManager` (framework) | Service | `NavigateTo` |
| `SubscriptionTierDto` | DTO | `Id`, `Level`, `AccessCategory` (hele objektet gives til `PricingCard`) |
| `BillingCycle` | Kontrakt (enum) | `Annual` |
| `GardenAccessLevel` | Kontrakt (enum) | `HaveArkitekt`, `BedDesigner`, `Planlaegger` |

`GetFeaturedTiersAsync` henter tiers med `IsFeatured`, vælger pr. `Level` den med højeste `AccessCategory` og sorterer efter `Level`.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen kaldes direkte af siden | n/a | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/onboarding/welcome` | href (CTA nederst) | Ingen | Ingen |
| `/onboarding/checkout` | NavigateTo | Valg på `PricingCard`, og tier findes i `featuredTiers` | `level={tier.Level}`, `category={tier.AccessCategory}` |
| `/onboarding/checkout` | NavigateTo | Valg på `PricingCard`, men tier findes ikke (værn) | Ingen |

Links i underkomponenter (fx `HeroBanner`) og layout dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Fejl ved hentning af fremhævede abonnementer | Error (forslag) | Mangler: hverken siden eller `SubscriptionPricingService` logger |

Ingen poster for siden eller servicen i Logging Event Ids.md. Der tildeles intet EventId, før logningen implementeres.

## XML-dokumentation
* Opdaterede medlemmer: `LandingPage` (klasse)
* Udeladt (internal/protected/private): `OnInitializedAsync` (`protected override`, fravalgt). `PricingService`, `NavigationManager`, `featuredTiers` og `HandleSelectPlan` (private).

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `LandingPage.razor` l. 11, 33, 63; `HeroBanner.razor` l. 4 (`container-fluid px-3 px-md-4`) | Hardkodning | Bootstrap-padding lægges oven i `.public-main-content` (`--mgp-page-x`), så indrykningen bliver dobbelt. Efter CSS-reglerne når baggrundene i hero og prissektion heller ikke ud til kanten (ikke verificeret visuelt). Samme mønster som D1 i terms.md. | Én fælles tokenbaseret indholdsklasse, og mulighed for full-bleed sektioner i `PublicLayout`. |
| D2 | `LandingPage.razor` l. 41-45 | Manglende komponent | Skeleton-kortet er håndskrevet. Appendiks A definerer `SkeletonCard` (ikke verificeret, om den findes i koden). | Brug eller opret `SkeletonCard`. |
| D3 | `LandingPage.razor` l. 49-57 | Manglende komponent | En tom `featuredTiers` giver en overskrift uden indhold og uden forklaring. | `EmptyState` jf. Appendiks A, eller markup med `.empty-state` fra `feedback.css`. |
| D4 | `LandingPage.razor.css` l. 16-21 (`.landing-cta-inner`) | Dublet | `display: grid` + `gap: var(--mgp-space-sm)` findes som `.stack-sm`. | Tilføj `stack-sm` i markup og behold kun centreringen lokalt. |
| D5 | `HeroBanner.razor.css` l. 8-10 | Dublet | `color`, `font-size` og `font-weight` gentager `h1` i `reset.css`. | Fjern de tre linjer. |
| D6 | `HeroBanner.razor.css` l. 17 (`max-width: 52ch`) | Hardkodning | Magic value, som også findes i `feedback.css` (`.empty-content`). | Token, fx `--mgp-measure-narrow: 52ch`. |
| D7 | `HeroBanner.razor.css` l. 40-43 | Dublet | Fuld bredde på mobil findes som `.btn-mobile-full` (`forms.css`). | Brug `btn-mobile-full` på de to links. |
| D8 | `FeatureCard.razor.css` l. 3-4 og 19; `PricingCard.razor.css` l. 4 | Dublet | `display: grid` (og `gap` i `FeatureCard`) findes i `.card-entity`. `font-size-md` gentager `h3` i `reset.css`. | Fjern de gentagne linjer. |
| D9 | `FeatureCard.razor.css` l. 8-11 | Hardkodning | `translateY(-2px)` afviger fra `.card-clickable` (`-1px`). Hover-løftet antyder desuden, at kortet kan klikkes. | Fjern hover-effekten, eller gør kortet klikbart med `.card-clickable`. |
| D10 | `PricingCard.razor.css` l. 11 (`rgba(184, 107, 75, 0.18)`) | Hardkodning | Hardkodet terracotta og `3px` uden token. | Token `--mgp-accent-ring` i `colors.css`. |
| D11 | `PricingCard.razor.css` l. 50-51 og 66 | Dublet / Hardkodning | Listen gentager `.stack-xs`. Ikonets `margin-top: 0.15rem` er uden token. | Brug `stack-xs`. Justér ikonet med `line-height` eller et token. |

## Åbne punkter
* `/onboarding/welcome` har `[Authorize]` (jf. E2E-PageIndex). En anonym bruger, der klikker "Opret gratis konto", sendes derfor til login og ikke til registrering. Afklar, om det er tilsigtet.
* Det er ikke verificeret, om `/onboarding/checkout` læser `level` og `category`.
* Ingen fejlhåndtering omkring `GetFeaturedTiersAsync`. En databasefejl vælter forsiden.
* Med prerendering (standard) kører `OnInitializedAsync` to gange: to databasekald og muligt skeleton-blink. Overvej `[PersistentState]`.
* Overskriftsniveauer: `h3` i `FeatureCard` følger direkte efter `h1` uden `h2`.
* `PricingCard` viser "Priser er ekskl. moms". Priser til private forbrugere skal som udgangspunkt vises inkl. moms. Bør afklares juridisk.
* `HeroBanner` har en tom pladsholder i stedet for illustration.
* `App.razor` har `<html lang="en">`, men indholdet er dansk (WCAG 3.1.1).
* E2E-dækning: A1 (`OffentligeSiderLoadTests`) loader siden.
