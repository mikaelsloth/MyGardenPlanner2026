# Dokumentation: ExternalLoginPicker

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `/Account/Login` (`Login.razor`), `/Account/Register` (`Register.razor`) |
| Filer | `Components\Account\Shared\ExternalLoginPicker.razor`, `ExternalLoginPicker.razor.cs` |
| Namespace | `MyGardenPlanner2026.Components.Account.Shared` |
| Render mode | Arvet. Begge sider er statisk SSR (`[ExcludeFromInteractiveRouting]`), ingen `@rendermode` |
| Adgang | Arves fra forælder (begge sider er offentlige) |

## Funktionalitet
Viser en knap pr. konfigureret ekstern login-tjeneste og poster valget til `Account/PerformExternalLogin`.
Er der ingen tjenester, vises teksten "Der er ikke konfigureret nogen eksterne login-tjenester."

## Primære filer
ExternalLoginPicker.razor / ExternalLoginPicker.razor.cs

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `ExternalLoginPicker` | `AntiforgeryToken` (framework). Ingen egne børnekomponenter |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `[Parameter]` / `[CascadingParameter]` | Ingen |
| `[SupplyParameterFromQuery]` (privat) | `ReturnUrl`, `string?`, default `null`. Sendes med i formularen som skjult felt |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | Interaktionen er en almindelig HTML-formular (POST) |

## Tilstande

| Tilstande | Beskrivelse |
| ---- | ---- |
| empty | `externalLogins.Length == 0`: forklarende tekst, ingen formular |
| default | En `submit`-knap pr. tjeneste med `DisplayName` som tekst |
| loading / error / disabled | Ingen |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `SignInManager<ApplicationUser>` | Service (Identity) | `GetExternalAuthenticationSchemesAsync()` (returnerer kun skemaer med et `DisplayName`) |
| `AuthenticationScheme` | DTO (framework) | `Name`, `DisplayName` |
| `ApplicationUser` | Entitet | Kun som typeargument |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `OnInitializedAsync` | Intern (protected override) | Ingen |
| Endpoint `POST /Account/PerformExternalLogin` (`IdentityComponentsEndpointRouteBuilderExtensions.cs`) | Ekstern | `provider: string`, `returnUrl: string` (`[FromForm]`) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/PerformExternalLogin` | form `action` (POST) | Mindst én tjeneste er konfigureret, og brugeren klikker | `provider`, `ReturnUrl` (skjult felt), antiforgery-token |

Efter POST starter endpointet en challenge hos udbyderen. Tilbagekaldet går til `/Account/ExternalLogin?ReturnUrl=...&Action=<LoginCallbackAction>`.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Komponenten logger ikke | - | Intet behov vurderet. 1245 er fortsat ledigt |

## XML-dokumentation
* Opdaterede medlemmer: `ExternalLoginPicker` (klasse), `OnInitializedAsync` (protected), `ReturnUrl` (privat)
* Udeladt (internal/protected/private): `externalLogins` (privat felt) og `SignInManager` (privat injektion). Ikke ønsket dokumenteret.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ExternalLoginPicker.razor` l. 3 | Dublet | `.card-description` (`cards.css`) bruges til tekst uden for et kort. | Brug `.meta` eller `.form-intro`. |
| D2 | `ExternalLoginPicker.razor` l. 9 | Afvigelse (Appendiks A, klassestruktur) | `form-horizontal` er en ældre Bootstrap-klasse, som ikke findes i Bootstrap 5 eller i de læste globale CSS-filer. | Fjern klassen. |
| D3 | `ExternalLoginPicker.razor` l. 15-18 | Manglende komponent | Rå `<button class="btn btn-secondary">`, selv om `Button` findes. Ikke verificeret, at `Button` understøtter `type="submit"`, `name` og `value`. | Brug `Button` (`secondary`), hvis den kan sende de tre attributter videre. |
| D4 | `ExternalLoginPicker.razor` l. 12 | Afvigelse (Appendiks A, mobil) | Knapper i `.btn-row` får ikke fuld bredde under 640 px. Appendiks A kræver det for knapper i mobilformularer. | Tilføj `btn-mobile-full` (`forms.css`) på knapperne. |
| D5 | `ExternalLoginPicker.razor` l. 15-17 | Afvigelse (accessibility) | Synlig tekst er kun udbydernavnet. Forklaringen ligger i `title`, som ikke vises ved touch. Teksten "Log ind med ..." passer heller ikke på Register-siden. | Synlig tekst "Fortsæt med @provider.DisplayName", og fjern `title`. |

## Åbne punkter
* Er `ReturnUrl` tom, sendes feltet uden værdi. Ikke verificeret, at endpointets ikke-nullable `returnUrl` accepterer det.
* Ukendt `provider` i POST valideres ikke i endpointet. Giver formentlig en fejl fra challenge (ikke verificeret).
* `ReturnUrl` valideres hverken i komponenten eller endpointet. Håndteringen i `ExternalLogin` er ikke læst.
* Antiforgery forudsætter middleware-opsætningen i `Program.cs` (ikke læst).
* `@foreach` mangler `@key`, som projektets konvention kræver. Ingen praktisk effekt ved statisk SSR.
* Login og Register viser deres overskrift om "en anden tjeneste", selv når ingen er konfigureret.
* `account-login.md` og `account-register.md` angiver "Ingen (næste iteration)" for komponenten. Kan opdateres til `ExternalLoginPicker.md`.
