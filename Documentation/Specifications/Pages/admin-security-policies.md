# Dokumentation: AdminSecurityPolicyPage

| Felt | Værdi |
| ---- | ---- |
| Route(r) | `/admin/security-policies` |
| Filer | `Components\Pages\Admin\AdminSecurityPolicyPage.razor`, `Components\Pages\Admin\AdminSecurityPolicyPage.razor.cs`, `Components\Pages\Admin\AdminSecurityPolicyPage.razor.css` |
| Layout | `MyGardenPlanner2026.Components.Layout.AdminLayout` (via `@layout` i `Components\Pages\Admin\_Imports.razor`). `AdminLayout` bruger selv `MainLayout`. |
| Render mode | `InteractiveServer` (sat på siden med `@rendermode`) |
| Adgang | `[Authorize(Policy = RequirePolicyAdminPolicy)]`: JIT-rolle `PolicyAdmin` (direkte eller aktiv eskalering) og `MfaRequirement` |

## Funktionalitet
Viser seks faner, én pr. runtime-konfigurerbar sikkerhedspolicy, og renderer den valgte editor. Siden ejer kun den aktive fane og en fælles succesbesked, som editorerne sender op via `OnStatusMessage`. Titel: "Sikkerhedspolicies – MyGardenPlanner". Sidens `h1`: "Sikkerhedspolicies".

## Primære filer
AdminSecurityPolicyPage.razor / AdminSecurityPolicyPage.razor.cs / AdminSecurityPolicyPage.razor.css

## Komponenter

| Komponent | Parametre (navn: type) | Egen dok. |
| ---- | ---- | ---- |
| `JitElevationPolicyEditor` (`Components\Domain\Admin`) | `OnStatusMessage: EventCallback<string>` (arvet fra `PolicyEditorBase`) | Ingen (næste iteration) |
| `ReAuthenticationPolicyEditor` | `OnStatusMessage: EventCallback<string>` | Ingen (næste iteration) |
| `ReAuthFailureTrackerEditor` | `OnStatusMessage: EventCallback<string>` | Ingen (næste iteration) |
| `AdminApiRateLimitEditor` | `OnStatusMessage: EventCallback<string>` | Ingen (næste iteration) |
| `LoginRateLimitEditor` | `OnStatusMessage: EventCallback<string>` | Ingen (næste iteration) |
| `AuditLogExportJobPolicyEditor` | `OnStatusMessage: EventCallback<string>` | Ingen (næste iteration) |
| `AdminLayout` (via `_Imports.razor`) | Ingen (`LayoutComponentBase`, `Body`) | Ingen (næste iteration) |
| `AdminNavMenu` (indirekte via layout) | Ikke læst | Ingen (næste iteration) |
| `PageTitle` (framework) | `ChildContent` | n/a |

Fane → editor (rækkefølge i markup; `JitElevation` er aktiv ved indlæsning):

| `AdminTab` | Fanetekst | Editor |
| ---- | ---- | ---- |
| `JitElevation` | JIT-eskalering | `JitElevationPolicyEditor` |
| `ReAuthentication` | Step-up re-auth | `ReAuthenticationPolicyEditor` |
| `ReAuthFailureTracker` | Fejl-tracker | `ReAuthFailureTrackerEditor` |
| `AdminApiRateLimit` | Admin-API rate limit | `AdminApiRateLimitEditor` |
| `LoginRateLimit` | Login rate limit | `LoginRateLimitEditor` |
| `AuditLogExportJob` | AuditLog-eksport | `AuditLogExportJobPolicyEditor` |

## Services, kontrakter og DTO'er

| Navn | Type (Service/Kontrakt/DTO) | Anvendte metoder / felter |
| ---- | ---- | ---- |
| Ingen | n/a | n/a |

Siden injicerer ingen services. Den refererer kun konstanten `AuthorizationServicesExtensions.RequirePolicyAdminPolicy` i `[Authorize]`. Editorernes admin-services dokumenteres i næste iteration.

## Hjælpere

| Hjælper | Intern / Ekstern | Parametre (navn: type) |
| ---- | ---- | ---- |
| `SelectTab` | Intern (private, `AdminSecurityPolicyPage.razor.cs`) | `tab: AdminTab` |
| `SetStatusMessage` | Intern (private, `AdminSecurityPolicyPage.razor.cs`) | `message: string` |
| `ToAriaValue` | Ekstern (`AriaExtensions`, `Components\Foundation`) | `value: bool` (extension) |

`SelectTab` sætter `activeTab` og rydder `statusMessage`. `SetStatusMessage` sætter `statusMessage` og er målet for `OnStatusMessage` i alle seks editors. Beskeden består af editorens gemt-tekst og " Gemt kl. HH:mm:ss UTC." (`PolicyEditorBase.BuildStatusMessage`). Den bliver stående, til en anden fane vælges eller en ny besked sættes.

## Links

| Målroute | Linktype (href/NavLink/NavigateTo) | Betingelse | Parametre |
| ---- | ---- | ---- | ---- |
| Ingen | n/a | n/a | n/a |

Siden har hverken `href`, `NavLink` eller `NavigateTo`. Admin-navigationen ligger i `AdminLayout`/`AdminNavMenu`. Omdirigeringer ved manglende adgang (`RedirectToLogin`, `RedirectToAccessDenied`) ligger i `Routes.razor`.

## Logging

| EventId | Navn / metode | Niveau | Status (findes / mangler / dublet) |
| ---- | ---- | ---- | ---- |
| – | Ingen logging i siden | – | Intet behov. Ingen poster for AdminSecurityPolicyPage i Logging Event Ids.md. |

Editorernes EventIds hører til næste iteration. 1073–1077 findes i Logging Event Ids.md. 1130 (`AuditLogExportJobPolicyEditor`) mangler, se Åbne punkter.

## XML-dokumentation
* Opdaterede medlemmer: `AdminSecurityPolicyPage` (klasse), `SelectTab`, `SetStatusMessage`
* Udeladt (private): `AdminTab` (enum), `activeTab`, `statusMessage`. Afventer svar på, om de skal dokumenteres.

## Designfund

| ID | Fil / linje | Kategori (Dublet / Hardkodning / Manglende komponent) | Beskrivelse | Forslag (token/komponent/klasse) |
| ---- | ---- | ---- | ---- | ---- |
| D1 | `AdminSecurityPolicyPage.razor` l. 7 (`container-fluid px-3 px-md-4`) | Hardkodning | Roden bruger en Bootstrap-container med hardkodet horisontal padding (1rem/1.5rem). Siden ligger i `AdminLayout`, hvor `.admin-layout-row` allerede giver `--mgp-page-x`, og kolonnen `col-lg-9` har sin egen gutter. Indrykningen lægges flere gange oven på hinanden (samme mønster som D1 i terms.md). Ikke verificeret visuelt. | Fjern `container-fluid px-3 px-md-4` og lad `--mgp-page-x` styre indrykningen. |
| D2 | `AdminSecurityPolicyPage.razor` l. 8-9 (`<h1>` + `<p class="card-description">`) | Manglende komponent | Sideoverskrift og intro er håndskrevet. `.card-description` er en kort-klasse (`cards.css`), brugt uden for et kort. `PageHeader` (`Title`, `Intro`) findes og bruges af TermsPage. Appendiks A beskriver den til offentlige sider. Ikke verificeret, at den passer i admin-layoutet. | `<PageHeader Title="Sikkerhedspolicies" Intro="…" />`. Alternativt `.form-intro` (dæmpet tekst, 68ch). |
| D3 | `AdminSecurityPolicyPage.razor` l. 11-17 | Manglende komponent | Succesbeskeden er håndskrevet som `div.status-message.status-success.status-page` + `.status-dot` + `.status-message-text`. `StatusMessage` findes (E2E-PageIndex afsnit 3). Komponentens parametre er ikke læst. | Erstat med `StatusMessage`. Bed om `StatusMessage.razor(.cs)`, hvis forslaget skal gøres konkret. |
| D4 | `AdminSecurityPolicyPage.razor` l. 19-44 | Manglende komponent / Dublet | Seks næsten identiske `<button role="tab" class="context-tab @(…)" aria-selected=… @onclick=…>`, hvor kun enum-værdi og tekst varierer. Appendiks A har `ContextTabs`. Ikke verificeret, at den er implementeret. Appendiks A binder den til `?tab=`, mens siden bruger lokal state. | Fælles faner-komponent med liste af (nøgle, label), `ActiveTab` og `OnSelect`, eller `ContextTabs`. Ved URL-binding skal E2E (`TabNavigation`) og "fanehop rydder status" vurderes. |
| D5 | `AdminSecurityPolicyPage.razor.css` l. 2-5 (`.admin-security-policy-page` padding-top/-bottom) | Dublet | `main` i `reset.css` giver allerede `padding: var(--mgp-page-y) …`, og `.admin-layout-row` giver `margin-top: var(--mgp-space-lg)`. Hvis siden ligger i `<main>` (`MainLayout` er ikke læst), stables lodret afstand tre gange. | Fjern klassen, eller bekræft `MainLayout`s markup først. |

## Åbne punkter
* Faneknapperne har `role="tab"` og `aria-selected`, men der er ikke noget `role="tabpanel"`, `aria-controls`/`id`, roving tabindex eller piltaster. Ikke et designfund, men afviger fra Appendiks A (`ContextTabs`: piltaster).
* `activeTab` ligger ikke i URL'en. Genindlæsning og deep-link giver altid JIT-fanen.
* Valg af den allerede aktive fane rydder kun statusbeskeden. Editoren genindlæses ikke (samme komponent-instans i `@switch`). Udledt af koden, ikke testet. E2E-PageIndex beskriver genindlæsning ved fanehop væk og tilbage.
* Statusbeskeden vises altid i success-stil. Fejl vises inde i editorerne (`ErrorMessage`).
* Adgang: `RequirePolicyAdmin` = `RequireJitRole(PolicyAdminRole)` + `MfaRequirement`. `RequireJitRole`, `MfaAuthorizationHandler` og `JitRoleAuthorizationHandler` er ikke læst. E2E-PageIndex: uden 2FA omdirigeres til EnableAuthenticator, uden rolle til AccessDenied, anonym til Login. Siden kræver ikke "recent auth". Step-up sker ved Gem i editorerne (`PolicyEditorBase` → `StepUpGuard`).
* E2E-dækning (E2E-PageIndex afsnit 5): D1, D2, D3, G1, G2a-f, H2, I1, I2. Titel og `h1` i E2E-PageIndex stemmer med koden.
* Til editor-iterationen:
  * `.security-policy-editor` (`display: grid; gap: var(--mgp-space-md)`) er identisk i alle seks `.razor.css`. Det svarer til den globale `.stack-md`.
  * Samme danger-`status-message`, `skeleton-card` og "Gem"-blok er kopieret i alle seks editors.
  * `ReAuthenticationPolicyEditor.razor` har to `<p class="help">` efter hinanden med næsten samme tekst. Den første har intervallet (1–@MaxAgeMinutes), den anden er en overskydende kopi uden.
* Logging: EventId 1130 (`ExportJobPolicySaveFailed` i `AuditLogExportJobPolicyEditor.razor.cs`) mangler i Logging Event Ids.md. E2E-PageIndex nævner 1130 for SMTP-transportfejl, mens Logging Event Ids.md har 1133 (`SmtpSecurityEmailSender.SendFailed`). Mulig dublet eller forældet henvisning, ikke verificeret mod koden. Jeg leverer tilføjelsen i editor-iterationen, når det er afklaret.
* De fire admin-sidefiler (`admin-*.md`) mangler under `/Documentation/Specifications/Pages/` i `MyGardenPlanner2026.slnx`. Tilføj `admin-security-policies.md` dér.