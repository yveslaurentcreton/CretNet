using System.Globalization;
using Bunit;
using CretNet.Platform.Blazor.Ui.Components;
using Shouldly;

namespace CretNet.Tests.Component;

public sealed class CnClockPanelTests : CnTestContext
{
    private const string ModulePath = "./_content/CretNet.Platform.Blazor.Ui/Components/CnClockPanel.razor.js";

    public CnClockPanelTests() =>
        JSInterop.SetupModule(ModulePath).Setup<double[]>("centreOf", _ => true).SetResult([0, 0]);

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
}
