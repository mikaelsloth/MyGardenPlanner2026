# Dokumentation: ConfirmEmailChange

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/ConfirmEmailChange` (query: `UserId`, `Email`, `Code`) |
| Filer | `Components\Account\Pages\ConfirmEmailChange.razor`, `Components\Account\Pages\ConfirmEmailChange.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` via `_Imports.razor`; intet `@rendermode` i `App.razor`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Bekræfter skift af e-mail via linket fra bekræftelsesmailen. Siden validerer query-parametrene, kalder `ChangeEmailAsync` og `SetUserNameAsync` og logger brugeren ind igen. Resultatet vises som `StatusMessage` i `AuthPageShell`. Titel: "Bekræft e-mailskift – MyGardenPlanner". Sidens `h1` ligger i `AuthPageShell` (Title = "Bekræft e-mailskift").

## Primære filer
ConfirmEmailChange.razor / ConfirmEmailChange.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Subtitle: string?` (ubrugt her), `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (ASP.NET Core Identity) | `FindByIdAsync`, `ChangeEmailAsync`, `SetUserNameAsync` |
| `SignInManager<ApplicationUser>` | Service (ASP.NET Core Identity) | `RefreshSignInAsync` |
| `IdentityRedirectManager` | Service (internal sealed, `Components\Account`) | `RedirectToWithStatus` |
| `ApplicationUser` | Entitet (`Core.Entities`) | Ingen egne felter anvendt |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `WebEncoders.Base64UrlDecode` | Ekstern (`Microsoft.AspNetCore.WebUtilities`) | `input: string` |
| `Encoding.UTF8.GetString` | Ekstern (`System.Text`) | `bytes: byte[]` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Login` | NavigateTo (via `IdentityRedirectManager.RedirectToWithStatus`) | `UserId`, `Email` eller `Code` mangler i query | Statusbesked i cookie `Identity.StatusMessage`: "Error: Ugyldigt link til bekræftelse af e-mailskift." |

Links i `PublicLayout`, `PublicHeader` og `PublicFooter` hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1190 | `EmailChanged` | Information | Findes (ny) |
| 1191 | `EmailChangeFailed` | Warning | Findes (ny). Dækker ugyldig kode (`FormatException`) og mislykket `ChangeEmailAsync`. |
| 1192 | `UserNameUpdateFailed` | Error | Findes (ny). E-mail er ændret, brugernavn er ikke. |

Ikke logget: manglende query-parametre og ukendt bruger (ubekræftet input).

## XML-dokumentation
* Opdaterede medlemmer: `ConfirmEmailChange` (klasse), `OnInitializedAsync` (protected override, efter ønske)
* Udeladt (private): `message`, `HttpContext`, `UserId`, `Email`, `Code`. Afventer svar på, om de skal dokumenteres. De er ikke `[Parameter]`, men `[SupplyParameterFromQuery]` og `[CascadingParameter]`.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ConfirmEmailChange.razor.cs` (alle `message = "…"` og `RedirectToWithStatus`-teksten) | Hardkodning | Brugerrettede tekster er skrevet direkte i koden. `AccountMessages.cs` er den fælles danske tekstkilde for kontosiderne (R8). | Flyt teksterne til `AccountMessages` som konstanter. "Error"-præfikset skal bevares (`StatusMessage` bruger `StartsWith("Error")`). |
| D2 | `ConfirmEmailChange.razor.cs`, fejl ved ukendt bruger | Dublet | Teksten "Error: Kunne ikke finde bruger med ID '{UserId}'." dublerer formålet med `AccountMessages.UserNotLoaded(userId)` ("Error: Brugeren med ID '…' kunne ikke indlæses."). | Brug `AccountMessages.UserNotLoaded(UserId)`. Ændrer teksten: opdatér evt. tests og E2E-PageIndex afsnit 4.2. |
| D3 | `ConfirmEmailChange.razor.cs`, `"Account/Login"` | Hardkodning | Rute-streng hardkodet. Ikke verificeret, om der findes en fælles konstant for login-stien. | Fælles rutekonstant, hvis den findes. |

Ingen CSS i siden (hverken lokal eller hardkodede farver, px eller spacing). Siden bruger kun `AuthPageShell` og `StatusMessage`.

## Åbne punkter
* `RefreshSignInAsync` kører også, hvis linket åbnes anonymt, og logger da formentlig brugeren ind uden login og 2FA (adgang udelukkende via token i mailen). Ikke verificeret; afklar, om det er tilsigtet.
* Hvis `ChangeEmailAsync` lykkes, men `SetUserNameAsync` fejler, er e-mailen ændret, mens brugernavnet er uændret. Siden viser kun fejlen "Der opstod en fejl ved opdatering af brugernavn." Ikke dækket af test.
* `HttpContext` er `[CascadingParameter]` og kræver statisk SSR. Ved interaktiv rendering er den `null`, og `RedirectToWithStatus` vil fejle. Siden er ekskluderet fra interaktiv routing.
* `return` efter `RedirectToWithStatus` er nødvendigt, fordi `BlazorDisableThrowNavigationException = true` i csproj (ingen `NavigationException`).
* `StatusMessage` ligger i `Components\Account\Shared`, mens Appendiks A placerer den i `Feedback/`. Afvigelse; behandles i iteration for underkomponenter.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1).
* E2E-dækning: C1 (`SkiftEmailTests`) dækker succes og fejl jf. E2E-PageIndex afsnit 4.2. Test af manglende query-parametre er ikke verificeret.