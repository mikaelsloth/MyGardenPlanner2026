# Dokumentation: RestoreGardenChoice

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `OnboardingCheckoutPage` (`/onboarding/checkout`) |
| Filer | `Components\Domain\Subscriptions\RestoreGardenChoice.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Subscriptions` |
| Render mode | Arvet (`InteractiveServer` fra `OnboardingCheckoutPage`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Radiovalg mellem "Opret en ny have" og gendannelse af en gemt have (R10.1e).
Haver, som det valgte køb ikke dækker, er deaktiveret og viser kravet samt knappen "Ændr abonnement".

## Primære filer
RestoreGardenChoice.razor / .razor.cs / .razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| – | Ingen. Komponenten bruger kun rå HTML med Bootstrap-klasser. |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse |
| ---- | ---- |
| `Gardens` | `IReadOnlyList<RestorableGardenDto>`, `default!`, `EditorRequired`. Gemte haver, der vises som valg. |
| `SelectedLayer` | `GardenAccessLevel`, ingen eksplicit default, `EditorRequired`. Det valgte købs lag. |
| `SelectedCategory` | `AccessCategory`, `Viewer`, `EditorRequired`. Det valgte købs adgangskategori. |
| `SelectedPendingRestoreId` | `Guid?`, `null`. Den valgte gendannelse. `null` = ingen gemt have valgt. |
| `SelectedPendingRestoreIdChanged` | `EventCallback<Guid?>`. Se Events. |
| `OnChangeSubscription` | `EventCallback`. Se Events. |
| `OtherChoiceActive` | `bool`, `false`. `true` = en anden gendannelseskilde er valgt, så "Opret en ny have" ikke markeres. |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| `SelectedPendingRestoreIdChanged` | `EventCallback<Guid?>`. Udløses ved valg af radioknap. `null` for "Opret en ny have", ellers havens `PendingRestoreId`. |
| `OnChangeSubscription` | `EventCallback`. Udløses ved klik på "Ændr abonnement" (vises kun for haver, der ikke er dækket). |

## Tilstande

| Tilstand | Beskrivelse |
| ---- | ---- |
| default | "Opret en ny have" er markeret, når `SelectedPendingRestoreId` er `null` og `OtherChoiceActive` er `false`. |
| selected | Haven med matchende `PendingRestoreId` er markeret. |
| disabled | Havens radioknap er deaktiveret, når `GardenRestoreCoverage.Covers` giver `false`. |
| anden kilde aktiv | "Opret en ny have" er ikke markeret. |
| empty | Ingen særskilt visning. Overskrift, introtekst og "Opret en ny have" vises stadig. |
| loading / error | Ingen. Håndteres af forælderen. |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `RestorableGardenDto` | DTO | `PendingRestoreId`, `Name`, `ExpiresUtc`, `Layer`, `Category` |
| `GardenRestoreCoverage` | Kontrakt (statisk regel) | `Covers` |
| `GardenAccessLevel` | Enum | Sammenlignes i `Covers`. Lavere værdi = højere niveau. |
| `AccessCategory` | Enum | Sammenlignes i `Covers`. Højere værdi = flere rettigheder. |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `IsCovered` | Intern (private) | `garden: RestorableGardenDto` |
| `SelectAsync` | Intern (private) | `pendingRestoreId: Guid?` |
| `ExpiryLabel` | Intern (private static) | `garden: RestorableGardenDto` |
| `RequiredLabel` | Intern (private static) | `garden: RestorableGardenDto` |
| `GardenAccessLevelExtensions.ToDisplayName` | Intern (Core) | `level: GardenAccessLevel` |
| `AccessCategoryExtensions.ToDisplayName` | Intern (Core) | `category: AccessCategory` |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| – | Ingen. "Ændr abonnement" er en knap med callback. | – | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen. Ren præsentationskomponent uden I/O eller fejlhåndtering. | – | Ikke relevant |

## XML-dokumentation
* Opdaterede medlemmer: `Gardens`, `SelectedCategory`, `SelectedPendingRestoreId`, `SelectedPendingRestoreIdChanged`, `IsCovered`, `SelectAsync`, `ExpiryLabel`, `RequiredLabel`.
* Udeladt (internal/protected/private): Ingen.
* Uændret (allerede dokumenteret): klassen, `SelectedLayer`, `OnChangeSubscription`, `OtherChoiceActive`.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `RestoreGardenChoice.razor` l. 34 (`btn btn-link`) | Hardkodning | `btn-link` har ingen MGP-override i `bootstrap-overrides.css`, så Bootstraps standard linkfarve bruges i stedet for paletten. | Brug `btn-ghost` (helst via `<Button Variant="Ghost" Size="Small">`). |
| D2 | `RestoreGardenChoice.razor` l. 34 (`p-0 ms-1`) | Hardkodning | Bootstrap-spacing i stedet for `--mgp-space-*`. `p-0` fjerner den vandrette luft, mens `.btn` stadig har `min-height` 44px inde i hjælpeteksten. | Fjern `p-0 ms-1`. Placér knappen efter `<p>` og styr afstanden med `--mgp-space-2xs` i `.razor.css`. |
| D3 | `RestoreGardenChoice.razor` l. 10-12 og 23-27 (`form-check-input`) | Hardkodning | Markeret radioknap får Bootstraps standardfarve. Ingen af de MGP-stylesheets, der er gennemgået, overstyrer den. | Global regel i `bootstrap-overrides.css`: `.form-check-input:checked` med `--mgp-primary`. |
| D4 | `RestoreGardenChoice.razor` l. 9-14 og 22-28 (`form-check`) | Hardkodning (afvigelse fra Appendiks A: touch target) | Radiorækkerne har ingen `min-height`, så de er lavere end 44px. | `min-height: var(--mgp-touch-target-min)` på rækken/labelen. Klassen `.check-row` (`forms.css`) kan genbruges. |
| D5 | `RestoreGardenChoice.razor` l. 29 (`form-text`) | Dublet | Bootstraps `form-text` giver egen dæmpet farve og størrelse, selvom `.meta` findes globalt med MGP-tokens. | Erstat `form-text` med `meta`. |
| D6 | `RestoreGardenChoice.razor` l. 4 (`legend class="h5"`) | Hardkodning | Bootstraps `h5` styrer størrelse og vægt. MGP's typografi dækker kun h1-h3. | Stil legenden i `.razor.css` med `--font-size-md` og `--font-weight-heavy`. |
| D7 | `RestoreGardenChoice.razor` l. 31-35 | Manglende komponent | Forklaringen til et deaktiveret valg er håndbygget, selvom `PermissionHint` findes til netop det formål. Det er ikke verificeret, at dens parametre understøtter `id`. | Brug `PermissionHint`, eller behold markup bevidst. |
| D8 | `RestoreGardenChoice.razor` l. 34 | Manglende komponent | Knappen er rå `<button>` i stedet for `Button`. | `<Button Variant="Ghost" Size="Small" OnClick="OnChangeSubscription">`. |
| D9 | `RestoreGardenChoice.razor` l. 34 | Hardkodning (afvigelse fra Appendiks A: accessibility) | Ved flere udækkede haver står der flere identiske "Ændr abonnement"-knapper uden angivelse af haven. | Tilføj `aria-describedby="@inputId-label"` og giv labelen det id, eller vis én fælles knap. |

## Åbne punkter
* Forælderens kode (`OnboardingCheckoutPage.razor` / `.razor.cs`) er ikke gennemgået til denne dokumentation. Følgende er derfor ikke verificeret:
  * Om komponenten skjules, når `Gardens` er tom. Ellers er teksten "Du har gemte haver" forkert.
  * Om `SelectedPendingRestoreId` nulstilles, når et nyt abonnement ikke længere dækker den valgte have. Komponenten gør det ikke selv.
* `ExpiryLabel` viser kun dato. `ExpiresUtc` har også et klokkeslæt, så fristen kan udløbe tidligere på dagen, end brugeren forventer.
* `name="restore-garden-choice"` og id'et `restore-garden-none` er faste. To instanser på samme side vil kollidere.
