namespace MyGardenPlanner2026.Tests.E2E.Smtp;

using Microsoft.Playwright;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

/// <summary>
/// Giver testflows adgang til brugermails i SMTP-sinken. Hver side, der oprettes via
/// PlaywrightAppFixture.NewPageAsync, knyttes til fixturens sink, så flows som
/// RegisteredUserFlow kan finde bekræftelseslinket uden at kende fixturen.
/// </summary>
internal static partial class UserMailbox
{
    /// <summary>Forventet emne på bekræftelsesmails (registrering og e-mailskift). Hardcodet, ikke udledt af produktionskoden.</summary>
    public const string ConfirmEmailSubject = "Bekræft din e-mail – MyGardenPlanner";

    private static readonly ConditionalWeakTable<IPage, TestSmtpServer> Sinks = [];

    [GeneratedRegex("href=\"(?<url>[^\"]+)\"")]
    private static partial Regex HrefRegex { get; }

    public static void Attach(IPage page, TestSmtpServer sink) => Sinks.AddOrUpdate(page, sink);

    public static TestSmtpServer SinkFor(IPage page) =>
        Sinks.TryGetValue(page, out var sink)
            ? sink
            : throw new InvalidOperationException(
                "Siden er ikke oprettet via PlaywrightAppFixture.NewPageAsync og har ingen SMTP-sink.");

    /// <summary>Antal bekræftelsesmails i sinken (til at bevise, at en handling ikke sendte en mail).</summary>
    public static int ConfirmationMailCount(IPage page) =>
        SinkFor(page).Messages.Count(m => m.Subject == ConfirmEmailSubject);

    /// <summary>
    /// Venter på en bekræftelsesmail til adressen og returnerer linket i den NYESTE (HTML-dekodet).
    /// Den nyeste, fordi samme e-mail kan registreres igen efter kontosletning.
    /// </summary>
    public static async Task<string> WaitForConfirmationLinkAsync(IPage page, string toEmail)
    {
        var sink = SinkFor(page);

        bool IsConfirmation(ReceivedMail mail) =>
            mail.Subject == ConfirmEmailSubject
            && mail.Recipients.Contains(toEmail, StringComparer.OrdinalIgnoreCase);

        await sink.WaitForMessageAsync(IsConfirmation);
        var latest = sink.Messages.Last(IsConfirmation);

        var match = HrefRegex.Match(latest.Body);
        if (!match.Success)
        {
            throw new InvalidOperationException($"Bekræftelsesmailen til '{toEmail}' indeholdt intet link. Krop: {latest.Body}");
        }

        // Identity-kalderne sender linket HTML-encodet.
        return WebUtility.HtmlDecode(match.Groups["url"].Value);
    }
}