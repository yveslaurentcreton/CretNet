using Bunit;
using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Dialogs;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace CretNet.Tests.Component;

/// <summary>What an application gets on a phone: the bar at the bottom, a button near the thumb and a swipe.</summary>
public sealed class CnPhoneTests : CnTestContext
{
    private const string Script = "./_content/CretNet.Platform.Blazor.Ui/cn-touch.js";

    [Fact]
    public void Bar_HasPlacesAndAButton_AndSaysWhereOneIs()
    {
        var pressed = 0;
        var cut = Render<CnBottomBar>(parameters => parameters.Add(bar => bar.Label, "Quickly to").AddChildContent(builder =>
        {
            builder.OpenComponent<CnBottomBarItem>(0);
            builder.AddAttribute(1, nameof(CnBottomBarItem.Label), "Tasks");
            builder.AddAttribute(2, nameof(CnBottomBarItem.Icon), CnIconKind.TaskCheck);
            builder.AddAttribute(3, nameof(CnBottomBarItem.Href), "tasks");
            builder.AddAttribute(4, nameof(CnBottomBarItem.Current), true);
            builder.AddAttribute(5, nameof(CnBottomBarItem.Count), 128);
            builder.CloseComponent();
            builder.OpenComponent<CnBottomBarItem>(6);
            builder.AddAttribute(7, nameof(CnBottomBarItem.Label), "Menu");
            builder.AddAttribute(8, nameof(CnBottomBarItem.Icon), CnIconKind.Menu);
            builder.AddAttribute(9, nameof(CnBottomBarItem.OnClick), Microsoft.AspNetCore.Components.EventCallback.Factory.Create(this, () => pressed++));
            builder.CloseComponent();
        }));

        cut.Find("nav.cn-bottombar").GetAttribute("aria-label").ShouldBe("Quickly to");
        var place = cut.Find("a.cn-bottombar-item.active");
        place.GetAttribute("href").ShouldBe("tasks");
        place.GetAttribute("aria-current").ShouldBe("page");
        place.QuerySelector(".cn-bottombar-count")!.TextContent.ShouldBe("99+");

        cut.Find("button.cn-bottombar-item").Click();
        cut.WaitForAssertion(() => pressed.ShouldBe(1));
        cut.FindAll("button .cn-bottombar-count").ShouldBeEmpty();
    }

    [Theory]
    [InlineData(CnThumb.InPlace, null)]
    [InlineData(CnThumb.Corner, "cn-btn--thumb")]
    [InlineData(CnThumb.Wide, "cn-btn--thumb-wide")]
    public void Button_KnowsWhereItLiesOnAPhone_AndKeepsItsName(CnThumb thumb, string? expected)
    {
        var button = Render<CnButton>(parameters => parameters.Add(b => b.Label, "New customer").Add(b => b.Icon, CnIconKind.Add).Add(b => b.Thumb, thumb)).Find("button");

        button.ClassList.Where(name => name.Contains("thumb")).ShouldBe(expected is null ? [] : [expected]);
        button.TextContent.Trim().ShouldBe("New customer");
    }

    [Fact]
    public void Swipe_OffersOnlyTheSidesThatDoSomething_OutOfSight()
    {
        var done = 0;
        var cut = Render<CnSwipe>(parameters => parameters.Add(swipe => swipe.OnRight, () => done++).Add(swipe => swipe.Icon, CnIconKind.Checkmark).AddChildContent("<p>A task</p>"));

        cut.Find(".cn-swipe--row > .cn-swipe-behind[aria-hidden=true] svg");
        cut.FindAll("[data-cn-swipe]").Select(side => side.GetAttribute("data-cn-swipe")).ShouldBe(["right"]);
        cut.Find("[data-cn-swipe=right]").HasAttribute("hidden").ShouldBeTrue();

        cut.Find("[data-cn-swipe=right]").Click();
        cut.WaitForAssertion(() => done.ShouldBe(1));
    }

    [Fact]
    public async Task Script_ComesOnce_ForWhoeverNeedsItFirst()
    {
        var dialogs = Services.GetRequiredService<CnDialogService>();
        var host = Render<CnDialogHost>();
        JSInterop.Invocations["import"].ShouldBeEmpty();

        _ = host.InvokeAsync(() => dialogs.ConfirmAsync("Sure?", "Sure?"));
        host.WaitForElement(".cn-dialog");
        Render<CnSwipe>(parameters => parameters.AddChildContent("one"));
        Render<CnSwipe>(parameters => parameters.AddChildContent("two"));

        await Task.Yield();
        JSInterop.Invocations["import"].Select(call => call.Arguments[0]).ShouldBe([Script]);
    }
}
