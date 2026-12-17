# Dokumentation: ResendEmailConfirmation

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/Account/ResendEmailConfirmation` |
| Filer | `Components\Account\Pages\ResendEmailConfirmation.razor`, `Components\Account\Pages\ResendEmailConfirmation.razor.cs` |
| Layout | `MyGardenPlanner2026.Components.Layout.PublicLayout` (`@layout` i `Components\Account\Pages\_Imports.razor`) |
| Render mode | Statisk SSR (`@attribute [ExcludeFromInteractiveRouting]` i `_Imports.razor`; ingen `@rendermode`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Lader en bruger få sendt et nyt bekræftelseslink til sin e-mail. Formularen "resend-email-confirmation" har ét felt (e-mail). Siden viser samme besked, uanset om e-mailen findes, så den ikke afslører, hvilke e-mails der er registreret. Titel: "Gensend bekræftelses-e-mail – MyGardenPlanner". Sidens `h1` ("Gensend bekræftelses-e-mail") ligger i `AuthPageShell`.

## Primære filer
ResendEmailConfirmation.razor / ResendEmailConfirmation.razor.cs

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `AuthPageShell` (`Components\Layout`) | `Title: string` (`[EditorRequired]`), `Subtitle: string?`, `ChildContent: RenderFragment` (`[EditorRequired]`) | Ingen (næste iteration) |
| `StatusMessage` (`Components\Account\Shared`) | `Message: string?` | Ingen (næste iteration) |
| `EditForm` (framework) | `Model`, `FormName`, `OnValidSubmit`, `method` | n/a |
| `DataAnnotationsValidator`, `ValidationSummary`, `ValidationMessage`, `InputText` (framework) | `For`, `@bind-Value`, `id` m.fl. | n/a |
| `PublicLayout` (via `@layout`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `PublicHeader`, `PublicFooter` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `UserManager<ApplicationUser>` | Service (Identity) | `FindByEmailAsync`, `GetUserIdAsync`, `GenerateEmailConfirmationTokenAsync` |
| `IEmailSender<ApplicationUser>` | Kontrakt (Identity) | `SendConfirmationLinkAsync` (implementeres af `IdentityEmailSender` ved Email:Provider = Smtp, ellers `IdentityNoOpEmailSender`) |
| `NavigationManager` | Service (framework) | `ToAbsoluteUri`, `GetUriWithQueryParameters` |
| `IdentityRedirectManager` | Service | Injiceret i `.razor`, men ikke brugt af siden |
| `ApplicationUser` | Entitet | Brugeren fra `FindByEmailAsync` |
| `InputModel` | DTO (privat, formularmodel) | `Email: string` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `WebEncoders.Base64UrlEncode` | Ekstern (`Microsoft.AspNetCore.WebUtilities`) | `input: byte[]` (UTF-8-bytes af tokenet) |
| `HtmlEncoder.Default.Encode` | Ekstern (`System.Text.Encodings.Web`) | `value: string` (callback-URL'en) |
| `AccountMessages.FieldRequired` / `AccountMessages.InvalidEmail` | Intern (`Components\Account\AccountMessages.cs`) | Valideringsbeskeder i `InputModel` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `/Account/ConfirmEmail` | Absolut URL i mailen (bygget med `GetUriWithQueryParameters`, sendes via `IEmailSender`) | Kun hvis e-mailen tilhører en bruger | `userId`, `code` (Base64Url-kodet token) |

Siden har ingen `href`, `NavLink` eller `NavigateTo`. Links i `PublicLayout`, `PublicHeader` og `PublicFooter` hører til layoutet. Hvilke sider der linker til denne side, er ikke undersøgt.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| 1233 | `ConfirmationEmailResent` | Information | Mangler (tilføjes i denne PR) |
| 1234 | `ConfirmationResendUnknownEmail` | Information | Mangler (tilføjes i denne PR) |

Ingen dubletter fundet. 1233 og 1234 er ikke brugt i Logging Event Ids.md. Filen når kun til 1208, men 1209-1232 er tildelt i tidligere PR'er (ikke verificeret mod filen).

## XML-dokumentation
* Opdaterede medlemmer: `ResendEmailConfirmation` (klasse), `OnValidSubmitAsync` (private), `InputModel` (private klasse) og `InputModel.Email`
* Udeladt (internal/protected/private): `message`, `Input` (`[SupplyParameterFromForm]`) og `OnInitialized` (ikke bedt om)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `ResendEmailConfirmation.razor.cs` l. 25 og 31 (`"Bekræftelses-e-mail sendt. Tjek venligst din e-mail."`) | Hardkodning | Samme besked er skrevet to gange som streng i koden. `AccountMessages` indeholder allerede `EmailVerificationSent` ("Bekræftelses-e-mail er sendt. Tjek din e-mail."), så teksten findes i to varianter. R8 samler brugerrettede tekster i `AccountMessages`. | Ny konstant i `AccountMessages` (fx `ConfirmationEmailResent`) eller genbrug `EmailVerificationSent`, så begge grene bruger den. |
| D2 | `ResendEmailConfirmation.razor` (`<ValidationSummary class="text-danger" role="alert" />`) | Hardkodning | `text-danger` er Bootstraps egen røde farve og ikke tokenet `--mgp-danger`. Mønsteret kan findes på flere kontosider (ikke verificeret). | Klasse der bruger `--mgp-danger` (fx i `forms.css`), eller `StatusMessage` med scope `form`. |
| D3 | `ResendEmailConfirmation.razor` (`<div class="field">`, `<label class="field-label">`, `ValidationMessage class="field-message"`) | Manglende komponent | Appendiks A beskriver `FormField` (tre-lags feltwrapper med label, kontrol og fejl). Siden bygger laget manuelt i markup. Om `FormField.razor` findes i koden, er ikke verificeret. | `FormField` med `Label`, `For` og `ChildContent`. |
| D4 | `ResendEmailConfirmation.razor` (`btn btn-primary w-100`) | Hardkodning | Bootstrap-utility `w-100` bruges til fuld bredde på alle skærme. Appendiks A har `.btn-mobile-full` til fuld bredde på mobil. Om fuld bredde på desktop er tilsigtet, er uafklaret. | `Button`-komponent (Appendiks A), eller `.btn-mobile-full` hvis kun mobil. |
| D5 | `ResendEmailConfirmation.razor` (`@using MyGardenPlanner2026.Core.Entities;`) | Dublet | `MyGardenPlanner2026.Core.Entities` er allerede importeret i `Components\_Imports.razor`. Afsluttende semikolon er unødvendigt i `@using`. | Fjern linjen. Bekræft først, at `Components\_Imports.razor` gælder for denne mappe (ikke verificeret). |

## Åbne punkter
* `IdentityEmailSender.SendConfirmationLinkAsync` kasserer returværdien (`bool`) fra `IUserEmailSender.SendAsync`. Fejler SMTP (soft fail), viser siden stadig succesbeskeden. Brugeren ser ikke fejlen. Fejlen logges kun i `SmtpUserEmailSender` (EventId 1171-1174).
* Ved Email:Provider = NoOp sendes ingen mail, men siden viser stadig succes.
* Siden afslører ikke, om en e-mail findes (samme besked), men ukendt e-mail returnerer uden at generere token og sende mail. Forskellen i svartid kan teoretisk afsløre det. Ikke målt.
* Siden tjekker ikke, om e-mailen allerede er bekræftet. Der sendes et nyt link alligevel.
* `Input.Email!` i `OnValidSubmitAsync`: `!` er unødvendig, da `InputModel.Email` er `string` (ikke nullable).
* `App.razor` har `<html lang="en">`, mens indholdet er dansk (WCAG 3.1.1).
* `IdentityRedirectManager` er injiceret i `.razor`, men ubrugt på siden.
* E2E-dækning: ikke fundet i E2E-PageIndex.md. Siden er ikke nævnt dér. Bekræftelsesmails sendes ellers via SMTP-sinken (`UserMailbox`).