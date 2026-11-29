namespace MyGardenPlanner2026.Tests.Unit.Services.Account;

using Microsoft.Extensions.Logging.Abstractions;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Contracts.Email;
using MyGardenPlanner2026.Infrastructure.Services.Account;
using NSubstitute;

public sealed class OwnershipTransferNotifierTests
{
    private readonly IUserEmailSender emailSender = Substitute.For<IUserEmailSender>();

    private OwnershipTransferNotifier Create() =>
        new(emailSender, NullLogger<OwnershipTransferNotifier>.Instance);

    private static OwnershipTransferNotice Notice(string recipientEmail, string gardenName = "Rosenhaven") =>
        new(Guid.NewGuid(), gardenName, "user-2", recipientEmail, "gammel@example.dk");

    [Fact]
    public async Task NotifyAsync_SendsOneMailPerNoticeToTheRecipient()
    {
        emailSender.SendAsync(Arg.Any<string>(), Arg.Any<EmailContent>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(true));

        await Create().NotifyAsync(
            [Notice("ny1@example.dk", "Alfa"), Notice("ny2@example.dk", "Bravo")],
            TestContext.Current.CancellationToken);

        await emailSender.Received(1).SendAsync(
            Arg.Is<string>(a => a == "ny1@example.dk"),
            Arg.Is<EmailContent>(c => c.HtmlBody.Contains("Alfa") && c.HtmlBody.Contains("gammel@example.dk")),
            Arg.Any<CancellationToken>());
        await emailSender.Received(1).SendAsync(
            Arg.Is<string>(a => a == "ny2@example.dk"),
            Arg.Is<EmailContent>(c => c.HtmlBody.Contains("Bravo")),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task NotifyAsync_WhenOneSendFails_StillSendsTheOthers()
    {
        emailSender.SendAsync(Arg.Any<string>(), Arg.Any<EmailContent>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(false), Task.FromResult(true));

        await Create().NotifyAsync(
            [Notice("ny1@example.dk"), Notice("ny2@example.dk")],
            TestContext.Current.CancellationToken);

        await emailSender.Received(2).SendAsync(
            Arg.Any<string>(), Arg.Any<EmailContent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task NotifyAsync_WithNoNotices_SendsNothing()
    {
        await Create().NotifyAsync([], TestContext.Current.CancellationToken);

        await emailSender.DidNotReceive().SendAsync(
            Arg.Any<string>(), Arg.Any<EmailContent>(), Arg.Any<CancellationToken>());
    }
}