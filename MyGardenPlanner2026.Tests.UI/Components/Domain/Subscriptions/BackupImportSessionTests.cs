namespace MyGardenPlanner2026.Tests.UI.Components.Domain.Subscriptions;

using FluentAssertions;
using MyGardenPlanner2026.Components.Domain.Subscriptions;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Entities.Common;
using Xunit;

public class BackupImportSessionTests
{
    private static BackupImportGardenItem Item(Guid id) =>
        new(id, "Rosenhaven", null, false, DateTimeOffset.UtcNow, GardenAccessLevel.BedDesigner,
            AccessCategory.Administrator, BackupGardenImportStatus.Importable, null);

    [Fact]
    public void SelectedGarden_IsTheItemWithTheSelectedId()
    {
        var id = Guid.NewGuid();
        var session = new BackupImportSession
        {
            Preview = new BackupImportPreview(BackupImportPreviewStatus.Ready, [Item(Guid.NewGuid()), Item(id)]),
            SelectedGardenId = id
        };

        session.SelectedGarden!.GardenId.Should().Be(id);
    }

    [Fact]
    public void SelectedGarden_IsNullWithoutPreviewOrSelection()
    {
        new BackupImportSession { SelectedGardenId = Guid.NewGuid() }.SelectedGarden.Should().BeNull();
        new BackupImportSession
        {
            Preview = new BackupImportPreview(BackupImportPreviewStatus.Ready, [Item(Guid.NewGuid())])
        }.SelectedGarden.Should().BeNull();
    }

    [Fact]
    public void ClearSelection_KeepsTheFileAndPreview()
    {
        var id = Guid.NewGuid();
        var session = new BackupImportSession
        {
            File = [1],
            Preview = new BackupImportPreview(BackupImportPreviewStatus.Ready, [Item(id)]),
            SelectedGardenId = id
        };

        session.ClearSelection();

        session.SelectedGardenId.Should().BeNull();
        session.File.Should().NotBeNull();
        session.Preview.Should().NotBeNull();
    }

    [Fact]
    public void Reset_ClearsEverything()
    {
        var session = new BackupImportSession
        {
            FileName = "backup.json",
            File = [1],
            Proof = BackupImportProof.UsingConfirmedEmail(),
            Preview = new BackupImportPreview(BackupImportPreviewStatus.Ready, []),
            SelectedGardenId = Guid.NewGuid()
        };

        session.Reset();

        session.FileName.Should().BeNull();
        session.File.Should().BeNull();
        session.Proof.Should().BeNull();
        session.Preview.Should().BeNull();
        session.SelectedGardenId.Should().BeNull();
    }
}