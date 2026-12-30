using Bunit;
using CretNet.Platform.Blazor.Ui.Components;
using Shouldly;

namespace CretNet.Tests.Component;

/// <summary>A group of the menu that folds. The host decides which one is open.</summary>
public sealed class CnNavGroupTests : CnTestContext
{
    private readonly List<bool> _asked = [];

    [Fact]
    public void Folded_ShowsItsName_AndAsksToOpen()
    {
        var cut = Group(open: false);

        var button = cut.Find("button.cn-nav-item");
        button.TextContent.Trim().ShouldBe("Verkoop");
        button.GetAttribute("title").ShouldBe("Verkoop");
        button.GetAttribute("aria-expanded").ShouldBe("false");
        cut.FindAll(".cn-nav-fold.is-open, .cn-nav-fold__away").ShouldBeEmpty();
        cut.Find("[role=group]").GetAttribute("aria-label").ShouldBe("Verkoop");

        button.Click();

        _asked.ShouldBe([true]);
    }

    [Fact]
    public void Open_Closes_OnItsName_OnAClickElsewhere_AndWithEscape()
    {
        var cut = Group(open: true);

        cut.Find("button.cn-nav-item").GetAttribute("aria-expanded").ShouldBe("true");
        cut.Find("button.cn-nav-item").Click();
        cut.Find(".cn-nav-fold__away").Click();
        cut.Find(".cn-nav-fold").KeyDown("ArrowDown");
        cut.Find(".cn-nav-fold").KeyDown("Escape");

        _asked.ShouldBe([false, false, false]);
    }

    [Theory]
    [InlineData(false, true, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    public void TheGroupStandsOut_OnlyWhenItHidesThePresentPage(bool open, bool current, bool stands)
    {
        Group(open, current).Find("button.cn-nav-item").ClassList.Contains("active").ShouldBe(stands);
    }

    private IRenderedComponent<CnNavGroup> Group(bool open, bool current = false) => Render<CnNavGroup>(parameters => parameters
        .Add(group => group.Label, "Verkoop")
        .Add(group => group.Icon, CnIconKind.Bag)
        .Add(group => group.Open, open)
        .Add(group => group.Current, current)
        .Add(group => group.OpenChanged, _asked.Add)
        .AddChildContent("<a class='cn-nav-item'>Klanten</a>"));
}
