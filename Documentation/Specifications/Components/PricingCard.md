# Dokumentation: PricingCard

| Felt | Værdi |
| ---- | ---- |
| Bruges af | `/` (`Components\Pages\LandingPage.razor`, linje 54) |
| Filer | `Components\Domain\Subscriptions\PricingCard.razor` |
| Namespace | `MyGardenPlanner2026.Components.Domain.Subscriptions` |
| Render mode | Arvet (`InteractiveServer` fra `LandingPage`) |
| Adgang | Arves fra forælder |

## Funktionalitet
Viser ét abonnementsniveau med navn, beskrivelse, pris, betalingsperiode, inkluderede funktioner og en valgknap.
Fremhævede niveauer får accentkant, badgen "Mest populær" og primær knap. Klik sender niveauets `Id` til forælderen.

## Primære filer
PricingCard.razor / PricingCard.razor.cs / PricingCard.razor.css

## Komponenter

| Komponenter | Børnekomponenter, som komponenten bruger |
| ---- | ---- |
| Ingen | Komponenten bruger kun rå HTML og CSS-klasser |

## Parametre

| Parametre | Navn, type, default, `EditorRequired`, beskrivelse (inkl. `[CascadingParameter]`) |
| ---- | ---- |
| `Tier` | `SubscriptionTierDto`, default `default!`, `EditorRequired`. Abonnementsniveauet, der vises. |
| `OnSelectPlan` | `EventCallback<Guid>`, ingen delegate som default, ikke påkrævet. Modtager `Tier.Id` ved valg. |

Ingen `[CascadingParameter]`.

## Events og RenderFragments

| Events og RenderFragments | Navn, type, hvornår den udløses/vises |
| ---- | ---- |
| Event | `OnSelectPlan`, `EventCallback<Guid>`. Udløses ved klik på "Vælg {Tier.Name}". |
| RenderFragments | Ingen |

## Tilstande

| Tilstande | fx loading, empty, error, disabled |
| ---- | ---- |
| Standard | `Tier.IsFeatured == false`: sekundær knap, ingen badge. |
| Fremhævet | `Tier.IsFeatured == true`: `.pricing-card-featured`, badge og primær knap. |
| Uden funktioner | Tom `IncludedFeatures`: listen udelades. |
| Loading, error, disabled | Ingen. Loading håndteres af forælderen. |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| `SubscriptionTierDto` | DTO | `Id`, `Name`, `Description`, `Price`, `BillingCycle`, `IsFeatured`, `IncludedFeatures` |
| `BillingCycle` | Kontrakt (enum) | `Annual`, `Monthly`, `Perpetual` |

Ingen services injiceres.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `FormattedPrice` (property) | Intern | Ingen. `Tier.Price` i format `C2`, kultur `da-DK`. |
| `PriceSuffix` (property) | Intern | Ingen. "/år", "/md.", "(engangsbeløb)", ellers tom. |
| `HandleSelectAsync` (metode) | Intern | Ingen |

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | – | Navigation sker i forælderens handler for `OnSelectPlan` | – |

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen | – | Ikke relevant: ren visningskomponent uden egen fejlhåndtering |

## XML-dokumentation
* Opdaterede medlemmer: `PricingCard` (klasse), `Tier`, `OnSelectPlan`, `PriceSuffix`, `HandleSelectAsync`
* Udeladt (internal/protected/private): `DanishCulture` og `FormattedPrice` (private, ikke ønsket dokumenteret)

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `PricingCard.razor` l. 3 | Manglende komponent | Kortet bygges med `div.card`, selvom `Card` findes. | Brug `Card`, hvis dens API dækker klasser og attributter. |
| D2 | `PricingCard.razor` l. 8 | Manglende komponent | Badgen bygges med `span.badge-role`, selvom `Badge` findes. | Brug `Badge` i primær variant. |
| D3 | `PricingCard.razor` l. 37-42 | Manglende komponent | Knappen er rå `button`, selvom `Button` findes. | Brug `Button` med variant `primary`/`secondary`. |
| D4 | `PricingCard.razor` l. 4 | Hardkodning | `data-density="default"` overskriver forælderens density. | Fjern attributten. |
| D5 | `PricingCard.razor.css` l. 11 | Hardkodning | `0 0 0 3px rgba(184, 107, 75, 0.18)` er terracotta og bredde uden token. | Nyt token `--mgp-accent-ring` i `colors.css`. |
| D6 | `PricingCard.razor.css` l. 49-54 | Dublet | `display: grid` og `gap` findes i `.stack-xs`. `padding: 0` dækkes af `.list-unstyled`. | Tilføj `stack-xs` og behold kun `margin: 0`. |
| D7 | `PricingCard.razor.css` l. 66 | Hardkodning | `margin-top: 0.15rem` uden token. | Justér med `line-height` eller et token. |
| D8 | `PricingCard.razor` l. 26 | Afvigelse (projektkonvention) | `@foreach` mangler `@key`. | `<li @key="feature" ...>`, hvis funktionsteksterne altid er unikke pr. niveau. |
| D9 | `PricingCard.razor` / `.razor.cs` | Afvigelse (Appendiks A) | Varianten `compact` findes ikke. | Tilføj varianten, eller fjern den fra Appendiks A. |
| D10 | `PricingCard.razor` / `.razor.cs` | Afvigelse (Appendiks A) | State `active-plan` findes ikke. Brugeren kan vælge sin nuværende plan. | Parameter, fx `IsActivePlan`, med badge og deaktiveret knap. |
| D11 | `PricingCard.razor.css` | Afvigelse (Appendiks A) | State `hover` findes ikke. | Afklar, om kortet skal have hover, når kun knappen er klikbar. Ellers ret Appendiks A. |

## Åbne punkter
* API'et for `Card`, `Badge` og `Button` er ikke kontrolleret mod koden (D1-D3).
* "Priser er ekskl. moms" står fast i markup. Priser til private forbrugere skal som udgangspunkt vises inkl. moms. Bør afklares juridisk.
* Valutaen er låst til DKK via `da-DK`. `SubscriptionTierDto` har intet valutafelt.
* Appendiks A angiver knapteksten "Vælg abonnement". Koden viser "Vælg {navn}", som giver unikke knapnavne. Appendiks A bør rettes.
