namespace MyGardenPlanner2026.Core.Contracts.Account;

using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Core.Entities.Layer1;

/// <summary>
/// Gendannelse af én have fra en backup som del af et betalt køb (R10.12). <paramref name="Email"/> skal være
/// brugerens bekræftede e-mail. Layer/Category/BillingCycle/tilkøb er det, brugeren har købt.
/// /// <paramref name="CheckoutDraftId"/> er en evt. gemt checkout-kladde, som slettes atomisk sammen med gendannelsen.
/// </summary>
public sealed record BackupGardenImportRequestDto(
    string UserId,
    string Email,
    byte[] BackupFile,
    BackupImportProof Proof,
    Guid GardenId,
    GardenAccessLevel Layer,
    AccessCategory Category,
    BillingCycle BillingCycle,
    IReadOnlyDictionary<Guid, int> AddOnQuantities,
    Guid? CheckoutDraftId = null);

/// <summary>Overskrivning af en eksisterende have, brugeren ejer, med oplysningerne i en backup (ingen betaling).</summary>
public sealed record BackupGardenOverwriteRequestDto(
    string UserId,
    string Email,
    byte[] BackupFile,
    BackupImportProof Proof,
    Guid GardenId);