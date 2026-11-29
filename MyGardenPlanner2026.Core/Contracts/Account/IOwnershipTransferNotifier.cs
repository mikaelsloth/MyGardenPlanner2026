namespace MyGardenPlanner2026.Core.Contracts.Account;

/// <summary>Sender notifikationer til nye ejere efter en ejerskabsoverdragelse ved kontosletning.</summary>
public interface IOwnershipTransferNotifier
{
    /// <summary>
    /// Sender én mail pr. notifikation. En mail, der ikke kan sendes, logges og stopper ikke de øvrige.
    /// </summary>
    Task NotifyAsync(IReadOnlyList<OwnershipTransferNotice> notices, CancellationToken cancellationToken = default);
}