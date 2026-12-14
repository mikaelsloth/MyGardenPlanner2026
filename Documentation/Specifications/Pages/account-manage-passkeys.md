# Dokumentation: Passkeys

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/Manage/Passkeys` |
| Filer | `Components\Account\Pages\Manage\Passkeys.razor`, `Components\Account\Pages\Manage\Passkeys.razor.cs` |
| Layout | `ManageLayout` (`@layout` i `Manage\_Imports.razor`; nærmeste `_Imports` vinder over `PublicLayout` fra `Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`@attribute [ExcludeFromInteractiveRouting]` fra `Pages\_Imports.razor`; ingen `@rendermode`) |
| Adgang | `[Authorize]` (fra `Manage\_Imports.razor`) |

## Funktionalitet
Viser brugerens registrerede passkeys i en tabel med knapperne "Omdøb" og "Slet" og lader brugeren tilføje en ny (maks. 100). Tilføjelse sker via `PasskeySubmit` (WebAuthn i browseren) og ender på `RenamePasskey`. Titel: "Administrer dine passkeys – MyGardenPlanner". Sidens `h3` er "Administrer dine passkeys"; `h1` ligger i `ManageLayout`.

## Primære filer
Passkeys.razor / Passkeys.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` (ubrugt her; læser statuscookie) | Ingen (næste iteration) |
| `PasskeySubmit` (`Components\Account\Shared`) | `Operation: PasskeyOperation` (`[EditorRequired]`, her `Create`), `Name: string` (`[EditorRequired]`, her `"Input"`), `EmailName: string?` (ubrugt), `ChildContent: RenderFragment?`, `AdditionalAttributes: IDictionary<string, object>?` (her `class="btn btn-primary"`) | Ingen (næste iteration) |
| `ManageLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ikke læst |
| `AntiforgeryToken`, `PageTitle` (framework) | n/a | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `GetUserAsync`, `GetPasskeysAsync`, `AddOrUpdatePasskeyAsync`, `RemovePasskeyAsync` (+ `GetUserId` via `IdentityRedirectManager`) |
| `SignInManager<ApplicationUser>` | Service (Identity) | `PerformPasskeyAttestationAsync` (`Succeeded`, `Failure.Message`, `Passkey`) |
| `IdentityRedirectManager` | Service (internal) | `RedirectTo`, `RedirectToCurrentPageWithStatus`, `RedirectToInvalidUser` |
| `AccountMessages` | Konstanter (internal) | `PasskeyBrowserDidNotProvide`, `PasskeyLimitReached`, `PasskeyNotAdded(detail)`, `PasskeyNotAddedToAccount`, `InvalidPasskeyId`, `PasskeyDeleteFailed`, `PasskeyDeleted` |
| `PasskeyInputModel` | DTO (`Components\Account\PasskeyInputModel.cs`) | `CredentialJson: string?`, `Error: string?` |
| `ILogger<Passkeys>` | Service (framework) | `LoggerMessage`-metoderne (se Logging) |
| `UserPasskeyInfo` | DTO (Identity) | `Name`, `CredentialId` |
| `ApplicationUser` | Entitet | Ingen direkte felter |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `Base64Url.EncodeToString` (`System.Buffers.Text`) | Ekstern | `source: byte[]` (CredentialId) |
| `Base64Url.DecodeFromChars` (`System.Buffers.Text`) | Ekstern | `source: string?` (CredentialId, som `ReadOnlySpan<char>`) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Manage/RenamePasskey/{credentialId}` | NavigateTo (via `RedirectManager.RedirectTo`) | Efter vellykket tilføjelse af passkey | `credentialId` = Base64Url af den nye passkeys id |
| `Account/Manage/RenamePasskey/{credentialId}` | NavigateTo (via `RedirectManager.RedirectTo`) | `Action == "rename"` | `credentialId` = formfeltet `CredentialId` |
| `/Account/Manage/Passkeys` (samme side) | NavigateTo (via `RedirectToCurrentPageWithStatus`) | Fejl ved tilføjelse, ukendt handling, ugyldigt id, sletning (succes/fejl) | Statuscookie `Identity.StatusMessage` |
| `Account/InvalidUser` | NavigateTo (via `RedirectToInvalidUser`) | Brugeren kan ikke indlæses (`user is null`) | Statuscookie med bruger-ID |

Ingen `href` eller `NavLink` i siden. `PasskeySubmit.razor.js` kalder `POST /Account/PasskeyCreationOptions` med fetch (ikke et link, endpointet er ikke læst).

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1196 | `PasskeyAdded` (`AddPasskeyAsync`) | Information | Findes |
| 1197 | `PasskeyAttestationFailed` (`AddPasskeyAsync`) | Warning | Findes |
| 1198 | `PasskeyAddFailed` (`AddPasskeyAsync`) | Warning | Findes |
| 1199 | `PasskeyDeleted` (`DeletePasskeyAsync`) | Information | Findes |
| 1200 | `PasskeyDeleteFailed` (`DeletePasskeyAsync`) | Warning | Findes |

Bevidst ikke logget: browserfejl, manglende credential, maksgrænse, ugyldigt id, ukendt handling og ukendt bruger. EventId 1194–1195 er ikke brugt.

## XML-dokumentation
* Opdaterede medlemmer: `Passkeys` (klasse), `OnInitializedAsync` (protected), `AddPasskeyAsync`, `UpdatePasskeyAsync`, `DeletePasskeyAsync` (private).
* Udeladt (private): `MaxPasskeyCount`, `user`, `currentPasskeys`, `HttpContext`, `Action`, `CredentialId`, `Input`. Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `Passkeys.razor` (`<table class="table">`) | Manglende komponent | Passkey-listen bruger Bootstrap-tabellen uden `<thead>`/`<th>`. Appendiks A kræver `DataTable` med semantiske `thead`/`th`, og `.data-table` (og `.data-table-responsive-stacked` på mobil) findes i `tables-lists.css`. Om `DataTable.razor` findes, er ikke verificeret. | Brug `.data-table` (eller `DataTable`) med kolonneoverskrifter og `data-label` til mobilvisning. |
| D2 | `Passkeys.razor` (`<p class="text-danger">` ved maksgrænsen) | Hardkodning | `.text-danger` er Bootstraps egen rød (`#dc3545`) og er ikke overstyret i `bootstrap-overrides.css`, så farven følger ikke `--mgp-danger`. | `StatusMessage`-markup (`.status-message.status-warning`) eller `.permission-hint`, så farven kommer fra tokens. |
| D3 | `Passkeys.razor` (`<p>Der er ikke registreret nogen passkeys.</p>`) | Manglende komponent | Tom tilstand er en ren `<p>`. Appendiks A har `EmptyState` (variant `first-use`/`context`), og `.empty-state`/`.empty-state-inline` findes i `feedback.css`. Komponenten findes muligvis ikke (jf. not-found.md). | `.empty-state.empty-state-inline` med forklaring og handling. |
| D4 | `Passkeys.razor` ("Slet"-knap, `btn btn-danger`) | Manglende komponent | Sletning udføres straks uden bekræftelse. Appendiks A foreskriver `InlineConfirm` (mindre destruktive handlinger i tabelrækker) eller `ConfirmDialog`. Bemærk: begge kræver interaktivitet, og siden er statisk SSR. | `InlineConfirm` eller et to-trins formular-flow i SSR. |
| D5 | `Passkeys.razor` (`<div>` omkring "Omdøb"/"Slet") | Manglende komponent | Knapperne ligger i en uklassificeret `<div>` uden afstand fra spacing-tokens. `.btn-row` (`forms.css`) giver `gap: var(--mgp-space-sm)`. | `<div class="btn-row">`. |
| D6 | `Passkeys.razor` ("Omdøb", `btn btn-primary`) | Manglende komponent | Appendiks A: ét primært handlingsniveau pr. visning. To primære knapper pr. række ("Omdøb" og "Tilføj en ny passkey") konkurrerer. | `btn-secondary` til "Omdøb" i rækkerne. |

## Åbne punkter
* `ManageLayout` er ikke læst. Layoutvalget bygger på `_Imports`-filerne og E2E-PageIndex afsnit 4.3.
* Hardkodet engelsk tekst: `UpdatePasskeyAsync` default-grenen bruger `$"Error: Unknown action '{Action}'."`, selvom `AccountMessages.UnknownAction` (dansk) findes.
* Teksten ved maksgrænsen i markup ("Du har nået det maksimale antal tilladte passkeys. Slet en, før du tilføjer en ny.") afviger fra `AccountMessages.PasskeyLimitReached` ("Error: Du har nået det maksimale antal tilladte passkeys."). Markup-teksten, "Passkey uden navn" og `title`-tekster ligger direkte i `.razor`.
* "Omdøb" og "Slet" har samme tilgængelige navn i alle rækker. Overvej `aria-label` med passkeyens navn (kræver tjek af E2E-locators).
* `UpdatePasskeyAsync` ("rename") validerer ikke `CredentialId` før redirect. Hvad en tom værdi giver (`…/RenamePasskey/`), er ikke verificeret.
* `DeletePasskeyAsync`: en `null`/tom `CredentialId` giver sandsynligvis ikke `FormatException` (tomt span). Adfærden er ikke verificeret.
* Sletning og omdøbning tjekker ikke ejerskab andet end via `UserManager`/`RenamePasskey` (sidstnævnte ikke læst).
* `OnInitializedAsync` returnerer uden at indlæse passkeys, hvis brugeren er `null`. Siden redirecter da til `Account/InvalidUser`.
* Endpointet `/Account/PasskeyCreationOptions` (kaldt af `PasskeySubmit.razor.js`) er ikke læst. Dokumenteres sammen med `IdentityComponentsEndpointRouteBuilderExtensions`.
* E2E-dækning: B5 (`PasskeyTests`) dækker siden. Titel og `h3` stemmer med E2E-PageIndex 4.3.