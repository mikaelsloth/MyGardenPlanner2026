# Dokumentation: EmptyState

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `OnboardingCheckoutPage` (l. 18 og 29), `InviteAcceptancePage` (l. 18) |
| Filer | `Components\Foundation\EmptyState.razor`, `.razor.cs` |
| Namespace | `MyGardenPlanner2026.Components.Foundation` |
| Render mode | Arvet (begge forbrugende sider er `InteractiveServer`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Generisk tom-tilstand til sider, sektioner og søgeresultater uden data. Viser ikon, overskrift, valgfri beskrivelse, ekstra indhold og handlinger (jf. Appendiks A, `EmptyState`).

## Primære filer
EmptyState.razor / .razor.cs (ingen .razor.css eller .js). Styling er global: `wwwroot/03-components/feedback.css` og `print.css`.

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Kun almindelig markup |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `Variant` | `EmptyStateVariant`, default `FirstUse`. Bestemmer den visuelle variant. |
| `IconClass` | `string`, `EditorRequired`. Bootstrap Icons-klasse, fx `bi-exclamation-triangle`. Præfikset `bi` sættes af komponenten. |
| `Title` | `string`, `EditorRequired`. Overskrift. |
| `Description` | `string?`, default `null`. Vises kun, hvis den ikke er tom eller blank. |
| `Inline` | `bool`, default `false`. Venstrestillet, kompakt visning (`.empty-state-inline`). |
| `HeadingLevel` | `int`, default `2`. `1` giver `h1`, `3` giver `h3`, alle andre værdier giver `h2`. |
| `[CascadingParameter]` | Ingen |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `ChildContent` | `RenderFragment?`. Vises i `.empty-content` efter beskrivelsen. |
| `Actions` | `RenderFragment?`. Vises i `.empty-actions`. Wrapperen udelades, når den er `null`. |
| Events | Ingen |

## Tilstande

| Tilstande | Visning |
| ---- | ---- |
| `FirstUse` (default), `Context` | Grundvisning uden ekstra klasse. Stiplet kant og grønt ikon. |
| `Filtered`, `Search` | Dæmpet ikon (`.empty-filtered`, `.empty-search`). |
| `Restricted` | Fuldt optrukket kant og dæmpet ikon (`.empty-restricted`). |
| `Processing` | Dæmpet ikonbaggrund (`.empty-processing`). |
| `Error` | Rød kant og rødt ikon (`.empty-error`). Eneste variant, der bruges af de to sider. |
| `Inline` | Kan kombineres med alle varianter. |
| Print | Skjules (`.empty-state` i `print.css`). |

Komponenten har ingen loading- eller disabled-tilstand.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | – | – |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `VariantClass` (privat property) | Intern | Ingen. Oversætter `Variant` til CSS-klasse. |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | – | Links i `Actions` hører til den forbrugende side. | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen (ren visningskomponent) | – | Ikke relevant |

## XML-dokumentation
* Opdaterede medlemmer: `EmptyStateVariant` (inkl. værdier), `Variant`, `IconClass`, `Title`, `Description`, `Inline`, `HeadingLevel`, `ChildContent`, `Actions`, `VariantClass`
* Udeladt (internal/protected/private): ingen. Klassens eksisterende `<summary>` er uændret.

## Designfund

| ID | Fil / linje | Kategori | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `feedback.css`, `.empty-content h2, .empty-content h3`; `EmptyState.razor` (`HeadingLevel == 1`) | Afvigelse | `h1` er ikke med i selektoren. Med `HeadingLevel="1"` får overskriften global størrelse (`--font-size-xxl`) og beholder bundmargin. | Tilføj `.empty-content h1` til selektoren, og sæt `font-size: var(--font-size-xl)`. |
| D2 | `feedback.css`, `.empty-state-inline` og `@media (max-width: 640px) .empty-state` | Afvigelse | Mobilreglen har samme specificitet og står senere. Den overskriver derfor padding for `Inline`, som får `--mgp-space-xl --mgp-space-md`. | Tilføj `.empty-state-inline { padding: var(--mgp-space-md); }` i media queryen. |
| D3 | `feedback.css`, `.empty-icon` (`width`/`height: 3rem`) | Hardkodning | Værdien svarer til `--mgp-space-2xl`. | `var(--mgp-space-2xl)`, eller et token `--mgp-empty-icon-size`. |
| D4 | `feedback.css`, `.empty-icon` (`font-size: 1.4rem`) | Hardkodning | Størrelse uden token. | `var(--font-size-lg)` (1.25rem, lidt mindre end nu). |
| D5 | `feedback.css`, `.empty-content` (`max-width: 52ch`) | Hardkodning | Magic value. | Token `--mgp-empty-content-max-width: 52ch`. |
| D6 | `feedback.css`, `.empty-filtered`/`.empty-search` og `.empty-restricted .empty-icon` | Dublet | Identiske deklarationer (`--mgp-surface-muted`, `--mgp-text-muted`). | Saml selektorerne i én regel. |
| D7 | `feedback.css`, `.empty-icon`; `cards.css`, `.action-icon`; `forms.css`, `.upload-icon` | Dublet | Samme runde ikonflade er defineret tre gange (3rem, 2.75rem, 2.75rem). | Fælles klasse `.icon-circle` med størrelsestoken. |
| D8 | `Components\Foundation\EmptyState.razor` (placering) | Afvigelse | Appendiks A placerer `EmptyState` under Feedback (kategori C og mappen `Components/Feedback/`). Koden ligger i `Foundation`. | Ret Appendiks A, eller flyt komponenten. |

## Åbne punkter
* Ingen af de to sider sætter `HeadingLevel`. Nogle tilstande har derfor ingen `h1` (se `invite.md` D8 og `onboarding-checkout.md`, Åbne punkter). Ret D1, før siderne sættes til `HeadingLevel="1"`.
* Appendiks A kræver svar på "næste skridt" og en primær handlingsknap. `Actions` er valgfri, og `InviteAcceptancePage` bruger den ikke.
* `Error`-varianten har ingen `role="alert"` eller `aria-live`. Det er ikke testet, om skærmlæsere annoncerer fejlen efter asynkron indlæsning.
* `FirstUse` og `Context` ser ens ud. Det er ikke afklaret, om `Context` skal have egen stil.
* Ugyldige `HeadingLevel`-værdier giver `h2` uden advarsel.
* "Start forfra" i `Actions` på `OnboardingCheckoutPage` er et råt `<a class="btn">` (se `onboarding-checkout.md` D7).
