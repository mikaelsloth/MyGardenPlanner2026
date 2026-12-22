# Dokumentation: PermissionGate

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `/demo-dashboard` (`DemoDashboardPage.razor`, l. 19) |
| Filer | `Components\Foundation\PermissionGate.razor` |
| Namespace | `MyGardenPlanner2026.Components.Foundation` |
| Render mode | Arvet |
| Adgang | Ingen egne opslag af roller eller policies. Forælderen beregner `IsAuthorized` |

## Funktionalitet
Logisk wrapper, der viser indholdet, når `IsAuthorized` er `true`. Ellers skjules det (`Hide`), eller det vises dæmpet med en valgfri forklaring (`Disable`).

**Ikke en sikkerhedsgrænse:** I `Disable` renderes indholdet med aktive event handlers. Adgang skal altid håndhæves i services eller på siden.

## Primære filer
PermissionGate.razor / PermissionGate.razor.cs

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `PermissionHint` | Kun når `IsAuthorized == false`, `Mode == Disable` og `HintText` har indhold. Har egen .md |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `IsAuthorized` | `bool`, `false`, `EditorRequired`. Om brugeren har adgang. Default afviser adgang |
| `Mode` | `PermissionGateMode` (`Hide`, `Disable`), `Disable`. Visning uden adgang |
| `HintText` | `string?`, `null`. Forklaring under deaktiveret indhold. Ignoreres ved `Hide` |
| `ChildContent` | `RenderFragment`, `EditorRequired`. Det beskyttede indhold |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `ChildContent` | `RenderFragment`. Vises altid ved adgang. Uden adgang kun ved `Disable` |

## Tilstande

| Tilstande | Visning |
| ---- | ---- |
| authorized | `ChildContent` uden wrapper |
| unauthorized + `Disable` | `div.permission-gate-disabled` (`aria-disabled="true"`) og evt. `PermissionHint` |
| unauthorized + `Hide` | Intet |

Skifter `IsAuthorized` (ved `Disable`), oprettes børnekomponenter i `ChildContent` på ny, og deres lokale tilstand går tabt.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | – | – |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| Ingen | – | – |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | – | – | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen | – | Intet behov. Komponenten har ingen handlinger eller fejlveje |

## XML-dokumentation
* Opdaterede medlemmer: `PermissionGate`, `PermissionGateMode` (inkl. `Hide`, `Disable`), `IsAuthorized`, `Mode`, `HintText`, `ChildContent`
* Udeladt (internal/protected/private): ingen. Klassen har ingen

## Designfund

| ID | Fil / linje | Kategori | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `PermissionGate.razor` l. 9-11; `bootstrap-overrides.css` `.permission-gate-disabled` | Afvigelse (accessibility) | `pointer-events: none` blokerer kun mus og touch. Knapper og links uden `disabled` kan stadig nås med Tab og aktiveres med tastatur | Brug `<fieldset disabled>` med nulstillet ramme og spacing til formularkontroller. Links deaktiveres ikke af `fieldset` og skal håndteres særskilt. `inert` dækker også links, men skjuler indholdet for skærmlæsere |
| D2 | `PermissionGate.razor` l. 9 | Afvigelse (accessibility) | `aria-disabled="true"` på en `div` uden rolle understøttes ikke pålideligt af skærmlæsere og deaktiverer intet | Løses med D1. Alternativt `role="group"` på wrapperen |
| D3 | `PermissionGate.razor` l. 9-14 | Afvigelse (accessibility) | Hinten er ikke koblet til det deaktiverede indhold med `aria-describedby` (krav i Appendiks A, PermissionHint) | Tilføj `Id`-parameter på `PermissionHint` og sæt `aria-describedby` på wrapperen |
| D4 | `bootstrap-overrides.css` `.permission-gate-disabled` og `.btn:disabled` | Dublet | Begge sætter `opacity: 0.55`. En deaktiveret knap inde i gaten får ca. 0,30 | Tilføj `.permission-gate-disabled .btn:disabled { opacity: 1; }` |
| D5 | `bootstrap-overrides.css` `.permission-gate-disabled` og `.btn:disabled` | Hardkodning | `opacity: 0.55` står to steder uden token | Indfør `--mgp-disabled-opacity` |
| D6 | `PermissionGate.razor.cs` l. 13 | Afvigelse (variant) | Appendiks A har varianten `read-only` (vis som `ReadOnlySection`). Den findes ikke | Tilføj ved første behov, eller ret Appendiks A |

## Åbne punkter
* Appendiks A placerer `PermissionGate.razor` i `Architecture/` og `PermissionHint.razor` i `Feedback/`. Begge ligger i `Foundation/`.
* `print.css` skjuler ikke `.permission-hint`, selvom Appendiks A kræver det. Hører til `PermissionHint.md`.
