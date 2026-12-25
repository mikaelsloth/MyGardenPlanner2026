# Dokumentation: ShowRecoveryCodes

| Felt | Værdi |
| ---- | ---- |
| Bruges af | Account/Manage: EnableAuthenticator.razor (linje 16), GenerateRecoveryCodes.razor (linje 14) |
| Filer | Components\Account\Shared\ShowRecoveryCodes.razor |
| Namespace | MyGardenPlanner2026.Components.Account.Shared |
| Render mode | Arvet (ingen egen `@rendermode`). Kræver statisk SSR, da børnekomponenten StatusMessage læser `HttpContext` |
| Adgang | Arves fra forælder |

## Funktionalitet
Viser brugerens gendannelseskoder med en advarsel om at gemme dem sikkert.
En eventuel statusbesked vises øverst via StatusMessage.

## Primære filer
ShowRecoveryCodes.razor / .razor.cs / .razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| StatusMessage | Components\Account\Shared\StatusMessage.razor (se StatusMessage.md) |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| RecoveryCodes | `string[]`, default `[]`, ikke `EditorRequired`. Koderne, der vises, i arrayets rækkefølge |
| StatusMessage | `string?`, default `null`, ikke `EditorRequired`. Sendes videre til StatusMessage som `Message` |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | - |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| empty | Tom `RecoveryCodes`: overskrift og advarsel vises, men ingen koder |
| success | Statusbesked, der ikke starter med "Error" |
| error | Statusbesked, der starter med "Error" (danger-variant) |
| cookie-fallback | `StatusMessage` er `null`: StatusMessage viser en eventuel besked fra statuscookien og sletter cookien |
| loading / disabled | Findes ikke |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | - | - |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | - | - |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | - | - | - |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Ingen logging i komponenten; den udfører ingen handlinger. Koderne må ikke logges | - | Intet mangler |

## XML-dokumentation
* Opdaterede medlemmer: `ShowRecoveryCodes`, `RecoveryCodes`, `StatusMessage`
* Udeladt (internal/protected/private): ingen i komponenten

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent / Afvigelse) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| SRC-01 | ShowRecoveryCodes.razor, 4-10 | Manglende komponent | Advarslen er håndskrevet `status-message`-markup. Den delte StatusMessage understøtter kun success/danger med page-scope | Fælles StatusMessage-komponent jf. Appendiks A §C.1 med variant, scope og titel |
| SRC-02 | ShowRecoveryCodes.razor, 11-16 | Manglende komponent | Koderne kan ikke kopieres samlet | Vurdér CopyButton (Components\Account\Shared). Dens parametre og krav til render mode er ikke verificeret |
| SRC-03 | ShowRecoveryCodes.razor, 14 | Dublet | `mono` er overflødig på `<code>`, da `code, .mono` styles ens i bootstrap-overrides.css | Fjern klassen `mono` |
| SRC-04 | ShowRecoveryCodes.razor.css, 2-4 | Dublet | `margin-top: var(--mgp-space-sm)` har ingen synlig effekt, når den kollapser med `.status-section` (`margin-bottom: var(--mgp-space-md)`). Forudsætter block-layout hos forælderen | Fjern reglen og klassen `recovery-code-grid` |
| SRC-05 | ShowRecoveryCodes.razor, 11-16 | Afvigelse (accessibility) | Koderne er ikke markeret som liste, og `form-grid` bruges til indhold uden formularfelter | `<ul>`/`<li>` med egen grid-klasse |
| SRC-06 | ShowRecoveryCodes.razor, 11 | Afvigelse (print) | print.css gør `.form-grid` til block med 12pt mellem børn. Koderne udskrives i én kolonne og kan deles over to sider | Tilføj `print-avoid-break` på gridden |

## Åbne punkter
* `<h3>`: Overskriftsniveauet er ikke kontrolleret mod forældresiderne.
* `RecoveryCodes`: Overvej `[EditorRequired]`.
* Børnekomponentens adfærd dokumenteres i StatusMessage.md (nr. 23 i rækkefølgen).
* Forældresider og deres sidedokumentation er ikke læst.
