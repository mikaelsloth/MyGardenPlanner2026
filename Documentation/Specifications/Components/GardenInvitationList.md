# Dokumentation: GardenInvitationList

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `GardenAccessManagementPage` (`/gardens/{GardenId:guid}/access`) |
| Filer | `Components\Domain\Gardens\GardenInvitationList.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Gardens` |
| Render mode | Arvet (`InteractiveServer` fra `GardenAccessManagementPage`) |
| Adgang | Arves fra forælder. Komponenten filtrerer kun visningen: uden `CanManageAll` vises brugerens egne invitationer. |

## Funktionalitet
Viser en haves invitationer grupperet i Afventende, Accepteret og Udløbet / Tilbagekaldt med antal pr. gruppe. Tilbagekaldelse bekræftes i en `ConfirmDialog`, før `OnRevoke` udløses.

## Primære filer
`GardenInvitationList.razor` / `GardenInvitationList.razor.cs`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `InvitationStatusCard` | Ét kort pr. invitation (`@key="invitation.Id"`). Kun kort i Afventende får `AllowRevoke` og `OnRevoke`. |
| `ConfirmDialog` | Bekræftelse af tilbagekaldelse. Titel "Tilbagekald invitation", bekræftknap "Ja, tilbagekald". |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `Invitations` | `IReadOnlyList<GardenInvitationDto>`, `[]`, ja. Havens invitationer. |
| `CanManageAll` | `bool`, `false`, nej. Viser alle invitationer og tillader tilbagekaldelse af dem. |
| `CurrentUserId` | `string`, `default!`, ja. Bruges til at finde brugerens egne invitationer. |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `OnRevoke` | `EventCallback<Guid>`. Udløses med invitationens Id, når brugeren bekræfter i dialogen. |

## Tilstande

| Tilstande | Beskrivelse |
| ---- | ---- |
| empty (Afventende) | Teksten "Ingen afventende invitationer." |
| empty (øvrige grupper) | Kun overskrift med "(0)". |
| bekræftelse | Dialogen er åben, når `pendingRevokeId` har en værdi. Lukkes med Annullér, Escape, klik på baggrunden eller bekræftelse. |
| loading, error, disabled | Ingen. |

Gruppering:

| Gruppe | Betingelse |
| ---- | ---- |
| Afventende | Ikke tilbagekaldt, ikke accepteret og `ExpiresUtc >= UtcNow` |
| Accepteret | `IsAccepted` |
| Udløbet / Tilbagekaldt | Ikke accepteret og (tilbagekaldt eller `ExpiresUtc < UtcNow`) |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `GardenInvitationDto` | DTO | `Id`, `InvitedByUserId`, `IsRevoked`, `IsAccepted`, `ExpiresUtc` |

Komponenten injicerer ingen services. `ConfirmDialog` kræver dog, at `IFocusTrapService` er registreret.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `VisibleInvitations` | Intern (property) | Ingen |
| `Pending` | Intern (property) | Ingen |
| `Accepted` | Intern (property) | Ingen |
| `ExpiredOrRevoked` | Intern (property) | Ingen |
| `RequestRevoke` | Intern | `invitationId: Guid` |
| `CancelRevoke` | Intern | Ingen |
| `ConfirmRevokeAsync` | Intern | Ingen |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | - | - | - |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Komponenten logger ikke og har ingen fejlhåndtering, der kræver det | - | - |
| 1104 | `InvitationRevoked` (`OnboardingService`) | Ikke verificeret | Findes (jf. Logging Event Ids.md) |

## XML-dokumentation
* Opdaterede medlemmer: `Invitations`, `CanManageAll`, `CurrentUserId`, `OnRevoke`, `RequestRevoke`, `CancelRevoke`, `ConfirmRevokeAsync`
* Uændret: klassens `<summary>`
* Udeladt (private, ikke ønsket): `pendingRevokeId`, `VisibleInvitations`, `Pending`, `Accepted`, `ExpiredOrRevoked`

## Designfund

`GardenInvitationList` har ikke sin egen post i komponentordbogen (Appendiks A).

| ID | Fil / linje | Kategori | Beskrivelse | Forslag |
| ---- | ---- | ---- | ---- | ---- |
| GIL-01 | `.razor` 5, 23, 31 | Hardkodning | `class="h6"` henter størrelse, vægt og bundmargin fra Bootstrap i stedet for MGP-tokens. Bundmarginen lægges oven i gap fra `stack-sm`. | Fælles klasse til gruppeoverskrifter med `--font-size-base`, `--font-weight-heavy` og `margin: 0`. |
| GIL-02 | `.razor` 8 | Manglende komponent | Tom tilstand vises som `<p class="card-description">`. Klassen er beregnet til kortbeskrivelser, og `EmptyState` bruges ikke. | Brug `EmptyState` i inline-udgave, eller en dæmpet tekstklasse (`meta`). |
| GIL-03 | `.razor` 22-36 | Manglende komponent | Accepteret og Udløbet / Tilbagekaldt har ingen tom tilstand, i modsætning til Afventende. | Samme tomme tilstand i alle tre grupper. |
| GIL-04 | `.razor` 39-45, `.razor.cs` 37-44 | Manglende komponent | Dialogen lukkes, før `OnRevoke` er færdig. `ConfirmDialog`s `submitting`-tilstand (`IsSubmitting`) bruges ikke, og "Tilbagekald" kan klikkes igen imens. | Hold dialogen åben med `IsSubmitting`, til `OnRevoke` er afsluttet. |
| GIL-05 | `.razor` 39-45 | Manglende komponent | Beskeden nævner ikke, hvilken invitation der tilbagekaldes. | Medtag e-mailadressen i `Message`. |
| GIL-06 | `.razor` 12-18 | Manglende komponent | Fokus returneres til "Tilbagekald"-knappen, som forsvinder, når listen genindlæses. Fokus går derefter tabt (ud fra koden, ikke afprøvet i browser). | Flyt fokus til gruppeoverskriften efter tilbagekaldelse. |
| GIL-07 | `.razor` 12-35 | Manglende komponent | Kortene ligger i `div`-elementer, så skærmlæsere får ikke listestruktur eller antal. | Brug `<ul>` / `<li>` pr. gruppe. |

## Åbne punkter
* `OnRevoke` kan kaste. `GardenAccessManagementPage.HandleRevokeAsync` fanger ikke fejl, fx hvis invitationen accepteres, mens siden er åben. Det hører til siden.
* `AllowRevoke="CanManageAll || ..."` er altid `true` for viste kort, da listen allerede er filtreret.
* Gruppe-properties filtrerer ved hvert kald og læser `UtcNow` hver gang. En invitation, der udløber under rendering, kan kortvarigt give et forkert antal.
* Sidedokumentationen (`gardens-gardenid-access.md`) har ikke været tilgængelig og er ikke sammenholdt med dette dokument.
