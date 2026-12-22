# Dokumentation: AuthPageShell

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `/Account/AccessDenied`, `/Account/ConfirmEmail`, `/Account/ConfirmEmailChange`, `/Account/ExternalLogin`, `/Account/ForgotPassword`, `/Account/ForgotPasswordConfirmation`, `/Account/InvalidPasswordReset`, `/Account/InvalidUser`, `/Account/Lockout`, `/Account/Login`, `/Account/LoginWith2fa`, `/Account/LoginWithRecoveryCode`, `/Account/Register`, `/Account/RegisterConfirmation`, `/Account/ResendEmailConfirmation`, `/Account/ResetPassword`, `/Account/ResetPasswordConfirmation` (17 sider) |
| Filer | `Components\Layout\AuthPageShell.razor`, `.razor.cs`, `.razor.css` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Arvet (ingen egen `@rendermode`). Alle 17 sider er statisk SSR |
| Adgang | Arves fra forælder |

## Funktionalitet
Layout-wrapper til kontosider med et dekorativt brandpanel og et formularkort med sidens `h1`, valgfri undertitel og forælderens indhold.
Brandpanelet skjules under 940 px.

## Primære filer
AuthPageShell.razor / AuthPageShell.razor.cs / AuthPageShell.razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Kun rå markup. Globale klasser: `card`, `list-unstyled` (Bootstrap) og `bi-check-lg` (Bootstrap Icons) |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `Title` | `string`, default `default!`, `EditorRequired`. Vises som sidens `h1` |
| `Subtitle` | `string?`, default `null`, valgfri. Vises under titlen, medmindre den er null, tom eller kun mellemrum. Bruges af 8 sider: `ExternalLogin` (dynamisk), `ForgotPassword`, `Login`, `LoginWith2fa`, `LoginWithRecoveryCode`, `Register`, `ResendEmailConfirmation`, `ResetPassword` |
| `[CascadingParameter]` | Ingen |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `ChildContent` | `RenderFragment`, `EditorRequired`. Vises altid i formularkortet under titel og undertitel |
| Events | Ingen |

## Tilstande

| Tilstand | Beskrivelse |
| ---- | ---- |
| Med/uden undertitel | Styres af `Subtitle` |
| Desktop (940 px og derover) | To lige brede kolonner: brandpanel og formularkort |
| Under 940 px | Én kolonne. Brandpanelet skjules |
| 640 px og derunder | Mindre padding i formularkortet |
| loading / empty / error / disabled | Ingen. Håndteres af forælderens indhold |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `string.IsNullOrWhiteSpace` | Ekstern (.NET) | `value: string?` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging | – | Intet behov. Næste ledige EventId er fortsat 1242 |

## XML-dokumentation
* Opdaterede medlemmer: `AuthPageShell` (klasse), `Title`, `Subtitle`, `ChildContent`
* Udeladt (internal/protected/private): Ingen (komponenten har ingen)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `AuthPageShell.razor.css` l. 11 | Hardkodning | `max-width: 960px` har intet token. | Token `--mgp-auth-shell-max-width: 960px` i `01-tokens/spacing.css`. |
| D2 | `AuthPageShell.razor.css` l. 35 | Hardkodning | `letter-spacing: 0.05em` har intet token. `.data-table th` og `.read-only-label` bruger `0.03em` til samme versal-stil. | Token `--mgp-letter-spacing-label` i `01-tokens/typography.css`, brugt alle tre steder. |
| D3 | `AuthPageShell.razor.css` l. 66 | Hardkodning | `margin-top: 0.2rem` ligger uden for spacing-skalaen. | `var(--mgp-space-2xs)`. Kontrollér ikonets flugtning visuelt. |
| D4 | `AuthPageShell.razor.css` l. 76 og 105-108 | Hardkodning | `.auth-form-panel-inner` overstyrer `.card`s `--mgp-card-padding` med `--mgp-space-xl` / `--mgp-space-lg`. Density (`[data-density]`) ignoreres dermed. Kan være tilsigtet. | Brug `--mgp-card-padding`, eller indfør et dedikeret auth-token. |
| D5 | `AuthPageShell.razor.css` l. 54 | Dublet | `padding: 0` er overflødig, da `<ul>` har `list-unstyled`. | Fjern `padding: 0`. Behold `margin: 0`. |
| D6 | `AuthPageShell.razor.css` l. 24-27, 50-52 og 81-84 | Dublet | `display: grid` + `gap` gentager `.stack-md`, `.stack-sm` og `.form-header`. | Brug de globale klasser i markup og fjern de lokale deklarationer. |
| D7 | `AuthPageShell.razor.css` l. 45-48 og 90-93 | Dublet | Begge undertitel-regler gentager `.form-intro` (dæmpet farve, `margin: 0`). `.form-intro` tilføjer kun `max-width: 68ch`, som `p` allerede har fra `reset.css`. | Brug `.form-intro` på begge afsnit. |
| D8 | `AuthPageShell.razor.css` l. 41-42 | Dublet | `.auth-brand-title` sætter `color` og `font-size`, som `h2` allerede får fra `reset.css`. | Fjern de to linjer. Behold `margin: 0`. |
| D9 | `AuthPageShell.razor.css` l. 13 | Dublet | `padding: 0 var(--mgp-page-x)` lægges oven i `main`s vandrette padding (`reset.css`). Ifølge dokumentationen for `/Account/Register` gør `.public-main-content` det samme (`PublicLayout.razor.css` er ikke læst her). Ikke verificeret visuelt. | Fjern den lokale vandrette padding. Vurder samtidig den lodrette på `.auth-shell` (l. 3). |
| D10 | `AuthPageShell.razor` l. 30 | Manglende komponent | Formularkortet bruger den rå `card`-klasse, selv om `Card.razor` findes. Ikke verificeret, at `Card` kan bære klassen `auth-form-panel-inner` med scoped CSS. | Vurder `Card`. Bemærk, at scoped CSS ikke rammer markup i en børnekomponent uden `::deep`. |

## Åbne punkter
* `.auth-form-panel-inner` er et grid med `gap`. Børn i `ChildContent` med egen margin (fx `mt-3` eller `.status-page`) får derfor både gap og margin.
* Appendiks A angiver `--radius-lg`. Brandpanelet bruger den, men formularkortet får `--radius-md` fra `.card`.
* Teksterne i brandpanelet er hardkodet og kan ikke ændres via parametre.
* Brandpanelets `h2` står før sidens `h1` i DOM. Panelet er `aria-hidden`, som Appendiks A kræver.
* `Title` og `ChildContent` er `EditorRequired`, men kontrolleres ikke ved runtime.
