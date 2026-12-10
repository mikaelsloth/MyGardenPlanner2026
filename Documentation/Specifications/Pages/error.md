# Dokumentation: Error

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Error` |
| Filer | `Components\Pages\Error.razor`, `Components\Pages\Error.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout`) |
| Render mode | Statisk SSR (arvet: hverken siden, `Routes` eller `App.razor` angiver `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]` i siden eller `Components\_Imports.razor`) |

## Funktionalitet
Viser en generel fejlbesked, et forespørgsels-ID (hvis det findes) og et link til forsiden. Viser desuden altid en boks om udviklingstilstand. Titel: "Fejl – MyGardenPlanner". h1: "Der opstod en fejl".

## Primære filer
Error.razor / Error.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `HttpContext` (`[CascadingParameter]`) | Framework-kontekst | `TraceIdentifier` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `Activity.Current?.Id` (`System.Diagnostics`) | Ekstern | Ingen |
| `ShowRequestId` (property) | Intern | Ingen (`true`, når `RequestId` ikke er tom) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/` | href ("Gå til forsiden") | Ingen | Ingen |

Links i layout, header og footer hører til layoutet.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Ingen poster for Error i Logging Event Ids.md; ingen tilføjelser |

## XML-dokumentation
* Opdaterede medlemmer: `Error` (klasse)
* Udeladt (private): `HttpContext`, `RequestId`, `ShowRequestId`
* Udeladt (protected): `OnInitialized` (afventer afklaring)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `Components\Pages\Error.razor` l. 7 (`container-fluid px-3 px-md-4`) | Hardkodning | Bootstrap-padding lægges oven på `.public-main-content`, som allerede indrykker med `--mgp-page-x`. Dobbelt indrykning. | Fjern `container-fluid px-3 px-md-4`. |
| D2 | `Error.razor` l. 8-23 (`empty-state empty-error`) | Manglende komponent | Empty state er håndskrevet. Appendiks A beskriver `EmptyState` (variant `error`), men komponenten findes ikke i koden. `feedback.css` styler kun `h2`/`h3` i `.empty-content`, så sidens `h1` får global `h1`-størrelse og margin. | Opret `EmptyState` med variant, titel (valgbart overskriftsniveau), indhold og handlinger. Tilføj `.empty-content h1` i `wwwroot\03-components\feedback.css`. |
| D3 | `Error.razor` l. 25-37 (`status-message status-warning`) | Manglende komponent | Statusboksen er håndskrevet. Ifølge E2E-PageIndex skelner den eksisterende `StatusMessage` kun mellem success og danger ud fra præfikset "Error" (komponentfilen er ikke læst). | Udvid `StatusMessage` med variant (`warning`) og titel jf. Appendiks A. Bortfalder, hvis boksen fjernes (se åbne punkter). |
| D4 | `Error.razor` l. 7-38 | Manglende komponent | `.empty-state` har ingen bundmargin, og containeren har intet gap, så de to bokse støder op til hinanden (udledt af CSS, ikke set i browser). | Brug den eksisterende klasse `.stack-md` (`layout-shell.css`) på containeren. |

## Åbne punkter
* Boksen "Udviklingstilstand" vises ubetinget, også i produktion. Den viser tekniske instruktioner til slutbrugere (rest fra Blazor-skabelonen). Anbefaling: fjern den, eller vis den kun i Development.
* Hvordan siden nås (fx `UseExceptionHandler` i `Program.cs`) er ikke verificeret.
* Antagelse: der findes ingen `Error.razor.css`.
* E2E-PageIndex har ingen post for `/Error` (hverken i afsnit 4 eller 5).
* Layoutfund for `PublicLayout` står i `terms.md` (D4, D5) og gentages ikke her.
