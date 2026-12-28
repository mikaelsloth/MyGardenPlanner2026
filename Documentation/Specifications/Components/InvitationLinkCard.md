# Dokumentation: InvitationLinkCard

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `Components\Pages\Gardens\GardenAccessManagementPage.razor` (linje 44), route `/gardens/{GardenId:guid}/access` |
| Filer | `Components\Domain\Gardens\InvitationLinkCard.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Gardens` |
| Render mode | Arvet (`InteractiveServer` fra `GardenAccessManagementPage`) |
| Adgang | Arves fra forælder (`[Authorize]` + policy `RequireGardenMember`) |

## Funktionalitet
Viser linket til en netop oprettet invitation med QR-kode samt knapperne "Kopiér link" og "Udskriv".
Forælderen viser kun komponenten, når `lastResult` er sat.

## Primære filer
* `InvitationLinkCard.razor`
* `InvitationLinkCard.razor.cs`
* `InvitationLinkCard.razor.js`
* Styling ligger globalt i `wwwroot/03-components/cards.css` (ingen `.razor.css`).

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `Badge` | Status "Klar til at dele" (`BadgeVariant.Primary`) |
| `Button` | "Kopiér link" og "Udskriv" (`ButtonVariant.Secondary`) |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `Result` | `CreateInvitationResultDto`, `default!`, **EditorRequired**. Den oprettede invitation. |
| `GardenName` | `string`, `default!`, **EditorRequired**. Havens navn i printblokken. |
| `InvitedEmail` | `string?`, `null`. Modtagerens e-mail i printblokken. |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| – | Ingen |

## Tilstande

| Tilstande | Beskrivelse |
| ---- | ---- |
| default | Link, QR-canvas og knapper. |
| copied | "Linket er kopieret." vises efter vellykket kopiering. Nulstilles ikke. |
| print-only | Printblok med havenavn, e-mail og link. |
| loading / error / disabled | Findes ikke. |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `NavigationManager` | Service | `ToAbsoluteUri` |
| `IJSRuntime` | Service | `InvokeAsync` (`import`), `InvokeVoidAsync` (`navigator.clipboard.writeText`) |
| `IJSObjectReference` | Service | `InvokeVoidAsync` (`renderQrCode`, `printSection`), `DisposeAsync` |
| `CreateInvitationResultDto` | DTO | `RawToken` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `InviteUrl` | Intern (property) | – |
| `renderQrCode` | Intern (`.razor.js`) | `canvasElement: HTMLCanvasElement`, `text: string` |
| `printSection` | Intern (`.razor.js`) | – |
| `window.QRCode.toCanvas` | Ekstern (CDN `qrcode`, `App.razor`) | `canvas`, `text`, `{ width: 200, margin: 1 }` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| – | Ingen. `/invite?token=…` vises kun som tekst og QR-kode. | | |

## Logging

| EventId | Navn / metode | Niveau | Status |
| ---- | ---- | ---- | ---- |
| 1250 (forslag) | `InvitationLinkCopyFailed` / `CopyLinkAsync` | Error | mangler |
| 1251 (forslag) | `InvitationQrRenderFailed` / `OnAfterRenderAsync` | Error | mangler |

Ingen dubletter fundet. `RawToken` og `InviteUrl` må aldrig logges; brug `Result.InvitationId`.

## XML-dokumentation
* Opdaterede medlemmer: `Result`, `GardenName`, `InvitedEmail`, `InviteUrl`, `OnAfterRenderAsync`, `CopyLinkAsync`, `PrintAsync`, `DisposeAsync`
* Udeladt (private): `ModulePath`, `JS`, `NavigationManager`, `qrCanvasElement`, `module`, `copied` (ikke bedt om)

## Designfund

| ID | Fil / linje | Kategori | Beskrivelse | Forslag |
| ---- | ---- | ---- | ---- | ---- |
| ILC-01 | `App.razor` linje 23 | Fejl (funktion) | Scriptet peger på `qrcode@1.5.4/build/qrcode.min.js`. npm-pakken 1.5.4 har ingen `build`-mappe. `window.QRCode` bliver derfor ikke sat, og `renderQrCode` gør intet uden fejl. | Brug `qrcode@1.5.1/build/qrcode.min.js`, eller læg biblioteket i `wwwroot`. |
| ILC-02 | `InvitationLinkCard.razor` linje 3, 16, 29-34 | Fejl (print) | Canvas ligger i `.screen-only`, som skjules ved print. Udskriften beder om at scanne en QR-kode, der ikke er med. | Vis QR-koden i printblokken (egen canvas eller `<img>` fra data-URL). |
| ILC-03 | `InvitationLinkCard.razor.js` linje 8-10 | Fejl (print) | `window.print()` udskriver hele siden. Kun kortet er `.screen-only`, så sidens øvrige tekst, fx medlems- og invitationslister, kan komme med til modtageren. | Indfør print-scope, der kun viser `.invitation-print-block`. |
| ILC-04 | `InvitationLinkCard.razor.cs`, `copied` | Fejl (tilstand) | `copied` nulstilles ikke ved ny `Result`. Beskeden vises for et link, der ikke er kopieret. | Nulstil i `OnParametersSet`, når `Result.InvitationId` skifter, eller sæt `@key` i forælderen. |
| ILC-05 | `InvitationLinkCard.razor.cs`, `CopyLinkAsync` | Fejl (robusthed) | JS-fejl fanges ikke, fx når clipboard ikke er tilgængelig (usikker kontekst, afvist tilladelse). I Interactive Server afbryder det circuit'et. | Fang `JSException`, vis fejlbesked og log 1250. |
| ILC-06 | `InvitationLinkCard.razor` linje 23-26 | Manglende komponent (accessibility) | Kvitteringen har ikke `role="status"`/`aria-live` og annonceres ikke sikkert. | `<p class="help" role="status">`, hvor elementet altid er i DOM. |
| ILC-07 | `InvitationLinkCard.razor` linje 3 | Manglende komponent | Rå `.card`-markup, selvom `Card` findes. `Card` har `Variant`, `Title`, `HeaderExtra`, `ChildContent` og `Actions`, men ingen `CssClass`. | Brug `Card Variant="Card.CardVariant.Entity"` i en wrapper-`div` med `invitation-link-card screen-only`. |
| ILC-08 | `InvitationLinkCard.razor.cs`, `CopyLinkAsync` | Dublet / Manglende komponent | Egen kopieringslogik. `CopyButton` kopierer teksten i et element (`TargetId`), viser fejltekst, nulstiller efter 2 sek. og har `aria-live`. Dens `<script>`-tag køres dog ikke, når den indsættes ved en interaktiv rendering. | Indlæs `CopyButton.razor.js` i `App.razor`, giv linket et `id` og brug `CopyButton`. Løser også ILC-04 til ILC-06. |
| ILC-09 | `InvitationLinkCard.razor` linje 12 + `cards.css` | Afvigelse (mobil) | Det lange link har ingen ombrydningsregel og kan løbe ud af kortet. | `.invitation-link-card .read-only-value { overflow-wrap: anywhere; }` |
| ILC-10 | `cards.css` `.invitation-link-card`; `.razor.js` linje 4 | Hardkodning | `max-width: 480px` (samme værdi som `.confirm-dialog`) og QR-bredde `200` uden token. | Token, fx `--mgp-card-narrow-max-width` og `--mgp-qr-size`. |
| ILC-11 | `InvitationLinkCard.razor` linje 3 | Hardkodning | `data-density="default"` overstyrer forælderens density. | Fjern attributten. |
| ILC-12 | `InvitationLinkCard.razor` linje 5 | Afvigelse (accessibility) | `h3` kommer efter sidens `h1` uden en `h2` imellem. | Brug `<h2 class="h6">`. |
| ILC-13 | Appendiks A | Afvigelse (ordbog) | `InvitationLinkCard` findes ikke i komponentordbogen. | Tilføj et opslag under Domain Components. |

## Åbne punkter
* `ToAbsoluteUri("/invite…")` ignorerer en eventuel base path. Uden betydning med `<base href="/">`.
* Skal udløbstidspunktet (`ExpiresUtc`) vises?
* Klassens eksisterende `<summary>` lover en printbar version med QR-kode. Det holder først, når ILC-01 og ILC-02 er rettet.
* `gardens-gardenid-access.md` var ikke vedlagt. Brugen er dokumenteret ud fra sidens kode.
