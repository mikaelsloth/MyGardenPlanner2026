namespace MyGardenPlanner2026.Tests.UI.Components.Account.Shared;

using Bunit;
using FluentAssertions;
using MyGardenPlanner2026.Components.Account.Shared;
using Xunit;

public class CopyButtonTests : BunitContext
{
    [Fact]
    public void Renders_ButtonPointingAtTheTargetWithDefaultTexts()
    {
        var cut = Render<CopyButton>(p => p.Add(c => c.TargetId, "min-kode"));

        var button = cut.Find("button");
        button.GetAttribute("type").Should().Be("button");
        button.GetAttribute("data-copy-target").Should().Be("min-kode");
        button.GetAttribute("data-copied-text").Should().Be("Kopieret");
        button.GetAttribute("data-failed-text").Should().Be("Kunne ikke kopiere");
        button.GetAttribute("aria-live").Should().Be("polite");
        button.TextContent.Should().Be("Kopiér");
    }

    [Fact]
    public void Renders_CustomTexts()
    {
        var cut = Render<CopyButton>(p => p
            .Add(c => c.TargetId, "x")
            .Add(c => c.Text, "Kopiér kode")
            .Add(c => c.CopiedText, "Kopieret!")
            .Add(c => c.FailedText, "Fejl"));

        var button = cut.Find("button");
        button.TextContent.Should().Be("Kopiér kode");
        button.GetAttribute("data-copied-text").Should().Be("Kopieret!");
        button.GetAttribute("data-failed-text").Should().Be("Fejl");
    }

    [Fact]
    public void Renders_ModuleScriptForTheButton() =>
        Render<CopyButton>(p => p.Add(c => c.TargetId, "x"))
            .Find("script[type='module']").GetAttribute("src")!.Should().Contain("CopyButton.razor.js");
}