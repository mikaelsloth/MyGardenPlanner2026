# Dokumentation: InvalidPasswordReset

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/InvalidPasswordReset` |
| Filer | `Components\Account\Pages\InvalidPasswordReset.razor` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Components\Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (arvet: hverken siden, `Routes` eller `HeadOutlet` i `App.razor` har `@rendermode`; `_Imports.razor` sætter `[ExcludeFromInteractiveRouting]`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Viser en fast fejlbesked om, at linket til nulstilling af adgangskode er ugyldigt. Siden nås via `ResetPassword.razor.cs`, som kalder `RedirectManager.RedirectTo("Account/InvalidPasswordReset")`, når query-parameteren `code` mangler. Siden har ingen interaktion, services eller dataadgang. Titel: "Ugyldigt link – MyGardenPlanner". Sidens eneste `h1` ligger i `AuthPageShell` ("Ugyldigt link til nulstilling").

## Primære filer
InvalidPasswordReset.razor

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Subtitle: string?` (ubrugt her), `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

Siden har ingen `@inject` og ingen code-behind.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

Links i `PublicLayout`, `PublicHeader` og `PublicFooter` (fx skip-linket `#main-content`) hører til layoutet og dokumenteres dér.

Indgående: `ResetPassword.razor.cs` (`OnInitialized`) navigerer hertil med `RedirectManager.RedirectTo("Account/InvalidPasswordReset")`, når `Code is null`.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov (ingen code-behind); ingen poster for InvalidPasswordReset i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: Ingen (siden har ingen code-behind og dermed ingen klasse, properties, `[Parameter]` eller events at dokumentere).
* Udeladt (internal/protected/private): Ingen.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `InvalidPasswordReset.razor` l. 6-11 (`<div class="status-message status-danger status-page" role="alert">` med `status-dot` og `status-message-text`) | Dublet | Markup'et for en fejlbesked er håndskrevet. `Components\Account\Shared\StatusMessage.razor` indeholder identisk markup for varianten `danger` (samme klasser og `role="alert"`). `ResetPasswordConfirmation.razor` håndskriver tilsvarende markup for succes. | Brug `StatusMessage` med `Message="Error: …"`, hvis det viste "Error: "-præfiks accepteres. Ellers indfør en genbrugelig `StatusMessage` i `Components\Feedback` (jf. Appendiks A C.1) med en `Variant`-parameter (`danger`, `success`), der ikke afhænger af tekstpræfikset. |
| D2 | `InvalidPasswordReset.razor` l. 6-11 | Manglende komponent | Siden er en blindgyde: ingen handling til at anmode om et nyt nulstillingslink eller gå til login. Appendiks A (`EmptyState`, `StatusMessage`) siger, at feedback skal guide til næste handling. | Tilføj en primær `Button` (`btn btn-primary`) til `/Account/ForgotPassword` og evt. et sekundært link til `/Account/Login` i `AuthPageShell`'s `ChildContent`, fx i en `.form-actions`-række. |

## Åbne punkter
* Teksterne "Ugyldigt link til nulstilling" og "Linket til nulstilling af adgangskode er ugyldigt." er hardkodet i markup og ligger ikke i `AccountMessages.cs` som øvrige kontotekster (R8). Ikke registreret som designfund, da kriterierne er farver/px/spacing, men det afviger fra mønstret.
* Siden er ikke i E2E-PageIndex.md (afsnit 4.2) og dækkes ikke af nogen tjekliste. Ikke verificeret, om bUnit dækker den.
* `ResetPassword.razor.cs` kalder `WebEncoders.Base64UrlDecode(Code)` uden try/catch. En `code` i ugyldigt Base64Url-format kaster formentlig `FormatException` (500) i stedet for at lande på denne side. Samme mønster som R2.3. Uden for scope her.
* Ugyldige eller udløbne tokens (korrekt format) fanges ikke her: de giver Identity-fejl på `ResetPassword`-siden. Siden vises kun, når `code` mangler.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1). Ikke et fund for denne side.
* `PublicHeader`/`PublicFooter` er ikke læst.