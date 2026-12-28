namespace MyGardenPlanner2026.Tests.UI.Components.Gardens;

using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyGardenPlanner2026.Components.Domain.Gardens;
using MyGardenPlanner2026.Core.Contracts.Onboarding;
using MyGardenPlanner2026.Core.Entities.Common;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

public sealed class GardenInvitationFormTests : BunitContext
{
    private readonly IOnboardingService onboardingService = Substitute.For<IOnboardingService>();

    private readonly RecordingLogger logger = new();

    public GardenInvitationFormTests()
    {
        Services.AddSingleton(onboardingService);
        Services.AddSingleton<ILogger<GardenInvitationForm>>(logger);
    }
    private static GardenMembershipDto CreateRequester(
        GardenAccessLevel layer = GardenAccessLevel.BedDesigner,
        AccessCategory category = AccessCategory.Editor) =>
        GardenTestData.Membership(userId: "owner", level: layer, category: category);

    [Fact]
    public void LayerDropdown_OnlyShowsOptionsAtOrBelowRequesterLevel()
    {
        var requester = CreateRequester(layer: GardenAccessLevel.BedDesigner);
        var cut = Render<GardenInvitationForm>(p => p
            .Add(f => f.GardenId, Guid.NewGuid())
            .Add(f => f.RequesterMembership, requester)
            .Add(f => f.FreeQuota, new FreeInvitationQuotaDto(0, 0, 0)));

        var options = cut.FindAll("#invite-layer option").Select(o => o.TextContent);

        options.Should().NotContain("Have Arkitekt");
        options.Should().Contain("Bed Designer");
        options.Should().Contain("Planlægger");
    }

    [Fact]
    public void CategoryDropdown_OnlyShowsOptionsAtOrBelowRequesterCategory()
    {
        var requester = CreateRequester(category: AccessCategory.Editor);
        var cut = Render<GardenInvitationForm>(p => p
            .Add(f => f.GardenId, Guid.NewGuid())
            .Add(f => f.RequesterMembership, requester)
            .Add(f => f.FreeQuota, new FreeInvitationQuotaDto(0, 0, 0)));

        var options = cut.FindAll("#invite-category option").Select(o => o.TextContent);

        options.Should().NotContain("Administrator");
        options.Should().Contain("Redaktør");
    }

    [Fact]
    public async Task EmptyEmail_ClickingSend_ShowsErrorMessage_WithoutCallingService()
    {
        var cut = Render<GardenInvitationForm>(p => p
            .Add(f => f.GardenId, Guid.NewGuid())
            .Add(f => f.RequesterMembership, CreateRequester())
            .Add(f => f.FreeQuota, new FreeInvitationQuotaDto(0, 0, 0)));

        await cut.Find(".form-actions .btn-primary").ClickAsync();

        cut.Find(".status-message.status-danger").Should().NotBeNull();
        await onboardingService.DidNotReceive().CreateInvitationAsync(Arg.Any<CreateInvitationRequestDto>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public void ValidEmail_ClickingSend_InvokesOnInvitationCreated_WithResultAndEmail()
    {
        (CreateInvitationResultDto Result, string Email)? invoked = null;
        var gardenId = Guid.NewGuid();
        var expectedResult = new CreateInvitationResultDto(Guid.NewGuid(), "raw-token", DateTimeOffset.UtcNow.AddDays(7), false);

        onboardingService.CreateInvitationAsync(Arg.Any<CreateInvitationRequestDto>(), Arg.Any<CancellationToken>())
            .Returns(expectedResult);

        var cut = Render<GardenInvitationForm>(p => p
            .Add(f => f.GardenId, gardenId)
            .Add(f => f.RequesterMembership, CreateRequester())
            .Add(f => f.FreeQuota, new FreeInvitationQuotaDto(0, 0, 0))
            .Add(f => f.OnInvitationCreated, r => invoked = r));

        cut.Find("#invite-email").Change("invited@example.com");
        cut.Find(".form-actions .btn-primary").Click();

        invoked.Should().NotBeNull();
        invoked!.Value.Result.Should().Be(expectedResult);
        invoked.Value.Email.Should().Be("invited@example.com");
    }

    [Fact]
    public void ValidEmail_ServiceThrowsInvalidOperationException_ShowsErrorMessage()
    {
        onboardingService.CreateInvitationAsync(Arg.Any<CreateInvitationRequestDto>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("Du har ingen ledige gratis invitationer tilbage."));

        var cut = Render<GardenInvitationForm>(p => p
            .Add(f => f.GardenId, Guid.NewGuid())
            .Add(f => f.RequesterMembership, CreateRequester())
            .Add(f => f.FreeQuota, new FreeInvitationQuotaDto(0, 0, 0)));

        cut.Find("#invite-email").Change("invited@example.com");
        cut.Find(".form-actions .btn-primary").Click();

        cut.Markup.Should().Contain("Du har ingen ledige gratis invitationer tilbage.");
    }

    [Fact]
    public void FreeSlotCheckbox_OnlyVisible_WhenQuotaAvailableAndTargetMatchesOwnLayerAndCategory()
    {
        var requester = CreateRequester(layer: GardenAccessLevel.BedDesigner, category: AccessCategory.Editor);
        var cut = Render<GardenInvitationForm>(p => p
            .Add(f => f.GardenId, Guid.NewGuid())
            .Add(f => f.RequesterMembership, requester)
            .Add(f => f.FreeQuota, new FreeInvitationQuotaDto(1, 0, 1)));

        cut.FindAll("#invite-free-slot").Should().HaveCount(1);
    }

    [Fact]
    public void FreeSlotCheckbox_HiddenWhenNoQuotaRemaining()
    {
        var cut = Render<GardenInvitationForm>(p => p
            .Add(f => f.GardenId, Guid.NewGuid())
            .Add(f => f.RequesterMembership, CreateRequester())
            .Add(f => f.FreeQuota, new FreeInvitationQuotaDto(1, 1, 0)));

        cut.FindAll("#invite-free-slot").Should().BeEmpty();
    }

    private async Task<IRenderedComponent<GardenInvitationForm>> RenderWithEmailAsync(
    Func<(CreateInvitationResultDto Result, string Email), Task>? onCreated = null)
    {
        var cut = Render<GardenInvitationForm>(p =>
        {
            p.Add(f => f.GardenId, Guid.NewGuid())
             .Add(f => f.RequesterMembership, CreateRequester())
             .Add(f => f.FreeQuota, new FreeInvitationQuotaDto(0, 0, 0));

            if (onCreated is not null)
            {
                p.Add(f => f.OnInvitationCreated, onCreated);
            }
        });

        await cut.Find("#invite-email").ChangeAsync(new ChangeEventArgs { Value = "invited@example.com" });
        return cut;
    }

    private void ServiceThrows(Exception exception) =>
        onboardingService.CreateInvitationAsync(Arg.Any<CreateInvitationRequestDto>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(exception);

    [Fact]
    public async Task UnexpectedError_ShowsGenericMessage_KeepsEmail_AndLogs1252()
    {
        var exception = new TimeoutException("intern detalje");
        ServiceThrows(exception);
        var callbackInvoked = false;
        var cut = await RenderWithEmailAsync(_ =>
        {
            callbackInvoked = true;
            return Task.CompletedTask;
        });

        await cut.Find(".form-actions .btn-primary").ClickAsync();

        cut.Find(".status-message.status-danger").TextContent.Should().Contain("Invitationen kunne ikke oprettes");
        cut.Markup.Should().NotContain("intern detalje");
        cut.Find("#invite-email").GetAttribute("value").Should().Be("invited@example.com");
        cut.Find(".form-actions .btn-primary").HasAttribute("disabled").Should().BeFalse();
        callbackInvoked.Should().BeFalse();
        logger.Entries.Should().ContainSingle()
            .Which.Should().Be((LogLevel.Error, 1252, (Exception?)exception));
    }

    [Fact]
    public async Task ExpectedRejection_DoesNotLog()
    {
        ServiceThrows(new InvalidOperationException("Afvist."));
        var cut = await RenderWithEmailAsync();

        await cut.Find(".form-actions .btn-primary").ClickAsync();

        cut.Find(".status-message.status-danger").TextContent.Should().Contain("Afvist.");
        logger.Entries.Should().BeEmpty();
    }

    [Fact]
    public async Task CanceledCall_ShowsNoError_AndDoesNotLog()
    {
        ServiceThrows(new OperationCanceledException());
        var cut = await RenderWithEmailAsync();

        await cut.Find(".form-actions .btn-primary").ClickAsync();

        cut.FindAll(".status-message.status-danger").Should().BeEmpty();
        logger.Entries.Should().BeEmpty();
    }

    [Fact]
    public async Task CallbackError_IsNotReportedAsSubmitFailure()
    {
        onboardingService.CreateInvitationAsync(Arg.Any<CreateInvitationRequestDto>(), Arg.Any<CancellationToken>())
            .Returns(new CreateInvitationResultDto(Guid.NewGuid(), "raw-token", DateTimeOffset.UtcNow.AddDays(7), false));
        var cut = await RenderWithEmailAsync(_ => Task.FromException(new InvalidOperationException("reload")));

        var act = () => cut.Find(".form-actions .btn-primary").ClickAsync();

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("reload");
        cut.FindAll(".status-message.status-danger").Should().BeEmpty();
        logger.Entries.Should().BeEmpty();
    }

    private sealed class RecordingLogger : ILogger<GardenInvitationForm>
    {
        public List<(LogLevel Level, int EventId, Exception? Exception)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, eventId.Id, exception));
    }
}