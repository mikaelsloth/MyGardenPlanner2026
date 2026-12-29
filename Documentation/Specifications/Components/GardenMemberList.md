# Dokumentation: GardenMemberList

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `/gardens/{GardenId}/access` (`GardenAccessManagementPage.razor`) |
| Filer | `MyGardenPlanner2026/MyGardenPlanner2026/Components/Domain/Gardens/GardenMemberList.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Gardens` |
| Render mode | Arvet (`InteractiveServer` fra `GardenAccessManagementPage`) |
| Adgang | Arves fra forælder: `[Authorize]` og policyen `RequireGardenMember`. Komponenten har ingen egne tjek. |

## Funktionalitet
Viser havens medlemmer i en kompakt tabel med bruger-id, rolle og indmeldelsesdato (`d. MMM yyyy`, `da-DK`).
Bruger-id vises råt, da e-mail-opslag mod Identity ikke er koblet på.

## Primære filer
`GardenMemberList.razor` / `GardenMemberList.razor.cs`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| GardenMemberList | `RoleBadge` (`Category`, `IsOwner`), én pr. medlem |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `Members` | `IReadOnlyList<GardenMembershipDto>`, default `[]`, `EditorRequired`. Medlemmerne, der vises i den modtagne rækkefølge. |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | – |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| loading | Ingen egen. Forælderen viser skeleton, til data er hentet. |
| empty | Ingen egen. Tabelhovedet vises med tom `tbody`. |
| error | Ingen egen. |
| disabled | Ikke relevant (ingen interaktion). |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `GardenMembershipDto` | DTO | `Id` (`@key`), `UserId`, `Category`, `IsOwner`, `JoinedAtUtc` |

Komponenten injicerer ingen services.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `DateTimeOffset.ToLocalTime` | Ekstern (.NET) | – |
| `DateTimeOffset.ToString` | Ekstern (.NET) | `format: string`, `formatProvider: IFormatProvider` (`DanishCulture`) |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | – | – | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen. Komponenten er ren visning uden handlinger eller fejlhåndtering. | – | Intet behov |

## XML-dokumentation
* Opdaterede medlemmer: `GardenMemberList` (klasse), `Members`
* Udeladt (internal/protected/private): `DanishCulture` (private, ikke ønsket dokumenteret)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| GML-01 | `GardenMemberList.razor`, linje 4 og 16-18 | Afvigelse fra Appendiks A (mobil) | `DataTable` skal blive til stablede rækker på mobil. Tabellen bruger kun `table-responsive` (vandret scroll). | Tilføj klassen `data-table-responsive-stacked` på `<table>` og `data-label="Bruger"`, `data-label="Rolle"` og `data-label="Medlem siden"` på cellerne. |
| GML-02 | `GardenMemberList.razor`, linje 4 | Afvigelse fra Appendiks A (print) | `DataTable` skal udskrives som flad `.print-table`. Klassen mangler. | Tilføj klassen `print-table` på `<table>`. Den er kun defineret under `@media print`. |
| GML-03 | `GardenMemberList.razor`, linje 4 | Dublet | Kompakt tabel styres med `data-density="compact"`, selv om varianten `.data-table-compact` findes i `tables-lists.css`. Varianten sætter også mindre skrift. | Vælg én mekanisme. Brug `data-table-compact`, hvis mindre skrift ønskes. Ellers bør den globale klasse udfases. |
| GML-04 | `GardenMemberList.razor`, linje 4 | Afvigelse (accessibility) | Tabellen har intet tilgængeligt navn. Overskriften "Medlemmer" ligger i forælderen og er ikke knyttet til tabellen. | Tilføj `<caption class="sr-only">Medlemmer</caption>`. |
| GML-05 | `GardenMemberList.razor`, linje 12-21 | Manglende komponent | Ved tom liste vises kun tabelhovedet. `EmptyState` bruges ikke. Lav prioritet, da siden kræver medlemskab, så listen normalt har mindst én række. | Vis `EmptyState`, når `Members.Count == 0`. |

## Åbne punkter
* `ToLocalTime()` bruger serverens tidszone under `InteractiveServer`, ikke brugerens. Datoen kan derfor afvige en dag omkring midnat.
* Alle havemedlemmer kan se de øvriges rå `UserId`. Afklar, om det er acceptabelt, indtil e-mail-opslag er koblet på.
* Kommentaren i koden henviser til "antagelse #12". Kilden er ikke identificeret.
* `Documentation/Specifications/Pages/gardens-gardenid-access.md` er ikke læst. "Bruges af" og adgang er udledt af kildekoden.
* `RoleBadge.md` dokumenteres særskilt.
