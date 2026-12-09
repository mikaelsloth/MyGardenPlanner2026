# Dokumentation: AboutPage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/about` |
| Filer | `Components\Pages\AboutPage.razor`, `Components\Pages\AboutPage.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout`) |
| Render mode | Statisk SSR (arvet: hverken siden, `Routes` eller `HeadOutlet` i `App.razor` har `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Viser en statisk, dansk informationsside om MyGardenPlanner: intro, fire funktionskort, afsnit om teknologi, krediteringer og kontakt. Siden har ingen interaktion, services eller dataadgang. Titel: "Om platformen – MyGardenPlanner". Sidens eneste `h1` ligger i `PageHeader`.

## Primære filer
AboutPage.razor / AboutPage.razor.cs (ingen `.razor.css`, ingen `.js`)

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `PageHeader` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Intro: string?` (bruges her), `LastUpdated: string?` (ubrugt her) | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (dokumenteres særskilt) |
| `PageTitle` (framework) | `ChildContent` | n/a |

Funktionskortene er almindelig markup (`div.card.card-entity`), ikke en komponent (se D3).

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

Sidens eneste data er `Features` (`private static readonly IReadOnlyList<(string Title, string Description)>`, 4 elementer: Projektstyring, Smart Budget, Botanisk Opslag, Billedarkiv), som rendres med `@foreach`.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `https://perenual.com` | href | Ingen | `target="_blank"`, `rel="noopener noreferrer"` |
| `https://icons.getbootstrap.com` | href | Ingen | `target="_blank"`, `rel="noopener noreferrer"` |
| `https://getbootstrap.com` | href | Ingen | `target="_blank"`, `rel="noopener noreferrer"` |
| `mailto:kontakt@mygardenplanner.dk` | href | Ingen | Ingen |

Links i `PublicLayout`, `PublicHeader` og `PublicFooter` (fx skip-linket `#main-content`) hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov; ingen poster for AboutPage i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: `AboutPage` (klasse)
* Udeladt (internal/protected/private): `Features` (`private static readonly`), iht. aftalt praksis (ingen XML-doc til private medlemmer).
* `PageHeader`-parametrene dokumenteres i næste iteration (underkomponent).

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `AboutPage.razor` l. 7 (`container-fluid px-3 px-md-4`) | Hardkodning | Indholdet pakkes i en Bootstrap-container med hardkodet horisontal padding (1rem/1.5rem). `.public-main-content` giver allerede sideindrykning via `--mgp-page-x`, så indrykningen lægges to gange. Samme mønster som `TermsPage.razor` l. 7. | Fjern `container-fluid px-3 px-md-4` og lad `--mgp-page-x` styre indrykningen, eller indfør én fælles indholdsklasse, der bruger tokens. |
| D2 | `AboutPage.razor` l. 6 (`<section class="section">`) | Dublet | `.section` (`reset.css`) giver `margin-top: var(--mgp-space-xl)`. `.public-main-content` giver allerede `padding-top: var(--mgp-page-y)` (= `--mgp-space-xl`). Top-afstanden lægges derfor to gange (ca. 4rem). Visuel effekt er ikke verificeret. Ikke verificeret, om Terms/Privacy har samme mønster. | Fjern klassen `section` fra den yderste `<section>`. `.section` bevares på de indre blokke, hvor afstanden mellem afsnit er tilsigtet. |
| D3 | `AboutPage.razor` l. 14-19 (`div.card.card-entity.h-100` × 4) | Manglende komponent | Funktionskortene er inline markup. Appendiks A har `FeatureCard` (Domain, "platformens nøglefunktioner", `h3`). `Components.Domain.Marketing` importeres i `_Imports.razor`, men det er ikke verificeret, at `FeatureCard.razor` findes. | Brug `FeatureCard` (`Title: string`, `Description: string`) i stedet for inline markup. Findes den ikke, oprettes den i `Components\Domain\Marketing`. |
| D4 | `AboutPage.razor` l. 15 (`data-density="default"`) | Dublet | `[data-density="default"]` (`density.css`) sætter præcis de samme værdier som `:root`-standarden. Attributten ændrer intet og er gentaget på hvert kort. | Fjern attributten. Hvis density skal styres, sættes den én gang på en overordnet container. |
| D5 | `AboutPage.razor` l. 16 (`<h3 class="h5">`) | Hardkodning | Bootstrap `.h5` omgår typografi-tokens. `reset.css` styrer `h3` via `--font-size-md`, men definerer ikke `.h5`. | Fjern `.h5`, eller definér `.card-title` i `cards.css` (klassen refereres allerede i `.card-archived .card-title`, men har ingen egen definition) med `font-size: var(--font-size-md)`. |
| D6 | `AboutPage.razor` l. 11 og 14 (`row g-4`, `col-md-6 col-lg-3`) | Hardkodning | Bootstrap-grid bruger sine egne breakpoints (md 768 px, lg 992 px) i stedet for designsystemets (640 px / 940 px). Gutter `g-4` (1.5rem) er hardkodet i stedet for `--mgp-space-lg`. | Ny klasse `.feature-grid` (fx i `cards.css`): `display: grid; grid-template-columns: repeat(auto-fit, minmax(<token>, 1fr)); gap: var(--mgp-space-lg);` (samme mønster som `.summary-grid` og `.thumbnail-grid`). |
| D7 | `AboutPage.razor` l. 23-29, 31-38, 40-49 (`div.section.stack-md` × 3) | Manglende komponent | Samme afsnitsmarkup (`h2` + indhold) er gentaget 3 gange. Samme mønster som `terms.md` D2 (bekræftet i About). Appendiks A har ingen komponent til tekstafsnit. | Ny komponent `ContentSection` (`Title: string`, `ChildContent`), delt med Terms og Privacy. |
| D8 | `AboutPage.razor` l. 34-36 (`target="_blank" rel="noopener noreferrer"` × 3) | Manglende komponent | Samme eksterne link-attributter er gentaget. Lav prioritet. | Komponent `ExternalLink` (`Href: string`, `ChildContent`), der sætter attributterne. |

## Åbne punkter
* **Placeholder-tekst i produktion:** `AboutPage.razor` l. 46-48 viser en synlig note: "Bemærk: e-mailadressen ovenfor er et forslag – indsæt jeres reelle kontaktadresse før udgivelse." Teksten skal fjernes eller afklares før udgivelse. Samme adresse (`kontakt@mygardenplanner.dk`) er hardkodet i `terms.md`. Ikke verificeret om Privacy og `PublicFooter` har den. Overvej én fælles konstant.
* **Heading-hierarki:** `h1` (PageHeader) efterfølges af `h3` i funktionskortene uden et `h2` imellem. Første `h2` er "Teknologi". Appendiks A kræver korrekt h1→h2-hierarki. Forslag: `h2` "Funktioner" over kortene (evt. `.sr-only`). Ikke et designfund (uden for kriterierne), men et tilgængelighedspunkt.
* **Indhold ikke verificeret mod implementering:** Funktionskortene (budget med "worst-case", Perenual-integration, billedarkiv) og krediteringen af Perenual er ikke kontrolleret mod koden (Infrastructure ikke læst). Krediteringerne af Bootstrap 5.3.8 og Bootstrap Icons 1.13.1 stemmer med CDN-links i `App.razor`.
* **Render mode og `_Imports`:** Statisk SSR er udledt af `App.razor` og siden selv. `Components/Pages/_Imports.razor` findes ikke. `PageHeader` importeres via `Components/_Imports.razor` (`@using MyGardenPlanner2026.Components.Layout`). Det lukker antagelsen i `terms.md`.
* **Delte fund:** `PageHeader.razor.css` (68ch som magic value), `PublicLayout.razor.css` (`.sr-only`-dublet, `z-index: 9999`) og skip-linkets Bootstrap-utilities (`terms.md` D3-D5) gælder også `/about`, men hører til layout/underkomponenter og repeteres ikke her.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1). Samme punkt som i `terms.md`.
* **E2E:** `E2E-PageIndex.md` (4.1) angiver titel og `h1`, og begge stemmer med koden. A1 (`OffentligeSiderLoadTests`) loader siden. Kort, sektioner og links er ikke beskrevet som dækket.