using System.Globalization;
using Bunit;
using CretNet.Platform.Blazor.Ui.Components;
using Microsoft.AspNetCore.Components.Web;
using Shouldly;

namespace CretNet.Tests.Component;

public sealed class CnClockPanelTests : CnTestContext
{
    private const string ModulePath = "./_content/CretNet.Platform.Blazor.Ui/Components/CnClockPanel.razor.js";

    private readonly JSRuntimeInvocationHandler<double[]> _grab;

    public CnClockPanelTests() => _grab = JSInterop.SetupModule(ModulePath).Setup<double[]>("grab", _ => true);

    [Fact]
    public void Face_InACultureWithADecimalComma_PlacesEveryNumber()
    {
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("nl-BE");
        try
        {
            var cut = Render<CnTimeField>(p => p.Add(x => x.Value, new TimeOnly(9, 15)));
            cut.Find(".cn-date-shell").Click();

            var styles = cut.FindAll(".cn-clock-num, .cn-clock-hand").Select(element => element.GetAttribute("style")!).ToList();

            styles.Count.ShouldBe(25);
            styles.ShouldAllBe(style => !style.Contains(','));
            styles.ShouldContain("left:168px; top:36.86px;");
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Fact]
    public void Dial_MovedBetweenTwoPresses_PicksTheNumberUnderThePointer()
    {
        var picked = new List<TimeOnly>();
        var cut = Render<CnClockPanel>(p => p.Add(x => x.Value, new TimeOnly(9, 15)).Add(x => x.ValueChanged, picked.Add));

        _grab.SetResult([500, 300]);
        Press(cut, 596, 300);
        _grab.SetResult([500, 700]);
        Press(cut, 500, 796);

        picked[^1].ShouldBe(new TimeOnly(3, 30));
    }

    [Fact]
    public void Dial_ReleasedBeforeItsPlaceIsKnown_StillPicksAndMovesOn()
    {
        var picked = new List<TimeOnly>();
        var cut = Render<CnClockPanel>(p => p.Add(x => x.Value, new TimeOnly(9, 15)).Add(x => x.ValueChanged, picked.Add));

        Press(cut, 596, 300);
        picked.ShouldBeEmpty();
        _grab.SetResult([500, 300]);

        cut.WaitForAssertion(() => cut.Find(".cn-clock-part--active").TextContent.ShouldBe("15"));
        picked.ShouldAllBe(time => time == new TimeOnly(3, 15));
    }

    private static void Press(IRenderedComponent<CnClockPanel> cut, double x, double y)
    {
        cut.Find(".cn-clock-dial").PointerDown(new PointerEventArgs { ClientX = x, ClientY = y });
        cut.Find(".cn-clock-dial").PointerUp(new PointerEventArgs { ClientX = x, ClientY = y });
    }
}
