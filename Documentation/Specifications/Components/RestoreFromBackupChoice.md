# Dokumentation: RestoreFromBackupChoice

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `OnboardingCheckoutPage` (betalingstrinnet, `OnboardingCheckoutPage.razor` l. 124) |
| Filer | `Components\Domain\Subscriptions\RestoreFromBackupChoice.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Subscriptions` |
| Render mode | Arvet (`InteractiveServer` fra `OnboardingCheckoutPage`) |
| Adgang | Ingen egne tjek. Arves fra forælder, som leverer `UserId` og en bekræftet `Email` |

## Funktionalitet
Lader brugeren uploade en backup-fil og vælge en have, der gendannes som en del af købet. Matcher filens e-mail ikke, dokumenteres ejerskab med gendannelseskode eller engangskode.

## Primære filer
RestoreFromBackupChoice.razor / .razor.cs / .razor.css (ingen .js)

Hjælpeklasse uden egen side: `BackupImportSession.cs` (ejes af siden, så fil, bevis og haveliste overlever, at komponenten genskabes).

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| `Button` (`Components\Foundation`) | `Variant="Secondary"`, `Loading`, `OnClick`. Egen dok.: Button.md |
| `InputFile` (framework) | `accept=".json,application/json"`, `OnChange`, `disabled` |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `Session` | `BackupImportSession`, `default!`, ja. Tilstand, som ejes af siden |
| `UserId` | `string`, `default!`, ja. Den indloggede brugers id |
| `Email` | `string`, `default!`, ja. Brugerens bekræftede e-mail |
| `SelectedLayer` | `GardenAccessLevel`, ingen eksplicit default, ja. Det valgte købs niveau |
| `SelectedCategory` | `AccessCategory`, `Viewer` (enum-default), ja. Det valgte købs adgangskategori |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `OnSelectionChanged` | `EventCallback`. Ved filvalg, "Fjern filen", valg af have og "Fortryd valg" |
| `OnChangeSubscription` | `EventCallback`. Ved "Ændr abonnement" på en have, købet ikke dækker |

Ingen RenderFragments.

## Tilstande

| Tilstande | Beskrivelse |
| ---- | ---- |
| empty (ingen fil) | Kun overskrift, forklaring og filvælger |
| busy | `isBusy`: filvælger er deaktiveret, knapper får `Loading` |
| error | `errorMessage` i `status-danger` (`role="alert"`) |
| info | `infoMessage` i `status-info` (kode sendt) |
| bevis kræves | `NeedsProof`: tre radioknapper (gendannelseskode, oprindelig e-mail, indtastet e-mail) |
| kode sendt | `codeSent`: felt til engangskode |
| preview uden haver | "Backuppen indeholder ingen haver." |
| haveliste | Én radioknap pr. have med hjælpetekst |
| disabled (have) | Have er ikke kandidat eller ikke dækket af købet |
| valgt | `Session.SelectedGardenId` sat; "Fortryd valg" vises |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `IBackupImportService` | Service (kontrakt) | `PreviewAsync` |
| `IBackupEmailChallengeService` | Service (kontrakt) | `RequestCodeAsync`, `VerifyCodeAsync` |
| `BackupImportProof` | DTO | `UsingConfirmedEmail`, `UsingRecoveryCode`, `UsingEmailChallenge`, `Kind` |
| `BackupImportPreview` | DTO | `Status`, `Gardens` |
| `BackupImportGardenItem` | DTO | `GardenId`, `Name`, `Status`, `RequiredLayer`, `RequiredCategory` |
| `BackupChallengeDelivery` | Enum | `OriginalEmail`, `CurrentEmailAfterTypingOriginal` |
| `BackupChallengeRequestResult` / `...Status` | DTO | `IsSent`, `Status` |
| `BackupChallengeVerifyResult` / `...Status` | DTO | `Status`, `RemainingAttempts` |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `GardenRestoreCoverage.Covers` | Intern | `SelectedLayer`, `SelectedCategory`, `garden.RequiredLayer`, `garden.RequiredCategory`. Dækker, når lagets tal er lig med eller lavere end det krævede, og kategorien er lig med eller højere |
| `GardenAccessLevelExtensions.ToDisplayName` | Intern | `level: GardenAccessLevel` |
| `AccessCategoryExtensions.ToDisplayName` | Intern | `category: AccessCategory` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| – | Ingen links | – | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen `ILogger` i komponenten | – | mangler |
| 1248 (foreslået) | `BackupFileReadFailed` | Error | mangler (`IOException` sluges i `LoadFileAsync`) |
| 1249 (foreslået) | `BackupFileTooLarge` | Information | mangler (fil over 5 MB afvises) |
| 1181-1185 | `BackupEmailChallengeService` | Information / Warning | findes |
| 1186-1189 | `BackupImportService` | Information / Warning | findes (1189 logges ikke fra `PreviewAsync`) |

Ingen dubletter fundet. EventId 1247 står ikke i Logging Event Ids.md.

## XML-dokumentation
* Opdaterede medlemmer: `Session`, `UserId`, `SelectedCategory`, `OnSelectionChanged`, `ProofChoice`, `NeedsProof`, `HandleFileSelectedAsync`, `UseFileAsync`, `LoadFileAsync`, `ResetFileAsync`, `ChooseProof`, `SubmitRecoveryCodeAsync`, `SendOriginalCodeAsync`, `SendTypedCodeAsync`, `RequestCodeAsync`, `VerifyCodeAsync`, `PreviewAsync`, `SelectGardenAsync`, `ClearSelectionAsync`, `ClearMessages`, `ResetProofState`, `IsCandidate`, `IsCovered`, `IsSelectable`, `RequiredLabel`, `HintFor`, `RequestMessage`. `BackupImportSession`: `FileName`, `File`, `Preview`, `SelectedGardenId`, `SelectedGarden`, `ClearSelection`, `Reset`.
* Udeladt (internal/protected/private): felter, konstanter og injicerede services. Der er ikke bedt om dem.

## Designfund

`RestoreFromBackupChoice.razor.css` bruger kun tokens. Ingen fund dér.

| ID | Fil / linje | Kategori | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `.razor` l. 24-27 og 32-35 | Manglende komponent | Statusmarkup skrevet inline to gange. | Ny fælles statuskomponent til interaktive sider. `StatusMessage` kan ikke bruges: den kræver statisk SSR (`HttpContext`), har kun `Message` og altid scope `status-page`. |
| D2 | `.razor` l. 17, 121, 129 | Manglende komponent / Afvigelse App. A | Rå `<button class="btn btn-link">`. `link` er ikke en variant, og `.btn-link` har ingen MGP-override (Bootstraps linkfarve). | `<Button Variant="Button.ButtonVariant.Ghost" Size="Button.ButtonSize.Small">`. |
| D3 | `.razor` l. 17, 121, 129 (`p-0 ms-1`) | Hardkodning | Spacing via Bootstrap-utilities uden MGP-token. | Scoped klasse med `var(--mgp-space-2xs)`. |
| D4 | `.razor` l. 43-60 og 109-115 | Manglende brug af klasse | Bootstraps `.form-check` med standardfarver. | `.check-row` (forms.css). |
| D5 | `.razor` l. 15, 73, 83, 101, 116 (`form-text`) | Dublet | Bootstraps hjælpetekst i stedet for MGP-klassen. | `.help` (forms.css). |
| D6 | `.razor` l. 4 (`class="h5"`) | Hardkodning | Bootstrap-typografi uden token. | Scoped klasse med `var(--font-size-md)`. |
| D7 | `.razor` l. 11 | Afvigelse App. A | Rå `InputFile` i stedet for `UploadZone` (ikke i Komponent-Index). Ingen synlig indlæsningsindikator. | `UploadZone`, eller mindst `InlineLoading`/spinner ved `isBusy`. |
| D8 | `.razor` l. 64-66, 79-81, 89-91 | Afvigelse App. A | Felterne er ikke koblet til fejlteksten (`aria-describedby`, `.field-error`). `FormField` bruges ikke. | `FormField`, eller tilføj kobling og `.field-error`. |
| D9 | `.razor` l. 43-60 og 104-124 | Afvigelse (tilgængelighed) | Radiogrupperne har ingen egen gruppeetiket. | Indre `fieldset`/`legend` eller `role="radiogroup"` med `aria-labelledby`. |

## Åbne punkter
Fund ud fra kodelæsning. Ikke afprøvet i browser.

* "Fjern filen" og bevis-radioknapperne deaktiveres ikke ved `isBusy` (`Button` med `Loading` gør). Fjernes filen, mens `PreviewAsync` kører, kan havelisten blive vist for en fjernet fil. Sker det under `VerifyCodeAsync`, kan `Session.File!` være `null` (`ArgumentNullException`).
* Filvælgeren nulstilles ikke ved "Fjern filen". Samme fil kan derfor formentlig ikke vælges igen. Forslag: `@key` på `InputFile`, som skiftes ved nulstilling.
* `proofChoice` og `codeSent` går tabt, når komponenten genskabes.
* Der er ingen "Send ny kode". Et klik på den allerede valgte radioknap udløser intet.
* Uventede exceptions fra services fanges ikke, og der sendes ingen `CancellationToken`.
* Uden for scope: `BackupImportService.PreviewAsync` logger ikke en afvist gendannelseskode (sikkerhedsrelevant).
* Uden for scope: `ConsumeVerifiedAsync` beskrives som kaldt af importen, men `ImportGardenAsync` kalder den ikke. Ikke afklaret, om det er tilsigtet.