# Dokumentation: NotFound

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/not-found` |
| Filer | `Components\Pages\NotFound.razor` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout`) |
| Render mode | Statisk SSR (arvet: hverken siden, `Routes` eller `HeadOutlet` i `App.razor` har `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`; `AuthorizeRouteView` i `Routes.razor` har kun `DefaultLayout` og `NotAuthorized`) |

## Funktionalitet
Viser en dansk "Siden blev ikke fundet"-besked med et link til forsiden. Siden nås på to måder: Blazor-routeren peger på den via `NotFoundPage="typeof(Pages.NotFound)"` (`Routes.razor`), og `UseStatusCodePagesWithReExecute("/not-found")` re-eksekverer pipelinen til ruten ved tomme 4xx/5xx-svar. Titel: "Side ikke fundet – MyGardenPlanner". Sidens eneste `h1` ligger i siden selv (ikke i `PageHeader`).

## Primære filer
NotFound.razor (ingen code-behind, ingen .razor.css)

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

Siden bruger ingen egne Razor-komponenter. `empty-state` er rå markup med klasserne fra `feedback.css` (`empty-state`, `empty-search`, `empty-icon`, `empty-content`, `empty-actions`).

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen i siden | n/a | n/a |

Infrastruktur uden for siden:
* `Routes.razor`: `NotFoundPage="typeof(Pages.NotFound)"`.
* `PipelineConfigurationExtensions.UseWebPipeline`: `app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true)`. Placeret efter exception handler/HSTS og før `UseHttpsRedirection`, `UseRateLimiter` og `UseAntiforgery`.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/` | href (`<a class="btn btn-primary">Gå til forsiden</a>`) | Ingen | Ingen |

Links i `PublicLayout`, `PublicHeader` og `PublicFooter` (fx skip-linket `#main-content`) hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov; ingen poster for NotFound i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: ingen (siden har ingen code-behind og dermed ingen medlemmer).
* Udeladt (internal/protected/private): ingen.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `NotFound.razor` l. 7 (`container-fluid px-3 px-md-4`) | Hardkodning | Indholdet pakkes i en Bootstrap-container med hardkodet horisontal padding (1rem/1.5rem). `.public-main-content` giver allerede sideindrykning via `--mgp-page-x`, så indrykningen lægges to gange oven på hinanden. Samme mønster som `terms.md` D1. | Fjern `container-fluid px-3 px-md-4` og lad `--mgp-page-x` styre indrykningen. |
| D2 | `NotFound.razor` l. 8-21 (rå `empty-state`-markup) | Manglende komponent | Appendiks A beskriver en `EmptyState`-komponent (`Components/Feedback/EmptyState.razor`) med varianterne `first-use`, `context`, `filtered`, `search`, `restricted`, `processing` og `error`. Komponenten findes ikke i koden, så siden gentager ikon-, indholds- og handlingsmarkup manuelt. Varianten `empty-search` er semantisk til tomme søgeresultater, ikke til 404. | Opret `EmptyState` med parametrene `Variant`, `Icon`, `Title`, `Description`, `Actions` og brug den her. Overvej en variant `not-found` (muted ikon som `empty-search`). |
| D3 | `NotFound.razor` l. 18 (`<a href="/" class="btn btn-primary">`) | Manglende komponent | Handlingen er et rå `<a>` med Bootstrap-klasser. Appendiks A beskriver en `Button`-komponent, men et link-til-knap-mønster er ikke beskrevet. Ikke verificeret, om `Foundation/Button.razor` findes og kan rendere et link. | Dokumentér og brug en `Button`/`LinkButton`-variant med `href`, eller behold `<a>` og angiv det som tilsigtet i Appendiks A. |

## Åbne punkter
* `h1` ligger i `.empty-content`, men `feedback.css` styler kun `.empty-content h2, .empty-content h3`. `h1` får globalt `--font-size-xxl` (op til 3,25rem) og Bootstrap-margin, så overskriften er langt større end i andre empty states. Ikke verificeret visuelt.
* `UseStatusCodePagesWithReExecute` gælder alle 400-599-svar uden body, ikke kun 404. Et endpoint, der returnerer fx 403 eller 400 uden body, vil derfor vise "Siden blev ikke fundet". Ikke verificeret mod appens endpoints.
* Samspillet mellem `NotFoundPage` i `Routes.razor` og re-execute-middlewaren (hvilken af de to der rendrer siden ved `NavigationManager.NotFound()`, og hvilken statuskode siden svarer med) er ikke verificeret ved kørsel. Statuskoden 404 bevares af re-execute, men siden selv sætter den ikke.
* `PublicLayout` arver `LayoutComponentBase`, ikke `MainLayout`, så `#blazor-error-ui` fra `MainLayout.razor` vises ikke på denne side. Det gælder formentlig alle sider med `PublicLayout` (ikke verificeret). E2E-asserten "skjult #blazor-error-ui" består også, hvis elementet mangler.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1).
* Siden bruger ikke `PageHeader` (som Terms), og `h1` ligger i `empty-content`. Afklar, om det er tilsigtet.
* `FocusOnNavigate Selector="h1"` i `Routes.razor` har ingen effekt på en statisk SSR-side.
* `/not-found` er ikke nævnt i `E2E-PageIndex.md` (afsnit 4.1). Det er ikke verificeret, om `OffentligeSiderLoadTests` (A1) dækker ruten.