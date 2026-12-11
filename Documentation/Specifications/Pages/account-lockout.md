# Dokumentation: Lockout

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Lockout` |
| Filer | `Components\Account\Pages\Lockout.razor` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (arvet fra `Components\Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` i `_Imports.razor`; `Routes` og `HeadOutlet` i `App.razor` har ingen `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Viser en statisk fejlbesked om, at kontoen er låst. Titel: "Konto låst – MyGardenPlanner". Sidens `h1` ("Konto låst") ligger i `AuthPageShell`.

## Primære filer
Lockout.razor

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Subtitle: string?` (ubrugt her), `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `PublicLayout` (via `_Imports.razor`) | Ingen sat af siden | Ingen (næste iteration) |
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
| Ingen | n/a | n/a | n/a |

Links i `PublicLayout` hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov; ingen poster for Lockout.razor i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: Ingen. Siden har ingen code-behind og ingen egne medlemmer.
* Udeladt: `AuthPageShell` og dens parametre (underkomponent, næste iteration).

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `Components\Account\Pages\Lockout.razor` l. 6-11 | Manglende komponent | Markup'en er identisk med danger-varianten i `Components\Account\Shared\StatusMessage.razor`. Komponenten kan ikke bruges uændret: den vælger kun danger, når teksten starter med "Error", og viser præfikset for brugeren. Den læser og sletter desuden status-cookien. | Tilføj en eksplicit `Variant`-parameter til `StatusMessage`, eller byg den generelle `StatusMessage` fra Appendiks A (varianter og scopes), og brug den her. |
| D2 | `Components\Layout\AuthPageShell.razor.css` l. 11 (`max-width: 960px`) | Hardkodning | Bredden på auth-layoutet er en px-værdi uden token. | Token `--mgp-auth-shell-max-width: 960px` i `spacing.css`. |
| D3 | `Components\Layout\AuthPageShell.razor.css` l. 35 (`letter-spacing: 0.05em`) | Hardkodning | Letter-spacing på versaltekst uden token. `forms.css` (`.read-only-label`) og `tables-lists.css` (`.data-table th`) bruger `0.03em` til samme formål. | Token `--mgp-letter-spacing-caps` i `typography.css`, brugt alle tre steder. |
| D4 | `Components\Layout\AuthPageShell.razor.css` l. 66 (`margin-top: 0.2rem`) | Hardkodning | Spacing uden for token-skalaen. | `var(--mgp-space-2xs)` (0.25rem). Kontrollér ikonets flugtning visuelt. |
| D5 | `Components\Layout\AuthPageShell.razor.css` l. 54 (`padding: 0`) | Dublet | `<ul>` har allerede Bootstrap-klassen `list-unstyled`, som fjerner venstre-padding. | Fjern `padding: 0`. |

## Åbne punkter
* Ifølge E2E-PageIndex redirecter Login kun hertil for en allerede låst bruger (`lockoutOnFailure: false`). Redirects fra andre sider er ikke verificeret.
* `.status-page` giver `margin-bottom` på `--mgp-space-lg` inde i kortet, hvor beskeden er sidste element. Ikke verificeret visuelt.
* `.auth-shell-grid` sætter horisontal padding med `--mgp-page-x`. Ifølge terms.md (D1) gør `.public-main-content` det også. `PublicLayout.razor.css` er ikke læst for denne side.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1). Samme punkt som i terms.md.
* E2E-dækning: B2 (`ForkertLoginTests`), status "ikke kørt". Titel og `h1` i E2E-PageIndex stemmer med koden.
