# Dokumentation: InvitationStatusCard

| Felt | Værdi |
| ---- | ---- |
| Bruges af | GardenInvitationList (siden `/gardens/{GardenId}/access`) |
| Filer | Components\Domain\Gardens\InvitationStatusCard.razor, InvitationStatusCard.razor.cs |
| Namespace | MyGardenPlanner2026.Components.Domain.Gardens |
| Render mode | Arvet |
| Adgang | Arves fra forælder. Komponenten har ingen egne adgangstjek; `AllowRevoke` styres af forælderen. |

## Funktionalitet
Viser én haveinvitation med e-mail, niveau, rolle, udløbsdato og statusbadge.
Afventende invitationer kan tilbagekaldes, når `AllowRevoke` er `true`.

## Primære filer
InvitationStatusCard.razor / .razor.cs

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| InvitationStatusCard | Ingen (rå Bootstrap-markup) |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Invitation | `GardenInvitationDto`, default `default!`, `EditorRequired`. Invitationen, der vises. |
| AllowRevoke | `bool`, default `false`. Forælderen tillader tilbagekaldelse. Knappen vises kun, hvis invitationen også afventer. |
| OnRevoke | `EventCallback<Guid>`, default tom. Modtager invitationens `Id`. |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| OnRevoke | `EventCallback<Guid>`. Udløses ved klik på "Tilbagekald invitation". `GardenInvitationList` åbner derefter `ConfirmDialog`. |

Ingen `RenderFragment`.

## Tilstande

| Tilstande | Badge-tekst | CSS-klasse | Tilbagekald-knap |
| ---- | ---- | ---- | ---- |
| Tilbagekaldt (`IsRevoked`) | Tilbagekaldt | `badge-danger-soft` | Nej |
| Accepteret (`IsAccepted`, ikke tilbagekaldt) | Accepteret | `badge-primary` | Nej |
| Udløbet (`ExpiresUtc` passeret) | Udløbet | `badge-archived` | Nej |
| Afventende | Afventer | `badge-accent` | Kun hvis `AllowRevoke` |

Rækkefølgen i tabellen er prioriteten. Ingen loading-, empty-, error- eller disabled-tilstand.

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| GardenInvitationDto | DTO | Id, Email, TargetLayer, TargetCategory, ExpiresUtc, IsAccepted, IsRevoked |

Komponenten injicerer ingen services.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| GardenAccessLevelExtensions.ToDisplayName | Ekstern | level: GardenAccessLevel |
| AccessCategoryExtensions.ToDisplayName | Ekstern | category: AccessCategory |
| DanishCulture (`da-DK`) | Intern | - |
| RoleLabel | Intern | - |
| IsPending | Intern | - |
| CanRevoke | Intern | - |
| StatusLabel | Intern | - |
| StatusBadgeClass | Intern | - |
| HandleRevokeAsync | Intern | - |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | - | - | - |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| - | Ingen logging i komponenten | - | Ikke nødvendig: komponenten videresender kun et event |

`InvitationRevoked` (1104) findes i `OnboardingService.cs` ifølge Logging Event Ids.md.

## XML-dokumentation
* Opdaterede medlemmer: `Invitation`, `OnRevoke`, `StatusLabel`, `StatusBadgeClass`, `HandleRevokeAsync`
* Uændrede (har allerede XML-doc): klassen, `AllowRevoke`
* Udeladt (private, ikke ønsket): `DanishCulture`, `RoleLabel`, `IsPending`, `CanRevoke`

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| ISC-01 | InvitationStatusCard.razor, knappen (linje 15-19) | Manglende komponent | Rå `<button class="btn btn-danger btn-sm">`, selv om `Button` findes. | Brug `Components\Foundation\Button.razor`. Bevar `aria-label`. |
| ISC-02 | InvitationStatusCard.razor:9 | Manglende komponent | Rå `<span class="badge-role">`. Appendiks A lader `RoleBadge` dække invitationsstatusser. | Brug `RoleBadge` eller `Badge`. Kontrollér først, at variants dækker de fire statusser. |
| ISC-03 | InvitationStatusCard.razor:3-10 | Manglende komponent | Kortet bygges med rå `.card`-markup, selv om `Card` findes. | Brug `Components\Foundation\Card.razor`, hvis den understøtter variant `entity`. |
| ISC-04 | InvitationStatusCard.razor:3 | Hardkodning | `data-density="default"` overskriver en density sat af en forælder. | Fjern attributten. |
| ISC-05 | InvitationStatusCard.razor:6 | Dublet | Kortets titel låner `compact-row-title`, som hører til `CompactEntityRow`. | Indfør en fælles korttitel-klasse, fx `.card-title` med samme tokens. |
| ISC-06 | InvitationStatusCard.razor:4; cards.css `.card-header` | Dublet | Bootstraps `.card-header` giver også padding, baggrund og bundkant oven i kortets egen padding. Udledt af CSS, ikke set i browser. | Nulstil `padding`, `background` og `border` i `.card-header`, eller brug en anden klasse. |
| ISC-07 | InvitationStatusCard.razor:14; cards.css `.card-actions` | Dublet | Afstanden over knappen kommer fra både `.card-entity` `gap` og `.card-actions` `margin-top` (begge `--mgp-space-sm`). | `.card-entity .card-actions { margin-top: 0; }` |
| ISC-08 | cards.css `.badge-role.badge-accent` | Hardkodning | `#FFF3E0` og `#E65100` bruges til "Afventer" uden token. | Brug `--mgp-warning-bg` og et nyt tekst-token afledt af `--mgp-accent`. Kontrollér kontrast. |
| ISC-09 | cards.css `.badge-role` | Hardkodning | `padding: 0.2em 0.65em` uden token. | Indfør et badge-padding-token. |
| ISC-10 | InvitationStatusCard.razor.cs:39 | Dublet | Afvigelse fra Appendiks A: "Udløbet" bruger `badge-archived`; ordbogen angiver `danger-soft` for udløbet. | Brug `badge-danger-soft`, eller ret Appendiks A. |
| ISC-11 | InvitationStatusCard.razor:4-10 | Dublet | Afvigelse fra Appendiks A (mobil "stackes"): headeren forbliver vandret, og en lang e-mail kan presse badgen. Der findes ingen CSS for `.invitation-status-card`. | Tilføj InvitationStatusCard.razor.css: stak headeren under 640px og brug `overflow-wrap: anywhere` på e-mailen. |
| ISC-12 | InvitationStatusCard.razor:3 | Dublet | Afvigelse fra Appendiks A (print): kortet skal skjules ved eksterne print, men kun knappen skjules. | Tilføj `screen-only` ved ekstern udskrift. |

*Kategorien "Dublet" bruges også for afvigelser fra Appendiks A, da skabelonen kun har tre kategorier.*

## Åbne punkter
* Udløbsdatoen bruger `ToLocalTime()`. Ved server-rendering er det serverens tidszone, ikke brugerens.
* Pending-logikken findes både i `InvitationStatusCard.IsPending` og `GardenInvitationList.Pending`. Overvej én fælles regel.
* En invitation med både `IsAccepted` og `IsRevoked` vises under "Accepteret", men med badgen "Tilbagekaldt". Det er ikke verificeret, om kombinationen kan opstå.
* Testhul: ingen bUnit-test for status "Tilbagekaldt" eller for `AllowRevoke = false`.
* `ToDisplayName`-hjælperne mangler XML-doc. Afklar, hvilken komponent der dokumenterer dem.
