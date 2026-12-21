# Dokumentation: Badge

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `GardenInvitationForm`, `InvitationLinkCard` (begge på `/gardens/{GardenId}/access`) |
| Filer | `MyGardenPlanner2026\MyGardenPlanner2026\Components\Foundation\Badge.razor` |
| Namespace | `MyGardenPlanner2026.Components.Foundation` |
| Render mode | Arvet (ingen egen `@rendermode`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Viser et kompakt mærkat med valgfrit indhold i en af fire visuelle varianter. Komponenten har ingen interaktion eller egen logik ud over valg af CSS-klasse.

## Primære filer
Badge.razor / Badge.razor.cs

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | n/a |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `Variant` | `BadgeVariant`, default `Neutral`, ikke `EditorRequired`. Vælger visuel variant: `Neutral`, `Primary`, `Accent`, `DangerSoft`. |
| `ChildContent` | `RenderFragment?`, default `null`, ikke `EditorRequired`. Mærkatets indhold. |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `ChildContent` | `RenderFragment?`. Vises altid inde i `<span>`. Ved `null` er mærkatet tomt. |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| `default` | Eneste tilstand (svarer til Appendiks A). |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `VariantClass` (private property) | Intern | Ingen. Oversætter `Variant` til `badge-primary`, `badge-accent`, `badge-danger-soft` eller tom streng. |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging | – | Ikke relevant (ren visningskomponent) |

## XML-dokumentation
* Opdaterede medlemmer: `Badge` (klasse), `BadgeVariant` (inkl. `Neutral`, `Primary`, `Accent`, `DangerSoft`), `Variant`, `ChildContent`, `VariantClass`
* Udeladt (internal/protected/private): Ingen

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `wwwroot\03-components\cards.css` l. 293-294 (`.badge-role.badge-accent`) | Hardkodning | `#FFF3E0` og `#E65100` er ikke tokens. Appendiks A angiver `--mgp-accent`. Kontrasten er ca. 3,5:1, under WCAG AA's 4,5:1 for lille tekst. | Brug `background: var(--mgp-warning-bg)` og en ny token `--mgp-warning-text: #653521` i `colors.css` (ca. 8:1). Reglen deles med `.attention-badge-level-2`, som også ændres. |
| D2 | `wwwroot\03-components\cards.css` l. 278 (`padding: 0.2em 0.65em`) | Hardkodning | Padding er faste værdier uden token. | Indfør komponent-tokens `--mgp-badge-padding-y` og `--mgp-badge-padding-x`. |
| D3 | `Components\Foundation\Badge.razor` l. 3 (`badge-role`) | Afvigelse fra Appendiks A (navngivning) | Den generelle `Badge` bruger en rollespecifik CSS-klasse, også til ikke-roller. | Omdøb til `.mgp-badge` (undgår sammenfald med Bootstraps `.badge`). Ret samtidig `cards.css`, `print.css` og `RoleBadge`. |
| D4 | `Components\Foundation\Badge.razor.cs` (`BadgeVariant`) | Afvigelse fra Appendiks A (variants) | Ordbogen har `neutral`, `primary`, `accent`, `danger`, `archived`. Koden har `DangerSoft` i stedet for `danger` og mangler `archived`. `.badge-archived` findes i `cards.css`, men kan ikke vælges via `Badge`. | Tilføj `Archived`, eller fjern den fra ordbogens `Badge`, hvis `ArchivedBadge` skal dække behovet. Ret navnet `danger` til `danger-soft` i ordbogen. |
| D5 | `Components\Domain\Gardens\RoleBadge.razor` l. 3 og `RoleBadge.razor.cs` (`VariantClass`) | Manglende komponent / Dublet | `RoleBadge` skriver selv `<span class="badge-role">` og gentager klassenavnene. | Brug `<Badge Variant="...">` og lad `RoleBadge` returnere `Badge.BadgeVariant`. |
| D6 | `Components\Domain\Gardens\GardenInvitationForm.razor` l. 38-40 | Afvigelse fra Appendiks A (formål) | En hel sætning om gratis invitationer vises som mærkat. `Badge` er til kompakt status. Forælderen `.stack-2xs` er et grid, så mærkatet strækkes formentlig i fuld bredde (ikke visuelt verificeret). | Vis teksten som `<p class="help">`. |

## Åbne punkter
* `Badge` videresender ikke ekstra attributter (`class`, `title`, `aria-*`). Overvej `[Parameter(CaptureUnmatchedValues = true)]`, når der opstår et konkret behov.
* "Bruges af" bygger på `Komponent-Rækkefølge.xlsx`. Der er ikke søgt i hele kildekoden.
