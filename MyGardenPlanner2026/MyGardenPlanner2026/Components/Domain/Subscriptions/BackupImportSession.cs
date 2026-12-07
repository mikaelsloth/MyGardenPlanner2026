namespace MyGardenPlanner2026.Components.Domain.Subscriptions;

using MyGardenPlanner2026.Core.Contracts.Account;

/// <summary>
/// Tilstand for gendannelse fra backup på checkout-siden (R10.12b). Ejes af siden, så den uploadede fil, beviset og
/// havelisten overlever, når brugeren skifter til "Ændr abonnement" og tilbage (komponenten genskabes).
/// </summary>
public sealed class BackupImportSession
{
    public string? FileName { get; set; }
    public byte[]? File { get; set; }

    /// <summary>Beviset, som gav en gyldig preview.</summary>
    public BackupImportProof? Proof { get; set; }

    public BackupImportPreview? Preview { get; set; }
    public Guid? SelectedGardenId { get; set; }

    public BackupImportGardenItem? SelectedGarden =>
        SelectedGardenId is { } id ? Preview?.Gardens.FirstOrDefault(g => g.GardenId == id) : null;

    public void ClearSelection() => SelectedGardenId = null;

    public void Reset()
    {
        FileName = null;
        File = null;
        Proof = null;
        Preview = null;
        SelectedGardenId = null;
    }
}