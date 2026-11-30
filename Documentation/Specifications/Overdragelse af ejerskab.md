# Overdragelse af ejerskab (R10.8)

Status: specifikation, ikke implementeret. Erstatter den nuværende direkte overdragelse (R10.1a), hvor modtageren straks hæves til Administrator uden accept og betaling.

Relaterede dokumenter: `HavePlanner2026 - Adgang og abonnement.md`, `Prismatrix.md`, `Adgangsrettigheder.md`, E2E-PageIndex afsnit 4.3 (DeletePersonalData) og 4.5 (onboarding).

Punkter markeret **Antagelse** eller **Å** (åbent punkt) er ikke besluttet og samles i afsnit 14.

---

## 1. Formål og afgrænsning

Overdragelse af ejerskab af en have sker ved en anmodning, som modtageren selv skal acceptere. Hvis modtagerens nuværende adgang ikke dækker det, en ejer kræver, betaler modtageren forskellen ved accept.

Overdragelse kan ske på to måder:

1. **Ved kontosletning.** Den afgående ejer er eneste ejer af en have med andre medlemmer og skal vælge, hvad der sker med haven.
2. **Som selvstændig handling.** En ejer overdrager en have uden at slette sin konto.

Uden for scope:

- Overdragelse til en person, der ikke er aktivt medlem af haven (invitation og overdragelse i ét).
- Rigtig betalingsintegration. `PaymentMockPage` er stadig simuleret, og specifikationen beskriver kun, hvornår betaling sker.
- Tilkøb og kvoter for Layer 2 og 3 (se Å5).

---

## 2. Begreber

| Begreb | Betydning |
| --- | --- |
| Ejer | Et aktivt `GardenMembership` med `IsOwner = true`. En have kan have flere ejere. |
| Afgående ejer | Ejeren, der afgiver ejerskab. |
| Modtager | Det aktive medlem, der tilbydes ejerskab. |
| Anmodning | En overdragelsesanmodning (`GardenOwnershipTransfer`). |
| Sletningsanmodning | En afventende kontosletning med overdragelser (`AccountDeletionRequest`). |
| Krævet adgang | Lag = havens niveau, kategori = Administrator. |
| Dækning | Købt lag er numerisk mindre end eller lig det krævede lag, og købt kategori er mindst lig den krævede (samme regel som ved gendannelse, R10). |
| Portefølje | Alle modtagerens haver med adgang og entitlement, plus den overdragne have. |
| Vægtet antal | Aktive haver tæller 1,0. En arkiveret have tæller 0,25, hvis brugerens kategori i haven er Administrator, ellers 1,0 (Adgang og abonnement, afsnit 3). |

**Antagelse A1:** Havens niveau er den afgående ejers `Layer` i havens medlemskab. Niveauet gemmes som `RequiredLayer` ved oprettelsen og genbekræftes ved accept.

---

## 3. Flow

### 3.1 Selvstændig overdragelse

1. Ejeren vælger en modtager på `/gardens/{id}/access`. Kun aktive medlemmer kan vælges.
2. Systemet opretter en anmodning (Pending) og sender modtageren en mail med et link til accept-siden (afsnit 4).
3. Ejeren beholder haven, indtil modtageren accepterer. Ejeren kan trække anmodningen tilbage.
4. Modtageren ser konsekvenserne og accepterer (og betaler om nødvendigt) eller afviser.
5. **Accept:** ejerskabet flyttes (afsnit 7.2).
6. **Afvisning, udløb eller tilbagetrækning:** ejeren får mail og et banner på havens adgangsside. Status quo gælder: ejeren er stadig ejer. En ny overdragelse kræver en ny handling.

### 3.2 Overdragelse ved kontosletning

1. På `DeletePersonalData` vælger den afgående ejer pr. blokerende have: overdrag til et medlem, eller slet for alle (som i dag).
2. Vælges mindst én overdragelse, oprettes en sletningsanmodning (AwaitingTransfers) og én anmodning pr. overdragelse. **Kontoen slettes ikke endnu**, og ejeren beholder alle sine haver.
3. Ejeren er stadig logget ind og kan bruge appen. Et info-banner viser, at sletningen afventer overdragelse.
4. Hver modtager får en mail og accepterer eller afviser (afsnit 4).
5. En accepteret overdragelse gør modtageren til medejer med det samme. Haven er så ikke længere blokerende for den afgående ejer.
6. **Når alle overdragelser er accepteret**, gennemføres kontosletningen automatisk (afsnit 7.1), også de valg, der ikke var overdragelser (slet for alle, sole-member-haver).
7. **Afvisning eller udløb af en overdragelse:** sletningsanmodningen ender (NeedsAttention). Ejeren får mail og et advarsels-banner og starter sletningen forfra på `DeletePersonalData` (overdrage eller slette for alle). Haver med accepteret overdragelse blokerer ikke i det nye forløb.
8. Ejeren kan annullere sletningsanmodningen (Å7). Så annulleres afventende overdragelser.

Hvis ejerens valg kun er "slet for alle" eller haver uden andre medlemmer, er der ingen overdragelse at vente på. Kontoen slettes straks, som i dag.

---

## 4. Accept-siden

Rute (forslag): `/gardens/transfer/{token}`. Siden kræver login. Linket i mailen indeholder en engangstoken (afsnit 9).

Siden viser:

- Havens navn og afsenderens e-mail.
- Hvad modtageren bliver: ejer og Administrator, med ret til at invitere, arkivere og slette haven.
- Modtagerens nuværende adgang i haven (lag, kategori, om der er et entitlement) og den krævede adgang.
- **Prisoversigt** (afsnit 5): pris før og efter for modtagerens portefølje, beløb til betaling nu, og en eventuel rabat-effekt på modtagerens øvrige haver.
- Valg af betalingscyklus (Årlig, Månedlig, Perpetual), hvis der skal betales.
- Knapperne "Acceptér og betal" (eller "Acceptér", når intet skal betales) og "Afvis".

Tilstande: indlæser (skeleton), gyldig, udløbet, allerede afgjort, trukket tilbage, og "ikke tilgængelig" (forkert bruger eller ukendt token, neutral besked uden afsløring).

Accept er ét handlingstrin: validering, betaling og opdatering sker i samme transaktion (afsnit 6.2).

---

## 5. Prisberegning for modtageren

Priserne hentes udelukkende fra basispris-matrixen og volumenrabat-kataloget (admin). Intet hardcodes.

```
Pris(portefølje, cyklus) = Σ over haver h:  vægt(h) × basispris(lag(h), kategori(h), cyklus) × rabatfaktor(vægtet antal)
rabatfaktor(n)           = trinnet med størst MinGardens ≤ n   (som PricingCalculatorService)
Betaling                 = max(0, Pris(efter) − Pris(før))  pr. valgt cyklus
```

Tre tilfælde:

| Tilfælde | Situation | Effekt |
| --- | --- | --- |
| Dækket | Modtageren har allerede et entitlement i haven, der dækker krævet adgang | Ingen betaling. Ejerskab og kategori opdateres. |
| Opgradering | Modtageren har et lavere entitlement i haven | Entitlementet erstattes af krævet adgang. Betaling er forskellen. |
| Nyt | Modtageren har intet entitlement i haven (fx gratis inviteret) | Haven tilføjes porteføljen. Betaling er det beregnede tillæg. |

Rabatten indgår, fordi forskellen beregnes på hele porteføljen: en ekstra have kan løfte det vægtede antal over et trin og ændre faktoren for alle modtagerens haver.

Regler:

- Beløbet beregnes på serveren. Det, siden viser, er kun en visning.
- Ved accept genberegnes prisen. Er den ændret siden visningen (katalog eller portefølje ændret), afvises accepten, og siden viser den nye pris til bekræftelse.
- Prisgrundlag (cyklus, før, efter, beløb, rabattrin) gemmes på anmodningen ved accept som dokumentation.
- Nuværende beregner (`PricingCalculatorService`) understøtter kun én ensartet konfiguration. Specifikationen kræver en porteføljevariant (Å11).

---

## 6. Tilstande og overgange

### 6.1 Anmodning (GardenOwnershipTransfer)

| Fra | Til | Udløser |
| --- | --- | --- |
| Pending | Accepted | Modtageren accepterer (og betaler om nødvendigt) |
| Pending | Declined | Modtageren afviser |
| Pending | Expired | `ExpiresUtc` passeret (oprydning, og kontrolleres også ved accept) |
| Pending | Cancelled | Afsenderen trækker tilbage, sletningsanmodningen annulleres, eller modtageren forlader haven eller slettes |

Der kan kun være én Pending anmodning pr. have. Afsluttede tilstande ændres ikke. `Status` er concurrency-token, så to samtidige afgørelser ikke begge lykkes.

### 6.2 Accept (revalidering)

Accepten afvises, hvis noget af følgende ikke længere gælder:

- Anmodningen er Pending og ikke udløbet.
- Den indloggede bruger er modtageren.
- Modtageren er stadig aktivt medlem af haven.
- Afsenderen er stadig ejer af haven.
- Haven er ikke slettet.
- Prisen er uændret siden visningen.

Ved accept sættes `IsOwner = true` og `Category = Administrator` på modtagerens medlemskab. Medlemskabets lag sættes til det lag, modtageren har betalt for (højere eller lig krævet lag). Entitlement oprettes eller opgraderes efter afsnit 5.

### 6.3 Sletningsanmodning (AccountDeletionRequest)

| Fra | Til | Udløser |
| --- | --- | --- |
| (ny) | AwaitingTransfers | Ejeren sender sletningen med mindst én overdragelse |
| AwaitingTransfers | (slettes) | Alle overdragelser Accepted: kontosletningen gennemføres, og rækken fjernes |
| AwaitingTransfers | NeedsAttention | En overdragelse Declined eller Expired |
| AwaitingTransfers eller NeedsAttention | Cancelled | Ejeren annullerer (Å7) |
| NeedsAttention | Superseded | Ejeren starter en ny sletning |

En ejer kan kun have én AwaitingTransfers-anmodning ad gangen. Ved overgang til NeedsAttention annulleres de øvrige Pending overdragelser (Å6). Accepterede overdragelser står ved lige.

---

## 7. Konsekvenser for den afgående ejer

### 7.1 Ved kontosletning

- Ved accept bliver den afgående ejer medejer (haven har flere ejere). Haven blokerer derfor ikke længere.
- Når kontosletningen gennemføres (alle accepteret), soft-slettes ejerens medlemskab og entitlement i de overdragne haver (`IsDeleted`, `DeletedAtUtc`, `DeletedByUserId`) og fjernes fysisk efter `GardenRestore:RetentionDays` af den eksisterende oprydning. Haven slettes ikke, og der oprettes ingen `PendingGardenRestore` for den.
- Slet-for-alle-valg og haver, hvor ejeren er eneste medlem, behandles som i dag (R10.1b), men først ved gennemførelsen.
- Gennemførelsen kører på serveren som systemhandling (`system-<klasse+metode>`, R10.11) med AuditLog-rækker som i dag.

### 7.2 Ved selvstændig overdragelse

Hvad den afgående ejer bliver i haven efter accept, er ikke besluttet (Å1).

---

## 8. Mails og bannere

| Hændelse | Modtager | Mail | Banner |
| --- | --- | --- | --- |
| Anmodning oprettet | Modtager | Ja, med link til accept-siden | Nej |
| Accepteret | Afgående ejer | Ja | Nej |
| Afvist, udløbet eller annulleret (modtager forlod/slettet) | Afgående ejer | Ja | Ja |
| Trukket tilbage eller annulleret af afsenderen | Modtager | Ja | Nej |

Bannere:

- **Info:** "Kontosletning afventer overdragelse" (AwaitingTransfers).
- **Advarsel, persistent:** "Overdragelsen af '<have>' blev afvist/udløb. Din konto er ikke slettet." med link til `DeletePersonalData` (NeedsAttention). Fjernes, når ejeren starter en ny sletning eller annullerer.
- **Ved selvstændig overdragelse:** banner på havens adgangsside, indtil ejeren har set det (`OwnerAcknowledgedUtc`).

Mails sendes via `IUserEmailSender` med danske skabeloner. Linket til accept-siden bygges af kalderen (UI) med `NavigationManager`, som bekræftelseslinks i `Register.razor.cs`. Mails fra oprydningen (udløb) har ikke en `HttpContext` og kræver en konfigureret base-URL (Å4).

---

## 9. Sikkerhed

- Token: 256 bit tilfældig, Base64Url. Kun SHA-256-hash gemmes. Engangsbrug.
- Linket giver ikke adgang alene. Siden kræver login som modtageren. Ved forkert bruger eller ukendt token vises en neutral "ikke tilgængelig"-besked.
- Udløb kontrolleres ved hver afgørelse, uden at stole på oprydningen.
- Prisen beregnes på serveren og genberegnes ved accept.
- Accept og afvis er beskyttet af antiforgery og af en rate limit (Å8: afklar, om accept kræver ny adgangskodebekræftelse).
- Logs og AuditLog indeholder bruger-ID og have-ID, ikke e-mailadresser.
- AuditLog-rækker: oprettelse, afgørelse og ejerskifte (`Garden`, `GardenMembership`, anmodningen og sletningsanmodningen).

---

## 10. Adgangsregler (tilføjes til `Adgangsrettigheder.md`)

| Handling | Hvem | Regel |
| --- | --- | --- |
| Oprette anmodning | Ejer af haven | Modtageren skal være aktivt medlem og ikke afsenderen |
| Trække tilbage | Anmodningens afsender | Kun Pending |
| Se accept-siden, acceptere, afvise | Anmodningens modtager | Kun Pending og ikke udløbet |
| Annullere sletningsanmodning | Ejeren selv | Kun AwaitingTransfers og NeedsAttention |
| Se banner | Afsenderen | Kun egne anmodninger |

---

## 11. Entitetsmodel (skitse)

Navne og typer er skitser og tilpasses kodebasen ved implementering.

```csharp
public enum TransferSource { AccountDeletion = 0, Standalone = 1 }
public enum TransferStatus { Pending = 0, Accepted = 1, Declined = 2, Expired = 3, Cancelled = 4 }

public sealed class GardenOwnershipTransfer
{
    public Guid Id { get; set; }                         // Guid.CreateVersion7()
    public Guid GardenId { get; set; }                   // FK Garden, cascade
    public string FromUserId { get; set; } = "";
    public string ToUserId { get; set; } = "";
    public TransferSource Source { get; set; }
    public Guid? AccountDeletionRequestId { get; set; }  // kun Source = AccountDeletion
    public GardenAccessLevel RequiredLayer { get; set; } // snapshot (A1)
    public TransferStatus Status { get; set; }           // concurrency token
    public string TokenHash { get; set; } = "";          // SHA-256 (hex) af engangstoken
    public DateTimeOffset CreatedUtc { get; set; }
    public DateTimeOffset ExpiresUtc { get; set; }
    public DateTimeOffset? DecidedUtc { get; set; }
    public DateTimeOffset? OwnerAcknowledgedUtc { get; set; } // banner (selvstændig overdragelse)

    // Afregningsgrundlag, kun ved Accepted
    public decimal? PriceBefore { get; set; }
    public decimal? PriceAfter { get; set; }
    public decimal? AmountPaid { get; set; }
    public Guid? ResultingEntitlementId { get; set; }
}

public enum DeletionRequestStatus { AwaitingTransfers = 0, NeedsAttention = 1, Cancelled = 2, Superseded = 3 }

public sealed class AccountDeletionRequest
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = "";
    public DeletionRequestStatus Status { get; set; }
    public DateTimeOffset CreatedUtc { get; set; }
    public DateTimeOffset? ClosedUtc { get; set; }
    public List<AccountDeletionGardenChoice> Choices { get; set; } = [];
}

public sealed class AccountDeletionGardenChoice
{
    public Guid Id { get; set; }
    public Guid AccountDeletionRequestId { get; set; }
    public Guid GardenId { get; set; }
    public GardenResolutionKind Kind { get; set; }       // Transfer eller DeleteForAll
    public Guid? TransferId { get; set; }                // kun ved Transfer
}
```

Indekser og regler:

- Unikt filtreret indeks på `GardenOwnershipTransfer(GardenId)` hvor `Status = Pending`.
- Unikt indeks på `TokenHash`.
- Indeks på `(ToUserId, Status)` og på `ExpiresUtc` hvor `Status = Pending`.
- Unikt filtreret indeks på `AccountDeletionRequest(UserId)` hvor `Status = AwaitingTransfers`.
- Gennemført kontosletning fjerner den tilhørende `AccountDeletionRequest` fysisk. AuditLog dokumenterer forløbet.
- Afsluttede anmodninger bevares (Å10).
- Begge entiteter skal klassificeres i `AccountDeletionCoverageTests` (R10.3).

---

## 12. Berørte eksisterende komponenter

- `IAccountDeletionService` og `AccountDeletionService`: planlægning og gennemførelse adskilles. `GardenOwnershipResolution.TransferTo` bliver en anmodning, ikke en øjeblikkelig overdragelse. Resultatet får en tredje udgang (afventer overdragelser).
- `DeletePersonalData` (razor og code-behind): ny tekst og tilstand for afventende sletning, annullering, banner.
- `OwnershipTransferNotifier` og `EmailTemplates`: skabeloner for de nye mails. Den nuværende mail "Du er blevet ejer af en have" erstattes.
- `GardenAccessManagementPage`: handling "Overdrag ejerskab" og banner.
- Oprydning: ny sweep efter mønster fra `GardenRestoreExpirySweepService` og `RoleElevationExpirySweepService`.
- `PricingCalculatorService`: porteføljevariant (Å11).
- Banner: genbrug af `GlobalBanner` og `StatusBanner`.
- E2E: `KontosletningHaverTests` (C5) tilpasses, da overdragelse ikke længere er øjeblikkelig.

---

## 13. Testplan

### 13.1 Enhedstests (xUnit, SQLite)

**Anmodninger (GardenOwnershipTransferServiceTests):**

- Oprettelse: afvises, hvis afsenderen ikke er ejer, modtageren ikke er aktivt medlem, modtageren er afsenderen, der allerede er en Pending anmodning, eller haven er slettet.
- Token: kun hash gemmes, `ExpiresUtc` følger indstillingen, `RequiredLayer` gemmes.
- Accept: dækket (ingen betaling), opgradering, nyt entitlement, ændret pris afvises, udløbet afvises, forkert bruger afvises, afsender ikke længere ejer, modtager ikke længere medlem, dobbelt accept (concurrency).
- Afvis, træk tilbage og udløb. Afsluttede tilstande ændres ikke.
- Modtager forlader haven eller slettes: anmodningen annulleres.

**Pris (TransferPricingTests):**

- Dækket giver 0, opgradering giver forskel, nyt giver tillæg.
- Rabattrin: vægtet antal krydser et trin (fx fra 5 til 6) og ændrer faktoren for øvrige haver.
- Arkiveret have vægter 0,25 for Administrator og 1,0 ellers.
- Alle tre cyklusser. Betaling er aldrig negativ.
- Dækningsregel: lag og kategori, inklusive grænsetilfælde.

**Sletningsanmodning (AccountDeletionRequestServiceTests):**

- Oprettelse venter og sletter intet. Kontoen er stadig brugbar.
- Gennemførelse, når sidste overdragelse accepteres: brugerdata slettet, medlemskab og entitlement soft-slettet i overdragne haver, slet-for-alle og sole-member-haver behandlet, AuditLog-rækker.
- Afvisning og udløb giver NeedsAttention, de øvrige Pending annulleres, og mails sendes.
- Annullering. Ny sletning giver Superseded. Accepterede overdragelser blokerer ikke i det nye forløb.

**Oprydning:** udløber kun Pending, rører ikke afsluttede, og sender mail og banner.

**Skabeloner:** kodning af værdier og generisk emne for alle fem mails.

**Arkitektur:** `AccountDeletionCoverageTests` klassificerer de to nye entiteter.

### 13.2 UI (bUnit)

- Accept-siden: skeleton, gyldig med betaling, gyldig uden betaling, udløbet, afgjort, forkert bruger (neutral), ukendt token.
- Prisoversigt: viser før, efter, beløb og rabat-effekt. Cyklusvalg opdaterer beløbet.
- `DeletePersonalData`: normal tilstand, afventende tilstand, NeedsAttention-banner, annullering.
- `GardenAccessManagementPage`: overdragelseshandling og banner.

### 13.3 E2E (Playwright)

Tjekliste C udvides:

- C8: sletning med overdragelse. Konto består, modtager accepterer, kontoen slettes, og modtageren er medejer.
- C9: afvisning giver mail og banner, og sletningen startes forfra med slet-for-alle.
- C10: udløbet link (seedet) viser udløbet-siden. Selve oprydningen dækkes af xUnit.

Ny tjekliste K (selvstændig overdragelse):

- K1: overdragelse uden betaling.
- K2: overdragelse med betaling (simuleret) og kontrol af prisvisning.
- K3: afvisning giver mail og banner, ejeren er stadig ejer.

Mails læses fra SMTP-sinken (`UserMailbox`).

---

## 14. Åbne punkter

| # | Punkt | Forslag |
| --- | --- | --- |
| Å1 | Selvstændig overdragelse: hvad bliver den afgående ejer i haven efter accept? | A: forbliver medlem med uændret kategori og entitlement. B: forlader haven. Forslag A. |
| Å2 | Udløbstid for anmodninger og påmindelser | 14 dage, konfigurerbar, ingen påmindelser |
| Å3 | Opgradering midt i en betalt periode: forholdsmæssig afregning og co-terming (Adgang og abonnement, afsnit 5) | Skal afklares før betalingsflowet |
| Å4 | Absolut base-URL til mails fra oprydningsjob | `App:PublicBaseUrl` |
| Å5 | Tilkøb og kvoter (Layer 2/3), og gratis invitationer, der hænger på afgående ejers abonnement | Skal afklares, når Layer 2/3 bygges |
| Å6 | Skal øvrige Pending overdragelser annulleres (og modtagerne have besked), når en afvises eller udløber? | Ja |
| Å7 | Må ejeren annullere en afventende sletning? | Ja |
| Å8 | Skal accept kræve ny adgangskodebekræftelse (step-up)? | Afklares |
| Å9 | Kan en arkiveret have overdrages? | Ja (vægt 0,25 for Administrator) |
| Å10 | Hvor længe bevares afsluttede anmodninger? | 5 år, som logdata |
| Å11 | Porteføljevariant af prisberegneren (nuværende beregner understøtter kun én konfiguration) | Ny variant i `PricingCalculatorService` |
| Å12 | `Prismatrix.md` og `Adgang og abonnement`, afsnit 3, har forskellige rabattrin | Rettes separat. Beregningen bruger kataloget. |

---

## 15. Forslag til implementeringsrækkefølge

1. Model, migration, enums, indstillinger og klassifikation i `AccountDeletionCoverageTests`.
2. Porteføljeprisberegning.
3. Anmodningsservice (opret, træk tilbage, afvis, accepter) uden UI.
4. Mailskabeloner og udvidelse af notifieren.
5. Accept-siden.
6. Oprydning (udløb).
7. Sletningsanmodning (service), `DeletePersonalData` og bannere.
8. Selvstændig overdragelse på `GardenAccessManagementPage`.
9. E2E (Tjekliste C-udvidelse og K).
10. Oprydning: fjern direkte overdragelse fra `DeleteUserDataAsync`, og tilpas `KontosletningHaverTests`.