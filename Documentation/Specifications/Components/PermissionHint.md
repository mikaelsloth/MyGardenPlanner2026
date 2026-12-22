# Dokumentation: PermissionHint

| Felt | Værdi |
| ---- | ---- |
| Bruges af | PermissionGate (direkte); /demo-dashboard (indirekte via PermissionGate) |
| Filer | Components\Foundation\PermissionHint.razor |
| Namespace | MyGardenPlanner2026.Components.Foundation |
| Render mode | Arvet (ingen egen `@rendermode`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Viser en kompakt forklarende tekst, fx under en deaktiveret knap eller et deaktiveret felt.
Komponenten har ingen egen logik. Forælderen bestemmer, hvornår den vises.

## Primære filer
PermissionHint.razor / PermissionHint.razor.cs

Styling ligger globalt i `wwwroot/03-components/feedback.css` (`.permission-hint`).

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | - |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `ChildContent` | `RenderFragment`, default `default!`, `EditorRequired`: ja. Den forklarende tekst, der vises i `<p class="permission-hint">`. |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| RenderFragment | `ChildContent` (`RenderFragment`). Vises altid, når komponenten renderes. |

Ingen events.

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| visible | Eneste tilstand. Er `ChildContent` null, renderes et tomt `<p>`. |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | - | - |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | - | - |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | - | - | - |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Ingen logging (ingen logik) | - | Ikke relevant |

## XML-dokumentation
* Opdaterede medlemmer: `ChildContent`
* Udeladt (internal/protected/private): ingen (komponenten har ingen)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent / Afvigelse fra Appendiks A) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| PH-01 | PermissionHint.razor, linje 3 | Afvigelse fra Appendiks A (accessibility) | Appendiks A kræver, at hintet kobles til den deaktiverede knap via `aria-describedby`. Komponenten kan ikke modtage et `id`, så en knap kan ikke pege på selve `<p>`-elementet. | Tilføj `[Parameter] public string? Id` (eller `AdditionalAttributes` med `CaptureUnmatchedValues`) og sæt det på `<p>`. Forælderen sætter `aria-describedby`. |
| PH-02 | wwwroot/03-components/print.css, skjul-listen i `@media print` | Afvigelse fra Appendiks A (print) | Appendiks A siger, at PermissionHint skjules ved print. `.permission-hint` står ikke på listen. | Tilføj `.permission-hint` til listen med `display: none !important`. |
| PH-03 | Components\Foundation\PermissionHint.razor (placering) | Afvigelse fra Appendiks A (mappestruktur) | Appendiks A placerer PermissionHint under Feedback (afsnit 1.3 C og 3.1). Koden har den i Foundation. | Vælg én: flyt komponenten til `Components\Feedback`, eller ret Appendiks A. |
| PH-04 | wwwroot/01-tokens/colors.css, linje 17 (brugt via `.permission-hint`) | Afvigelse (tilgængelighed, WCAG 2.1 AA kontrast) | `--mgp-text-muted` (#6F766D) giver ca. 4,7:1 på hvid, 4,4:1 på `--mgp-bg` og 3,9:1 på `--mgp-surface-muted`. Kravet er 4,5:1 for lille tekst (`--font-size-xs`). | Gør `--mgp-color-gray-600` mørkere, fx #626860 (mindst 4,5:1 på alle tre). Bemærk: ændringen slår igennem globalt. |

Ingen dubletter eller hardkodede værdier fundet i `.permission-hint`. Farve, skriftstørrelse og top-margin bruger tokens.

## Åbne punkter
* Dokumentationen af PermissionGate skal afklare, hvornår hintet vises, og om `aria-describedby` håndteres dér.
* Ligger hintet inde i et element med `.permission-gate-disabled` (`opacity: 0.55`), bliver kontrasten lavere. Tjekkes i PermissionGate.
