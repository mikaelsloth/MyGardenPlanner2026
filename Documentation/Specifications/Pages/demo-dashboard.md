# Dokumentation: DemoDashboardPage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/demo-dashboard` |
| Filer | `Components\Pages\DemoDashboardPage.razor` |
| Layout | `MyGardenPlanner2026.Components.Layout.AppShell` (`@layout`) |
| Render mode | InteractiveServer (`@rendermode` på siden) |
| Adgang | `[Authorize]` (kun login, ingen rolle eller policy). Desuden sender `OnboardingGate` i `AppShell` brugere uden aktiv haveadgang til `/onboarding/welcome` |

## Funktionalitet
Viser en sandkasse-visning for brugere på den gratis prøveversion: en advarselsbanner med link til opgradering, `h1` "Din sandkasse-have" og et `Card` "Bede" med en deaktiveret knap "Opret nyt bed" (bag `PermissionGate`). Siden har ingen data, services eller interaktion. Titel: "Demo Dashboard – MyGardenPlanner". Anonyme brugere sendes til login via `Routes.razor` (`RedirectToLogin`).

## Primære filer
DemoDashboardPage.razor / DemoDashboardPage.razor.cs (tom partial class) / DemoDashboardPage.razor.css

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `StatusBanner` (`Components\Foundation`) | `Variant: StatusBannerVariant` (her `Warning`), `IconClass: string?` (her `bi-exclamation-triangle`), `Dismissible: bool` (ubrugt), `OnDismiss: EventCallback` (ubrugt), `ChildContent: RenderFragment?` | Ingen (næste iteration) |
| `Card` (`Components\Foundation`) | `Variant: CardVariant` (her `Entity`), `Title: string?` (her "Bede"), `Description: string?`, `DataDensity: string` (ubrugt, standard "default"), `HeaderExtra: RenderFragment?` (ubrugt), `ChildContent: RenderFragment?`, `Actions: RenderFragment?` (ubrugt) | Ingen (næste iteration) |
| `PermissionGate` (`Components\Foundation`) | `IsAuthorized: bool` (`[EditorRequired]`, her `false`), `Mode: PermissionGateMode` (standard `Disable`), `HintText: string?` (her "Tilkøb abonnement for at oprette ubegrænsede bede"), `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `AppShell` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `OnboardingGate` (`Components\Layout`, via `AppShell`) | `ChildContent: RenderFragment?` | Ingen (næste iteration) |
| `AppNavDrawer` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `PermissionHint` (indirekte via `PermissionGate`) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/onboarding/checkout` | href (`<a class="btn btn-primary btn-sm ms-3">` "Opgrader abonnement nu", inde i `StatusBanner`) | Ingen (banneren vises altid) | Ingen |

Links i `AppShell` hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov (ingen logik); ingen poster for DemoDashboardPage i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: `DemoDashboardPage` (klasse)
* Udeladt (internal/protected/private): ingen. Klassen har ingen medlemmer.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `DemoDashboardPage.razor` l. 8 (`container-fluid px-3 px-md-4`), `DemoDashboardPage.razor.css` l. 3-4 (`padding-top/bottom: var(--mgp-page-y)`) | Hardkodning | Bootstrap-container med hardkodet horisontal padding (1rem/1.5rem). Den lokale CSS lægger desuden `--mgp-page-y` som lodret padding. `main` i `reset.css` bruger allerede `--mgp-page-x` og `--mgp-page-y`, så indrykningen lægges flere gange oven på hinanden. Samme mønster som D1 i terms.md. | Fjern `container-fluid px-3 px-md-4` og den lodrette padding i `.demo-dashboard-page`. Lad `--mgp-page-x` og `--mgp-page-y` styre indrykningen. |
| D2 | `DemoDashboardPage.razor.css` l. 2-7 (`.demo-dashboard-page`) | Dublet | Efter D1 består klassen kun af `display: grid; gap: var(--mgp-space-lg)`. Det er identisk med utility-klassen `.stack-lg` i `layout-shell.css`. | Brug `class="stack-lg"` på rod-`div` og slet `DemoDashboardPage.razor.css`. |
| D3 | `DemoDashboardPage.razor` l. 11 (`ms-3`) | Hardkodning | Bootstrap-utility bruges til afstand mellem tekst og knap i banneren i stedet for spacing-token. `StatusBanner` har ingen slot til handlinger, så knappen ligger i `ChildContent`. | Dedikeret klasse (fx `.status-banner-action` i `feedback.css` med `margin-inline-start: var(--mgp-space-md)`) eller en `Actions`-parameter på `StatusBanner`. |
| D4 | `DemoDashboardPage.razor` l. 19-20 (`PermissionGate` + `<button ... disabled>`) | Dublet | Knappen er deaktiveret to gange. `.permission-gate-disabled` (`bootstrap-overrides.css`) sætter `opacity: 0.55` på wrapperen, og `.btn:disabled` sætter `opacity: 0.55` på knappen. Opaciteterne ganges, så knappen vises med ca. 0,30. Bemærk: fjernes kun `disabled`, kan knappen stadig nås med tastatur, fordi wrapperen kun har `pointer-events: none`. | Vælg ét lag. Enten kun `disabled` på knappen uden wrapper-opacity, eller `inert` + opacity i `PermissionGate` og ingen `disabled` på knappen. Afgøres i dokumentationen af `PermissionGate`. |

## Åbne punkter
* Render mode afklaret: `@rendermode InteractiveServer` på siden er nødvendig, fordi `AppShell` (arvet) har en mobilmenu-toggle med `@onclick`. Selve siden har ingen interaktion.
* `OnboardingGate` (læst): redirect til `/onboarding/welcome` sker via `NavigateTo`, og linket hører til layoutet. Gaten skelner ikke mellem sandkasse-have og betalt have.
* Siden kræver mindst én haveadgang (via `OnboardingGate`), men tjekker ikke, at brugeren har en sandkasse-have eller prøveperiode. En bruger med en betalt have ser også "Du benytter i øjeblikket en gratis prøveversion" og en deaktiveret "Opret nyt bed".
* Siden er ikke dækket af E2E (ikke i E2E-PageIndex 4.6). E2E-PageIndex 4.5 oplyser, at "Opret gratis prøveperiode" på `/onboarding/welcome` navigerer hertil. `OnboardingWelcomePage` er ikke læst.
* Heading-hierarki: `Card` renderer `Title` som `h3`, så siden springer fra `h1` til `h3`. Hører til `Card` (næste iteration). Appendiks A kræver h1 → h2.
* `PermissionGate` forbinder ikke hinten til den deaktiverede knap med `aria-describedby`, som Appendiks A (PermissionHint) kræver. Hører til `PermissionGate` (næste iteration).
* `StatusBanner` ligger inde i et padded container. Appendiks A beskriver den som tværgående linje øverst på siden. Ikke verificeret visuelt.
* Knappen "Opret nyt bed" er en rå `<button class="btn btn-primary">`. Appendiks A nævner `Button.razor`, men filen er ikke læst, og det er ikke verificeret, at den findes.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1). Se terms.md.