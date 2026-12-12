# Dokumentation: RegisterConfirmation

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/RegisterConfirmation` |
| Filer | `Components\Account\Pages\RegisterConfirmation.razor`, `Components\Account\Pages\RegisterConfirmation.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` i `Account\Pages\_Imports.razor`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Viser en neutral besked om at tjekke sin e-mail for at bekræfte kontoen, uanset om e-mailadressen findes. Er query-parameteren `email` ikke angivet, redirectes brugeren til forsiden. Siden slår aldrig brugeren op, og bekræftelseslinket sendes kun som mail.

## Primære filer
RegisterConfirmation.razor / RegisterConfirmation.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`, her "Bekræft registrering"), `Subtitle: string?` (ubrugt her), `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

`AuthPageShell` renderer sidens eneste `h1` (= `Title`). Brandpanelet er `aria-hidden` og har en `h2`.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IdentityRedirectManager` (`Components\Account`, `internal sealed`) | Service (injiceret med `@inject`) | `RedirectTo(string? uri)` kaldt med `""` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/` (forsiden) | NavigateTo (via `IdentityRedirectManager.RedirectTo("")`) | Kun hvis query-parameteren `email` er `null` | Ingen |

Siden har ingen `href`- eller `NavLink`-elementer. Links i `PublicLayout`, `PublicHeader` og `PublicFooter` (fx skip-linket `#main-content`) dokumenteres i layoutet.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov; ingen poster for RegisterConfirmation i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: `RegisterConfirmation` (klasse)
* Udeladt (internal/protected/private): `Email` (`private`, `[SupplyParameterFromQuery]`) og `OnInitialized` (`protected override`). Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `RegisterConfirmation.razor` l. 8 (`<p role="alert">`) | Manglende komponent | Beskeden er rå markup. Appendiks A har `StatusMessage` med variant `info`/`success` til persistent kontekstuel feedback. `role="alert"` er assertivt og bruges ellers til kritiske fejl, mens beskeden her er informativ. Ikke verificeret, om `StatusMessage` understøtter neutral tekst uden "Error"-præfiks (komponenten er ikke læst). | Brug `StatusMessage` (variant `info`/`success`, scope `page`, `role="status"`), eller behold `<p>` uden `role="alert"`. |

Ingen dubletter eller hardkodning: siden har ingen lokal CSS, ingen farver, px eller spacing.

## Åbne punkter
* `Email` bruges kun til `null`-tjek og vises ikke. Det er tilsigtet (ingen afsløring af eksisterende brugere), men e-mailadressen ligger i URL'en. Ikke verificeret, hvordan `Register.razor.cs` bygger redirect-URL'en.
* Siden har ingen vej videre (fx "Send e-mail igen" til `/Account/ResendEmailConfirmation` eller "Tilbage til login"). Det er en funktionel afgrænsning, ikke et designfund.
* `Redirect` ved `Email == null` sker i `OnInitialized` under statisk SSR. `BlazorDisableThrowNavigationException` er `true` i csproj, så `NavigateTo` kaster ikke `NavigationException`.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1). Ikke et designfund.
* E2E-dækning: B1 (`OpretBrugerTests`) tager skærmbilleder `Oprettelse_RegisterConfirmation_<bredde>`. Titel og `h1` i E2E-PageIndex stemmer med koden.