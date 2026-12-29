# Dokumentation: ConfirmDialog

| Felt | Værdi |
| ---- | ---- |
| Bruges af | GardenInvitationList (`/gardens/{GardenId}/access`) |
| Filer | `Components/Interaction/ConfirmDialog.razor` |
| Namespace | `MyGardenPlanner2026.Components.Interaction` |
| Render mode | Arvet (ingen egen `@rendermode`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Modal bekræftelsesdialog til destruktive eller kritiske handlinger. Har fokus-trap, starter fokus på Annullér og lukkes (via `OnCancel`) med Annullér, Escape eller klik på baggrunden.

Komponenten ændrer ikke selv `IsOpen`. Forælderen lukker dialogen i `OnConfirm`/`OnCancel`.

## Primære filer
`ConfirmDialog.razor` / `ConfirmDialog.razor.cs`

Styling ligger globalt i `wwwroot/03-components/dialogs-drawers.css`.

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Rå `<button>`-elementer (se D1) |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Parameter | `IsOpen`: `bool`, `false`, **EditorRequired**. Om dialogen vises. |
| Parameter | `Title`: `string`, **EditorRequired**. Overskrift og dialogens tilgængelige navn. |
| Parameter | `Message`: `string`, **EditorRequired**. Brødtekst. |
| Parameter | `ImpactNote`: `string?`, `null`. Fremhævet konsekvenstekst. Skjules, hvis tom eller kun mellemrum. |
| Parameter | `ConfirmLabel`: `string`, `"Bekræft"`. Tekst på bekræftknappen. |
| Parameter | `CancelLabel`: `string`, `"Annullér"`. Tekst på annullerknappen. |
| Parameter | `IsDangerous`: `bool`, `true`. Giver `btn-danger` (ellers `btn-primary`) og `data-autofocus` på Annullér. |
| Parameter | `IsSubmitting`: `bool`, `false`. Deaktiverer begge knapper, viser spinner og blokerer luk. |
| Parameter | `CloseOnBackdropClick`: `bool`, `true`. Klik på baggrunden udløser `OnCancel`. |
| CascadingParameter | Ingen |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnConfirm`: `EventCallback`. Klik på bekræft, når `IsSubmitting` er `false`. |
| Event | `OnCancel`: `EventCallback`. Annullér, Escape eller baggrundsklik (hvis `CloseOnBackdropClick`), når `IsSubmitting` er `false`. |
| RenderFragment | Ingen |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| Lukket | `IsOpen = false`. Intet renderes. |
| Åben | Backdrop og dialog vises. Fokus-trap aktiveres efter render. |
| Submitting | `IsSubmitting = true`. Knapper deaktiveret, spinner på bekræft, Escape og baggrundsklik ignoreres. |
| Med konsekvenstekst | `ImpactNote` udfyldt. |
| Error | Ingen egen fejltilstand. Forælderen viser fejl. |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IFocusTrapService` | Service (injected) | `ActivateAsync` (via `FocusTrapScope`) |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `FocusTrapScope` | Intern | ctor `(focusTrapService: IFocusTrapService)`, `SyncAsync(shouldBeActive: bool, container: ElementReference)`, `DisposeAsync()` |
| `FocusTrapService` | Intern | `ActivateAsync(container: ElementReference)` |
| `wwwroot/js/focus-trap.js` | Intern (JS-modul) | `activate(container)`, `deactivate(id)` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | | | |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| Ingen | Komponenten logger ikke og har ingen egne fejlgrene. | | |

## XML-dokumentation
* Opdaterede medlemmer: `IsOpen`, `Title`, `Message`, `ImpactNote`, `ConfirmLabel`, `CancelLabel`, `IsDangerous`, `IsSubmitting`, `CloseOnBackdropClick`, `OnConfirm`, `OnCancel`, `HandleConfirmAsync`, `HandleCancelAsync`, `HandleBackdropClickAsync`, `OnAfterRenderAsync`, `DisposeAsync`, `HandleKeyDownAsync`
* Uændret: klassens `<summary>`
* Udeladt (internal/protected/private): `titleId`, `dialogElement`, `focusTrapScope`, `FocusTrap`, `FocusTrapService`

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | ConfirmDialog.razor, l. 19-29 | Manglende komponent | Rå `<button>` med manuel variant, disabled og spinner. `aria-busy` mangler under submit. | Brug `Button` (`Secondary`, `Danger`/`Primary`, `Disabled`, `Loading`). `data-autofocus` kan sendes som ekstra attribut. |
| D2 | dialogs-drawers.css, l. 9 | Hardkodning | `rgba(0, 0, 0, 0.4)`. `.drawer-backdrop` bruger en anden farve, `rgba(36, 49, 40, 0.4)`. | Fælles token `--mgp-backdrop`. |
| D3 | dialogs-drawers.css, l. 12 | Hardkodning | `z-index: 1060` (samme værdi i `.filter-drawer`). | Token `--mgp-z-dialog`. |
| D4 | dialogs-drawers.css, l. 21 | Hardkodning | `max-width: 480px`. | Token `--mgp-dialog-max-width`. |
| D5 | dialogs-drawers.css, l. 43 | Hardkodning | `line-height: 1.5` uden token. | `var(--mgp-line-height-base)` (værdien bliver 1.55). |
| D6 | dialogs-drawers.css, l. 49 | Hardkodning | `border-left: 3px` uden token. | Token for accentkant, fx `--mgp-border-accent-width`. |
| D7 | dialogs-drawers.css, l. 145 | Dublet | `justify-content: center` findes allerede i `.btn` (bootstrap-overrides.css). | Fjern linjen. |
| D8 | print.css, skjul-listen (ca. l. 23-47) | Afvigelse (Appendiks A: Print) | `.confirm-dialog-backdrop` skjules ikke ved print. Kun knapperne skjules. | Tilføj `.confirm-dialog-backdrop` til listen. |
| D9 | dialogs-drawers.css, l. 15-25 | Afvigelse (mobil) | Ingen `max-height`/scroll. Lang tekst kan gå uden for skærmen. | `max-height: calc(100dvh - 2 * var(--mgp-space-md)); overflow-y: auto;` |
| D10 | ConfirmDialog.razor, l. 6-11 | Afvigelse (accessibility) | `Message` og `ImpactNote` er ikke koblet til dialogen. | `aria-describedby` på brødteksten. Overvej `role="alertdialog"` ved `IsDangerous`. |
| D11 | ConfirmDialog.razor, l. 7 | Afvigelse (accessibility) | Escape virker kun, når fokus er i dialogen. Med `CloseOnBackdropClick = false` kan et baggrundsklik flytte fokus ud, indtil der trykkes Tab. | Bevar fokus i dialogen ved baggrundsklik. |
| D12 | ConfirmDialog.razor, l. 20 | Dublet | `data-autofocus` har ingen praktisk effekt: Annullér er i forvejen første fokuserbare element. | Fjern, eller behold som eksplicit hensigt. |
| D13 | ConfirmDialog (hele komponenten) | Manglende komponent | Varianten `strong-confirmation` (navnematch) fra Appendiks A findes ikke. | Tilføj, når der er et konkret behov. |

## Åbne punkter
* Fejler aktiveringen af fokus-trap'et, forsøger `FocusTrapScope` først igen, når dialogen har været lukket og åbnet.
* `GardenInvitationList` lukker dialogen, før `OnRevoke` kaldes. `IsSubmitting` bruges derfor ikke.
* Ved tilbagekaldelse forsvinder udløserknappen formentlig. Fokus kan så ikke returneres til den (bør verificeres i browser).
* `Logging Event Ids.md` i konteksten slutter ved 1249. Næste ledige er oplyst som 1253; ConfirmDialog bruger ingen.
* Kategorien "Afvigelse" er tilføjet, da skabelonens tre kategorier ikke dækker afvigelser fra Appendiks A.
