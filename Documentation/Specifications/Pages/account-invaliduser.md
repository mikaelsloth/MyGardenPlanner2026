# Dokumentation: InvalidUser

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/InvalidUser` |
| Filer | `Components\Account\Pages\InvalidUser.razor` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Components\Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`@attribute [ExcludeFromInteractiveRouting]` i `_Imports.razor`; ingen `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Fejlside, som brugeren sendes til, når den aktuelle bruger ikke kan indlæses (`UserManager.GetUserAsync` giver `null`). Siden viser titlen "Ugyldig bruger" og den statusbesked, som afsenderen har lagt i cookien `Identity.StatusMessage`. Uden cookie vises kun titlen.

## Primære filer
InvalidUser.razor (ingen .razor.cs, .razor.css eller .js)

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`, bruges: "Ugyldig bruger"), `Subtitle: string?` (ubrugt her), `ChildContent: RenderFragment` (`[EditorRequired]`, indeholder `StatusMessage`) | Ingen (næste iteration) |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (ubrugt her, beskeden læses fra cookien) | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen direkte i siden | n/a | n/a |

Indirekte (via `StatusMessage`): cookien `IdentityRedirectManager.StatusCookieName` (`Identity.StatusMessage`, SameSite=Strict, HttpOnly, MaxAge 5 sek.). `StatusMessage` sletter cookien, når den er læst.
Beskeden afsendes af `IdentityRedirectManager.RedirectToInvalidUser`, som bruger `AccountMessages.UserNotLoaded(userId)` (`"Error: Brugeren med ID '<id>' kunne ikke indlæses."`). Beskeden starter med "Error" og vises derfor som danger (`role="alert"`).

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

Indgående: andre sider når `/Account/InvalidUser` via `IdentityRedirectManager.RedirectToInvalidUser` (`RedirectToWithStatus` → `NavigateTo`), fx `ChangePassword.razor.cs`. Links i `PublicLayout`, `PublicHeader` og `PublicFooter` hører til layoutet.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov; ingen poster for InvalidUser i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: Ingen. Siden har ingen code-behind, så der er ingen public medlemmer.
* Udeladt (internal/protected/private): Ingen.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `InvalidUser.razor` l. 5-7 (`<StatusMessage />` uden fallback) | Manglende komponent | Cookien har MaxAge 5 sek. og slettes ved læsning. Ved genindlæsning, direkte URL eller bogmærke er `DisplayMessage` tom, og `StatusMessage` renderer intet. Brugeren ser kun en `h1` i et ellers tomt kort, uden forklaring og uden vej videre (ingen link til login eller forside). Appendiks A kræver, at en tom tilstand svarer på: hvad er tomt, hvorfor og hvad er næste skridt (`EmptyState`). | Vis en fast fallback-tekst (fx "Din bruger kunne ikke indlæses. Log ind igen.") med en `btn btn-primary`-knap til `Account/Login`, når der ingen besked er. Alternativt `EmptyState` (variant `error`, `.empty-error`). |

## Åbne punkter
* `App.razor` har `<html lang="en">`, mens indholdet er dansk. Afviger fra WCAG 3.1.1.
* `StatusMessage` ligger i `Components\Account\Shared`, mens Appendiks A placerer `StatusMessage` i `Components\Feedback`. Kontosiderne `InvalidPasswordReset.razor` og `ShowRecoveryCodes.razor` gentager desuden `.status-message`-markup i stedet for at bruge komponenten. Hører til dokumentationen af disse sider.
* Beskeden indeholder bruger-ID'et (GUID) som klartekst i cookien og på siden. Ikke vurderet, om det er tilsigtet.
* Hvilke sider der kalder `RedirectToInvalidUser`, er ikke gennemgået.
* `AuthPageShell.razor.css` indeholder magic values (fx `960px`, `0.2rem`, `0.05em`). Rapporteres ved dokumentation af `AuthPageShell`.
* E2E: `/Account/InvalidUser` har ingen post i E2E-PageIndex.md afsnit 4.2 og ingen testdækning.