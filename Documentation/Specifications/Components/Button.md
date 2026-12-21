# Dokumentation: Button

| Felt | Værdi |
| ---- | ---- |
| Bruges af | GardenInvitationForm, InvitationLinkCard, PaymentMockPage, RestoreFromBackupChoice, onboarding, /invite |
| Filer | `Components\Foundation\Button.razor` |
| Namespace | `MyGardenPlanner2026.Components.Foundation` |
| Render mode | Arvet |
| Adgang | Arves fra forælder |

## Funktionalitet
Fælles knap med varianter, størrelser samt disabled- og loading-tilstand. Klik videresendes kun, når knappen hverken er deaktiveret eller indlæser.

## Primære filer
Button.razor / .razor.cs

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Button | Ingen |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Variant | `ButtonVariant`, `Primary`, nej. Visuel variant: `Primary`, `Secondary`, `Accent`, `Danger`, `Ghost`, `Icon`. |
| Size | `ButtonSize`, `Default`, nej. `Default`, `Small` (`btn-sm`), `Large` (`btn-lg`). |
| Type | `string`, `"button"`, nej. HTML-attributten `type`. |
| Disabled | `bool`, `false`, nej. Deaktiverer knappen. |
| Loading | `bool`, `false`, nej. Viser spinner, deaktiverer knappen og sætter `aria-busy="true"`. |
| AriaLabel | `string?`, `null`, nej. Tilgængeligt navn. |
| CssClass | `string?`, `null`, nej. Ekstra CSS-klasser. |
| AdditionalAttributes | `IDictionary<string, object>?`, `null`, nej. Øvrige HTML-attributter (`CaptureUnmatchedValues`). |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnClick`, `EventCallback`. Udløses ved klik, når `Disabled` og `Loading` er `false`. |
| RenderFragment | `ChildContent`, `RenderFragment?`. Knappens indhold. Vises også under loading. |

## Tilstande

| Tilstand | Manifestation |
| ---- | ---- |
| default | `btn btn-{variant}` |
| hover / focus | CSS i `bootstrap-overrides.css` og `accessibility.css` |
| disabled | `disabled`, opacity 0.55 |
| loading | `.btn-spinner`, `disabled`, `aria-busy="true"` |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `VariantClass` | Intern | Ingen (læser `Variant`) |
| `SizeClass` | Intern | Ingen (læser `Size`) |
| `HandleClickAsync` | Intern | Ingen |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging. Ren UI-komponent. | – | Ikke relevant |

## XML-dokumentation
* Opdaterede medlemmer: `Button`, `ButtonVariant`, `ButtonSize` (inkl. værdier), alle `[Parameter]`-properties, `HandleClickAsync`
* Udeladt (private): `VariantClass`, `SizeClass`. Ikke bedt om.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent / Appendiks A) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `bootstrap-overrides.css` l. 107-112 (`.btn:disabled`) | Appendiks A | Sætter ikke farver. Bootstraps `.btn:disabled` har højere specificitet end `.btn-primary` m.fl. og bruger `--bs-btn-disabled-bg`. Disabled/loading `Primary` vil derfor vise Bootstraps blå. Vurderet ud fra CSS, ikke testet i browser. | Sæt `--bs-btn-disabled-bg`, `-color` og `-border-color` pr. variant med `--mgp-*`-tokens. |
| D2 | `bootstrap-overrides.css` l. 22-84 (varianter) | Appendiks A | `active`-tilstanden er ikke defineret. Bootstraps `.btn:first-child:active` overstyrer farverne. Vurderet ud fra CSS, ikke testet i browser. | Sæt `--bs-btn-active-bg`, `-color` og `-border-color` pr. variant. |
| D3 | `bootstrap-overrides.css` l. 86-88 (`.btn-icon`) | Hardkodning | `2.5rem` bredde. `min-height` fra `accessibility.css` giver 40×44 px. Kravet er 44×44 px. | `width` og `height: var(--mgp-touch-target-min)`. |
| D4 | `bootstrap-overrides.css` l. 48-52 (`.btn-accent`) | Appendiks A | Hvid tekst på `--mgp-accent` (#B86B4B) har kontrast ca. 4,0:1. WCAG AA kræver 4,5:1 for denne tekststørrelse. | Indfør en mørkere accent-token til knapbaggrund. |
| D5 | `bootstrap-overrides.css` l. 56 | Hardkodning | `filter: brightness(0.95)` som hover. | Token `--mgp-accent-dark`. |
| D6 | `bootstrap-overrides.css` l. 8 | Hardkodning | `font-size: 0.95rem` uden token. | `--font-size-sm` eller `--font-size-base`, evt. ny knap-token. |
| D7 | `bootstrap-overrides.css` l. 122 | Dublet | `.btn-spinner` har `margin-right`, og `.btn` har allerede `gap`. Afstanden bliver dobbelt. | Fjern `margin-right`. |
| D8 | `bootstrap-overrides.css` l. 117 og 119 | Hardkodning | `2px` og `999px`. | `var(--radius-pill)`. Evt. token for spinnerens stregtykkelse. |
| D9 | `bootstrap-overrides.css` l. 110-111 | Appendiks A | `pointer-events: none` betyder, at `cursor: not-allowed` aldrig vises. | Fjern `pointer-events: none`. Attributten `disabled` blokerer allerede klik. |
| D10 | `accessibility.css` (reduced motion, `.btn-spinner`) | Appendiks A | Spinneren får lys fyldfarve (`--mgp-surface-muted`) som skeletons. | Fjern `.btn-spinner` fra `background`-reglen, behold `animation: none`. |
| D11 | `Button.razor` l. 4-8 | Appendiks A | `@attributes` står efter `class`, `aria-busy` og `aria-label`. `class="..."` fra en forælder erstatter alle knappens klasser. | Flyt `@attributes` før de faste attributter. Brug `CssClass` til ekstra klasser. |
| D12 | `Button.razor.cs` l. 15 | Appendiks A | `AriaLabel` kræves ikke for `Variant="Icon"`. | Validér i `OnParametersSet` eller med bUnit-test hos kalderne. |
| D13 | `Button.razor.cs` l. 8 | Appendiks A | `ButtonSize` findes ikke i komponentordbogen. | Tilføj størrelserne i Appendiks A. |

Print (`.btn` skjules) og mobil (`.btn-mobile-full`) følger Appendiks A.

## Åbne punkter
* "Bruges af" er taget fra Komponent-Rækkefølge.xlsx. Alle kaldere er ikke verificeret mod kildekoden.
* "onboarding" i "Bruges af" angiver ikke en konkret side.
* Loading-tekst i bydeform (Appendiks A) er kalderens ansvar. Komponenten skifter ikke selv tekst.
