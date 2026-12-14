# Dokumentation: RenamePasskey

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/RenamePasskey/{Id}` |
| Filer | `Components\Account\Pages\Manage\RenamePasskey.razor`, `Components\Account\Pages\Manage\RenamePasskey.razor.cs` |
| Layout | `ManageLayout` (`@layout` i `Manage\_Imports.razor`; overstyrer `PublicLayout` fra `Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` fra `Pages\_Imports.razor`, ingen `@rendermode`) |
| Adgang | `[Authorize]` (arvet fra `Manage\_Imports.razor`, ingen policy eller rolle) |

## Funktionalitet
Lader en indlogget bruger omdøbe en af sine passkeys. Credential-ID'et læses fra ruten (`Id`, Base64Url), og passkeyen slås op på brugeren. Formularen (`rename-passkey`, POST) har ét felt, "Passkey-navn" (påkrævet, højst 200 tegn). Alle udfald (succes og fejl) redirecter til `Account/Manage/Passkeys` med en statusbesked. Titel: "Omdøb passkey – MyGardenPlanner". Siden har ingen egen `h1`: den ligger i `ManageLayout`.

## Primære filer
RenamePasskey.razor / RenamePasskey.razor.cs (ingen .razor.css eller .js)

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `ManageLayout` (via `@layout`) | Ikke læst | Ingen (næste iteration) |
| `EditForm` (framework) | `Model: object` (= `Input`), `OnValidSubmit: EventCallback<EditContext>` (= `RenameAsync`), `FormName: string` (`"rename-passkey"`), `method: string` (`"post"`) | n/a |
| `DataAnnotationsValidator` (framework) | Ingen | n/a |
| `ValidationSummary` (framework) | `class: string` (`"text-danger"`), `role: string` (`"alert"`) | n/a |
| `InputText` (framework) | `@bind-Value: string` (= `Input.Name`), `id: string` (`"Input.Name"`), `class`, `aria-required`, `placeholder` (`"Min passkey"`) | n/a |
| `ValidationMessage` (framework) | `For: Expression<Func<string>>` (= `Input.Name`), `class: string` | n/a |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserAsync(ClaimsPrincipal)`, `GetUserId(ClaimsPrincipal)` (via `IdentityRedirectManager.RedirectToInvalidUser`), `GetPasskeyAsync(user, byte[])`, `AddOrUpdatePasskeyAsync(user, UserPasskeyInfo)` |
| `IdentityRedirectManager` | Service (internal, scoped formodet) | `RedirectToInvalidUser`, `RedirectToWithStatus` |
| `ApplicationUser` | DTO/entitet | Bruges som type (`user`) |
| `UserPasskeyInfo` | DTO (Identity) | `Name` (læses og sættes) |
| `AccountMessages` | Konstanter (internal) | `FieldRequired`, `PasskeyNameTooLong`, `InvalidPasskeyId`, `PasskeyNotFound`, `PasskeyUpdateFailed`, `PasskeyUpdated`, `UserNotLoaded` |
| `PasskeyInputModel` | – | Ikke brugt på denne side |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `Base64Url.DecodeFromChars` (`System.Buffers.Text`) | Ekstern | `source: ReadOnlySpan<char>` (kaldt med `Id`) |
| `IdentityRedirectManager.RedirectToInvalidUser` | Intern | `userManager: UserManager<ApplicationUser>`, `context: HttpContext` |
| `IdentityRedirectManager.RedirectToWithStatus` | Intern | `uri: string`, `message: string`, `context: HttpContext` |

## Links
Siden har ingen `href` eller `NavLink`. Alle redirects sker via `IdentityRedirectManager` (`NavigationManager.NavigateTo`) og sætter statuscookien `Identity.StatusMessage`.

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/InvalidUser` | NavigateTo (`RedirectToInvalidUser`) | Brugeren kan ikke indlæses | Cookie: "Error: Brugeren med ID '…' kunne ikke indlæses." |
| `Account/Manage/Passkeys` | NavigateTo (`RedirectToWithStatus`) | `Id` er ikke gyldig Base64Url (`FormatException`) | Cookie: "Error: Det angivne passkey-ID har et ugyldigt format." |
| `Account/Manage/Passkeys` | NavigateTo (`RedirectToWithStatus`) | Passkey ikke fundet for brugeren | Cookie: "Error: Den angivne passkey blev ikke fundet." |
| `Account/Manage/Passkeys` | NavigateTo (`RedirectToWithStatus`) | `AddOrUpdatePasskeyAsync` fejler | Cookie: "Error: Passkeyen kunne ikke opdateres." |
| `Account/Manage/Passkeys` | NavigateTo (`RedirectToWithStatus`) | Omdøbning lykkes | Cookie: "Passkeyen er opdateret." |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Mangler. Ingen poster for RenamePasskey i Logging Event Ids.md. Forslag i PR 2 |

## XML-dokumentation
* Opdaterede medlemmer: `RenamePasskey` (klasse), `Id`, `OnInitializedAsync` (protected), `RenameAsync` (private), `InputModel` (private) inkl. `Name`.
* Udeladt (private): `user`, `passkey`, `HttpContext`, `Input`. Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `RenamePasskey.razor` l. 23-27 (`form-floating mb-3`, `form-control`, `form-label`) | Manglende komponent | Feltet er bygget direkte med Bootstraps floating-label-markup. Appendiks A har `FormField` (label, required/optional, control-slot, reserveret fejl-/hjælpetekst) og `FormSection`; `forms.css` har det tilsvarende `.field`/`.field-label`/`.field-message`. Ikke verificeret, om `FormField` findes som Razor-komponent. | Brug `FormField` (eller `.field`/`.field-label`/`.field-message`) og pak formularen i `.form`/`FormSection`. |
| D2 | `RenamePasskey.razor` l. 23 (`mb-3`), l. 29 (`w-100 btn btn-lg btn-primary`) | Hardkodning | Bootstrap-utilities bruges til spacing og bredde i stedet for tokens. `mb-3` (1rem) omgår `--mgp-space-md`. `w-100` giver altid fuld bredde, også på desktop. | `.form-actions` (`forms.css`) til knaprækken, `.btn-mobile-full` til fuld bredde kun på mobil, og `Button`-komponenten (`primary`). Drop `mb-3`. |
| D3 | `RenamePasskey.razor` l. 22 og l. 26 (`text-danger`) | Hardkodning | `text-danger` er Bootstraps farve (#dc3545), ikke `--mgp-danger` (#9F3A38). `bootstrap-overrides.css` overstyrer kun `.text-primary`. Valideringsfejl afviger dermed farvemæssigt fra resten af designsystemet. | `.field-message` (bruger `--mgp-danger`), eller en override af `.text-danger` i `bootstrap-overrides.css`. |
| D4 | `RenamePasskey.razor` (hele siden) | Manglende komponent | Siden har ingen vej tilbage til passkey-listen, hvis brugeren fortryder (ingen "Annullér"/tilbage-link). Appendiks A har `ContextBackButton` ("← Tilbage til …"). | `ContextBackButton` eller et sekundært `btn-secondary`-link til `Account/Manage/Passkeys` i `.form-actions`. |

## Åbne punkter
* `ManageLayout` og `ManageNavMenu` er ikke læst. Layoutnavnet er taget fra `@layout ManageLayout`. At den nærmeste `_Imports` vinder over `PublicLayout`, er en antagelse. E2E-PageIndex afsnit 4.3 bekræfter, at Manage-siderne ligger i `ManageLayout`.
* Det indgående link ("Omdøb") ligger i `Passkeys.razor`, som ikke er læst her. Det dokumenteres i `account-manage-passkeys.md`.
* Ikke verificeret: `OnInitializedAsync` redirecter og returnerer, men `RenameAsync` bruger `user!` og `passkey!`. Med `BlazorDisableThrowNavigationException = true` er det ikke undersøgt, om formularhændelsen stadig dispatches efter en redirect. Hvis den gør, giver det `NullReferenceException` ved en POST med ugyldigt `Id`.
* `user = (await UserManager.GetUserAsync(...))!` efterfulgt af `if (user is null)` er selvmodsigende (null-forgiving og null-tjek). Kun kodekvalitet, ikke et designfund.
* Overskriften er `h4`, mens øvrige Manage-sider ifølge E2E-PageIndex bruger `h3` (layout: `h1` → `h2` "Skift dine kontoindstillinger"). `h4` springer et niveau over (Appendiks A: korrekt overskriftshierarki).
* `StringLength(200)` er en hardkodet grænse. Ikke verificeret, om den matcher en grænse i Identity eller i `Passkeys.razor`.
* Navnet trimmes ikke før lagring (`Input.Name` gemmes som indtastet).
* E2E: B5 (`PasskeyTests`, skærmbilleder `Passkey_RenamePasskey_<bredde>`) dækker siden. Fejlstierne (ugyldigt `Id`, ukendt passkey, mislykket opdatering) er ikke nævnt i E2E-PageIndex og er ikke verificeret.
* Småting: `@using MyGardenPlanner2026.Core.Entities;` har overflødigt semikolon, og `using System;` i `.razor.cs` er overflødig (`ImplicitUsings`).