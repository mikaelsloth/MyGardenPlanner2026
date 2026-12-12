# Dokumentation: ConfirmEmail

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/ConfirmEmail` (query: `UserId`, `Code`, `ReturnUrl`) |
| Filer | `Components\Account\Pages\ConfirmEmail.razor`, `Components\Account\Pages\ConfirmEmail.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`@attribute [ExcludeFromInteractiveRouting]` i `_Imports.razor`; hverken `Routes` eller `HeadOutlet` i `App.razor` har `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`; `AuthorizeRouteView` kræver intet uden attribut) |

## Funktionalitet
Bekræfter en brugers e-mail via linket i bekræftelsesmailen: slår brugeren op på `UserId`, afkoder `Code` (Base64Url) og kalder `UserManager.ConfirmEmailAsync`. Viser resultatet i `StatusMessage` og, ved succes, et link til login (med `ReturnUrl` bevaret). Siden logger ikke brugeren ind.

## Primære filer
ConfirmEmail.razor / ConfirmEmail.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Subtitle: string?` (ubrugt her), `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (ASP.NET Core Identity, `@inject`) | `FindByIdAsync(string)`, `ConfirmEmailAsync(ApplicationUser, string)` |
| `IdentityRedirectManager` | Service (`internal sealed`, `@inject`) | `RedirectTo(string?)` |
| `ApplicationUser` | Entitet (`Core.Entities`, arver `IdentityUser`) | Kun som typeparameter |
| `HttpContext` | Framework (`[CascadingParameter]`) | `Response.StatusCode` |

Ingen DTO'er eller kontrakter. `StatusMessage` (underkomponent) læser og sletter selv cookien `Identity.StatusMessage`; den bruges ikke af denne side.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `WebEncoders.Base64UrlDecode` | Ekstern (`Microsoft.AspNetCore.WebUtilities`) | `input: string` |
| `Encoding.UTF8.GetString` | Ekstern (BCL) | `bytes: byte[]` |
| `Uri.EscapeDataString` | Ekstern (BCL) | `stringToEscape: string` |
| `LoginUrl` (private property) | Intern | Ingen (bruger `ReturnUrl`) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Login` (relativ, `<base href="/">`) | href | `confirmationSucceeded` = true | `ReturnUrl` (URL-escaped) kun hvis ikke tom/whitespace |
| `/` (Root) | NavigateTo (via `IdentityRedirectManager.RedirectTo("")`) | `UserId` eller `Code` mangler i query | Ingen |

Links i `PublicLayout`, `PublicHeader` og `PublicFooter` (fx skip-linket `#main-content`) hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov for tilføjelser; ingen poster for ConfirmEmail i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: `ConfirmEmail` (klasse), `OnInitializedAsync` (`protected override`)
* Udeladt (internal/protected/private): `UserId`, `Code`, `ReturnUrl`, `LoginUrl`, `statusMessage`, `confirmationSucceeded`, `HttpContext` (alle private). Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ConfirmEmail.razor` l. 11 (`<p><a href="@LoginUrl">Klik her for at logge ind</a></p>`) | Manglende komponent | Eneste næste handling efter succes er et almindeligt tekstlink i et afsnit. Appendiks A har `Button` (variant `primary`) til primære handlinger, og `.btn-primary` findes i `bootstrap-overrides.css`. Ikke verificeret, om `Button.razor` findes i koden. | Brug `Button`-komponenten eller `<a class="btn btn-primary">` til login-handlingen. |
| D2 | `AuthPageShell.razor.css` l. 11 (`max-width: 960px`) | Hardkodning | Fast px-værdi uden token. | Indfør layout-token, fx `--mgp-auth-shell-max-width: 960px` i `spacing.css`. |
| D3 | `AuthPageShell.razor.css` l. 35 (`letter-spacing: 0.05em`) og l. 66 (`margin-top: 0.2rem`) | Hardkodning | `letter-spacing: 0.05em` (brand-badge) og `margin-top: 0.2rem` (ikon i feature-liste) er magic values. `.data-table th` bruger `0.03em` til samme formål, så værdierne er ikke ens. | Token til uppercase-letterspacing i `typography.css`. Brug `--mgp-space-2xs` (0,25 rem) i stedet for 0,2 rem. |
| D4 | `PublicLayout.razor.css` l. 12-35 (`.sr-only`, `.sr-only-focusable:focus`) | Dublet | `.sr-only` er allerede defineret globalt i `accessibility.css` (med `!important`). Den lokale kopi er overflødig. `z-index: 9999` er hardkodet uden token. (Samme fund som D4 i terms.md.) | Fjern lokal `.sr-only`. Flyt `.sr-only-focusable:focus` til `accessibility.css` med z-index-token. |
| D5 | `PublicLayout.razor` l. 6 (`position-absolute p-2 m-2`) | Hardkodning | Bootstrap-utilities til spacing på skip-linket i stedet for spacing-tokens. (Samme fund som D5 i terms.md.) | Dedikeret klasse (fx `.skip-link`) med `--mgp-space-xs`. |

## Åbne punkter
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1). Ikke et designfund.
* Statuskode er inkonsistent: ukendt bruger giver 404, mens ugyldigt Base64Url-format og fejlet bekræftelse giver 200 (jf. E2E-PageIndex afsnit 3).
* Fejlteksten for ukendt bruger ("Error: Kunne ikke finde bruger med ID {UserId}.") gentager `UserId` fra query-strengen og afslører, at ID'et ikke findes. Overvej en neutral fejltekst som for den øvrige fejlgren.
* `ReturnUrl` URL-escapes i login-linket, men valideres ikke her. Beskyttelse mod open redirect hviler på `Login` (ikke læst).
* `BlazorDisableThrowNavigationException` er `true` i `MyGardenPlanner2026.csproj`. `RedirectTo("")` kaster derfor ikke, og `return` efter kaldet er nødvendigt for at undgå, at koden kører videre med `null`-parametre.
* Fejlgrenen er beskrevet i E2E-PageIndex 4.2. Konkret testdækning af fejlgrenen er ikke verificeret.
* Tidspunkt for, hvornår `Code` udløber, afgøres af Identity token provider og er ikke konfigureret i denne side.