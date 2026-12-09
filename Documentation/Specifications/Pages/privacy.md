# Dokumentation: Privatlivspolitik

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/privacy` |
| Filer | `Components\Pages\PrivacyPage.razor` (+ `.razor.cs`) |
| Layout | `@layout MyGardenPlanner2026.Components.Layout.PublicLayout` |
| Render mode | Statisk SSR (ingen `@rendermode` på siden; `App.razor` sætter heller ingen på `<Routes />`) |
| Adgang | Offentlig (ingen `[Authorize]`) |

## Funktionalitet
Statisk, offentlig privatlivspolitik med 9 nummererede afsnit (dataansvarlig, oplysninger, retsgrundlag, deling, cookies, logning, opbevaring inkl. 30-dages gendannelsesperiode for haver, rettigheder, kontakt). Sidetitel: "Privatlivspolitik – MyGardenPlanner". Datoen "Sidst opdateret" vises via `PageHeader`.

## Primære filer
PrivacyPage.razor / PrivacyPage.razor.cs
(Ingen `.razor.css` eller `.js` til siden. `PageHeader.razor.css` og `PublicLayout.razor.css` ejes af underkomponenterne.)

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| PageHeader | Title: string (`EditorRequired`), Intro: string? (ikke brugt her), LastUpdated: string? | Næste iteration |
| PublicLayout (layout) | Ingen (arver `LayoutComponentBase`; indeholder skip-link, `PublicHeader`, `main#main-content`, `PublicFooter`) | Næste iteration |
| PublicHeader / PublicFooter (via layout) | Ikke læst | Næste iteration |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| – | – | Ingen. Siden injicerer ingen services og læser ikke databasen. |

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `PrivacyPage.LastUpdated` (`private const string`, "17. november 2026") | Intern | – |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| `mailto:privacy@mygardenplanner.dk` | href | Ingen | – |
| `#main-content` (skip-link) | href | Altid (i PublicLayout, ikke selve siden) | – |

Ingen `NavLink` eller `NavigateTo` på siden. Links i `PublicHeader`/`PublicFooter` dokumenteres sammen med dem.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | – | – | Ingen logning på siden. Ingen tilføjelser og ingen dubletter i Logging Event Ids.md. |

## XML-dokumentation
* Opdaterede medlemmer: klassen `PrivacyPage` (public partial)
* Udeladt (internal/protected/private): `LastUpdated` (private const). Begrundelse: privat, samme beslutning som for `/terms`. Ingen `[Parameter]`, events eller metoder, og dermed ingen Exceptions.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| DF-PRIV-01 | PrivacyPage.razor, `<div class="container-fluid px-3 px-md-4">` | Dublet | Bootstrap-utilities `px-3 px-md-4` (hardkodet 16/24 px) lægger sig oven på sidens padding fra `.public-main-content` (`--mgp-page-x`/`--mgp-page-y`). Giver dobbelt vandret padding og følger ikke tokenet. | Fjern `container-fluid px-3 px-md-4`, eller erstat med en fælles klasse, der bruger `--mgp-page-x`. Afklar, om `.section` alene er nok. |
| DF-PRIV-02 | PrivacyPage.razor, afsnit 7, "gemmes dog i 30 dage" | Hardkodning | Opbevaringsperioden er skrevet som tekst. Appen styres af `GardenRestore:RetentionDays` (standard 30). Ændres konfigurationen, er politikken forkert. | Injicér `IOptions<GardenRestoreOptions>` (navn skal bekræftes) og vis værdien. Alternativt dokumentér, at værdien skal holdes i sync, og tilføj en test. |
| DF-PRIV-03 | PrivacyPage.razor.cs, `LastUpdated` | Hardkodning | "17. november 2026" er hardkodet og skal rettes manuelt ved hver ændring af teksten. | Behold som konstant, men saml den med de øvrige juridiske sider (fx `LegalPageInfo`) eller tilføj en review-note. |
| DF-PRIV-04 | PrivacyPage.razor, afsnit 9, `mailto:privacy@mygardenplanner.dk` | Hardkodning | Kontaktadressen er hardkodet. Om den også står på /terms og i footer er ikke verificeret. | Samlet konstant eller konfiguration (fx `Contact:PrivacyEmail`), hvis den forekommer flere steder. |
| DF-PRIV-05 | PrivacyPage.razor, 9 × `<div class="stack-xs"><h2>…</h2><p>…</p></div>` | Manglende komponent | Gentaget afsnitsmønster. Sandsynligvis det samme på /terms (ikke læst her). | Komponent `LegalSection` (Title: string, ChildContent: RenderFragment) i Layout/ eller Domain/. Appendiks A skal udvides med den. |
| DF-PRIV-06 | App.razor, `<html lang="en">` | Hardkodning | Siden er dansk, men dokumentets sprog er "en". Brud på WCAG 3.1.1 (skærmlæsere udtaler teksten forkert). Gælder hele appen. | Sæt `lang="da"`. Bør rettes globalt, ikke kun her. |
| DF-PRIV-07 | PublicLayout.razor.css, `.sr-only` / `.sr-only-focusable` | Dublet | `.sr-only` findes allerede globalt i `02-base/accessibility.css`. Den scopede kopi dublerer reglen (uden `!important`). `.sr-only-focusable:focus` bruger hardkodet `z-index: 9999`. | Fjern `.sr-only` fra den scopede fil. Flyt `.sr-only-focusable` til accessibility.css og tilføj et z-index-token. |

## Åbne punkter
* Indholdet er ikke juridisk gennemgået. Dataansvarlig er ikke navngivet (ingen virksomhed, CVR eller adresse).
* Afsnit 4 siger "ingen tredjeparter". Mail sendes via SMTP (`Smtp:Host`), og betalingen er i dag en mock. Teksten skal revurderes, når en rigtig mailudbyder eller betaling tages i brug.
* Backup-filen ved kontosletning (R10.2) og ejerskabsoverdragelse med mail til ny ejer er ikke nævnt i politikken. Det skal afklares, om "Sidst opdateret" og teksten skal justeres.
* `PublicHeader` og `PublicFooter` er ikke læst. Deres links, render mode og designfund hører til deres egen dokumentation.
* `_Imports.razor` er ikke læst. Antagelsen om offentlig adgang bygger på manglende `[Authorize]` og E2E-PageIndex 4.1.