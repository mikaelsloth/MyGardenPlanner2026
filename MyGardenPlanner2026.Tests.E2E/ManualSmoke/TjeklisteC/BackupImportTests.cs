namespace MyGardenPlanner2026.Tests.E2E.ManualSmoke.TjeklisteC;

using FluentAssertions;
using Microsoft.Playwright;
using MyGardenPlanner2026.Core.Entities.Common;
using MyGardenPlanner2026.Core.Entities.Layer1;
using MyGardenPlanner2026.Tests.E2E.Smtp;
using System.Text.RegularExpressions;
using static MyGardenPlanner2026.Tests.E2E.ManualSmoke.TjeklisteC.CheckoutPage;

/// <summary>
/// Tjekliste C8: gendan en have fra en backup-fil i checkout (R10.12b). Backup-filen hentes via UI fra
/// DeletePersonalData; haven fjernes derefter fysisk, så Id'et er ledigt. Købet er simuleret. Havens tidligere
/// niveau er BedDesigner/Administrator (ejer). Engangskoder læses fra SMTP-sinken. Overskrivning af en aktiv
/// have har endnu ingen UI. Layer 2/3-indhold findes ikke i backuppen.
/// </summary>
[Collection(PlaywrightAppCollection.Name)]
[Trait(TestCategories.Category, TestCategories.ManualSmoke)]
public sealed partial class BackupImportTests(PlaywrightAppFixture fixture) : IDisposable
{
    private const GardenAccessLevel FormerLayer = GardenAccessLevel.BedDesigner;
    private const GardenAccessLevel TooLowLayer = GardenAccessLevel.Planlaegger;
    private const AccessCategory TooLowCategory = AccessCategory.Editor;
    private const string IgnoredGardenName = "Bruges ikke ved gendannelse";
    private const string ChallengeMailSubject = "Din engangskode til MyGardenPlanner-backup";

    private readonly List<string> _tempFiles = [];

    private sealed record Backup(SmokeTestUser Owner, SeededGarden Garden, string FilePath, string RecoveryCode, IPage Page);

    private string ConnectionString => fixture.AppConnectionString;

    public void Dispose()
    {
        foreach (var file in _tempFiles)
        {
            File.Delete(file);
        }
    }

    // ---------- Scenarier ----------

    [Fact]
    public async Task GendanFraBackup_MedSammeEmail_GendannerHavenMedNyEjer()
    {
        var backup = await ArrangeBackupAsync();
        await DeletePersonalDataPage.SubmitAsync(backup.Page, backup.Owner);
        await DeletePersonalDataPage.ExpectLandingPageAsync(backup.Page);
        await GardenTestData.DeleteGardenAsync(ConnectionString, backup.Garden.Id);

        await GardenRestoreFlow.RegisterAndLoginAsync(fixture, backup.Page, backup.Owner.Email);
        var newUserId = await IdOfAsync(backup.Owner);
        await CheckoutPage.OpenAsync(fixture, backup.Page);
        await ConfigureAsync(backup.Page, IgnoredGardenName, FormerLayer, AccessCategory.Administrator);

        await UploadAsync(backup.Page, backup);

        await Assertions.Expect(BackupGardenRadio(backup.Page, backup.Garden.Name)).ToBeEnabledAsync();
        await BackupGardenRadio(backup.Page, backup.Garden.Name).CheckAsync();
        await Assertions.Expect(PaymentPage(backup.Page)).ToContainTextAsync(backup.Garden.Name);
        await Assertions.Expect(ConfirmButton(backup.Page, BackupConfirmLabel)).ToBeVisibleAsync();
        await ConfirmButton(backup.Page, BackupConfirmLabel).ClickAsync();
        await ExpectGardenAccessPageAsync(backup.Page, backup.Garden);

        await ExpectImportedAsync(backup.Garden, newUserId);
    }

    [Fact]
    public async Task GendanFraBackup_MedGendannelseskodeOgAndenEmail_GendannerHaven()
    {
        var backup = await ArrangeBackupAsync();
        await GardenTestData.DeleteGardenAsync(ConnectionString, backup.Garden.Id);
        var (other, page) = await OpenCheckoutAsOtherUserAsync();
        await ConfigureAsync(page, IgnoredGardenName, FormerLayer, AccessCategory.Administrator);

        await UploadAsync(page, backup);
        await BackupChoice(page).GetByLabel("Jeg har gendannelseskoden", new() { Exact = true }).CheckAsync();
        await FillAsync(page, "#backup-code-input", backup.RecoveryCode.ToLowerInvariant().Replace("-", string.Empty));
        await ClickBackupButtonAsync(page, "Fortsæt");

        await Assertions.Expect(BackupGardenRadio(page, backup.Garden.Name)).ToBeEnabledAsync();
        await BackupGardenRadio(page, backup.Garden.Name).CheckAsync();
        await ConfirmButton(page, BackupConfirmLabel).ClickAsync();
        await ExpectGardenAccessPageAsync(page, backup.Garden);

        await ExpectImportedAsync(backup.Garden, await IdOfAsync(other));
    }

    [Fact]
    public async Task GendanFraBackup_EngangskodeTilOprindeligEmail_GendannerHaven()
    {
        var backup = await ArrangeBackupAsync();
        await GardenTestData.DeleteGardenAsync(ConnectionString, backup.Garden.Id);
        var (other, page) = await OpenCheckoutAsOtherUserAsync();
        await ConfigureAsync(page, IgnoredGardenName, FormerLayer, AccessCategory.Administrator);

        await UploadAsync(page, backup);
        await BackupChoice(page).GetByLabel("Send en engangskode til den oprindelige e-mailadresse", new() { Exact = true }).CheckAsync();
        await ClickBackupButtonAsync(page, "Send engangskode");

        // Koden går til den oprindelige e-mail i filen, ikke til den nuværende bruger.
        var code = await ReadChallengeCodeAsync(backup.Owner.Email);
        await FillAsync(page, "#backup-challenge-code", code);
        await ClickBackupButtonAsync(page, "Bekræft kode");

        await Assertions.Expect(BackupGardenRadio(page, backup.Garden.Name)).ToBeEnabledAsync();
        await BackupGardenRadio(page, backup.Garden.Name).CheckAsync();
        await ConfirmButton(page, BackupConfirmLabel).ClickAsync();
        await ExpectGardenAccessPageAsync(page, backup.Garden);

        await ExpectImportedAsync(backup.Garden, await IdOfAsync(other));
        fixture.SmtpServer.Messages.Should().NotContain(
            m => m.Subject == ChallengeMailSubject && m.Recipients.Contains(other.Email));
    }

    [Fact]
    public async Task GendanFraBackup_BrugerIndtasterOprindeligEmail_KodenSendesTilNuvaerendeEmail()
    {
        var backup = await ArrangeBackupAsync();
        await GardenTestData.DeleteGardenAsync(ConnectionString, backup.Garden.Id);
        var (other, page) = await OpenCheckoutAsOtherUserAsync();
        await ConfigureAsync(page, IgnoredGardenName, FormerLayer, AccessCategory.Administrator);

        await UploadAsync(page, backup);
        await BackupChoice(page).GetByLabel(
            "Jeg kender den oprindelige e-mailadresse – send koden til min nuværende", new() { Exact = true }).CheckAsync();
        await FillAsync(page, "#backup-original-email", backup.Owner.Email);
        await ClickBackupButtonAsync(page, "Send engangskode");

        var code = await ReadChallengeCodeAsync(other.Email);
        await FillAsync(page, "#backup-challenge-code", code);
        await ClickBackupButtonAsync(page, "Bekræft kode");

        await Assertions.Expect(BackupGardenRadio(page, backup.Garden.Name)).ToBeEnabledAsync();
        await BackupGardenRadio(page, backup.Garden.Name).CheckAsync();
        await ConfirmButton(page, BackupConfirmLabel).ClickAsync();
        await ExpectGardenAccessPageAsync(page, backup.Garden);

        await ExpectImportedAsync(backup.Garden, await IdOfAsync(other));
    }

    [Fact]
    public async Task GendanFraBackup_MedForLavtKoeb_KraeverOpgraderingOgGendannesBagefter()
    {
        var backup = await ArrangeBackupAsync();
        await GardenTestData.DeleteGardenAsync(ConnectionString, backup.Garden.Id);
        var (other, page) = await OpenCheckoutAsOtherUserAsync();
        await ConfigureAsync(page, IgnoredGardenName, TooLowLayer, TooLowCategory);

        await UploadAsync(page, backup);
        await BackupChoice(page).GetByLabel("Jeg har gendannelseskoden", new() { Exact = true }).CheckAsync();
        await FillAsync(page, "#backup-code-input", backup.RecoveryCode);
        await ClickBackupButtonAsync(page, "Fortsæt");

        await Assertions.Expect(BackupGardenRadio(page, backup.Garden.Name)).ToBeDisabledAsync();
        await Assertions.Expect(BackupChoice(page)).ToContainTextAsync("Kræver mindst Bed Designer / Administrator");
        await Assertions.Expect(BackupChoice(page)).ToContainTextAsync("Dit nuværende valg dækker ikke haven.");

        await ChangeSubscriptionButton(page).ClickAsync();
        await Assertions.Expect(ActiveStep(page)).ToHaveTextAsync(ConfigurationStep);
        await Assertions.Expect(GardenNameInput(page)).ToHaveValueAsync(IgnoredGardenName);

        await ChooseSubscriptionAsync(page, FormerLayer, AccessCategory.Administrator);

        // Filen og beviset er bevaret: ingen ny upload.
        await Assertions.Expect(BackupGardenRadio(page, backup.Garden.Name)).ToBeEnabledAsync();
        await BackupGardenRadio(page, backup.Garden.Name).CheckAsync();
        await ConfirmButton(page, BackupConfirmLabel).ClickAsync();
        await ExpectGardenAccessPageAsync(page, backup.Garden);

        await ExpectImportedAsync(backup.Garden, await IdOfAsync(other));
    }

    [Fact]
    public async Task GendanFraBackup_ForkertGendannelseskode_AfvisesMedBesked()
    {
        var backup = await ArrangeBackupAsync();
        await GardenTestData.DeleteGardenAsync(ConnectionString, backup.Garden.Id);
        var (_, page) = await OpenCheckoutAsOtherUserAsync();
        await ConfigureAsync(page, IgnoredGardenName, FormerLayer, AccessCategory.Administrator);

        await UploadAsync(page, backup);
        await BackupChoice(page).GetByLabel("Jeg har gendannelseskoden", new() { Exact = true }).CheckAsync();
        await FillAsync(page, "#backup-code-input", "AAAA-AAAA-AAAA-AAAA-AAAA");
        await ClickBackupButtonAsync(page, "Fortsæt");

        await Assertions.Expect(BackupChoice(page).GetByRole(AriaRole.Alert))
            .ToContainTextAsync("Gendannelseskoden passer ikke til filen.");
        await Assertions.Expect(BackupGardenRadio(page, backup.Garden.Name)).ToHaveCountAsync(0);
        (await GardenTestData.FindGardenAsync(ConnectionString, backup.Garden.Id)).Should().BeNull();
    }

    [Fact]
    public async Task GendanFraBackup_ForkertEngangskode_TaellerForsoegNed()
    {
        var backup = await ArrangeBackupAsync();
        await GardenTestData.DeleteGardenAsync(ConnectionString, backup.Garden.Id);
        var (_, page) = await OpenCheckoutAsOtherUserAsync();
        await ConfigureAsync(page, IgnoredGardenName, FormerLayer, AccessCategory.Administrator);

        await UploadAsync(page, backup);
        await BackupChoice(page).GetByLabel("Send en engangskode til den oprindelige e-mailadresse", new() { Exact = true }).CheckAsync();
        await ClickBackupButtonAsync(page, "Send engangskode");
        await ReadChallengeCodeAsync(backup.Owner.Email);

        await FillAsync(page, "#backup-challenge-code", "AAAA-AAAA");
        await ClickBackupButtonAsync(page, "Bekræft kode");

        await Assertions.Expect(BackupChoice(page).GetByRole(AriaRole.Alert))
            .ToContainTextAsync("Forkert kode. Du har 4 forsøg tilbage.");
        await Assertions.Expect(BackupGardenRadio(page, backup.Garden.Name)).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task GendanFraBackup_IndtastetOprindeligEmailPasserIkke_SenderIngenKode()
    {
        var backup = await ArrangeBackupAsync();
        var (other, page) = await OpenCheckoutAsOtherUserAsync();
        await ConfigureAsync(page, IgnoredGardenName, FormerLayer, AccessCategory.Administrator);

        await UploadAsync(page, backup);
        await BackupChoice(page).GetByLabel(
            "Jeg kender den oprindelige e-mailadresse – send koden til min nuværende", new() { Exact = true }).CheckAsync();
        await FillAsync(page, "#backup-original-email", "forkert@example.dk");
        await ClickBackupButtonAsync(page, "Send engangskode");

        await Assertions.Expect(BackupChoice(page).GetByRole(AriaRole.Alert))
            .ToContainTextAsync("Den indtastede e-mailadresse passer ikke til filen.");
        fixture.SmtpServer.Messages.Should().NotContain(
            m => m.Subject == ChallengeMailSubject && m.Recipients.Contains(other.Email));
    }

    // ---------- Hjælpere ----------

    /// <summary>
    /// Seeder en bruger med en have (ejer), henter backup-filen via UI og gemmer den som midlertidig fil sammen
    /// med gendannelseskoden. Siden står på DeletePersonalData.
    /// </summary>
    private async Task<Backup> ArrangeBackupAsync()
    {
        var owner = await fixture.SeedExtraUserAsync(twoFactorEnabled: false);
        var garden = await GardenTestData.SeedAsync(ConnectionString, new GardenSeed(
            NewName("Backup"), [GardenMemberSeed.Owner(owner.Email, FormerLayer)]));

        var page = await DeletePersonalDataPage.OpenAsync(fixture, owner);
        var code = (await DeletePersonalDataPage.BackupCode(page).TextContentAsync())!.Trim();

        await DeletePersonalDataPage.BackupSavedCheckbox(page).CheckAsync();
        var download = await page.RunAndWaitForDownloadAsync(
            () => page.GetByRole(AriaRole.Button, new() { Name = "Download backup", Exact = true }).ClickAsync());

        var filePath = Path.Combine(Path.GetTempPath(), $"mgp-backup-{Guid.NewGuid():N}.json");
        await download.SaveAsAsync(filePath);
        _tempFiles.Add(filePath);

        return new Backup(owner, garden, filePath, code, page);
    }

    /// <summary>En anden, ny bruger (uden gamle haver), som åbner checkout.</summary>
    private async Task<(SmokeTestUser User, IPage Page)> OpenCheckoutAsOtherUserAsync()
    {
        var other = await fixture.SeedExtraUserAsync(twoFactorEnabled: false);
        var page = await fixture.LoginAndGotoAsync(other, E2ERoutes.OnboardingWelcome, null);
        await CheckoutPage.OpenAsync(fixture, page);
        return (other, page);
    }

    private static async Task UploadAsync(IPage page, Backup backup) =>
        await BackupFileInput(page).SetInputFilesAsync(backup.FilePath);

    /// <summary>Felterne bindes ved blur (@bind): fyld, og forlad feltet.</summary>
    private static async Task FillAsync(IPage page, string selector, string value)
    {
        var input = BackupChoice(page).Locator(selector);
        await input.FillAsync(value);
        await input.BlurAsync();
    }

    private static Task ClickBackupButtonAsync(IPage page, string name) =>
        BackupChoice(page).GetByRole(AriaRole.Button, new() { Name = name, Exact = true }).ClickAsync();

    /// <summary>Henter koden fra den nyeste engangskode-mail til adressen i SMTP-sinken.</summary>
    private async Task<string> ReadChallengeCodeAsync(string toEmail)
    {
        bool IsChallengeMail(ReceivedMail mail) =>
            mail.Subject == ChallengeMailSubject && mail.Recipients.Contains(toEmail, StringComparer.OrdinalIgnoreCase);

        await fixture.SmtpServer.WaitForMessageAsync(IsChallengeMail);
        var latest = fixture.SmtpServer.Messages.Last(IsChallengeMail);

        var match = ChallengeCodePattern.Match(latest.Body);
        match.Success.Should().BeTrue("mailen skal indeholde en engangskode. Krop: {0}", latest.Body);
        return match.Value;
    }

    private async Task ExpectImportedAsync(SeededGarden garden, string newUserId)
    {
        var found = await GardenTestData.FindGardenAsync(ConnectionString, garden.Id);
        found.Should().NotBeNull();
        found!.IsDeleted.Should().BeFalse();
        found.Name.Should().Be(garden.Name);

        // Ejerskabet gives til den nye bruger med det købte niveau. Filens entitlement bruges ikke.
        (await GardenTestData.GetMembershipsAsync(ConnectionString, garden.Id)).Should().BeEquivalentTo(
        [
            new MembershipSnapshot(newUserId, true, FormerLayer, AccessCategory.Administrator, false),
        ]);
        (await GardenTestData.GetEntitlementsAsync(ConnectionString, garden.Id)).Should().BeEquivalentTo(
        [
            new EntitlementSnapshot(newUserId, FormerLayer, AccessCategory.Administrator, BillingCycle.Annual, false, false),
        ]);

        // R10.4: importen dokumenteres eksplicit.
        (await AuditLogTestData.CountForEntityAsync(
            ConnectionString, "Garden", garden.Id.ToString(), AuditAction.Update)).Should().BeGreaterThanOrEqualTo(1);
    }

    private Task<string> IdOfAsync(SmokeTestUser user) =>
        SmokeTestDataSeeder.GetUserIdAsync(ConnectionString, user.Email);

    private static string NewName(string prefix) => $"{prefix} {Guid.NewGuid():N}";

    [GeneratedRegex("[A-Z2-7]{4}-[A-Z2-7]{4}")]
    private static partial Regex ChallengeCodePattern { get; }
}