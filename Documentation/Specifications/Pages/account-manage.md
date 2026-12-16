
# Dokumentation: Index (Profil)

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage` |
| Filer | `Components\Account\Pages\Manage\Index.razor`, `Components\Account\Pages\Manage\Index.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Account.Shared.ManageLayout` (`@layout` i `Manage\_Imports.razor`; ManageLayout bruger selv `MainLayout`) |
| Render mode | Statisk SSR (arvet: ingen `@rendermode`; `[ExcludeFromInteractiveRouting]` kommer fra `Pages\_Imports.razor`) |
| Adgang | `[Authorize]` (via `Manage\_Imports.razor`; ingen policy eller rolle, alle loggede brugere) |

## Funktionalitet
Viser den loggede brugers brugernavn (skrivebeskyttet) og lader brugeren redigere og gemme sit telefonnummer. Formularen postes (`FormName="profile"`), og efter indsendelse omdirigeres til samme side med en statusbesked. Titel: "Profil – MyGardenPlanner". Sidens egen overskrift er `h3` "Profil"; sidens `h1` ("Administrer din konto") ligger i `ManageLayout`.

## Primære filer
Index.razor / Index.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (ubrugt her; komponenten læser statuscookien `Identity.StatusMessage`) | Ingen (næste iteration) |
| `ManageLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `MainLayout` (indirekte via `ManageLayout`) | Ikke læst | Ingen (næste iteration) |
| `ManageNavMenu` (indirekte via `ManageLayout`) | Ingen (ikke læst) | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |
| `EditForm` (framework) | `Model: object`, `FormName: string`, `OnValidSubmit: EventCallback<EditContext>`, `method="post"` (uparret attribut) | n/a |
| `DataAnnotationsValidator` (framework) | Ingen | n/a |
| `ValidationSummary` (framework) | `class`, `role` (uparrede attributter) | n/a |
| `InputText` (framework) | `@bind-Value: string?`, `id`, `class`, `placeholder` | n/a |
| `ValidationMessage` (framework) | `For: Expression<Func<string?>>`, `class` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (ASP.NET Core Identity) | `GetUserAsync(ClaimsPrincipal)`, `GetUserNameAsync`, `GetPhoneNumberAsync`, `SetPhoneNumberAsync` |
| `SignInManager<ApplicationUser>` | Service (ASP.NET Core Identity) | `RefreshSignInAsync` |
| `IdentityRedirectManager` (`internal sealed`, `Components\Account`) | Service | `RedirectToInvalidUser`, `RedirectToCurrentPageWithStatus` |
| `ApplicationUser` (`Core\Entities`, arver `IdentityUser`) | Entitet | Typeparameter; telefonnummeret læses og sættes via `UserManager` |
| `HttpContext` | Framework (`[CascadingParameter]`) | `User` (til `GetUserAsync`); videregives til `IdentityRedirectManager` |
| `InputModel` (privat, i `Index.razor.cs`) | DTO (formularmodel) | `PhoneNumber: string?` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `AccountMessages` (`internal static`, `Components\Account`) | Intern | Konstanter: `InvalidPhone`, `PhoneNumberNotSaved`, `ProfileUpdated` (alle `string`) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/InvalidUser` | NavigateTo (via `IdentityRedirectManager.RedirectToInvalidUser`) | Betinget: brugeren kan ikke indlæses (`GetUserAsync` giver `null`). Sker i både `OnInitializedAsync` og `OnValidSubmitAsync` | Statuscookie `Identity.StatusMessage` = "Error: Brugeren med ID '…' kunne ikke indlæses." |
| `/Account/Manage` (aktuel side) | NavigateTo (via `IdentityRedirectManager.RedirectToCurrentPageWithStatus`) | Betinget: efter gyldig indsendelse, når brugeren er indlæst. Sker både ved succes og ved fejl ved gem af telefonnummer | Statuscookie `Identity.StatusMessage` = "Din profil er opdateret." eller "Error: Telefonnummeret kunne ikke gemmes." |

Siden har ingen egne `href` eller `NavLink`. Links i `ManageLayout`/`ManageNavMenu` hører til layoutet og dokumenteres dér.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Mangler (ingen poster for `Index.razor.cs` i Logging Event Ids.md; se åbne punkter) |

## XML-dokumentation
* Opdaterede medlemmer: `Index` (klasse), `OnInitializedAsync` (protected), `OnValidSubmitAsync` (private), `InputModel` (private) inkl. `PhoneNumber`
* Udeladt (internal/protected/private): felterne `user`, `username`, `phoneNumber`, propertyen `Input` og `[CascadingParameter] HttpContext` (alle private; ikke efterspurgt)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `Index.razor` l. 15-16 (`row`, `col-xl-6`) og l. 20, 24 (`mb-3`) | Hardkodning | Bootstraps grid og margin-utilities bruges til layout og spacing i stedet for spacing-tokens. `col-xl-6` giver halv bredde fra 1200 px uden token, og `mb-3` er Bootstraps egen margin. | Brug `.form` / `.form-section` (forms.css, gap via `--mgp-section-gap` / `--mgp-space-md`) eller `.stack-md` (layout-shell.css). Begræns bredden med en token-baseret klasse. |
| D2 | `Index.razor` l. 20-28 (`form-floating`, `<input>`, `<label>`, `ValidationMessage`) | Manglende komponent | Appendiks A's `FormField` (tre lag: label, control, reserveret plads til hjælp og fejl) bruges ikke. Siden bruger Bootstraps `form-floating` med label efter inputtet. Fejlteksten er ikke koblet til inputtet med `aria-describedby`, som Appendiks A kræver. Det er ikke verificeret, om `FormField.razor` findes i koden. | `FormField` (Interaction), alternativt `.field`, `.field-label` og `.field-message` fra forms.css. |
| D3 | `Index.razor` l. 21-23 (`<input type="text" ... disabled>` til brugernavn) | Manglende komponent | Brugernavnet vises i et deaktiveret inputfelt. Appendiks A: `ReadOnlySection` erstatter deaktiverede inputfelter. Placeholderen "Dit brugernavn" har ingen funktion på et deaktiveret felt. | `.read-only-field` med `.read-only-label` og `.read-only-value` (forms.css), eller `ReadOnlySection`. |
| D4 | `Index.razor` l. 19 (`ValidationSummary class="text-danger"`) og l. 27 (`ValidationMessage class="text-danger"`) | Hardkodning | Bootstraps `.text-danger` bruges til fejlfarve. Den er ikke overskrevet i bootstrap-overrides.css, så valideringsfejl vises i Bootstraps standardrød og ikke i projektets `--mgp-danger` (#9F3A38). | `.field-message` (forms.css, `color: var(--mgp-danger)`) til `ValidationMessage`. Tilsvarende token-baseret klasse til `ValidationSummary`. |
| D5 | `Index.razor` l. 29 (`btn btn-lg btn-primary w-100`) | Hardkodning | `w-100` gør knappen fuld bredde på alle skærme. Appendiks A: fuld bredde kun på mobil (`.btn-mobile-full` / `.form-actions .btn` under 640 px). Knappen ligger heller ikke i en `.form-actions`-container. | `<div class="form-actions"><button class="btn btn-primary">Gem</button></div>`. |

## Åbne punkter
* `ManageLayout` er læst. `MainLayout` og `ManageNavMenu` er ikke læst og dokumenteres i næste iteration.
* Antagelse: siden bruger `ManageLayout`, fordi `Manage\_Imports.razor` ligger nærmest siden. `Pages\_Imports.razor` sætter `PublicLayout`. E2E-PageIndex afsnit 4.3 bekræfter, at Manage-siderne ligger i `ManageLayout`.
* `Input.PhoneNumber ??= phoneNumber` i `OnInitializedAsync` kører også ved POST. Hvis formularbindingen giver `null` for et tomt felt, genindsættes det gemte nummer, og brugeren kan ikke fjerne sit telefonnummer. Ikke verificeret, bør afprøves.
* `[Phone]` accepterer `null` og tom streng (standardadfærd for `PhoneAttribute`), så et tomt felt giver ikke valideringsfejl. Ikke verificeret i denne app.
* `RefreshSignInAsync` kaldes, og "Din profil er opdateret." vises også, når telefonnummeret er uændret. Sammenlign med e-mail-siden, som har "Din e-mail er uændret."
* `@using MyGardenPlanner2026.Core.Entities;` (l. 4) er overflødig, da `Components\_Imports.razor` allerede importerer namespacet. Semikolonet er unødvendigt.
* Ingen E2E-dækning: `/Account/Manage` har ingen post i E2E-PageIndex afsnit 4.3 eller 5 (kun navlinket "Profil" er nævnt).
* Siden har ingen logging. Ønskes logning af fejlet gem af telefonnummer, kræver det en ny EventId-række og en logging-PR.
