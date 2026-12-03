namespace MyGardenPlanner2026.Core.Contracts.Account;

/// <summary>
/// Opretter og verificerer signerede backup-filer med brugerens data (R10.2). Der er endnu ingen
/// import: Verify og VerifyWithRecoveryCode er beregnet til en senere importer, som SKAL angive den nye
/// brugers BEKRÆFTEDE e-mail.
/// </summary>
public interface IAccountBackupService
{
    /// <summary>
    /// Bygger en signeret backup-fil (UTF-8 JSON, version 2). <paramref name="personalData"/> er brugerens
    /// personlige data (samme indhold som PersonalData.json); haverne læses fra databasen. Filen bindes til
    /// <paramref name="email"/> via et hash og indeholder et hash af <paramref name="recoveryCode"/>
    /// (BackupRecoveryCode). Kaster ArgumentException ved en kode med ugyldigt format.
    /// </summary>
    Task<byte[]> CreateAsync(
        string userId, string email, IReadOnlyDictionary<string, string> personalData, string recoveryCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Verificerer en backup-fil mod <paramref name="email"/>: format, version, signatur og e-mail (i den
    /// rækkefølge). Kaster aldrig på ugyldigt indhold, men returnerer en status.
    /// </summary>
    AccountBackupVerification Verify(byte[] backupFile, string email);

    /// <summary>
    /// Verificerer en backup-fil mod en gendannelseskode: format, version, signatur og kode (i den
    /// rækkefølge). E-mailbindingen ignoreres. Koden normaliseres (bindestreger, mellemrum og
    /// versalfølsomhed er uden betydning). Kaster aldrig på ugyldigt indhold, men returnerer en status.
    /// </summary>
    AccountBackupVerification VerifyWithRecoveryCode(byte[] backupFile, string recoveryCode);

    /// <summary>
    /// Verificerer kun filens integritet: format, version og signatur (ingen e-mail eller kode). Bruges af
    /// engangskode-flowet (R10.9a), som selv afgør, hvem der må bruge filen. Fingeraftrykket binder en kode til én fil.
    /// Kaster aldrig på ugyldigt indhold, men returnerer en status.
    /// </summary>
    AccountBackupVerification VerifyIntegrity(byte[] backupFile);
}