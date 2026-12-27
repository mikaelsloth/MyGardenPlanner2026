namespace MyGardenPlanner2026.Components.Domain.Subscriptions;

using MyGardenPlanner2026.Core.Contracts.Account;

/// <summary>
/// Tilstand for gendannelse fra backup på checkout-siden (R10.12b). Ejes af siden, så den uploadede fil, beviset og
/// havelisten overlever, når brugeren skifter til "Ændr abonnement" og tilbage (komponenten genskabes).
/// </summary>
public sealed class BackupImportSession
{
    /// <summary>Den uploadede fils navn.</summary>
    public string? FileName { get; set; }

    /// <summary>Den uploadede fils indhold.</summary>
    public byte[]? File { get; set; }

    /// <summary>Beviset, som gav en gyldig preview.</summary>
    public BackupImportProof? Proof { get; set; }

    /// <summary>Seneste gyldige preview.</summary>
    public BackupImportPreview? Preview { get; set; }

    /// <summary>Id på den valgte have, ellers <c>null</c>.</summary>
    public Guid? SelectedGardenId { get; set; }

    /// <summary>Den valgte have i preview, ellers <c>null</c>.</summary>
    public BackupImportGardenItem? SelectedGarden => SelectedGardenId is { } id ? Preview?.Gardens.FirstOrDefault(g => g.GardenId == id) : null;

    /// <summary>Fjerner havevalget.</summary>
    public void ClearSelection() => SelectedGardenId = null;

    /// <summary>Rydder fil, bevis, preview og valg.</summary>
    public void Reset()
    {
        FileName = null;
        File = null;
        Proof = null;
        Preview = null;
        SelectedGardenId = null;
    }
}