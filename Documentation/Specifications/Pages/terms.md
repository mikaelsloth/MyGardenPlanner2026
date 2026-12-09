# Dokumentation: TermsPage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/terms` |
| Filer | `Components\Pages\TermsPage.razor`, `Components\Pages\TermsPage.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout`) |
| Render mode | Statisk SSR (arvet: hverken siden, `Routes` eller `HeadOutlet` i `App.razor` har `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Viser MyGardenPlanners handelsbetingelser som statisk dansk tekst i 9 nummererede afsnit. Siden har ingen interaktion, services eller dataadgang. Titel: "Handelsbetingelser – MyGardenPlanner". Sidens eneste `h1` ligger i `PageHeader`.

## Primære filer
TermsPage.razor / TermsPage.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `PageHeader` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Intro: string?` (ubrugt her), `LastUpdated: string?` | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

Sidens eneste data er konstanten `LastUpdated` (`"20. august 2026"`, `private const string`).

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `mailto:kontakt@mygardenplanner.dk` | href | Ingen | Ingen |

Links i `PublicLayout`, `PublicHeader` og `PublicFooter` (fx skip-linket `#main-content`) hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov; ingen poster for TermsPage i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: `TermsPage` (klasse)
* Udeladt (internal/protected/private): `LastUpdated` (`private const`). Afventer svar på, om den skal dokumenteres.
* `PageHeader`-parametrene dokumenteres i næste iteration (underkomponent).

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `TermsPage.razor` l. 7 (`container-fluid px-3 px-md-4`) | Hardkodning | Sidens indhold pakkes i en Bootstrap-container med hardkodet horisontal padding (1rem/1.5rem). `.public-main-content` giver allerede sideindrykning via `--mgp-page-x`, så indrykningen lægges to gange oven på hinanden. Ikke verificeret, om About og Privacy har samme mønster. | Fjern `container-fluid px-3 px-md-4` og lad `--mgp-page-x` styre indrykningen. Alternativt indfør én fælles indholdsklasse, der bruger tokens. |
| D2 | `TermsPage.razor` l. 10-65 (9 × `<div class="stack-xs"><h2>…</h2><p>…</p></div>`) | Manglende komponent | Samme afsnitsmarkup er gentaget 9 gange. Appendiks A har ingen komponent til tekstafsnit (`FormSection` og `ReadOnlySection` passer ikke). | Ny komponent, fx `ContentSection` med parametrene `Title: string` og `ChildContent`. Den kan genbruges i About og Privacy (ikke verificeret, at de har samme mønster). |
| D3 | `PageHeader.razor.css` l. 5 (`max-width: 68ch`) | Hardkodning | 68ch er en magic value, som også findes i `reset.css` (`p`), `forms.css` (`.form-intro`) og `cards.css` (`.card-description`). | Token `--mgp-measure-readable: 68ch` i `spacing.css` eller `typography.css`, brugt alle fire steder. |
| D4 | `PublicLayout.razor.css` l. 12-35 (`.sr-only`, `.sr-only-focusable:focus`) | Dublet | `.sr-only` er allerede defineret globalt i `accessibility.css` (med `!important`). Den lokale kopi er overflødig. `z-index: 9999` er hardkodet uden token. | Fjern `.sr-only` fra den lokale CSS. Flyt `.sr-only-focusable:focus` til `accessibility.css` med et z-index-token. |
| D5 | `PublicLayout.razor` l. 6 (`position-absolute p-2 m-2`) | Hardkodning | Bootstrap-utilities bruges til spacing på skip-linket i stedet for spacing-tokens. | Dedikeret klasse (fx `.skip-link`) med `--mgp-space-xs`. |

## Åbne punkter
* `PageHeader` bruges uden `@using` i `TermsPage.razor`. Antagelse: namespacet importeres via en `_Imports.razor` (ikke læst).
* `App.razor` har `<html lang="en">`, mens indholdet er dansk. Det er ikke et designfund, men afviger fra WCAG 3.1.1 (sprog på siden).
* `LastUpdated` er en hardkodet streng (`"20. august 2026"`). Overvej `DateOnly` med da-DK-formatering, så datoen ikke vedligeholdes som fritekst.
* `kontakt@mygardenplanner.dk` er hardkodet i markup. Ikke verificeret, om samme adresse findes i Privacy og `PublicFooter`.
* Afsnit 6 henviser til "afsnit 4" som fast tekst. Ændres nummereringen, skal henvisningen rettes manuelt.
* Hvorvidt `PublicHeader`/`NavDrawer` er interaktive (hamburger, fokus-trap) er ikke verificeret. Siden selv er statisk.
* E2E-dækning: A1 (`OffentligeSiderLoadTests`) loader siden. Titel og `h1` i E2E-PageIndex stemmer med koden.