# Dokumentation: PublicFooter

| Felt | Værdi |
| ---- | ---- |
| Bruges af | PublicLayout |
| Filer | `Components\Layout\PublicFooter.razor`, `Components\Layout\PublicFooter.razor.css` |
| Namespace | `MyGardenPlanner2026.Components.Layout` |
| Render mode | Arvet (ingen egen `@rendermode`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Offentlig sidefod med produkttekst og copyright-år, navigationslinks, abonnementslinks samt statisk driftstatus og version.
Året hentes fra `DateTime.UtcNow.Year`.

## Primære filer
`PublicFooter.razor` / `PublicFooter.razor.css`

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Kun HTML og Bootstrap-klasser |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| Ingen | – |

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Ingen | – |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| default | Eneste tilstand. Driftstatus er fast tekst og afspejler ikke systemets faktiske tilstand. |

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
| `/` | href | Altid | – |
| `/pricing` | href | Altid | – |
| `/about` | href | Altid | – |
| `/terms` | href | Altid | – |
| `/privacy` | href | Altid | – |
| `/pricing#free` | href | Altid | Fragment: `free` |
| `/pricing#pro` | href | Altid | Fragment: `pro` |
| `/pricing#faq` | href | Altid | Fragment: `faq` |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen (ingen code-behind eller handlinger) | – | – |

## XML-dokumentation
* Opdaterede medlemmer: Ingen (komponenten har ingen code-behind).
* Udeladt (internal/protected/private): Ingen.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| PF-01 | PublicFooter.razor, linje 9, 12, 60, 62 | Hardkodning | Bootstraps `text-muted` giver Bootstraps dæmpede farve, ikke `--mgp-text-muted` som angivet i Appendiks A. | Erstat med en global utility, fx `.text-mgp-muted { color: var(--mgp-text-muted); }`, eller en scoped klasse. |
| PF-02 | PublicFooter.razor, linje 59 | Hardkodning | `bg-success` giver Bootstraps grønne farve uden for MGP-paletten. | Brug `--mgp-primary`, se PF-03. |
| PF-03 | PublicFooter.razor, linje 59; PublicFooter.razor.css, linje 29-33 | Dublet | `.status-indicator-dot` (8px) svarer til den globale `.status-dot` i feedback.css. | `<span class="status-success"><span class="status-dot mt-0"></span></span>` og slet den lokale klasse. Prikken bliver 0.75rem. |
| PF-04 | PublicFooter.razor.css, linje 13-15 | Dublet | `.footer-section-title` sætter `--mgp-text`, som reset.css allerede sætter på `h3`. | Slet reglen og klassen i markup. |
| PF-05 | PublicFooter.razor.css, linje 10 | Hardkodning | `letter-spacing: 0.05em` uden token. | Indfør fx `--mgp-letter-spacing-caps` i typography.css. |
| PF-06 | PublicFooter.razor.css, linje 20 | Hardkodning | `min-height: 24px` uden token. 24px svarer til minimum i WCAG 2.2 AA (2.5.8), men projektets `--mgp-touch-target-min` er 44px. | Brug `var(--mgp-touch-target-min)`, eller indfør et token til tekstlinks, hvis 24px er et bevidst valg. |
| PF-07 | PublicFooter.razor, linje 44, 47 | Hardkodning | Abonnementsnavne og ankre er faste. Appendiks A angiver, at abonnementsniveauer hentes fra databasen. | Behold som bevidst valg, eller generér links ud fra aktive abonnementer. |
| PF-08 | PublicFooter.razor, linje 60, 63 | Hardkodning | "Driftstatus: Normal" og "Version 1.0.0" er fast tekst. | Hent version fra assembly-information. Fjern driftstatus, indtil der findes en reel statuskilde. |
| PF-09 | PublicFooter.razor, linje 17-64; print.css | Hardkodning | Afvigelse fra Appendiks A (print: simpel tekst). print.css har ingen regler for sidefoden, så navigation og status udskrives også. | Tilføj den eksisterende klasse `screen-only` på kolonne 2-4. |

## Åbne punkter
* `PricingPage.razor` har ingen `id="free"`, `id="pro"` eller `id="faq"` i egen markup og ingen FAQ-sektion. Børnekomponenterne (`PricingMatrixTable`, `GardenVolumeDiscountTable`, `SubscriptionAddOnCard`, `PricingCalculator`) er ikke kontrolleret. Findes id'erne ikke dér, lander de tre links på `/pricing` uden at hoppe til et afsnit. Rettelsen ligger uden for scope.