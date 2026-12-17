# Dokumentation: ResetPasswordConfirmation

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/ResetPasswordConfirmation` |
| Filer | `Components\Account\Pages\ResetPasswordConfirmation.razor` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Components\Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`[ExcludeFromInteractiveRouting]` i `_Imports.razor`; hverken `Routes` eller `HeadOutlet` i `App.razor` har `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Bekræftelsesside efter nulstilling af adgangskode. Viser teksten "Din adgangskode er blevet nulstillet." og et link til login. Siden har ingen interaktion, services eller dataadgang. Titel: "Adgangskode nulstillet – MyGardenPlanner". Sidens `h1` ("Adgangskode nulstillet") ligger i `AuthPageShell`.

## Primære filer
ResetPasswordConfirmation.razor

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

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `Account/Login` (relativ; opløses mod `<base href="/">` til `/Account/Login`) | href | Ingen | Ingen |

Indgående: `ResetPassword.razor.cs` omdirigerer hertil via `RedirectManager.RedirectTo("Account/ResetPasswordConfirmation")` (se Åbne punkter). Links i `PublicLayout`, `PublicHeader` og `PublicFooter` hører til layoutet.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov; ingen poster for ResetPasswordConfirmation i Logging Event Ids.md |

## XML-dokumentation
* Opdaterede medlemmer: Ingen (siden har ingen code-behind og dermed ingen public klasser, metoder, properties, `[Parameter]` eller events).
* Udeladt (internal/protected/private): Ingen.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ResetPasswordConfirmation.razor` l. 6-8 (`<p role="alert">`) | Manglende komponent | Bekræftelsen er en rå `<p>` med `role="alert"`. Appendiks A reserverer `role="alert"` til kritiske fejl; succesbeskeder bruger `status-message status-success status-page` med `role="status"` og `aria-live="polite"`. `InvalidPasswordReset.razor` bruger allerede `status-message`-mønsteret. | Brug `<div class="status-message status-success status-page" role="status" aria-live="polite">` med `<span class="status-dot" aria-hidden="true">` og `<div class="status-message-text"><p>…</p></div>`. |
| D2 | `ResetPasswordConfirmation.razor` l. 7 (`href="Account/Login"`) | Hardkodning | Relativ sti uden foranstillet `/`. Den virker kun, fordi `<base href="/">` står i `App.razor`. `PublicHeader` bruger `/account/login` (anden versalbrug). | Brug `/Account/Login` (eller én fælles route-konstant for login-stien) i alle links. |
| D3 | `ResetPasswordConfirmation.razor` l. 7 (link inde i brødtekst) | Manglende komponent | Sidens eneste næste skridt er et almindeligt tekstlink midt i en sætning. Appendiks A har `Button` (`.btn-primary`) til primære handlinger, og touch target-baseline er 44 px (`--mgp-touch-target-min`). Et tekstlink opfylder ikke baselinen. Ikke verificeret, hvordan øvrige bekræftelsessider løser det. | Sæt linket som `<a class="btn btn-primary" href="/Account/Login">Log ind</a>` under beskeden. |

## Åbne punkter
* `ResetPassword.razor.cs` omdirigerer til denne side både ved succes og når e-mailen ikke findes (`user is null`). Teksten "Din adgangskode er blevet nulstillet." vises derfor også, når intet er nulstillet. Det forhindrer formentlig e-mail-enumeration, men teksten er misvisende. Overvej en neutral formulering. Ikke en designfund.
* `Code` fra query (`ResetPassword`) dekodes uden try/catch (`WebEncoders.Base64UrlDecode`). Hører til `ResetPassword`, ikke til denne side.
* Siden er ikke i `E2E-PageIndex.md` og har ingen E2E-dækning. Titel og `h1` er ikke verificeret mod en test.
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1).
* `AuthPageShell`-parametrene dokumenteres i næste iteration (underkomponent). `Subtitle` bruges ikke her.
* `Components\Account\_Imports.razor` er ikke læst (kun `Pages\_Imports.razor`). Antagelse: `AuthPageShell` importeres via `Components\_Imports.razor` (`@using MyGardenPlanner2026.Components.Layout`).