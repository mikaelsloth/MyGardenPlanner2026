namespace MyGardenPlanner2026.Tests.UI.Components.Domain.Subscriptions;

using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using MyGardenPlanner2026.Components.Domain.Subscriptions;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Entities.Common;
using NSubstitute;
using Xunit;

public class RestoreFromBackupChoiceTests : BunitContext
{
    private const string UserId = "user-1";
    private const string Email = "bruger@example.dk";

    private readonly IBackupImportService _import = Substitute.For<IBackupImportService>();
    private readonly IBackupEmailChallengeService _challenge = Substitute.For<IBackupEmailChallengeService>();

    public RestoreFromBackupChoiceTests()
    {
        Services.AddSingleton(_import);
        Services.AddSingleton(_challenge);
    }

    private sealed class FakeBrowserFile(string name, byte[] content, long? reportedSize = null) : IBrowserFile
    {
        public string Name => name;

        public DateTimeOffset LastModified => DateTimeOffset.UtcNow;

        public long Size => reportedSize ?? content.Length;

        public string ContentType => "application/json";

        public Stream OpenReadStream(long maxAllowedSize = 512000, CancellationToken cancellationToken = default) =>
            Size > maxAllowedSize ? throw new IOException("For stor") : new MemoryStream(content);
    }

    private static BackupImportGardenItem Item(
        string name,
        BackupGardenImportStatus status = BackupGardenImportStatus.Importable,
        Guid? id = null,
        GardenAccessLevel layer = GardenAccessLevel.BedDesigner,
        AccessCategory category = AccessCategory.Administrator) =>
        new(id ?? Guid.NewGuid(), name, null, false, DateTimeOffset.UtcNow, layer, category, status, null);

    private static BackupImportPreview Ready(params BackupImportGardenItem[] items) =>
        new(BackupImportPreviewStatus.Ready, items);

    private static BackupImportPreview Failed(BackupImportPreviewStatus status) => new(status, []);

    private void SetPreview(BackupImportProofKind kind, BackupImportPreview preview) =>
        _import.PreviewAsync(
                Arg.Any<string>(), Arg.Any<string>(), Arg.Any<byte[]>(),
                Arg.Is<BackupImportProof>(p => p.Kind == kind), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(preview));

    private IRenderedComponent<RestoreFromBackupChoice> RenderChoice(
        BackupImportSession? session = null,
        GardenAccessLevel layer = GardenAccessLevel.BedDesigner,
        AccessCategory category = AccessCategory.Administrator,
        Action? onSelection = null,
        Action? onChangeSubscription = null) =>
        Render<RestoreFromBackupChoice>(p => p
            .Add(c => c.Session, session ?? new BackupImportSession())
            .Add(c => c.UserId, UserId)
            .Add(c => c.Email, Email)
            .Add(c => c.SelectedLayer, layer)
            .Add(c => c.SelectedCategory, category)
            .Add(c => c.OnSelectionChanged, onSelection ?? (() => { }))
            .Add(c => c.OnChangeSubscription, onChangeSubscription ?? (() => { })));

    private static Task UploadAsync(IRenderedComponent<RestoreFromBackupChoice> cut, long? reportedSize = null) =>
        cut.InvokeAsync(() => cut.Instance.UseFileAsync(new FakeBrowserFile("backup.json", [1, 2, 3], reportedSize)));

    private static Task ChooseProofAsync(IRenderedComponent<RestoreFromBackupChoice> cut, string radioId) =>
        cut.Find($"#{radioId}").ChangeAsync(new ChangeEventArgs { Value = true });

    private static Task ClickAsync(IRenderedComponent<RestoreFromBackupChoice> cut, string buttonText) =>
        cut.FindAll("button").Single(b => b.TextContent.Trim() == buttonText).ClickAsync();

    // ---------- Visning og upload ----------

    [Fact]
    public void Renders_FileInputAndNoProofOptionsBeforeUpload()
    {
        var cut = RenderChoice();

        cut.Find("legend").TextContent.Should().Contain("Gendan fra en backup-fil?");
        cut.Find("input#backup-file").GetAttribute("type").Should().Be("file");
        cut.FindAll("input[name='backup-proof']").Should().BeEmpty();
        cut.FindAll("input[type='radio']").Should().BeEmpty();
    }

    [Fact]
    public async Task Upload_WhenTheConfirmedEmailMatches_ListsGardensWithStatusHints()
    {
        var importable = Item("Rosenhaven");
        var fromDb = Item("Køkkenhaven", BackupGardenImportStatus.RestorableFromDatabase);
        var notOwned = Item("Fælles", BackupGardenImportStatus.NotOwnedInBackup);
        var unavailable = Item("Optaget", BackupGardenImportStatus.Unavailable);
        var exists = Item("Min have", BackupGardenImportStatus.ExistsOverwritable);
        SetPreview(BackupImportProofKind.ConfirmedEmail, Ready(importable, fromDb, notOwned, unavailable, exists));
        var cut = RenderChoice();

        await UploadAsync(cut);

        cut.FindAll("input[name='backup-proof']").Should().BeEmpty();
        cut.Find($"#backup-garden-{importable.GardenId}").HasAttribute("disabled").Should().BeFalse();
        cut.Find($"#backup-garden-{fromDb.GardenId}").HasAttribute("disabled").Should().BeFalse();
        cut.Find($"#backup-garden-{notOwned.GardenId}").HasAttribute("disabled").Should().BeTrue();
        cut.Find($"#backup-garden-{unavailable.GardenId}").HasAttribute("disabled").Should().BeTrue();
        cut.Find($"#backup-garden-{exists.GardenId}").HasAttribute("disabled").Should().BeTrue();
        cut.Find($"#backup-garden-{fromDb.GardenId}-hint").TextContent.Should().Contain("Findes også som gemt have");
        cut.Find($"#backup-garden-{notOwned.GardenId}-hint").TextContent.Should().Contain("Du var ikke ejer");
        cut.Find($"#backup-garden-{unavailable.GardenId}-hint").TextContent.Should().Contain("kan ikke gendannes");
        cut.Find($"#backup-garden-{exists.GardenId}-hint").TextContent.Should().Contain("findes allerede på din konto");
        cut.Find("label[for='backup-garden-" + importable.GardenId + "']").TextContent
            .Should().Contain("Gendan fra backup: Rosenhaven");
    }

    [Fact]
    public async Task Upload_WhenThePurchaseDoesNotCoverTheGarden_DisablesItAndOffersChangeSubscription()
    {
        var garden = Item("Rosenhaven");
        SetPreview(BackupImportProofKind.ConfirmedEmail, Ready(garden));
        var changeSubscription = 0;
        var cut = RenderChoice(layer: GardenAccessLevel.Planlaegger, onChangeSubscription: () => changeSubscription++);

        await UploadAsync(cut);

        cut.Find($"#backup-garden-{garden.GardenId}").HasAttribute("disabled").Should().BeTrue();
        cut.Find($"#backup-garden-{garden.GardenId}-hint").TextContent
            .Should().Contain("Kræver mindst Bed Designer / Administrator")
            .And.Contain("Dit nuværende valg dækker ikke haven.");

        await ClickAsync(cut, "Ændr abonnement");

        changeSubscription.Should().Be(1);
    }

    [Fact]
    public async Task Upload_WhenTheEmailDoesNotMatch_ShowsProofOptionsWithoutError()
    {
        SetPreview(BackupImportProofKind.ConfirmedEmail, Failed(BackupImportPreviewStatus.ProofRejected));
        var cut = RenderChoice();

        await UploadAsync(cut);

        cut.FindAll("input[name='backup-proof']").Should().HaveCount(3);
        cut.FindAll("[role='alert']").Should().BeEmpty();
        cut.Markup.Should().Contain("Filen er ikke knyttet til din e-mailadresse");
    }

    [Fact]
    public async Task Upload_InvalidFile_ShowsErrorAndNoOptions()
    {
        SetPreview(BackupImportProofKind.ConfirmedEmail, Failed(BackupImportPreviewStatus.InvalidFile));
        var session = new BackupImportSession();
        var cut = RenderChoice(session);

        await UploadAsync(cut);

        cut.Find("[role='alert']").TextContent.Should().Contain("ikke en gyldig backup-fil");
        cut.FindAll("input[name='backup-proof']").Should().BeEmpty();
        session.File.Should().BeNull();
    }

    [Fact]
    public async Task Upload_TooLargeFile_ShowsErrorWithoutCallingTheService()
    {
        var cut = RenderChoice();

        await UploadAsync(cut, reportedSize: 6 * 1024 * 1024);

        cut.Find("[role='alert']").TextContent.Should().Contain("højst fylde 5 MB");
        await _import.DidNotReceive().PreviewAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<BackupImportProof>(), Arg.Any<CancellationToken>());
    }

    // ---------- Gendannelseskode ----------

    [Fact]
    public async Task RecoveryCode_Accepted_ShowsGardensAndUsesTheTypedCode()
    {
        var garden = Item("Rosenhaven");
        SetPreview(BackupImportProofKind.ConfirmedEmail, Failed(BackupImportPreviewStatus.ProofRejected));
        SetPreview(BackupImportProofKind.RecoveryCode, Ready(garden));
        var session = new BackupImportSession();
        var cut = RenderChoice(session);
        await UploadAsync(cut);

        await ChooseProofAsync(cut, "backup-proof-recovery");
        await cut.Find("#backup-code-input").ChangeAsync("k7qd-4m2x-wh3p-2rta-5nbe");
        await ClickAsync(cut, "Fortsæt");

        cut.Find($"#backup-garden-{garden.GardenId}").HasAttribute("disabled").Should().BeFalse();
        session.Proof!.Kind.Should().Be(BackupImportProofKind.RecoveryCode);
        session.Proof.RecoveryCode.Should().Be("k7qd-4m2x-wh3p-2rta-5nbe");
    }

    [Fact]
    public async Task RecoveryCode_Rejected_ShowsMessageAndKeepsTheOptions()
    {
        SetPreview(BackupImportProofKind.ConfirmedEmail, Failed(BackupImportPreviewStatus.ProofRejected));
        SetPreview(BackupImportProofKind.RecoveryCode, Failed(BackupImportPreviewStatus.ProofRejected));
        var cut = RenderChoice();
        await UploadAsync(cut);

        await ChooseProofAsync(cut, "backup-proof-recovery");
        await cut.Find("#backup-code-input").ChangeAsync("AAAA-AAAA-AAAA-AAAA-AAAA");
        await ClickAsync(cut, "Fortsæt");

        cut.Find("[role='alert']").TextContent.Should().Contain("Gendannelseskoden passer ikke til filen.");
        cut.FindAll("input[name='backup-proof']").Should().HaveCount(3);
    }

    [Fact]
    public async Task RecoveryCode_Blank_ShowsMessageWithoutCallingTheServiceAgain()
    {
        SetPreview(BackupImportProofKind.ConfirmedEmail, Failed(BackupImportPreviewStatus.ProofRejected));
        var cut = RenderChoice();
        await UploadAsync(cut);

        await ChooseProofAsync(cut, "backup-proof-recovery");
        await ClickAsync(cut, "Fortsæt");

        cut.Find("[role='alert']").TextContent.Should().Contain("Angiv gendannelseskoden.");
        await _import.Received(1).PreviewAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<BackupImportProof>(), Arg.Any<CancellationToken>());
    }

    // ---------- Engangskode ----------

    private async Task<IRenderedComponent<RestoreFromBackupChoice>> RenderAtProofAsync(BackupImportSession? session = null)
    {
        SetPreview(BackupImportProofKind.ConfirmedEmail, Failed(BackupImportPreviewStatus.ProofRejected));
        var cut = RenderChoice(session);
        await UploadAsync(cut);
        return cut;
    }

    private void SetRequest(BackupChallengeRequestStatus status) =>
        _challenge.RequestCodeAsync(
                Arg.Any<string>(), Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<BackupChallengeDelivery>(),
                Arg.Any<string?>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new BackupChallengeRequestResult(status)));

    private void SetVerify(BackupChallengeVerifyStatus status, int remaining = 0) =>
        _challenge.VerifyCodeAsync(Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new BackupChallengeVerifyResult(status, remaining)));

    [Fact]
    public async Task OriginalEmailCode_SendVerifyAndListGardens()
    {
        var garden = Item("Rosenhaven");
        SetRequest(BackupChallengeRequestStatus.Sent);
        SetVerify(BackupChallengeVerifyStatus.Verified, 5);
        var cut = await RenderAtProofAsync();
        SetPreview(BackupImportProofKind.EmailChallenge, Ready(garden));

        await ChooseProofAsync(cut, "backup-proof-original");
        await ClickAsync(cut, "Send engangskode");

        await _challenge.Received(1).RequestCodeAsync(
            Arg.Is<string>(u => u == UserId), Arg.Is<string>(e => e == Email), Arg.Any<byte[]>(),
            Arg.Is<BackupChallengeDelivery>(d => d == BackupChallengeDelivery.OriginalEmail),
            Arg.Is<string?>(t => t == null), Arg.Any<CancellationToken>());
        cut.Find("[role='status']").TextContent.Should().Contain("oprindelige e-mailadresse");

        await cut.Find("#backup-challenge-code").ChangeAsync("ABCD-EFGH");
        await ClickAsync(cut, "Bekræft kode");

        await _challenge.Received(1).VerifyCodeAsync(
            Arg.Is<string>(u => u == UserId), Arg.Any<byte[]>(), Arg.Is<string>(c => c == "ABCD-EFGH"), Arg.Any<CancellationToken>());
        cut.Find($"#backup-garden-{garden.GardenId}").HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task TypedEmailCode_SendsTheTypedAddressAndTellsThatTheCodeGoesToTheCurrentEmail()
    {
        SetRequest(BackupChallengeRequestStatus.Sent);
        var cut = await RenderAtProofAsync();

        await ChooseProofAsync(cut, "backup-proof-typed");
        await cut.Find("#backup-original-email").ChangeAsync("gammel@example.dk");
        await ClickAsync(cut, "Send engangskode");

        await _challenge.Received(1).RequestCodeAsync(
            Arg.Is<string>(u => u == UserId), Arg.Is<string>(e => e == Email), Arg.Any<byte[]>(),
            Arg.Is<BackupChallengeDelivery>(d => d == BackupChallengeDelivery.CurrentEmailAfterTypingOriginal),
            Arg.Is<string?>(t => t == "gammel@example.dk"), Arg.Any<CancellationToken>());
        cut.Find("[role='status']").TextContent.Should().Contain("din nuværende e-mailadresse");
        cut.Find("#backup-challenge-code").Should().NotBeNull();
    }

    [Fact]
    public async Task TypedEmailCode_Blank_ShowsMessageWithoutSending()
    {
        var cut = await RenderAtProofAsync();

        await ChooseProofAsync(cut, "backup-proof-typed");
        await ClickAsync(cut, "Send engangskode");

        cut.Find("[role='alert']").TextContent.Should().Contain("Angiv den oprindelige e-mailadresse.");
        await _challenge.DidNotReceive().RequestCodeAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<BackupChallengeDelivery>(),
            Arg.Any<string?>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(BackupChallengeRequestStatus.OriginalEmailMissing, "ingen oprindelig e-mailadresse")]
    [InlineData(BackupChallengeRequestStatus.Locked, "For mange forkerte koder")]
    [InlineData(BackupChallengeRequestStatus.UserThrottled, "den seneste time")]
    [InlineData(BackupChallengeRequestStatus.TargetThrottled, "det seneste døgn")]
    [InlineData(BackupChallengeRequestStatus.SendFailed, "kunne ikke sendes")]
    [InlineData(BackupChallengeRequestStatus.InvalidFile, "ikke en gyldig backup-fil")]
    [InlineData(BackupChallengeRequestStatus.OriginalEmailMismatch, "passer ikke til filen")]
    public async Task RequestCode_NotSent_ShowsTheMatchingMessageAndNoCodeField(
        BackupChallengeRequestStatus status, string expectedText)
    {
        SetRequest(status);
        var cut = await RenderAtProofAsync();

        await ChooseProofAsync(cut, "backup-proof-original");
        await ClickAsync(cut, "Send engangskode");

        cut.Find("[role='alert']").TextContent.Should().Contain(expectedText);
        cut.FindAll("#backup-challenge-code").Should().BeEmpty();
    }

    [Theory]
    [InlineData(BackupChallengeVerifyStatus.InvalidCode, 3, "Du har 3 forsøg tilbage.")]
    [InlineData(BackupChallengeVerifyStatus.InvalidCode, 0, "ingen forsøg tilbage")]
    [InlineData(BackupChallengeVerifyStatus.Locked, 0, "For mange forkerte koder")]
    [InlineData(BackupChallengeVerifyStatus.NoActiveCode, 0, "Bed om en ny")]
    public async Task VerifyCode_Rejected_ShowsTheMatchingMessage(
        BackupChallengeVerifyStatus status, int remaining, string expectedText)
    {
        SetRequest(BackupChallengeRequestStatus.Sent);
        SetVerify(status, remaining);
        var cut = await RenderAtProofAsync();
        await ChooseProofAsync(cut, "backup-proof-original");
        await ClickAsync(cut, "Send engangskode");

        await cut.Find("#backup-challenge-code").ChangeAsync("AAAA-AAAA");
        await ClickAsync(cut, "Bekræft kode");

        cut.Find("[role='alert']").TextContent.Should().Contain(expectedText);
        cut.FindAll("input[name='restore-garden-choice']").Should().BeEmpty();
    }

    [Fact]
    public async Task VerifyCode_NoActiveCode_ReturnsToTheSendStep()
    {
        SetRequest(BackupChallengeRequestStatus.Sent);
        SetVerify(BackupChallengeVerifyStatus.NoActiveCode);
        var cut = await RenderAtProofAsync();
        await ChooseProofAsync(cut, "backup-proof-original");
        await ClickAsync(cut, "Send engangskode");

        await cut.Find("#backup-challenge-code").ChangeAsync("AAAA-AAAA");
        await ClickAsync(cut, "Bekræft kode");

        cut.FindAll("#backup-challenge-code").Should().BeEmpty();
        cut.FindAll("button").Should().Contain(b => b.TextContent.Trim() == "Send engangskode");
    }

    // ---------- Valg og session ----------

    [Fact]
    public async Task SelectingAGarden_SetsTheSessionNotifiesTheParentAndCanBeUndone()
    {
        var garden = Item("Rosenhaven");
        SetPreview(BackupImportProofKind.ConfirmedEmail, Ready(garden));
        var session = new BackupImportSession();
        var notifications = 0;
        var cut = RenderChoice(session, onSelection: () => notifications++);
        await UploadAsync(cut);

        await cut.Find($"#backup-garden-{garden.GardenId}").ChangeAsync(new ChangeEventArgs { Value = true });

        session.SelectedGardenId.Should().Be(garden.GardenId);
        session.SelectedGarden!.Name.Should().Be("Rosenhaven");
        notifications.Should().Be(1);

        await ClickAsync(cut, "Fortryd valg");

        session.SelectedGardenId.Should().BeNull();
        notifications.Should().Be(2);
    }

    [Fact]
    public void WithAnExistingSession_ShowsTheGardenListWithoutANewUpload()
    {
        var garden = Item("Rosenhaven");
        var session = new BackupImportSession
        {
            File = [1, 2, 3],
            FileName = "backup.json",
            Proof = BackupImportProof.UsingConfirmedEmail(),
            Preview = Ready(garden),
            SelectedGardenId = garden.GardenId
        };

        var cut = RenderChoice(session);

        cut.Markup.Should().Contain("Valgt fil: backup.json");
        cut.Find($"#backup-garden-{garden.GardenId}").HasAttribute("checked").Should().BeTrue();
    }

    [Fact]
    public async Task RemoveFile_ResetsTheSessionAndNotifiesTheParent()
    {
        var garden = Item("Rosenhaven");
        SetPreview(BackupImportProofKind.ConfirmedEmail, Ready(garden));
        var session = new BackupImportSession();
        var notifications = 0;
        var cut = RenderChoice(session, onSelection: () => notifications++);
        await UploadAsync(cut);

        await ClickAsync(cut, "Fjern filen");

        session.File.Should().BeNull();
        session.Preview.Should().BeNull();
        cut.FindAll("input[type='radio']").Should().BeEmpty();
        notifications.Should().Be(1);
    }
}