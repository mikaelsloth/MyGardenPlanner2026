# Dokumentation: ForgotPasswordConfirmation

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/ForgotPasswordConfirmation` |
| Filer | `Components\Account\Pages\ForgotPasswordConfirmation.razor` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (arvet: hverken siden, `Routes` eller `HeadOutlet` i `App.razor` har `@rendermode`; `[ExcludeFromInteractiveRouting]` er sat via `_Imports.razor`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Bekræftelsesside efter anmodning om nulstilling af adgangskode. Viser altid den samme tekst: "Tjek venligst din e-mail for at nulstille din adgangskode." Siden slår ingen bruger op og har ingen interaktion, services eller dataadgang. Titel: "Tjek din e-mail – MyGardenPlanner". Sidens eneste `h1` ("Tjek din e-mail") ligger i `AuthPageShell`.

## Primære filer
ForgotPasswordConfirmation.razor

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`, bruges her), `Subtitle: string?` (ubrugt her), `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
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

Links i `PublicLayout`, `PublicHeader` og `PublicFooter` (fx skip-linket `#main-content`) hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov; ingen poster for ForgotPasswordConfirmation i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: ingen (siden har ingen code-behind og dermed ingen medlemmer).
* Udeladt (internal/protected/private): ingen.
* `AuthPageShell`-parametrene dokumenteres i næste iteration (underkomponent).

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ForgotPasswordConfirmation.razor` l. 6-8 (`<p role="alert">`) | Manglende komponent | Bekræftelsen er en rå `<p>` med `role="alert"`. Appendiks A (`StatusMessage`) reserverer `role="alert"` til kritiske fejl; ikke-kritisk feedback bruger `aria-live="polite"`/`role="status"` og `.status-message`-mønsteret. Siden har dermed hverken status-prik eller `.status-message`-styling. Samme mønster er dokumenteret for `/Account/RegisterConfirmation` i E2E-PageIndex afsnit 4.2. Ikke verificeret, om andre bekræftelsessider har samme mønster. | Erstat med `.status-message.status-success.status-page` + `role="status" aria-live="polite"` (som i `ShowRecoveryCodes.razor`), eller `<StatusMessage Message="…" />`. Bemærk: `StatusMessage` kender kun success/danger (`StartsWith("Error")`) og læser status-cookien. Hvis en neutral `info`-variant ønskes, skal komponenten udvides. |

## Åbne punkter
* `ForgotPassword.razor` er ikke læst. Antagelse: siden nås via redirect derfra efter anmodning om nulstilling (ikke verificeret).
* Siden har intet link videre (fx tilbage til `/Account/Login`) og dermed ingen handling til brugeren. Ikke et designfund efter kriterierne, men kan overvejes.
* Teksten ligger hardkodet i markup (ikke i `AccountMessages`), som på de øvrige statiske bekræftelsessider. Ikke et fund, kun en observation.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1). Samme observation som i terms.md.
* Siden er ikke dækket af E2E: `ForgotPasswordConfirmation` findes ikke i `E2ERoutes` eller E2E-PageIndex afsnit 4.2.
* `.sr-only`-dublet og `z-index: 9999` i `PublicLayout.razor.css` er allerede registreret som D4 i terms.md og gentages ikke her.