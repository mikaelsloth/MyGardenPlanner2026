# Dokumentation: PasskeySubmit

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `Account/Login` (`Login.razor`, `Request`), `Account/Manage/Passkeys` (`Passkeys.razor`, `Create`) |
| Filer | `Components\Account\Shared\PasskeySubmit.razor` |
| Namespace | `MyGardenPlanner2026.Components.Account.Shared` |
| Render mode | Arvet. Kræver statisk SSR, da `HttpContext` hentes som cascading parameter |
| Adgang | Arves fra forælder |

## Funktionalitet
Submit-knap, der sammen med custom elementet `<passkey-submit>` opretter eller anmoder om en passkey i browseren (WebAuthn) og poster resultatet med den omgivende formular.
Ved `Request` forsøges også autofill (conditional mediation) ved indlæsning, hvis browseren understøtter det.

## Primære filer
PasskeySubmit.razor / PasskeySubmit.razor.cs / PasskeySubmit.razor.js

`PasskeySubmit.razor.js` indlæses globalt som modul i `Components\App.razor`.

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `PasskeySubmit` | Ingen Blazor-komponenter. Renderer `<button>` og custom elementet `<passkey-submit>` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `Operation` | `PasskeyOperation`, default `Create`, `EditorRequired`. Opret (`Create`) eller anmod (`Request`) |
| `Name` | `string`, `EditorRequired`. Præfiks for de postede felter `{Name}.CredentialJson` og `{Name}.Error` |
| `EmailName` | `string?`, default `null`. Navnet på formularens e-mailfelt. Bruges kun ved `Request` |
| `ChildContent` | `RenderFragment?`, default `null`. Knappens indhold |
| `AdditionalAttributes` | `IDictionary<string, object>?`, `CaptureUnmatchedValues`. Splattes på `<button>` |
| `HttpContext` | `HttpContext`, `[CascadingParameter]` (private). Bruges til antiforgery-tokens |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `ChildContent` | `RenderFragment?`. Vises altid inde i knappen |

Ingen `EventCallback`. Resultatet leveres som formularfelter ved fuld POST (`form.submit()`).

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| default | Knappen vises |
| autofill | Kun `Request`: conditional mediation ved indlæsning. Fejl logges kun i browserkonsollen |
| afbrudt | `AbortError`: intet postes |
| error | Fejlteksten postes i `{Name}.Error`. Gælder også manglende browserunderstøttelse |
| loading | Ingen visning under passkey-forløbet (se D1) |
| disabled | Kun via `AdditionalAttributes` |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IServiceProvider` | Service (`@inject`) | `GetService<IAntiforgery>()` |
| `IAntiforgery` | Service (framework) | `GetTokens(HttpContext)` |
| `AntiforgeryTokenSet` | DTO (framework) | `HeaderName`, `RequestToken` |
| `PasskeyOperation` | Enum | `Create = 0`, `Request = 1` |
| `PasskeyInputModel` | DTO (modtager på serveren) | `CredentialJson`, `Error` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `connectedCallback` / `disconnectedCallback` | Intern (JS) | Ingen |
| `obtainAndSubmitCredential` | Intern (JS) | `useConditionalMediation: boolean = false` |
| `obtainCredential` | Intern (JS) | `useConditionalMediation: boolean`, `signal: AbortSignal` |
| `tryAutofillPasskey` | Intern (JS) | Ingen |
| `createCredential` | Intern (JS) | `headers: object`, `signal: AbortSignal` |
| `requestCredential` | Intern (JS) | `email: string`, `mediation: string?`, `headers: object`, `signal: AbortSignal` |
| `fetchWithErrorHandling` | Intern (JS) | `url: string`, `options: object = {}` |
| `navigator.credentials.create` / `get` | Ekstern (browser) | `publicKey`, `mediation`, `signal` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/Account/PasskeyCreationOptions` | `fetch` POST (JS) | `Operation = Create`, ved klik | Antiforgery-header |
| `/Account/PasskeyRequestOptions` | `fetch` POST (JS) | `Operation = Request`, ved klik eller autofill | `username`, antiforgery-header |

Ingen `href`, `NavLink` eller `NavigateTo`.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Komponenten har ingen C#-logging | - | - |

Ingen nye EventId'er. Næste ledige er fortsat 1245.

## XML-dokumentation
* Opdaterede medlemmer: `PasskeySubmit` (klasse), `Operation`, `Name`, `EmailName`, `ChildContent`, `AdditionalAttributes`, `OnInitialized` (protected)
* Udeladt (internal/protected/private): `tokens` og `HttpContext` (private, ikke ønsket dokumenteret)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `PasskeySubmit.razor` l. 4 | Manglende komponent | Rå `<button>` uden `loading`-tilstand. Appendiks A kræver `loading` med `.btn-spinner` og tekst. Gentagne klik afbryder og genstarter forløbet. | Brug `Button`/`LoadingButton`, hvis de understøtter `type="submit"`, `name` og splatting (ikke verificeret). Ellers sæt `disabled` og `.btn-spinner` fra JS. |

Komponenten har ingen CSS, så der er ingen fund om dubletter eller hardkodning.

## Åbne punkter
* `PasskeySubmit.razor.js` l. 32: `username=${email}` er ikke URL-kodet. `+` tolkes som mellemrum, og `&` afbryder værdien. Forslag: `encodeURIComponent(email ?? '')`.
* Uden `EmailName` eller e-mailfelt bliver værdien til teksten `null`.
* `@attributes` står efter `type` og `name` (l. 4) og kan derfor overskrive dem. Overskrives `name`, stopper passkey-flowet.
* Flere `PasskeySubmit` i samme formular vil alle reagere på samme klik (fælles `name="__passkeySubmit"`).
* JS forudsætter en omgivende formular. Ellers er `internals.form` `null`, og der kastes `TypeError`.
* `attachInternals` kan kun kaldes én gang pr. element. Flyttes elementet i DOM, vil `connectedCallback` fejle. Submit-lytteren fjernes heller ikke. Ikke testet ved enhanced navigation.
* Fejlteksten `Unknown passkey operation` (l. 85) er engelsk. Browserens `error.message` kan også være engelsk.
* `GetTokens` gemmer ikke antiforgery-cookien. Flowet forudsætter, at formularens antiforgery-token allerede har gjort det (ikke verificeret).
* Mangler `IAntiforgery`, renderes tokens tomme uden fejl eller log.
* Endpoints i `IdentityComponentsEndpointRouteBuilderExtensions.cs` og `Passkeys.razor` er ikke læst.
