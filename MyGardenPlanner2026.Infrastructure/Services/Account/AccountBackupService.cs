namespace MyGardenPlanner2026.Infrastructure.Services.Account;

using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Infrastructure.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Standardimplementering af IAccountBackupService. Signatur = Data Protection-token (Protect) over et
/// SHA-256-hash af en KANONISK serialisering af filens øvrige felter (format, version, tidspunkt, e-mail-hash,
/// hash af gendannelseskoden og indhold, personlige data sorteret). Verifikation gen-serialiserer det indlæste
/// indhold på samme måde, så omformatering af filen er uden betydning, mens enhver ændring af indholdet gør
/// signaturen ugyldig. Signaturen dækker e-mail-hashen og kode-hashen, så de ikke kan udskiftes.
///
/// Version 2 (R10.9): filen indeholder hashet af en gendannelseskode, som brugeren opbevarer adskilt fra filen.
/// Version 1 understøttes ikke (ingen produktionsserver; gamle filer er ugyldige, jf. R10.13).
///
/// OBS: Verifikation kræver samme Data Protection-nøglering som ved oprettelsen. Nøgleringen persisteres i
/// admin.DataProtectionKeys (R10.13, krypteret med certifikat i Production) og ApplicationName er fast
/// ("MyGardenPlanner"). Mistes nøgleringen eller certifikatet, kan gamle filer ikke verificeres.
/// </summary>
public sealed class AccountBackupService(
    IDbContextFactory<PlannerDbContext> contextFactory,
    IDataProtectionProvider dataProtectionProvider,
    TimeProvider timeProvider) : IAccountBackupService
{
    public const string FormatName = "MyGardenPlanner.AccountBackup";
    public const int CurrentVersion = 2;

    private const string ProtectorPurpose = "MyGardenPlanner.AccountBackup.v1";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    private static readonly JsonSerializerOptions FileOptions = new(JsonOptions) { WriteIndented = true };

    private readonly IDataProtector protector = dataProtectionProvider.CreateProtector(ProtectorPurpose);

    public async Task<byte[]> CreateAsync(
        string userId, string email, IReadOnlyDictionary<string, string> personalData, string recoveryCode,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentNullException.ThrowIfNull(personalData);
        ArgumentException.ThrowIfNullOrWhiteSpace(recoveryCode);

        var recoveryCodeHash = BackupRecoveryCode.Hash(recoveryCode);
        var payload = new AccountBackupPayload(personalData, await LoadGardensAsync(userId, cancellationToken));
        var createdUtc = timeProvider.GetUtcNow();
        var emailHash = RestoreEmailHasher.Hash(email);

        var hash = ComputeHash(FormatName, CurrentVersion, createdUtc, emailHash, recoveryCodeHash, payload);
        var file = new AccountBackupFile(
            FormatName, CurrentVersion, createdUtc, emailHash, recoveryCodeHash, payload, protector.Protect(hash));

        return JsonSerializer.SerializeToUtf8Bytes(file, FileOptions);
    }

    public AccountBackupVerification Verify(byte[] backupFile, string email)
    {
        ArgumentNullException.ThrowIfNull(backupFile);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        var (file, failure) = ReadAndVerifySignature(backupFile);
        return file is null
            ? Rejected(failure)
            : string.Equals(file.EmailHash, RestoreEmailHasher.Hash(email), StringComparison.Ordinal)
            ? new AccountBackupVerification(AccountBackupStatus.Valid, file.Payload, FingerprintOf(file))
            : Rejected(AccountBackupStatus.EmailMismatch);
    }

    public AccountBackupVerification VerifyWithRecoveryCode(byte[] backupFile, string recoveryCode)
    {
        ArgumentNullException.ThrowIfNull(backupFile);
        ArgumentException.ThrowIfNullOrWhiteSpace(recoveryCode);

        var (file, failure) = ReadAndVerifySignature(backupFile);
        return file is null
            ? Rejected(failure)
            : BackupRecoveryCode.TryNormalize(recoveryCode, out _)
            && HashesMatch(file.RecoveryCodeHash, BackupRecoveryCode.Hash(recoveryCode))
            ? new AccountBackupVerification(AccountBackupStatus.Valid, file.Payload, FingerprintOf(file))
            : Rejected(AccountBackupStatus.RecoveryCodeMismatch);
    }

    public AccountBackupVerification VerifyIntegrity(byte[] backupFile)
    {
        ArgumentNullException.ThrowIfNull(backupFile);

        var (file, failure) = ReadAndVerifySignature(backupFile);
        return file is null
            ? Rejected(failure)
            : new AccountBackupVerification(AccountBackupStatus.Valid, file.Payload, FingerprintOf(file));
    }

    /// <summary>SHA-256 (hex) af signaturen: samme fil (også omformateret) giver samme fingeraftryk.</summary>
    private static string FingerprintOf(AccountBackupFile file) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(file.Signature)));

    private static AccountBackupVerification Rejected(AccountBackupStatus status) => new(status, null);

    private static bool HashesMatch(string actual, string expected) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(actual), Encoding.UTF8.GetBytes(expected));

    /// <summary>Fælles kontrol for begge verifikationer: format, version og signatur (i den rækkefølge).</summary>
    private (AccountBackupFile? File, AccountBackupStatus Failure) ReadAndVerifySignature(byte[] backupFile)
    {
        AccountBackupFile? file;
        try
        {
            file = JsonSerializer.Deserialize<AccountBackupFile>(backupFile, JsonOptions);
        }
        catch (JsonException)
        {
            return (null, AccountBackupStatus.InvalidFormat);
        }

        if (file is null
            || file.Format != FormatName
            || file.Payload?.PersonalData is null
            || file.Payload.Gardens is null
            || string.IsNullOrWhiteSpace(file.EmailHash)
            || string.IsNullOrWhiteSpace(file.Signature))
        {
            return (null, AccountBackupStatus.InvalidFormat);
        }

        // Versionen kontrolleres før kode-hashen, så en version 1-fil (uden kode-hash) giver UnsupportedVersion.
        if (file.Version != CurrentVersion)
        {
            return (null, AccountBackupStatus.UnsupportedVersion);
        }

        if (string.IsNullOrWhiteSpace(file.RecoveryCodeHash))
        {
            return (null, AccountBackupStatus.InvalidFormat);
        }

        var expectedHash = ComputeHash(
            file.Format, file.Version, file.CreatedUtc, file.EmailHash, file.RecoveryCodeHash, file.Payload);

        return SignatureMatches(file.Signature, expectedHash)
            ? (file, AccountBackupStatus.Valid)
            : (null, AccountBackupStatus.InvalidSignature);
    }

    private bool SignatureMatches(string signature, string expectedHash)
    {
        try
        {
            return HashesMatch(protector.Unprotect(signature), expectedHash);
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException)
        {
            return false;
        }
    }

    private static string ComputeHash(
        string format, int version, DateTimeOffset createdUtc, string emailHash, string recoveryCodeHash,
        AccountBackupPayload payload)
    {
        var personalData = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var (key, value) in payload.PersonalData)
        {
            personalData[key] = value;
        }

        var signedPart = new SignedPart(
            format, version, createdUtc, emailHash, recoveryCodeHash, personalData, payload.Gardens);
        var canonicalBytes = JsonSerializer.SerializeToUtf8Bytes(signedPart, JsonOptions);

        return Convert.ToHexStringLower(SHA256.HashData(canonicalBytes));
    }

    private async Task<IReadOnlyList<AccountBackupGarden>> LoadGardensAsync(string userId, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        // Query-filtrene udelader soft-slettede medlemskaber og haver.
        var memberships = await context.GardenMemberships
            .AsNoTracking()
            .Where(m => m.UserId == userId)
            .ToListAsync(cancellationToken);

        if (memberships.Count == 0)
        {
            return [];
        }

        var gardenIds = memberships.Select(m => m.GardenId).ToList();

        var gardens = await context.Gardens
            .AsNoTracking()
            .Where(g => gardenIds.Contains(g.Id))
            .ToListAsync(cancellationToken);

        var entitlements = await context.UserEntitlements
            .AsNoTracking()
            .Where(e => e.UserId == userId && gardenIds.Contains(e.GardenId))
            .ToListAsync(cancellationToken);

        return
        [
            .. memberships
                .Join(gardens, m => m.GardenId, g => g.Id, (m, g) => (Membership: m, Garden: g))
                .OrderBy(x => x.Garden.Id)
                .Select(x =>
                {
                    var entitlement = entitlements.FirstOrDefault(e => e.GardenId == x.Garden.Id);

                    return new AccountBackupGarden(
                        x.Garden.Id, x.Garden.Name, x.Garden.Description, x.Garden.Archived, x.Garden.CreatedAtUtc,
                        x.Membership.IsOwner, x.Membership.Layer, x.Membership.Category, x.Membership.JoinedAtUtc,
                        entitlement is null
                            ? null
                            : new AccountBackupEntitlement(
                                entitlement.Layer, entitlement.Category, entitlement.BillingCycle, entitlement.ValidToUtc,
                                entitlement.IsTrial, entitlement.ExtraBedProposalsCount, entitlement.ExtraPlannedBedsCount,
                                entitlement.ExtraCategoryAArtifactsCount, entitlement.ExtraCategoryBArtifactsCount));
                })
        ];
    }

    /// <summary>Det signerede indhold i kanonisk form (personlige data sorteret). Rækkefølgen af felter er fast.</summary>
    private sealed record SignedPart(
        string Format,
        int Version,
        DateTimeOffset CreatedUtc,
        string EmailHash,
        string RecoveryCodeHash,
        SortedDictionary<string, string> PersonalData,
        IReadOnlyList<AccountBackupGarden> Gardens);
}