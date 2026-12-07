namespace MyGardenPlanner2026.Tests.UI.Components.Domain.Subscriptions;

using Bunit;
using FluentAssertions;
using MyGardenPlanner2026.Components.Domain.Subscriptions;
using MyGardenPlanner2026.Core.Contracts.Account;
using MyGardenPlanner2026.Core.Entities.Common;
using Xunit;

public class RestoreGardenChoiceOtherChoiceTests : BunitContext
{
    private IRenderedComponent<RestoreGardenChoice> RenderChoice(bool otherChoiceActive)
    {
        IReadOnlyList<RestorableGardenDto> gardens =
        [
            new RestorableGardenDto(
                Guid.NewGuid(), Guid.NewGuid(), "Rosenhaven", DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddDays(10),
                GardenAccessLevel.BedDesigner, AccessCategory.Administrator)
        ];

        return Render<RestoreGardenChoice>(parameters => parameters
            .Add(c => c.Gardens, gardens)
            .Add(c => c.SelectedLayer, GardenAccessLevel.BedDesigner)
            .Add(c => c.SelectedCategory, AccessCategory.Administrator)
            .Add(c => c.OtherChoiceActive, otherChoiceActive));
    }

    [Fact]
    public void NewGardenRadio_IsCheckedByDefault() =>
        RenderChoice(otherChoiceActive: false).Find("#restore-garden-none").HasAttribute("checked").Should().BeTrue();

    [Fact]
    public void NewGardenRadio_IsNotCheckedWhenABackupGardenIsChosen() =>
        RenderChoice(otherChoiceActive: true).Find("#restore-garden-none").HasAttribute("checked").Should().BeFalse();
}