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

    private enum ProofChoice
    {
        None,
        RecoveryCode,
        OriginalEmail,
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

    [Parameter, EditorRequired] public BackupImportSession Session { get; set; } = default!;
    [Parameter, EditorRequired] public string UserId { get; set; } = default!;

    /// <summary>Brugerens BEKRÆFTEDE e-mail.</summary>
    [Parameter, EditorRequired] public string Email { get; set; } = default!;

    /// <summary>Det valgte købs niveau, som skal dække havens tidligere niveau.</summary>
    [Parameter, EditorRequired] public GardenAccessLevel SelectedLayer { get; set; }

    [Parameter, EditorRequired] public AccessCategory SelectedCategory { get; set; }

    /// <summary>Rejses, når valget af have ændres (eller ryddes), så siden kan opdatere de øvrige valg.</summary>
    [Parameter] public EventCallback OnSelectionChanged { get; set; }

    /// <summary>Rejses ved klik på "Ændr abonnement" (tilbage til valg af abonnement).</summary>
    [Parameter] public EventCallback OnChangeSubscription { get; set; }

    private bool NeedsProof => Session.File is not null && Session.Preview is null;

    private async Task HandleFileSelectedAsync(InputFileChangeEventArgs e)
    {
        if (e.FileCount > 0)
        {
            await UseFileAsync(e.File);
        }

        await OnSelectionChanged.InvokeAsync();
    }

    internal async Task UseFileAsync(IBrowserFile file)
    {
        await LoadFileAsync(file);

        // Kaldes både fra InputFile-eventet (hvor Blazor selv renderer) og direkte fra tests: sørg for, at
        // resultatet (valgmuligheder, haveliste eller fejl) altid tegnes.
        StateHasChanged();
    }

    private async Task LoadFileAsync(IBrowserFile file)
    {
        ClearMessages();
        ResetProofState();
        Session.Reset();

        if (file.Size > MaxFileBytes)
        {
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
        catch (IOException)
        {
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

    private Task ResetFileAsync()
    {
        ClearMessages();
        ResetProofState();
        Session.Reset();
        return OnSelectionChanged.InvokeAsync();
    }

    private void ChooseProof(ProofChoice choice)
    {
        proofChoice = choice;
        codeSent = false;
        challengeCodeInput = string.Empty;
        ClearMessages();
    }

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

    private Task SendOriginalCodeAsync() => RequestCodeAsync(BackupChallengeDelivery.OriginalEmail, null);

    private Task SendTypedCodeAsync()
    {
        if (string.IsNullOrWhiteSpace(typedOriginalEmail))
        {
            errorMessage = "Angiv den oprindelige e-mailadresse.";
            return Task.CompletedTask;
        }

        return RequestCodeAsync(BackupChallengeDelivery.CurrentEmailAfterTypingOriginal, typedOriginalEmail);
    }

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

    private Task SelectGardenAsync(Guid gardenId)
    {
        Session.SelectedGardenId = gardenId;
        return OnSelectionChanged.InvokeAsync();
    }

    private Task ClearSelectionAsync()
    {
        Session.ClearSelection();
        return OnSelectionChanged.InvokeAsync();
    }

    private void ClearMessages()
    {
        errorMessage = null;
        infoMessage = null;
    }

    private void ResetProofState()
    {
        proofChoice = ProofChoice.None;
        codeSent = false;
        recoveryCodeInput = string.Empty;
        typedOriginalEmail = string.Empty;
        challengeCodeInput = string.Empty;
    }

    private static bool IsCandidate(BackupImportGardenItem garden) =>
        garden.Status is BackupGardenImportStatus.Importable or BackupGardenImportStatus.RestorableFromDatabase;

    private bool IsCovered(BackupImportGardenItem garden) =>
        GardenRestoreCoverage.Covers(SelectedLayer, SelectedCategory, garden.RequiredLayer, garden.RequiredCategory);

    private bool IsSelectable(BackupImportGardenItem garden) => IsCandidate(garden) && IsCovered(garden);

    private static string RequiredLabel(BackupImportGardenItem garden) =>
        $"{garden.RequiredLayer.ToDisplayName()} / {garden.RequiredCategory.ToDisplayName()}";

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