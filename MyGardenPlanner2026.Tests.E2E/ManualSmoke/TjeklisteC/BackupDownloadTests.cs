namespace MyGardenPlanner2026.Tests.E2E.ManualSmoke.TjeklisteC;

using FluentAssertions;
using Microsoft.Playwright;
using MyGardenPlanner2026.Tests.E2E.Screenshots;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

/// <summary>
/// Tjekliste C4: download af backup før kontosletning (R10.2/R10.14, R10.9). Smoke-brugeren logger ind, åbner
/// /Account/Manage/DeletePersonalData, afkrydser at gendannelseskoden er gemt og henter MyGardenPlanner-backup.json.
/// Testen verificerer filens format og kode-hashen, ikke signaturen: E2E-appen kører i en separat proces med egen
/// nøglering (signaturen dækkes af AccountBackupServiceTests og PersistedDataProtectionTests i Tests.Unit).
/// Ingen skærmbilleder: C3 viser kortet på DeletePersonalData ved alle bredder.
/// </summary>
[Collection(PlaywrightAppCollection.Name)]
[Trait(TestCategories.Category, TestCategories.ManualSmoke)]
public sealed class BackupDownloadTests(PlaywrightAppFixture fixture)
{
    private const string BackupCardTitle = "Hent en backup, før du sletter";
    private const string BackupButtonName = "Download backup";
    private const string BackupFileName = "MyGardenPlanner-backup.json";
    private const string BackupFormat = "MyGardenPlanner.AccountBackup";
    private const string CodePattern = "^[A-Z2-7]{4}(-[A-Z2-7]{4}){4}$";

    [Fact]
    public async Task DownloadBackup_Knap_HenterJsonMedKuvertFormatVersionHashOgSignatur()
    {
        var page = await OpenDeletePageAsync(SmokeTestPersonas.Plain);

        using var json = await DownloadBackupAsync(page);
        var root = json.RootElement;

        root.GetProperty("format").GetString().Should().Be(BackupFormat);
        root.GetProperty("version").GetInt32().Should().Be(2);
        root.GetProperty("createdUtc").GetDateTimeOffset()
            .Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(5));
        root.GetProperty("emailHash").GetString().Should().MatchRegex("^[0-9a-fA-F]{64}$");
        root.GetProperty("recoveryCodeHash").GetString().Should().MatchRegex("^[0-9a-f]{64}$");
        root.GetProperty("signature").GetString().Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task DownloadBackup_Indhold_HarBrugerensEmailMenIngenAuthenticatorNoegle()
    {
        var user = fixture.SmokeTestUsers[SmokeTestPersonas.Plain];
        var page = await OpenDeletePageAsync(SmokeTestPersonas.Plain);

        using var json = await DownloadBackupAsync(page);
        var personalData = json.RootElement.GetProperty("payload").GetProperty("personalData");

        personalData.GetProperty("Email").GetString().Should().Be(user.Email);
        // Authenticator-nøglen er en hemmelighed og eksporteres ikke (samme regel som PersonalData.json, R2.5).
        personalData.TryGetProperty("Authenticator Key", out _).Should().BeFalse();
    }

    [Fact]
    public async Task DownloadBackup_Haver_ErEnListe()
    {
        var page = await OpenDeletePageAsync(SmokeTestPersonas.Plain);

        using var json = await DownloadBackupAsync(page);

        json.RootElement.GetProperty("payload").GetProperty("gardens").ValueKind.Should().Be(JsonValueKind.Array);
    }

    [Fact]
    public async Task DownloadBackup_EmailHash_ErStabilPrBrugerOgForskelligMellemBrugere()
    {
        var plainPage = await OpenDeletePageAsync(SmokeTestPersonas.Plain);
        using var first = await DownloadBackupAsync(plainPage);
        using var second = await DownloadBackupAsync(plainPage);

        var otherPage = await OpenDeletePageAsync(SmokeTestPersonas.NoMfa);
        using var other = await DownloadBackupAsync(otherPage);

        var hash = EmailHash(first);
        EmailHash(second).Should().Be(hash);
        EmailHash(other).Should().NotBe(hash);
    }

    [Fact]
    public async Task DownloadBackup_Gendannelseskode_ViserKodenOgFilenIndeholderKunDensHash()
    {
        var page = await OpenDeletePageAsync(SmokeTestPersonas.Plain);
        var code = await ReadCodeAsync(page);
        code.Should().MatchRegex(CodePattern);

        using var json = await DownloadBackupAsync(page);

        var expectedHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(code.Replace("-", string.Empty))));
        json.RootElement.GetProperty("recoveryCodeHash").GetString().Should().Be(expectedHash);

        // Koden står aldrig i filen, hverken med eller uden bindestreger.
        var raw = json.RootElement.GetRawText();
        raw.Should().NotContain(code).And.NotContain(code.Replace("-", string.Empty));
    }

    [Fact]
    public async Task DownloadBackup_Gendannelseskode_ErForskelligVedHverSideindlaesning()
    {
        var firstPage = await OpenDeletePageAsync(SmokeTestPersonas.Plain);
        var secondPage = await OpenDeletePageAsync(SmokeTestPersonas.Plain);

        (await ReadCodeAsync(secondPage)).Should().NotBe(await ReadCodeAsync(firstPage));
    }

    [Fact]
    public async Task DownloadBackup_Gendannelseskode_BevaresEfterFejletSletning()
    {
        var page = await OpenDeletePageAsync(SmokeTestPersonas.Plain);
        var code = await ReadCodeAsync(page);

        await page.GetByLabel("Adgangskode", new() { Exact = true }).FillAsync("forkert-adgangskode");
        await DeletePersonalDataPage.DeleteButton(page).ClickAsync();

        await Assertions.Expect(DeletePersonalDataPage.ErrorMessage(page)).ToContainTextAsync("Adgangskoden er forkert");
        (await ReadCodeAsync(page)).Should().Be(code);
    }

    [Fact]
    public async Task DownloadBackup_UdenAfkrydsning_DownloaderIkke()
    {
        var page = await OpenDeletePageAsync(SmokeTestPersonas.Plain);
        var downloaded = false;
        page.Download += (_, _) => downloaded = true;

        await BackupButton(page).ClickAsync();

        await Assertions.Expect(page.Locator("#backup-code-saved:invalid")).ToBeVisibleAsync();
        await page.WaitForTimeoutAsync(1000);
        downloaded.Should().BeFalse();
    }

    [Fact]
    public async Task DownloadBackup_KopierKnap_KopiererKodenTilUdklipsholderen()
    {
        var page = await OpenDeletePageAsync(SmokeTestPersonas.Plain);
        await page.Context.GrantPermissionsAsync(["clipboard-read", "clipboard-write"]);
        var code = await ReadCodeAsync(page);

        await DeletePersonalDataPage.CopyCodeButton(page).ClickAsync();

        await Assertions.Expect(DeletePersonalDataPage.CopyCodeButton(page)).ToHaveTextAsync("Kopieret");
        (await page.EvaluateAsync<string>("navigator.clipboard.readText()")).Should().Be(code);
    }

    [Theory]
    [InlineData(Viewports.Mobile)]
    [InlineData(Viewports.BelowBreakpoint)]
    public async Task DownloadBackup_SmaaViewports_KortetVisesOgDownloadVirker(int width)
    {
        var page = await OpenDeletePageAsync(SmokeTestPersonas.Plain, width);

        await Assertions.Expect(page.GetByText(BackupCardTitle, new() { Exact = true })).ToBeVisibleAsync();
        await Assertions.Expect(DeletePersonalDataPage.BackupCode(page)).ToBeVisibleAsync();
        await Assertions.Expect(BackupButton(page)).ToBeVisibleAsync();

        using var json = await DownloadBackupAsync(page);

        json.RootElement.GetProperty("format").GetString().Should().Be(BackupFormat);
    }

    /// <summary>Logger ind som persona og lander på DeletePersonalData (ReturnUrl).</summary>
    private async Task<IPage> OpenDeletePageAsync(string persona, int? width = null)
    {
        var page = await fixture.LoginAndGotoAsync(persona, E2ERoutes.DeletePersonalData, width);
        await SmokePageAssertions.ExpectPageAsync(page, ManagePageTexts.DeleteTitle, ManagePageTexts.ManageHeading);
        return page;
    }

    private static ILocator BackupButton(IPage page) =>
        page.GetByRole(AriaRole.Button, new() { Name = BackupButtonName, Exact = true });

    private static async Task<string> ReadCodeAsync(IPage page) =>
        (await DeletePersonalDataPage.BackupCode(page).TextContentAsync())!.Trim();

    /// <summary>
    /// Afkrydser "Jeg har gemt gendannelseskoden", klikker "Download backup", kontrollerer filnavnet og returnerer
    /// den indlæste JSON. Kalderen disposer.
    /// </summary>
    private static async Task<JsonDocument> DownloadBackupAsync(IPage page)
    {
        await DeletePersonalDataPage.BackupSavedCheckbox(page).CheckAsync();
        var download = await page.RunAndWaitForDownloadAsync(() => BackupButton(page).ClickAsync());

        download.SuggestedFilename.Should().Be(BackupFileName);

        var path = await download.PathAsync()
            ?? throw new InvalidOperationException("Download gav ingen filsti.");

        return JsonDocument.Parse(await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken));
    }

    private static string? EmailHash(JsonDocument json) =>
        json.RootElement.GetProperty("emailHash").GetString();
}