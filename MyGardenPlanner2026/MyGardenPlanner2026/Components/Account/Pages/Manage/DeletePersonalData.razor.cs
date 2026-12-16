namespace MyGardenPlanner2026.Components.Account.Pages.Manage;

using Microsoft.AspNetCore.Components;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Entities;
using MyGardenPlanner2026.Core.Entities.Common;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Kodebag til siden <c>/Account/Manage/DeletePersonalData</c> (statisk SSR, kræver login). Siden lader brugeren
/// hente en backup med gendannelseskode, vælge hvad der skal ske med haver, hvor vedkommende er eneste ejer og som
/// deles med andre, og derefter slette sine data (<c>IAccountDeletionService</c>) og selve Identity-brugeren.
/// </summary>
public partial class DeletePersonalData
{
    private const string TransferPrefix = "transfer:";
    private const string DeleteChoice = "delete";

    private readonly Dictionary<string, string> candidateEmails = [];

    private string? message;

    private ApplicationUser? user;

    private bool requirePassword;

    private IReadOnlyList<BlockingGardenDto> blockingGardens = [];

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    private int RestoreDays => RestoreOptions.CurrentValue.RetentionDays;

    [LoggerMessage(EventId = 1019, Level = LogLevel.Information, Message = "User with ID '{UserId}' deleted themselves.")]
    static partial void UserSelfDeleted(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1083, Level = LogLevel.Warning, Message = "Deleting user with ID '{UserId}' failed: {Errors}.")]
    static partial void UserDeleteFailed(ILogger logger, string UserId, string Errors);

    [LoggerMessage(EventId = 1207, Level = LogLevel.Warning, Message = "Deletion of account for user '{UserId}' rejected: incorrect password.")]
    static partial void IncorrectPasswordEntered(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1208, Level = LogLevel.Information, Message = "Deletion of account for user '{UserId}' rejected: choice for garden '{GardenId}' is missing or invalid ({Reason}).")]
    static partial void GardenChoiceRejected(ILogger logger, string UserId, Guid GardenId, string Reason);

    /// <summary>
    /// Kører ved både GET og POST. Opretter <c>Input</c>, sikrer en gyldig <c>Input.BackupRecoveryCode</c> (en ny kode
    /// genereres kun, hvis feltet er tomt eller ugyldigt, så koden ikke skifter, når en afvist sletning genindlæser siden),
    /// henter den aktuelle bruger, afgør via <c>HasPasswordAsync</c>, om adgangskode kræves, og indlæser blokerende haver
    /// via <see cref="LoadBlockingGardensAsync"/>. Findes brugeren ikke, omdirigeres til <c>Account/InvalidUser</c>, og
    /// metoden afsluttes uden at indlæse haver.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når siden er initialiseret.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra Identity-stores og <c>IAccountDeletionService.GetBlockingGardensAsync</c> ved databasefejl.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Implicit fra <c>IdentityRedirectManager.RedirectToInvalidUser</c> (<c>Response.Cookies.Append</c>), hvis svaret allerede
    /// er påbegyndt (forventes ikke i statisk SSR, ikke verificeret).
    /// </exception>
    protected override async Task OnInitializedAsync()
    {
        Input ??= new();

        // Koden bæres i et skjult felt i begge formularer, så den ikke skifter, hvis sletningen afvises
        // (static SSR genindlæser siden), og brugeren allerede har gemt den.
        if (!BackupRecoveryCode.TryNormalize(Input.BackupRecoveryCode, out _))
        {
            Input.BackupRecoveryCode = BackupRecoveryCode.Generate();
        }

        user = await UserManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        requirePassword = await UserManager.HasPasswordAsync(user);
        await LoadBlockingGardensAsync();
    }

    /// <summary>
    /// Håndterer indsendelse af sletteformularen. <c>InputModel</c> har ingen valideringsattributter, så metoden kører altid.
    /// Rækkefølge: (1) ukendt bruger omdirigeres til <c>Account/InvalidUser</c>; (2) hvis adgangskode kræves, giver en forkert
    /// adgangskode <c>AccountMessages.IncorrectPasswords</c>; (3) <see cref="TryBuildResolutions"/> – mangler et havevalg, eller
    /// passer navnebekræftelsen ikke, afbrydes uden sletning; (4) <c>IAccountDeletionService.DeleteUserDataAsync</c> kaldes med
    /// valgene – er resultatet blokeret, vises <c>AccountMessages.AccountDeletionBlocked</c>, og haverne genindlæses;
    /// (5) <c>UserManager.DeleteAsync</c> – fejler den, logges <c>UserDeleteFailed</c> (EventId 1083), og
    /// <c>AccountMessages.AccountNotDeleted</c> vises (brugerdata er da allerede slettet); (6) ved succes logges brugeren ud,
    /// <c>UserSelfDeleted</c> (EventId 1019) logges, og der omdirigeres til forsiden. Fejlbeskeder gemmes i <c>message</c>
    /// og vises af <c>StatusMessage</c>.
    /// </summary>
    /// <returns>En <see cref="Task"/>, der fuldføres, når sletningen er forsøgt og siden er omdirigeret eller har fået en besked.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra Identity-stores og <c>IAccountDeletionService</c> ved databasefejl.
    /// </exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">
    /// Implicit fra <c>IAccountDeletionService.DeleteUserDataAsync</c> (<c>SaveChangesAsync</c>, inkl. samtidighedsfejl); hele sletningen rulles tilbage.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Implicit fra <c>IAccountDeletionService.DeleteUserDataAsync</c>, hvis bruger-ID er tomt (forventes ikke for en fundet bruger).
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Implicit fra <c>IdentityRedirectManager.RedirectToInvalidUser</c> (<c>Response.Cookies.Append</c>), hvis svaret allerede
    /// er påbegyndt (forventes ikke i statisk SSR, ikke verificeret).
    /// </exception>
    private async Task OnValidSubmitAsync()
    {
        if (user is null)
        {
            RedirectManager.RedirectToInvalidUser(UserManager, HttpContext);
            return;
        }

        var userId = await UserManager.GetUserIdAsync(user);

        if (requirePassword && !await UserManager.CheckPasswordAsync(user, Input.Password))
        {
            IncorrectPasswordEntered(Logger, userId);
            message = AccountMessages.IncorrectPasswords;
            return;
        }

        if (!TryBuildResolutions(userId, out var resolutions))
        {
            return;
        }

        var email = await UserManager.GetEmailAsync(user);

        var dataResult = await AccountDeletionService.DeleteUserDataAsync(userId, email, resolutions, CancellationToken.None);
        if (dataResult.IsBlocked)
        {
            message = AccountMessages.AccountDeletionBlocked(dataResult.BlockingGardenNames);
            await LoadBlockingGardensAsync();
            return;
        }

        var result = await UserManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            UserDeleteFailed(Logger, userId, string.Join(", ", result.Errors.Select(e => e.Code)));
            message = AccountMessages.AccountNotDeleted;
            return;
        }

        await SignInManager.SignOutAsync();

        UserSelfDeleted(Logger, userId);

        // D4-2: efter sletning sendes brugeren til forsiden.
        RedirectManager.RedirectTo("");
    }

    /// <summary>
    /// Indlæser blokerende haver fra <c>IAccountDeletionService.GetBlockingGardensAsync</c>, slår e-mailen op for hver
    /// distinkt modtagerkandidat (<c>candidateEmails</c> bruges som cache; kandidater uden bruger eller e-mail caches ikke) og
    /// sikrer, at <c>Input.Gardens</c> har præcis ét element pr. blokerende have i samme rækkefølge. Elementer matches på
    /// <c>GardenId</c> og bevarer brugerens valg efter et afvist submit.
    /// </summary>
    /// <remarks>Kaldes kun, når <c>user</c> er sat.</remarks>
    /// <returns>En <see cref="Task"/>, der fuldføres, når haver, e-mails og <c>Input.Gardens</c> er opdateret.</returns>
    /// <exception cref="System.Data.Common.DbException">
    /// Implicit fra <c>IAccountDeletionService</c> og <c>UserManager.FindByIdAsync</c> ved databasefejl.
    /// </exception>
    private async Task LoadBlockingGardensAsync()
    {
        var userId = await UserManager.GetUserIdAsync(user!);
        blockingGardens = await AccountDeletionService.GetBlockingGardensAsync(userId, CancellationToken.None);

        foreach (var candidate in blockingGardens.SelectMany(g => g.Candidates).DistinctBy(c => c.UserId))
        {
            if (candidateEmails.ContainsKey(candidate.UserId))
            {
                continue;
            }

            var candidateUser = await UserManager.FindByIdAsync(candidate.UserId);
            if (candidateUser?.Email is { } candidateEmail)
            {
                candidateEmails[candidate.UserId] = candidateEmail;
            }
        }

        Input.Gardens =
        [
            .. blockingGardens.Select(g =>
                Input.Gardens.FirstOrDefault(i => i.GardenId == g.GardenId)
                ?? new GardenChoiceInput { GardenId = g.GardenId })
        ];
    }

    /// <summary>
    /// Bygger visningsteksten for en modtagerkandidat i valglisten: <c>&lt;e-mail&gt; (&lt;kategori&gt;, &lt;niveau&gt;)</c>,
    /// fx <c>mia@test.dk (Redaktør, Have Arkitekt)</c>. Kategori og niveau kommer fra <c>ToDisplayName()</c>.
    /// E-mailen hentes fra <c>candidateEmails</c>; mangler den, vises "Ukendt medlem".
    /// </summary>
    /// <param name="candidate">Det aktive medlem, som ejerskabet kan overdrages til.</param>
    /// <returns>Teksten til <c>option</c>-elementet, uden "Overdrag ejerskab til".</returns>
    private string CandidateLabel(GardenTransferCandidateDto candidate)
    {
        var email = candidateEmails.GetValueOrDefault(candidate.UserId, "Ukendt medlem");
        return $"{email} ({candidate.Category.ToDisplayName()}, {candidate.Layer.ToDisplayName()})";
    }

    /// <summary>
    /// Oversætter brugerens valg i <c>Input.Gardens</c> til <c>GardenOwnershipResolution</c> pr. blokerende have.
    /// Valget <c>delete</c> kræver, at <c>ConfirmName</c> (trimmet, uden forskel på store/små bogstaver) er lig havens navn,
    /// ellers sættes <c>AccountMessages.GardenDeleteNameMismatch</c>. Valget <c>transfer:&lt;bruger-ID&gt;</c> med et
    /// ikke-tomt bruger-ID giver en overdragelse. Alt andet (også det tomme valg) sætter <c>AccountMessages.GardenChoiceMissing</c>.
    /// Modtagerens gyldighed kontrolleres ikke her, men i <c>IAccountDeletionService</c>.
    /// </summary>
    ///<param name="userId">Bruger-ID til logning.</param>
    /// <param name="resolutions">Valgene pr. have (nøgle = <c>GardenId</c>). Er ufuldstændig, når metoden returnerer <c>false</c>.</param>
    /// <returns><c>true</c>, hvis alle blokerende haver har et gyldigt valg. Ellers <c>false</c>, og <c>message</c> er sat.</returns>
    private bool TryBuildResolutions(string userId, out Dictionary<Guid, GardenOwnershipResolution> resolutions)
    {
        resolutions = [];

        foreach (var garden in blockingGardens)
        {
            var input = Input.Gardens.FirstOrDefault(i => i.GardenId == garden.GardenId);
            var choice = input?.Choice;

            if (choice == DeleteChoice)
            {
                if (!string.Equals(input!.ConfirmName?.Trim(), garden.Name.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    GardenChoiceRejected(Logger, userId, garden.GardenId, "NameMismatch");
                    message = AccountMessages.GardenDeleteNameMismatch(garden.Name);
                    return false;
                }

                resolutions[garden.GardenId] = GardenOwnershipResolution.DeleteForAll();
            }
            else if (choice is not null
                && choice.StartsWith(TransferPrefix, StringComparison.Ordinal)
                && !string.IsNullOrWhiteSpace(choice[TransferPrefix.Length..]))
            {
                resolutions[garden.GardenId] = GardenOwnershipResolution.TransferTo(choice[TransferPrefix.Length..]);
            }
            else
            {
                GardenChoiceRejected(Logger, userId, garden.GardenId, "ChoiceMissing");
                message = AccountMessages.GardenChoiceMissing(garden.Name);
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Formularmodel for sletteformularen (bindes via <c>[SupplyParameterFromForm]</c>). Har ingen valideringsattributter.
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>Brugerens nuværende adgangskode (<c>DataType.Password</c>). Bruges kun, når adgangskode kræves. Intet <c>[Required]</c>: et tomt felt giver "Adgangskoden er forkert".</summary>
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        /// <summary>Gendannelseskode til backup-filen. Bæres i et skjult felt, så den ikke skifter, når en afvist sletning genindlæser siden. Bruges ikke af selve sletningen.</summary>
        public string BackupRecoveryCode { get; set; } = "";

        /// <summary>Ét element pr. blokerende have, i samme rækkefølge som <c>blockingGardens</c>. Bindes fra felterne <c>Input.Gardens[n].*</c>.</summary>
        public List<GardenChoiceInput> Gardens { get; set; } = [];
    }

    /// <summary>
    /// Brugerens valg for én blokerende have. Bindes fra felterne <c>Input.Gardens[n].*</c>.
    /// </summary>
    private sealed class GardenChoiceInput
    {
        /// <summary>Id på den blokerende have (skjult felt).</summary>
        public Guid GardenId { get; set; }

        /// <summary>Tom (intet valgt), <c>transfer:&lt;bruger-ID&gt;</c> (overdrag ejerskab) eller <c>delete</c> (slet haven for alle).</summary>
        public string Choice { get; set; } = "";

        /// <summary>Havens navn, indtastet som bekræftelse. Kræves kun ved <c>delete</c>.</summary>
        public string ConfirmName { get; set; } = "";
    }
}