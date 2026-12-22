# Dokumentation: FormSection

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `GardenInvitationForm` (l. 3), `InviteAcceptancePage` (l. 52), `OnboardingCheckoutPage` (l. 54) |
| Filer | `Components\Layout\FormSection.razor`, `.razor.cs` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Arvet (ingen egen `@rendermode`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Visuel opdeling af en formular: valgfri overskrift og introtekst over et form-grid med 1-4 kolonner. Kan markeres med en rød venstrestreg ved fejl.

## Primære filer
FormSection.razor / .razor.cs (ingen .razor.css eller .js; styling ligger globalt i `forms.css`)

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Kun rå HTML. Indhold leveres af forælderen via `ChildContent`. |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `Title` | `string?`, default `null`, nej. Overskrift (`h3`). Udelades ved tom eller blank værdi. |
| `Intro` | `string?`, default `null`, nej. Introtekst. Udelades ved tom eller blank værdi. |
| `HasError` | `bool`, default `false`, nej. Tilføjer klassen `form-section-error`. |
| `Columns` | `int`, default `1`, nej. Antal kolonner (2, 3 eller 4). Alle andre værdier giver 1 kolonne. Under 640 px vises altid 1 kolonne. |
| `ChildContent` | `RenderFragment?`, default `null`, nej. Se nedenfor. |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `ChildContent` | `RenderFragment?`. Vises i `div.form-grid`. Div'en renderes også, når `ChildContent` er `null`. |

Ingen events.

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| `default` | Overskrift, intro og grid. |
| `error` | `HasError = true`: 5 px rød venstrestreg (`--mgp-danger`). |

Ingen `loading`, `empty` eller `disabled`.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | – | – |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `GridClass` | Intern (private property) | Ingen. Oversætter `Columns` til `form-grid-2/3/4` eller tom streng. |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | – | – | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging (ren præsentationskomponent) | – | Intet behov. 1242 er fortsat næste ledige. |

## XML-dokumentation
* Opdaterede medlemmer: `FormSection` (klasse), `Title`, `Intro`, `HasError`, `Columns`, `ChildContent`, `GridClass`
* Udeladt (internal/protected/private): ingen

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `FormSection.razor` l. 7 (`<h3 class="h5">`) | Hardkodning | Bootstraps `.h5` har højere specificitet end `h3` i `reset.css`. Overskriften får derfor Bootstraps størrelse, vægt og linjehøjde i stedet for `--font-size-md`, `--font-weight-heavy` og `--mgp-line-height-tight`. | Erstat `h5` med en egen klasse, fx `.form-section-title`, i `forms.css` baseret på tokens. |
| D2 | `forms.css` l. 34 (`border-left: 5px solid var(--mgp-danger)`) | Hardkodning | `5px` har intet token, og `.form-section` har ingen venstre padding, så indholdet støder op mod stregen. | Indfør fx `--mgp-accent-border-width` og tilføj `padding-left: var(--mgp-space-md)`. `.card-attention` bruger samme 5 px. |
| D3 | `FormSection.razor` l. 3 / `forms.css` `.form-section` | Manglende komponent (afvigelse fra Appendiks A) | Appendiks A beskriver tematisk afgrænsede paneler med `--mgp-surface` og `--mgp-border`. Sektionen har hverken flade, kant eller padding. | Tilføj panelstil på `.form-section`, eller ret Appendiks A, hvis det flade udtryk er bevidst. |
| D4 | `FormSection.razor` l. 3 | Manglende komponent (accessibility) | Fejltilstanden vises kun med farve (WCAG 1.4.1). Der er ingen tekst til skærmlæsere og ingen kobling til formularvalideringen. | Tilføj fx en `ErrorMessage`-parameter, der vises som tekst og kobles på sektionen med `aria-describedby`. |
| D5 | `FormSection.razor` l. 3 og 7 | Manglende komponent (accessibility) | `<section>` har intet tilgængeligt navn og bliver derfor ikke et `region`-landemærke. | Giv overskriften et unikt `id` og sæt `aria-labelledby` på `<section>`. |
| D6 | `FormSection.razor` l. 7 | Hardkodning | Overskriftsniveauet er fast `h3`. Det kan give spring fra `h1` til `h3` afhængigt af siden (ikke verificeret i sidernes markup). | Tilføj `HeadingLevel`-parameter, som `EmptyState` har. |

## Åbne punkter
* `InviteAcceptancePage` bruger ifølge `invite.md` ikke `ChildContent`. Så renderes et tomt `.form-grid`, som giver et ekstra `gap` i bunden. Forslag: render kun div'en, når `ChildContent` ikke er `null`.
* `GardenInvitationForm` viser en fejlbesked, men sætter ikke `HasError`. Fejlblokken ligger desuden i én celle i 2-kolonne-gridet. Vurderes i dokumentationen af `GardenInvitationForm`.
* `Columns` uden for 2-4 giver 1 kolonne uden fejl eller advarsel.
