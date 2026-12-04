namespace MyGardenPlanner2026.Core.Contracts.Account;

using MyGardenPlanner2026.Core.Contracts.Onboarding;

/// <summary>
/// Import af haver fra en signeret backup-fil (R10.12). Filens entitlement bruges aldrig: adgangen til en
/// gendannet have kommer fra det køb, brugeren gennemfører (som ved gendannelse fra databasen, R10.1d).
/// Layer 2/3-indhold findes endnu ikke i backuppen (version 2: profil og haver).
/// </summary>
public interface IBackupImportService
{
    /// <summary>
    /// Verificerer filen og beviset og viser, hvad der kan gøres med hver have. Ændrer intet og forbruger ikke
    /// engangskoden.
    /// </summary>
    Task<BackupImportPreview> PreviewAsync(
        string userId, string email, byte[] backupFile, BackupImportProof proof,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gendanner én have fra filen som del af et betalt køb: opretter haven med dens oprindelige Id og filens
    /// værdier, gør brugeren til ejer med det KØBTE Layer/Category og opretter et nyt entitlement fra købet.
    /// Er haven soft-slettet med en gyldig gendannelsesbillet, erstattes DB-kopien. Kaster InvalidOperationException
    /// (uden ændringer), hvis filen eller beviset er ugyldigt, haven ikke findes i filen, brugeren ikke var ejer,
    /// købet ikke dækker, eller haven ikke kan gendannes.
    /// </summary>
    Task<PaidGardenProvisionResultDto> ImportGardenAsync(
        BackupGardenImportRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Overskriver navn, beskrivelse og arkiveret-flag på en aktiv have, brugeren er ejer af, med filens værdier.
    /// Kaster InvalidOperationException (uden ændringer) ved ugyldig fil/bevis, eller hvis haven ikke findes i filen,
    /// ikke er aktiv eller ikke ejes af brugeren.
    /// </summary>
    Task OverwriteGardenAsync(
        BackupGardenOverwriteRequestDto request, CancellationToken cancellationToken = default);
}