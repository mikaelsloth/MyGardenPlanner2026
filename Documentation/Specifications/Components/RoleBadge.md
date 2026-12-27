# Dokumentation: RoleBadge

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `/gardens/{GardenId}/access` via GardenMemberList, `/invite` (InviteAcceptancePage) |
| Filer | `Components\Domain\Gardens\RoleBadge.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Gardens` |
| Render mode | Arvet (ingen egen `@rendermode`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Viser en haves medlemsrolle som dansk klartekst i et badge. Er `IsOwner` sat, vises "Ejer" uanset `Category`.

## Primære filer
`RoleBadge.razor` / `RoleBadge.razor.cs`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| RoleBadge | Ingen (ren `<span>`) |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Category | `AccessCategory`, default `Viewer`, ikke `EditorRequired`. Medlemmets adgangskategori. Har ingen betydning for tekst eller farve, når `IsOwner` er `true`. |
| IsOwner | `bool`, default `false`, ikke `EditorRequired`. Markerer havens ejer. |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | - |

## Tilstande

| Tilstande | Tekst | CSS-klasser |
| ---- | ---- | ---- |
| Ejer | Ejer | `badge-role badge-primary` |
| Administrator | Administrator | `badge-role badge-primary` |
| Redaktør | Redaktør | `badge-role badge-accent` |
| Læser+ | Læser+ | `badge-role` |
| Læser | Læser | `badge-role` |

Ingen loading-, empty-, error- eller disabled-tilstand.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| AccessCategory | Enum (Core, ikke service/DTO) | `Administrator`, `Editor`; øvrige værdier via `ToDisplayName` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `Label` | Intern (private property) | - |
| `VariantClass` | Intern (private property) | - |
| `AccessCategoryExtensions.ToDisplayName` | Ekstern (Core) | `category: AccessCategory` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | - | - | - |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Ingen logging. Ren visning, intet behov. | - | - |

## XML-dokumentation
* Opdaterede medlemmer: `RoleBadge` (klasse), `Category`, `IsOwner`, `VariantClass`, `AccessCategoryExtensions` (klasse), `ToDisplayName`
* Udeladt (internal/protected/private): `Label` (private, ikke bedt om, selvforklarende)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| RB-01 | `wwwroot/03-components/cards.css`, `.badge-role.badge-accent` (ca. linje 291-295) | Hardkodning | `#FFF3E0` og `#E65100` bruges uden token. Kontrasten er ca. 3,46:1 og opfylder ikke WCAG AA (4,5:1) for lille tekst. Rammer "Redaktør". `#E65100` gentages i `.attention-summary-note`. | Indfør `--mgp-badge-accent-bg: var(--mgp-warning-bg)` og `--mgp-badge-accent-text: #653521` i `01-tokens/colors.css` (ca. 8,41:1), og brug dem i klassen. |
| RB-02 | `wwwroot/03-components/cards.css`, `.badge-role` (ca. linje 273-284) | Hardkodning | `padding: 0.2em 0.65em` har ingen token. | Indfør `--mgp-badge-padding-y` og `--mgp-badge-padding-x`. |
| RB-03 | `RoleBadge.razor.cs`, `VariantClass` | Afvigelse fra Appendiks A | Appendiks A: Redaktør = `secondary`, `accent` er forbeholdt "Afventer". Koden bruger `badge-accent` til Redaktør. `muted` (Læser) har ingen eksplicit klasse. `badge-secondary` og `badge-muted` findes ikke i `cards.css`. Administrator er ikke nævnt i appendikset. | Tilføj `.badge-role.badge-secondary`, brug den til Redaktør, og beskriv Administrator i Appendiks A. |
| RB-04 | `RoleBadge` (hele komponenten) | Afvigelse fra Appendiks A | Appendiks A nævner også invitationsstatusser (Afventer, Udløbet). Komponenten understøtter kun medlemsroller. | Udvid komponenten, eller ret appendikset til kun roller. |
| RB-05 | `RoleBadge.razor`, linje 3 | Manglende komponent | Egen `<span class="badge-role">` i stedet for Foundation-komponenten `Badge`. Ikke verificeret, om `Badge` kan dække varianterne. | Vurdér at bygge `RoleBadge` oven på `Badge`. |
| RB-06 | `InviteAcceptancePage.razor`, linje 29 (CSS: `.badge-role`) | Layout (udledt af CSS, ikke testet i browser) | Badget er direkte barn af `.stack-sm` (`display: grid`) og strækkes derfor i hele kortets bredde. | Tilføj `justify-self: start;` på `.badge-role`. |

## Åbne punkter
* RB-05 kræver `Badge.razor` og `Badge.razor.cs` for at kunne afgøres.
