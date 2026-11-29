namespace MyGardenPlanner2026.Core.Contracts.Account;

/// <summary>
/// En notifikation til en ny ejer af en have, når den tidligere eneste ejer har slettet sin konto og
/// overdraget ejerskabet (R10.1a). <paramref name="FormerOwnerEmail"/> er null, hvis den slettede
/// brugers e-mail ikke var kendt.
/// </summary>
public sealed record OwnershipTransferNotice(
    Guid GardenId, string GardenName, string RecipientUserId, string RecipientEmail, string? FormerOwnerEmail);