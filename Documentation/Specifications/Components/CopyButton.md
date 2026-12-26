# Dokumentation: CopyButton

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `DeletePersonalData` (`/Account/Manage/DeletePersonalData`) |
| Filer | `Components\Account\Shared\CopyButton.razor` |
| Namespace | `MyGardenPlanner2026.Components.Account.Shared` |
| Render mode | Arvet. Virker i statisk SSR uden interaktiv render mode |
| Adgang | Arves fra forælder |

## Funktionalitet
Knap, der kopierer teksten i elementet med id `TargetId` til udklipsholderen. Knapteksten viser resultatet i 2 sekunder og skifter derefter tilbage.

## Primære filer
`CopyButton.razor` / `CopyButton.razor.cs` / `CopyButton.razor.js`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| CopyButton | Ingen |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `TargetId` | `string`, `""`, `EditorRequired`. Id på elementet, hvis tekst kopieres |
| `Text` | `string`, `"Kopiér"`. Knappens normale tekst |
| `CopiedText` | `string`, `"Kopieret"`. Vises efter vellykket kopiering |
| `FailedText` | `string`, `"Kunne ikke kopiere"`. Vises, hvis skrivning til udklipsholderen fejler |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | Klik håndteres i JavaScript, ikke med `EventCallback` |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| default | Viser `Text` |
| success | Viser `CopiedText` i 2 sekunder |
| error | Viser `FailedText` i 2 sekunder |
| Manglende mål | Intet element med id `TargetId`: klikket ignoreres uden besked |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | - | - |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `click`-lytter på `document` (`CopyButton.razor.js`), fanger `[data-copy-target]` | Intern | `event: MouseEvent` |
| `navigator.clipboard.writeText` | Ekstern (browser-API) | `text: string` (målets `textContent`, trimmet) |
| `Assets[...]` | Ekstern (Blazor) | `path: string` |

Data-attributter mellem markup og JS: `data-copy-target`, `data-copied-text`, `data-failed-text`. JS tilføjer selv `data-original-text`.

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | - | - | - |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Ingen C#-logik at logge. Fejl ved kopiering fanges i JS og vises kun på knappen | - | Ikke relevant |

## XML-dokumentation
* Opdaterede medlemmer: `TargetId`, `Text`, `CopiedText`, `FailedText`
* Udeladt (internal/protected/private): ingen findes. Klassens eksisterende `<summary>` er uændret

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| CB-D1 | `CopyButton.razor`, linje 1-2 | Manglende komponent | Rå `<button class="btn btn-secondary btn-sm">` i stedet for den eksisterende `Button`-komponent | Brug `Components\Foundation\Button`, hvis den kan videresende `data-*`- og `aria-*`-attributter (ikke verificeret) |
| CB-D2 | `CopyButton.razor`, linje 2 | Afvigelse fra Appendiks A (accessibility) | `aria-live="polite"` sidder på selve knappen. Skærmlæsere annoncerer ikke nødvendigvis tekstskiftet pålideligt | Fast knaptekst til hjælpemidler og resultatet i et separat `<span class="visually-hidden" role="status">` |
| CB-D3 | Appendiks A, afsnit 1.3 | Afvigelse fra Appendiks A (komponentordbog) | `CopyButton` findes ikke i komponentordbogen | Tilføj under Interaction Components med variant `btn-secondary btn-sm` og tilstandene default, success og error |

## Åbne punkter
* **Mulig fejl:** `<script>` ligger i komponenten. Blazor kører ikke sådanne scripts ved enhanced navigation. Nås siden uden fuld sideindlæsning, og er modulet ikke allerede indlæst, reagerer knappen ikke. Kommentaren i JS-filen om enhanced navigation gælder kun, når modulet er indlæst. Ikke afprøvet i browser.
* Forslag til rettelse: indlæs `CopyButton.razor.js` i `App.razor` på samme måde som `PasskeySubmit.razor.js`, og fjern `<script>` fra komponenten (separat PR).
* Gentagne klik inden for 2 sekunder: den første timer gendanner teksten før tid. Kosmetisk.
