using Bunit;
using CretNet.Platform.Blazor.Ui.Components;
using Shouldly;

namespace CretNet.Tests.Component;

/// <summary>Where a click on a time field, or on the time of a date-time field, takes a person.</summary>
public sealed class CnTimeFieldTests : CnTestContext
{
    private const string InputModule = "./_content/CretNet.Platform.Blazor.Ui/Components/CnDateInput.razor.js";

    private readonly BunitJSModuleInterop _inputModule;

    public CnTimeFieldTests()
    {
        _inputModule = JSInterop.SetupModule(InputModule);
        _inputModule.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void Time_ClickOnTheFrame_OpensAndPutsTheCaretInTheField()
    {
        var cut = Render<CnTimeField>(p => p.Add(x => x.Value, new TimeOnly(9, 15)));

        cut.Find(".cn-date-shell").Click();

        cut.FindAll(".cn-clock").Count.ShouldBe(1);
        _inputModule.VerifyInvoke("focusAtEnd");
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void Time_ReadOnlyOrDisabled_FrameClickDoesNothing(bool readOnly, bool disabled)
    {
        var cut = Render<CnTimeField>(p => p
            .Add(x => x.Value, new TimeOnly(9, 15))
            .Add(x => x.ReadOnly, readOnly)
            .Add(x => x.Disabled, disabled));

        cut.Find(".cn-date-shell").Click();

        cut.FindAll(".cn-clock").ShouldBeEmpty();
        _inputModule.Invocations.Where(call => call.Identifier == "focusAtEnd").ShouldBeEmpty();
    }

    [Fact]
    public void DateTime_ClickInTheTime_OpensTheClock()
    {
        var cut = Render<CnDateTimeField>(p => p.Add(x => x.Value, new DateTime(2026, 9, 24, 9, 15, 0)));

        ClickInto(cut, ".cn-time-input");

        cut.FindAll(".cn-clock").Count.ShouldBe(1);
        cut.FindAll(".cn-cal").ShouldBeEmpty();
    }

    [Fact]
    public void DateTime_ClickInTheDateAfterTheTime_ReturnsToTheCalendar()
    {
        var cut = Render<CnDateTimeField>(p => p.Add(x => x.Value, new DateTime(2026, 9, 24, 9, 15, 0)));
        ClickInto(cut, ".cn-time-input");
        _ = cut.Find(".cn-time-input").BlurAsync();

        ClickInto(cut, ".cn-date-input");

        cut.WaitForAssertion(() =>
        {
            cut.FindAll(".cn-cal").Count.ShouldBe(1);
            cut.FindAll(".cn-clock").ShouldBeEmpty();
        });
    }

    [Fact]
    public void DateTime_ClickOnTheFrame_OpensTheCalendarAndPutsTheCaretInTheDate()
    {
        var cut = Render<CnDateTimeField>(p => p.Add(x => x.Value, new DateTime(2026, 9, 24, 9, 15, 0)));

        cut.Find(".cn-date-shell").Click();

        cut.FindAll(".cn-cal").Count.ShouldBe(1);
        _inputModule.VerifyInvoke("focusAtEnd");
    }

    // A browser gives the focus first; the click then also reaches the frame around the input.
    private static void ClickInto(IRenderedComponent<CnDateTimeField> cut, string selector)
    {
        cut.Find(selector).Focus();
        cut.Find(selector).Click();
    }
}
