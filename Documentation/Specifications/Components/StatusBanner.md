# Dokumentation: StatusBanner

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `/demo-dashboard` (`DemoDashboardPage`), `/onboarding/checkout` (`OnboardingCheckoutPage`, 2 steder), `/onboarding/welcome` (`OnboardingWelcomePage`) |
| Filer | `Components\Foundation\StatusBanner.razor`, `Components\Foundation\StatusBanner.razor.cs` |
| Namespace | `MyGardenPlanner2026.Components.Foundation` |
| Render mode | Arvet (ingen egen `@rendermode`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Tværgående, vedvarende informations-, advarsels- eller farelinje med valgfrit ikon og valgfri lukkeknap.
Komponenten skjuler ikke sig selv. Ved klik på luk rejses `OnDismiss`, og forælderen styrer visningen.

## Primære filer
StatusBanner.razor / .razor.cs (styling ligger globalt i `wwwroot/03-components/feedback.css`)

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Kun almindelig HTML og Bootstrap Icons |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `Variant` | `StatusBannerVariant`, default `Info`, ikke `EditorRequired`. Styrer farver (`status-banner-{variant}`) og ARIA-rolle |
| `IconClass` | `string?`, default `null`, ikke `EditorRequired`. Bootstrap Icons-klasse. Tom eller kun mellemrum giver intet ikon |
| `Dismissible` | `bool`, default `false`, ikke `EditorRequired`. Viser lukkeknappen |
| `OnDismiss` | `EventCallback`, default tom, ikke `EditorRequired`. Se Events |
| `ChildContent` | `RenderFragment?`, default `null`, ikke `EditorRequired`. Bannerets indhold |
| `[CascadingParameter]` | Ingen |

Komponenten tager ikke imod umatchede attributter (fx `class` eller `data-*`).

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnDismiss`, `EventCallback`. Udløses ved klik på lukkeknappen. Kræver `Dismissible="true"` og interaktiv rendering |
| RenderFragment | `ChildContent`, `RenderFragment?`. Vises altid, pakket i et `<span>` |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| `info` (default) | `role="status"` |
| `warning` | `role="status"` |
| `danger` | `role="alert"` |
| Med ikon | `IconClass` har en værdi. Ikonet har `aria-hidden="true"` |
| Kan lukkes | `Dismissible="true"`. Knappen har `aria-label="Luk besked"` |
| loading / empty / disabled | Findes ikke. Uden `ChildContent` vises et tomt banner |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `VariantClass` (private property) | Intern | Ingen. Variantnavnet med små bogstaver |
| `Role` (private property) | Intern | Ingen. `alert` ved `Danger`, ellers `status` |
| `HandleDismissAsync` (private metode) | Intern | Ingen. Kalder `OnDismiss.InvokeAsync()` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

Links i `ChildContent` hører til forælderen.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging | – | Intet behov (ren UI, ingen forretningslogik) |

## XML-dokumentation
* Opdaterede medlemmer: `StatusBannerVariant` (inkl. `Info`, `Warning`, `Danger`), `Variant`, `IconClass`, `Dismissible`, `OnDismiss`, `ChildContent`, `HandleDismissAsync`
* Udeladt (internal/protected/private): `VariantClass` og `Role` (ikke bedt om). Klassens eksisterende `<summary>` er uændret.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `feedback.css`, `.status-banner-warning` | Hardkodning / Dublet | Tekstfarven `#653521` er hardkodet. Samme værdi står i `.nav-badge` i `navigation.css`. | Nyt token `--mgp-warning-text: #653521` i `colors.css`, brugt begge steder. |
| D2 | `feedback.css`, `.status-banner-dismiss` | Hardkodning | `padding: 0.25rem` er skrevet direkte. | `var(--mgp-space-2xs)`, eller fjern reglen som led i D3. |
| D3 | `StatusBanner.razor` l. 13-15, `feedback.css` `.status-banner-dismiss` | Manglende komponent (genbrug af klasse) | Lukkeknappen har intet minimumsmål og er mindre end 44×44 px (ikke målt visuelt). `.icon-button` (`accessibility.css`) giver allerede målet og centreringen. | `class="icon-button status-banner-dismiss"`. Fjern `padding`, `display`, `align-items` og `justify-content` fra `.status-banner-dismiss`, da `feedback.css` indlæses senere og ellers overskriver `.icon-button`. |
| D4 | `print.css`, listen over skjulte elementer | Afvigelse (Appendiks A: print) | Appendiks A: skjules ved print, medmindre kritisk. `.status-banner` er ikke nævnt, så alle varianter og lukkeknappen udskrives. | Skjul `.status-banner-info`, `.status-banner-warning` og `.status-banner-dismiss` ved print. Behold `danger`. |
| D5 | `StatusBanner.razor` l. 9 | Manglende komponent (manglende slot) | Der er ingen plads til handlinger. `DemoDashboardPage` og `OnboardingWelcomePage` lægger et knaplink i `ChildContent` med `ms-3` som afstand. | Ny parameter `Actions: RenderFragment?` med klassen `.status-banner-actions` (`gap: var(--mgp-space-sm)`). |
| D6 | `feedback.css`, `@media (max-width: 640px)` `.status-banner` | Afvigelse (mobil) | `flex-direction: column` lægger lukkeknappen under teksten, venstrestillet. | Behold `row` med `align-items: flex-start`. Løses sammen med D5, så kun handlinger ombrydes. |
| D7 | `feedback.css`, `.status-banner-*` | Afvigelse (Appendiks A: tokens) | Appendiks A angiver `--mgp-accent`, `--mgp-danger` og `--mgp-surface`. CSS bruger `--mgp-primary-soft`, `--mgp-primary-dark`, `--mgp-warning-bg`, `--mgp-danger-bg`, `--mgp-danger` og `--mgp-border`. | Ret token-listen i Appendiks A. CSS-valgene er semantisk dækkende. |

Kontrast (beregnet ud fra farveværdierne): info ca. 7:1, warning ca. 8:1, danger ca. 6:1. Alle opfylder WCAG AA for tekst.

## Åbne punkter
* `Dismissible` og `OnDismiss` bruges ikke af de fire kendte anvendelser.
* `Dismissible="true"` uden `OnDismiss` giver en knap uden effekt.
* Appendiks A har kun tilstanden `persistent`. Lukkemuligheden er en udvidelse, som ordbogen ikke nævner.
* `role="status"` på indhold, der renderes sammen med siden, annonceres ikke nødvendigvis af skærmlæsere. Ikke testet.
* Placeringen inde i sideindhold frem for øverst på siden er et fund på siderne (se `onboarding-welcome.md` D5).
