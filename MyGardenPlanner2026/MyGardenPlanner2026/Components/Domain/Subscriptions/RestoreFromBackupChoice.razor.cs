namespace MyGardenPlanner2026.Components.Domain.Subscriptions;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Entities.Common;

/// <summary>
/// Gendannelse af en have fra en backup-fil som del af et køb (R10.12b). Brugeren uploader filen; den bekræftede
/// e-mail prøves automatisk, ellers dokumenteres ejerskab med gendannelseskode eller engangskode (R10.9). Filen,
/// beviset og havelisten ligger i <see cref="BackupImportSession"/> (ejet af siden). Haver, hvis tidligere niveau
/// ikke dækkes af det valgte køb (GardenRestoreCoverage), er deaktiveret med en opgraderingsbesked.
/// </summary>
public partial class RestoreFromBackupChoice
{
    private const long MaxFileBytes = 5 * 1024 * 1024;

    private const string InvalidFileMessage = "Filen er ikke en gyldig backup-fil, eller den er blevet ændret.";
    private const string LockedMessage = "For mange forkerte koder i alt for denne fil. Brug gendannelseskoden.";

    /// <summary>Valgt måde at dokumentere ejerskab af backup-filen på.</summary>
    private enum ProofChoice
    {
        /// <summary>Intet valgt.</summary>
        None,
        /// <summary>Brugeren har gendannelseskoden.</summary>
        RecoveryCode,
        /// <summary>Engangskode sendes til filens oprindelige e-mail.</summary>
        OriginalEmail,
        /// <summary>Brugeren indtaster den oprindelige e-mail og får koden på sin nuværende.</summary>
        TypedEmail
    }

    private ProofChoice proofChoice;
    private bool codeSent;
    private bool isBusy;
    private string recoveryCodeInput = string.Empty;
    private string typedOriginalEmail = string.Empty;
    private string challengeCodeInput = string.Empty;
    private string? errorMessage;
    private string? infoMessage;

    [Inject] private IBackupImportService ImportService { get; set; } = default!;
    [Inject] private IBackupEmailChallengeService ChallengeService { get; set; } = default!;
    [Inject] private ILogger<RestoreFromBackupChoice> Logger { get; set; } = default!;

    [LoggerMessage(EventId = 1248, Level = LogLevel.Error, Message = "Backup-fil kunne ikke læses for bruger '{UserId}'.")]
    static partial void BackupFileReadFailed(ILogger logger, string UserId, Exception exception);

    [LoggerMessage(EventId = 1249, Level = LogLevel.Information, Message = "Backup-fil afvist for bruger '{UserId}': {Size} bytes overskrider grænsen.")]
    static partial void BackupFileTooLarge(ILogger logger, string UserId, long Size);

    /// <summary>Tilstand for upload og haveliste. Ejes af siden.</summary>
    [Parameter, EditorRequired] public BackupImportSession Session { get; set; } = default!;

    /// <summary>Den indloggede brugers id.</summary>
    [Parameter, EditorRequired] public string UserId { get; set; } = default!;

    /// <summary>Brugerens BEKRÆFTEDE e-mail.</summary>
    [Parameter, EditorRequired] public string Email { get; set; } = default!;

    /// <summary>Det valgte købs niveau, som skal dække havens tidligere niveau.</summary>
    [Parameter, EditorRequired] public GardenAccessLevel SelectedLayer { get; set; }

    /// <summary>Det valgte købs adgangskategori, som skal dække havens tidligere kategori.</summary>
    [Parameter, EditorRequired] public AccessCategory SelectedCategory { get; set; }

    /// <summary>Rejses ved filvalg, fjernelse af filen, valg af have og fortrydelse af valget.</summary>
    [Parameter] public EventCallback OnSelectionChanged { get; set; }

    /// <summary>Rejses ved klik på "Ændr abonnement" (tilbage til valg af abonnement).</summary>
    [Parameter] public EventCallback OnChangeSubscription { get; set; }

    /// <summary>Angiver, om der er en fil, som endnu ikke har givet en gyldig preview.</summary>
    /// <exception cref="NullReferenceException">Hvis <see cref="Session"/> ikke er sat.</exception>
    private bool NeedsProof => Session.File is not null && Session.Preview is null;

    /// <summary>Håndterer filvalg og underretter siden.</summary>
    /// <param name="e">Argumenter fra <c>InputFile</c>.</param>
    /// <returns>En task, der afsluttes, når filen er behandlet, og siden er underrettet.</returns>
    /// <exception cref="NullReferenceException">Hvis <paramref name="e"/> er <c>null</c>.</exception>
    /// <exception cref="Exception">Fejl fra <see cref="UseFileAsync"/> eller sidens callback videregives.</exception>
    private async Task HandleFileSelectedAsync(InputFileChangeEventArgs e)
    {
        if (e.FileCount > 0)
        {
            await UseFileAsync(e.File);
        }

        await OnSelectionChanged.InvokeAsync();
    }

    /// <summary>Indlæser filen og gentegner komponenten. Internal af hensyn til test.</summary>
    /// <param name="file">Den valgte fil.</param>
    /// <returns>En task, der afsluttes, når filen er indlæst og vist.</returns>
    /// <exception cref="NullReferenceException">Hvis <paramref name="file"/> er <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">Hvis metoden kaldes uden for rendererens dispatcher.</exception>
    /// <exception cref="Exception">Fejl fra <see cref="LoadFileAsync"/> videregives.</exception>
    internal async Task UseFileAsync(IBrowserFile file)
    {
        await LoadFileAsync(file);

        // Kaldes både fra InputFile-eventet (hvor Blazor selv renderer) og direkte fra tests: sørg for, at
        // resultatet (valgmuligheder, haveliste eller fejl) altid tegnes.
        StateHasChanged();
    }

    /// <summary>
    /// Nulstiller tilstanden, læser filen (højst 5 MB) og prøver den bekræftede e-mail som bevis.
    /// For store eller ulæselige filer giver en fejlbesked.
    /// </summary>
    /// <param name="file">Den valgte fil.</param>
    /// <returns>En task, der afsluttes efter preview eller afvisning.</returns>
    /// <exception cref="NullReferenceException">Hvis <paramref name="file"/> eller <see cref="Session"/> er <c>null</c>.</exception>
    /// <exception cref="OperationCanceledException">Hvis overførslen afbrydes. Fanges ikke.</exception>
    /// <exception cref="Exception">Andre fejl end <see cref="IOException"/> fra læsningen og fejl fra preview videregives.</exception>
    private async Task LoadFileAsync(IBrowserFile file)
    {
        ClearMessages();
        ResetProofState();
        Session.Reset();

        if (file.Size > MaxFileBytes)
        {
            BackupFileTooLarge(Logger, UserId, file.Size);
            errorMessage = "Filen er for stor. Backup-filer må højst fylde 5 MB.";
            return;
        }

        isBusy = true;
        try
        {
            await using var stream = file.OpenReadStream(MaxFileBytes);
            using var buffer = new MemoryStream();
            await stream.CopyToAsync(buffer);
            Session.File = buffer.ToArray();
            Session.FileName = file.Name;
        }
        catch (IOException ex)
        {
            BackupFileReadFailed(Logger, UserId, ex);
            Session.Reset();
            errorMessage = "Filen kunne ikke læses.";
            return;
        }
        finally
        {
            isBusy = false;
        }

        await PreviewAsync(BackupImportProof.UsingConfirmedEmail(), automatic: true);
    }

    /// <summary>Fjerner filen og al tilhørende tilstand og underretter siden.</summary>
    /// <returns>Sidens callback-task.</returns>
    /// <exception cref="Exception">Fejl fra sidens callback videregives.</exception>
    private Task ResetFileAsync()
    {
        ClearMessages();
        ResetProofState();
        Session.Reset();
        return OnSelectionChanged.InvokeAsync();
    }

    /// <summary>Vælger bevismetode, skjuler kodefeltet og rydder beskeder.</summary>
    /// <param name="choice">Den valgte metode.</param>
    private void ChooseProof(ProofChoice choice)
    {
        proofChoice = choice;
        codeSent = false;
        challengeCodeInput = string.Empty;
        ClearMessages();
    }

    /// <summary>Prøver gendannelseskoden som bevis. Tom kode giver en fejlbesked.</summary>
    /// <returns>En task for preview, eller en afsluttet task ved tom kode.</returns>
    /// <exception cref="Exception">Fejl fra <see cref="PreviewAsync"/> videregives.</exception>
    private Task SubmitRecoveryCodeAsync()
    {
        if (string.IsNullOrWhiteSpace(recoveryCodeInput))
        {
            errorMessage = "Angiv gendannelseskoden.";
            return Task.CompletedTask;
        }

        ClearMessages();
        return PreviewAsync(BackupImportProof.UsingRecoveryCode(recoveryCodeInput), automatic: false);
    }

    /// <summary>Beder om en engangskode til filens oprindelige e-mail.</summary>
    /// <returns>En task for anmodningen.</returns>
    /// <exception cref="Exception">Fejl fra <see cref="RequestCodeAsync"/> videregives.</exception>
    private Task SendOriginalCodeAsync() => RequestCodeAsync(BackupChallengeDelivery.OriginalEmail, null);

    /// <summary>Beder om en engangskode til den nuværende e-mail, efter at den oprindelige er indtastet.</summary>
    /// <returns>En task for anmodningen, eller en afsluttet task ved tomt felt.</returns>
    /// <exception cref="Exception">Fejl fra <see cref="RequestCodeAsync"/> videregives.</exception>
    private Task SendTypedCodeAsync()
    {
        if (string.IsNullOrWhiteSpace(typedOriginalEmail))
        {
            errorMessage = "Angiv den oprindelige e-mailadresse.";
            return Task.CompletedTask;
        }

        return RequestCodeAsync(BackupChallengeDelivery.CurrentEmailAfterTypingOriginal, typedOriginalEmail);
    }

    /// <summary>Udsteder en engangskode og viser resultatet. Gør intet uden en fil.</summary>
    /// <param name="delivery">Hvor koden sendes hen.</param>
    /// <param name="typedEmail">Indtastet oprindelig e-mail, ellers <c>null</c>.</param>
    /// <returns>En task, der afsluttes, når anmodningen er besvaret.</returns>
    /// <exception cref="ArgumentException">Hvis <see cref="UserId"/> eller <see cref="Email"/> er tom.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Hvis <paramref name="delivery"/> er ukendt.</exception>
    /// <exception cref="Exception">Database- og mailfejl, som servicen ikke håndterer, videregives.</exception>
    private async Task RequestCodeAsync(BackupChallengeDelivery delivery, string? typedEmail)
    {
        if (Session.File is null)
        {
            return;
        }

        ClearMessages();
        isBusy = true;
        try
        {
            var result = await ChallengeService.RequestCodeAsync(UserId, Email, Session.File, delivery, typedEmail);
            if (result.IsSent)
            {
                codeSent = true;
                infoMessage = delivery == BackupChallengeDelivery.OriginalEmail
                    ? "Vi har sendt en engangskode til den oprindelige e-mailadresse. Indtast den herunder."
                    : "Vi har sendt en engangskode til din nuværende e-mailadresse. Indtast den herunder.";
            }
            else
            {
                errorMessage = RequestMessage(result.Status);
            }
        }
        finally
        {
            isBusy = false;
        }
    }

    /// <summary>Kontrollerer den indtastede engangskode og henter preview, hvis den godkendes.</summary>
    /// <returns>En task, der afsluttes efter kontrol og eventuel preview.</returns>
    /// <exception cref="ArgumentException">Hvis <see cref="UserId"/> er tom.</exception>
    /// <exception cref="ArgumentNullException">Hvis filen fjernes, før preview startes.</exception>
    /// <exception cref="Exception">Databasefejl videregives.</exception>
    private async Task VerifyCodeAsync()
    {
        if (Session.File is null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(challengeCodeInput))
        {
            errorMessage = "Angiv engangskoden.";
            return;
        }

        ClearMessages();
        isBusy = true;
        try
        {
            var result = await ChallengeService.VerifyCodeAsync(UserId, Session.File, challengeCodeInput);
            switch (result.Status)
            {
                case BackupChallengeVerifyStatus.Verified:
                    break;
                case BackupChallengeVerifyStatus.InvalidCode:
                    errorMessage = result.RemainingAttempts > 0
                        ? $"Forkert kode. Du har {result.RemainingAttempts} forsøg tilbage."
                        : "Forkert kode. Du har ingen forsøg tilbage. Brug gendannelseskoden.";
                    return;
                case BackupChallengeVerifyStatus.Locked:
                    errorMessage = LockedMessage;
                    return;
                case BackupChallengeVerifyStatus.NoActiveCode:
                    codeSent = false;
                    errorMessage = "Der er ingen aktiv engangskode. Bed om en ny.";
                    return;
                default:
                    Session.Reset();
                    ResetProofState();
                    errorMessage = InvalidFileMessage;
                    return;
            }
        }
        finally
        {
            isBusy = false;
        }

        await PreviewAsync(BackupImportProof.UsingEmailChallenge(), automatic: false);
    }

    /// <summary>Verificerer fil og bevis og gemmer resultatet i <see cref="Session"/>.</summary>
    /// <param name="proof">Beviset, der prøves.</param>
    /// <param name="automatic"><c>true</c> ved det automatiske e-mailforsøg, hvor afvisning ikke vises som fejl.</param>
    /// <returns>En task, der afsluttes, når tilstanden er opdateret.</returns>
    /// <exception cref="ArgumentException">Hvis <see cref="UserId"/> eller <see cref="Email"/> er tom.</exception>
    /// <exception cref="ArgumentNullException">Hvis <see cref="BackupImportSession.File"/> er <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Hvis bevistypen er ukendt.</exception>
    /// <exception cref="Exception">Databasefejl videregives.</exception>
    private async Task PreviewAsync(BackupImportProof proof, bool automatic)
    {
        isBusy = true;
        try
        {
            var preview = await ImportService.PreviewAsync(UserId, Email, Session.File!, proof);
            switch (preview.Status)
            {
                case BackupImportPreviewStatus.Ready:
                    Session.Proof = proof;
                    Session.Preview = preview;
                    Session.SelectedGardenId = null;
                    ClearMessages();
                    break;
                case BackupImportPreviewStatus.InvalidFile:
                    Session.Reset();
                    ResetProofState();
                    errorMessage = InvalidFileMessage;
                    break;
                default:
                    Session.Proof = null;
                    Session.Preview = null;
                    if (!automatic)
                    {
                        errorMessage = proof.Kind == BackupImportProofKind.RecoveryCode
                            ? "Gendannelseskoden passer ikke til filen."
                            : "Engangskoden er ikke bekræftet eller er udløbet.";
                    }

                    break;
            }
        }
        finally
        {
            isBusy = false;
        }
    }

    /// <summary>Vælger en have og underretter siden.</summary>
    /// <param name="gardenId">Id på haven i backuppen.</param>
    /// <returns>Sidens callback-task.</returns>
    /// <exception cref="Exception">Fejl fra sidens callback videregives.</exception>
    private Task SelectGardenAsync(Guid gardenId)
    {
        Session.SelectedGardenId = gardenId;
        return OnSelectionChanged.InvokeAsync();
    }

    /// <summary>Fortryder havevalget og underretter siden.</summary>
    /// <returns>Sidens callback-task.</returns>
    /// <exception cref="Exception">Fejl fra sidens callback videregives.</exception>
    private Task ClearSelectionAsync()
    {
        Session.ClearSelection();
        return OnSelectionChanged.InvokeAsync();
    }

    /// <summary>Rydder fejl- og infobesked.</summary>
    private void ClearMessages()
    {
        errorMessage = null;
        infoMessage = null;
    }

    /// <summary>Nulstiller bevisvalg, kodestatus og indtastede værdier.</summary>
    private void ResetProofState()
    {
        proofChoice = ProofChoice.None;
        codeSent = false;
        recoveryCodeInput = string.Empty;
        typedOriginalEmail = string.Empty;
        challengeCodeInput = string.Empty;
    }

    /// <summary>Angiver, om haven kan gendannes fra backuppen, uanset det valgte køb.</summary>
    /// <param name="garden">Haven fra preview.</param>
    /// <returns><c>true</c> ved status Importable eller RestorableFromDatabase.</returns>
    /// <exception cref="NullReferenceException">Hvis <paramref name="garden"/> er <c>null</c>.</exception>
    private static bool IsCandidate(BackupImportGardenItem garden) =>
            garden.Status is BackupGardenImportStatus.Importable or BackupGardenImportStatus.RestorableFromDatabase;

    /// <summary>Angiver, om det valgte niveau og den valgte kategori dækker haven.</summary>
    /// <param name="garden">Haven fra preview.</param>
    /// <returns><c>true</c>, hvis købet dækker haven.</returns>
    /// <exception cref="NullReferenceException">Hvis <paramref name="garden"/> er <c>null</c>.</exception>
    private bool IsCovered(BackupImportGardenItem garden) =>
        GardenRestoreCoverage.Covers(SelectedLayer, SelectedCategory, garden.RequiredLayer, garden.RequiredCategory);

    /// <summary>Angiver, om haven kan vælges.</summary>
    /// <param name="garden">Haven fra preview.</param>
    /// <returns><c>true</c>, hvis haven er kandidat og dækket af købet.</returns>
    /// <exception cref="NullReferenceException">Hvis <paramref name="garden"/> er <c>null</c>.</exception>
    private bool IsSelectable(BackupImportGardenItem garden) => IsCandidate(garden) && IsCovered(garden);

    /// <summary>Danner teksten for det krævede niveau og den krævede kategori.</summary>
    /// <param name="garden">Haven fra preview.</param>
    /// <returns>Fx "Bed Designer / Redaktør".</returns>
    /// <exception cref="NullReferenceException">Hvis <paramref name="garden"/> er <c>null</c>.</exception>
    private static string RequiredLabel(BackupImportGardenItem garden) =>
        $"{garden.RequiredLayer.ToDisplayName()} / {garden.RequiredCategory.ToDisplayName()}";

    /// <summary>Finder hjælpeteksten ud fra havens status.</summary>
    /// <param name="garden">Haven fra preview.</param>
    /// <returns>Dansk hjælpetekst.</returns>
    /// <exception cref="NullReferenceException">Hvis <paramref name="garden"/> er <c>null</c>.</exception>
    private static string HintFor(BackupImportGardenItem garden) => garden.Status switch
    {
        BackupGardenImportStatus.Importable => "Kan gendannes fra backuppen.",
        BackupGardenImportStatus.RestorableFromDatabase =>
            "Findes også som gemt have. Gendannelse fra backup erstatter den gemte kopi.",
        BackupGardenImportStatus.ExistsOverwritable => "Haven findes allerede på din konto.",
        BackupGardenImportStatus.NotOwnedInBackup =>
            "Du var ikke ejer af haven. Kun haver, du var ejer af, kan gendannes.",
        _ => "Haven kan ikke gendannes fra denne backup."
    };

    /// <summary>Oversætter status for en afvist kodeanmodning til en fejlbesked.</summary>
    /// <param name="status">Status fra servicen.</param>
    /// <returns>Dansk fejlbesked. Ukendte værdier giver en generel besked.</returns>
    private static string RequestMessage(BackupChallengeRequestStatus status) => status switch
    {
        BackupChallengeRequestStatus.InvalidFile => InvalidFileMessage,
        BackupChallengeRequestStatus.OriginalEmailMissing =>
            "Filen indeholder ingen oprindelig e-mailadresse. Brug gendannelseskoden.",
        BackupChallengeRequestStatus.OriginalEmailMismatch => "Den indtastede e-mailadresse passer ikke til filen.",
        BackupChallengeRequestStatus.Locked => LockedMessage,
        BackupChallengeRequestStatus.UserThrottled =>
            "Du har bedt om for mange koder i den seneste time. Prøv igen senere.",
        BackupChallengeRequestStatus.TargetThrottled =>
            "Der er sendt for mange koder til den e-mailadresse i det seneste døgn. Prøv igen senere.",
        BackupChallengeRequestStatus.SendFailed => "Engangskoden kunne ikke sendes. Prøv igen senere.",
        _ => "Engangskoden kunne ikke udstedes."
    };
}