# Dokumentation: GardenInvitationForm

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `/gardens/{GardenId:guid}/access` (`GardenAccessManagementPage`) |
| Filer | `Components\Domain\Gardens\GardenInvitationForm.razor`, `.razor.cs` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Gardens` |
| Render mode | Arvet fra `GardenAccessManagementPage` (`InteractiveServer`) |
| Adgang | Arves fra forælder (`[Authorize]` + policy `RequireGardenMember`). Valg af niveau og kategori begrænses til brugerens egne rettigheder. `OnboardingService` håndhæver det samme. |

## Funktionalitet
Formular til at oprette en haveinvitation med e-mail, niveau, adgangskategori, selv-opgradering og evt. gratis invitation.
Ved succes ryddes formularen, og forælderen får resultat og e-mail.

## Primære filer
`GardenInvitationForm.razor` / `GardenInvitationForm.razor.cs`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `FormSection` | Sektion med titlen "Opret ny invitation", 2 kolonner |
| `Badge` | Gratis invitationskvote (`Accent`) |
| `Button` | "Send invitation" (`Primary`, `Loading`) |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `GardenId` | `Guid`, `Guid.Empty`, ja. Haven, der inviteres til. |
| `RequesterMembership` | `GardenMembershipDto`, `default!`, ja. Afsenderens medlemskab. Sætter loft og forvalg. |
| `FreeQuota` | `FreeInvitationQuotaDto`, `default!`, ja. Gratis invitationer i alt, brugt og tilbage. |
| `OnInvitationCreated` | `EventCallback<(CreateInvitationResultDto Result, string Email)>`, nej. Se Events. |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `OnInvitationCreated` | `EventCallback<(CreateInvitationResultDto, string)>`. Udløses, efter `CreateInvitationAsync` er lykkedes, og formularen er ryddet. |

## Tilstande

| Tilstande | Beskrivelse |
| ---- | ---- |
| default | Niveau og kategori er forvalgt til brugerens egne. |
| loading | Knappen viser spinner og er deaktiveret. Felterne er stadig aktive. |
| error | `.status-message.status-danger` ved tom e-mail eller `InvalidOperationException`. |
| gratis invitation mulig | Checkboks vises, når der er kvote tilbage, og valget matcher eget niveau og kategori. |
| success | Håndteres af forælderen. |

## Services, kontrakter og DTO'er

| Navn | Type | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IOnboardingService` | Service | `CreateInvitationAsync` |
| `CreateInvitationRequestDto` | DTO | `GardenId`, `InvitedByUserId`, `Email`, `TargetLayer`, `TargetCategory`, `MaxAllowedLayer`, `MaxAllowedCategory`, `AllowSelfUpgrade`, `UseFreeSlot`, `ValidFor` (7 dage) |
| `CreateInvitationResultDto` | DTO | Sendes videre uændret |
| `GardenMembershipDto` | DTO | `UserId`, `Layer`, `Category` |
| `FreeInvitationQuotaDto` | DTO | `RemainingFreeSlots`, `TotalFreeSlots` |
| `GardenAccessLevel`, `AccessCategory` | Kontrakt (enum) | Valgmuligheder |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `AllowedLayers` | Intern | Ingen |
| `AllowedCategories` | Intern | Ingen |
| `CanUseFreeSlot` | Intern | Ingen |
| `ToDisplayName` (`GardenAccessLevelExtensions`) | Ekstern | `level: GardenAccessLevel` |
| `ToDisplayName` (`AccessCategoryExtensions`) | Ekstern | `category: AccessCategory` |

## Links

| Målroute | Linktype | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | – | – | – |

## Logging

| EventId | Navn / metode | Niveau | Status |
| ---- | ---- | ---- | ---- |
| 1252 (forslag) | `InvitationSubmitFailed` (uventet fejl i `SubmitAsync`) | Error | mangler |

Afvisninger logges allerede af `OnboardingService` (1102, 1103). Der er ingen dubletter.

## XML-dokumentation
* Opdaterede medlemmer: `GardenId`, `RequesterMembership`, `FreeQuota`, `OnInvitationCreated`, `OnParametersSet`, `AllowedLayers`, `AllowedCategories`, `CanUseFreeSlot`, `SubmitAsync`
* Udeladt (private): `OnboardingService` (injiceret service) og felterne (ikke ønsket dokumenteret). Klassens `<summary>` findes og er uændret.

## Designfund

| ID | Fil / linje | Kategori | Beskrivelse | Forslag |
| ---- | ---- | ---- | ---- | ---- |
| GIF-01 | `.razor` 4-27 | Manglende komponent | Felterne bygges manuelt. Appendiks A's `FormField` bruges ikke. Required-markering og `aria-describedby` mangler. | Opret og brug `FormField`. |
| GIF-02 | `.razor` 4-6, 52-55 | Afvigelse (Appendiks A) | Fejlen er ikke koblet til e-mailfeltet (`aria-invalid`, `aria-describedby`). | Vis feltfejl i `.field-message` med `.field-error`. |
| GIF-03 | `.razor` 52-55 | Dublet / Manglende komponent | Statusbeskedens markup gentages, bl.a. i `GardenAccessManagementPage`. | Fælles `StatusMessage` med variant og scope (Account-udgaven er knyttet til "Error"-præfikset). |
| GIF-04 | `.razor` 3, 57-60 | Manglende komponent | Ingen `<form>`/`EditForm`. Enter sender ikke, og `type="email"` valideres ikke. | `EditForm` med `DataAnnotationsValidator` og submit-knap. |
| GIF-05 | `.razor` 37-55 | Afvigelse (Appendiks A) | Kvote, checkboks og fejlbesked ligger som celler i 2-kolonne-gridet. Fejlen får ikke fuld bredde. | Flyt fejlen uden for gridet, eller brug `grid-column: 1 / -1`. |
| GIF-06 | `.razor` 38-40 | Afvigelse (Appendiks A) | `Badge` bruges til en hel sætning. Komponentordbogen beskriver den som kompakt indikator. | Brug `<p class="help">`. |
| GIF-07 | `.razor` 30, 44 | Hardkodning | `.form-check-input` har ingen MGP-override og får Bootstraps standardfarve. | Sæt checked/focus til `--mgp-primary` og `--mgp-focus-ring` i `bootstrap-overrides.css`. |
| GIF-08 | `.razor` 3 (`FormSection`) | Afvigelse (Appendiks A) | Sektionen giver `h3` direkte efter sidens `h1`. | Gør overskriftsniveauet valgbart i `FormSection`. |
| GIF-09 | `.razor.cs` ca. 68 | Hardkodning | Gyldighed `TimeSpan.FromDays(7)` står inline. | Navngiven konstant eller konfiguration. |

## Åbne punkter
* **Mulig fejl:** `OnParametersSet` nulstiller niveau og kategori, hver gang forælderen gentegner, fx efter tilbagekaldelse af en invitation. Brugerens valg går tabt. Forslag: nulstil kun, når `RequesterMembership` ændres.
* `OnInvitationCreated` kaldes inde i `try`. En `InvalidOperationException` fra forælderens genindlæsning vises som formularfejl, selv om invitationen er oprettet.
* `ex.Message` vises direkte og kan indeholde tekniske tekster.
* E-mailformatet valideres hverken i komponenten eller i `CreateInvitationAsync`.
* `MaxAllowedLayer`/`MaxAllowedCategory` i requesten bruges ikke af servicen, som selv beregner dem.
* Alle medlemmer, også læsere, ser ud til at kunne invitere. Skal bekræftes mod `Adgangsrettigheder.md`.
* Sidedokumentationen `gardens-gardenid-access.md` er ikke gennemgået.
