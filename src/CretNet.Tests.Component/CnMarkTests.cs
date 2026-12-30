using System.Globalization;
using Bunit;
using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Toasts;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace CretNet.Tests.Component;

/// <summary>How far something is: on its own, in a badge, in a status and on the way of a document.</summary>
public sealed class CnMarkTests : CnTestContext
{
    [Theory]
    [InlineData(0, "--cn-done:0;")]
    [InlineData(0.4, "--cn-done:0.4;")]
    [InlineData(1, "--cn-done:1;")]
    [InlineData(-3, "--cn-done:0;")]
    [InlineData(7, "--cn-done:1;")]
    public void Mark_SaysHowFarItIs_InEveryCulture(double done, string style)
    {
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("nl-BE");
        try
        {
            Render<CnMark>(parameters => parameters.Add(mark => mark.Done, done))
                .Find(".cn-mark").GetAttribute("style").ShouldBe(style);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Fact]
    public void Mark_IsHiddenFromAScreenReader_UnlessItHasItsOwnWords()
    {
        var silent = Render<CnMark>(parameters => parameters.Add(mark => mark.Done, .5)).Find(".cn-mark");
        var spoken = Render<CnMark>(parameters => parameters.Add(mark => mark.Done, .5).Add(mark => mark.Label, "2 van 5")).Find(".cn-mark");

        silent.GetAttribute("aria-hidden").ShouldBe("true");
        silent.HasAttribute("role").ShouldBeFalse();
        spoken.GetAttribute("aria-label").ShouldBe("2 van 5");
        spoken.GetAttribute("role").ShouldBe("img");
        spoken.HasAttribute("aria-hidden").ShouldBeFalse();
    }

    [Fact]
    public void Badge_ShowsTheMarkBeforeItsText_OnlyWhenItKnowsHowFar()
    {
        var plain = Render<CnBadge>(parameters => parameters.AddChildContent("Betaald"));
        var marked = Render<CnBadge>(parameters => parameters.Add(badge => badge.Done, 1).AddChildContent("Betaald"));

        plain.FindAll(".cn-mark").ShouldBeEmpty();
        marked.Find(".cn-badge").FirstElementChild!.ClassList.ShouldContain("cn-mark");
        marked.Find(".cn-badge").TextContent.ShouldBe("Betaald");
    }

    [Fact]
    public void Badge_AsksForAttention_AndPassesOtherAttributesOn()
    {
        var warned = Render<CnBadge>(parameters => parameters.Add(badge => badge.Warn, true).AddUnmatched("data-row", "7").AddChildContent("Kijk dit na")).Find(".cn-badge");
        var late = Render<CnBadge>(parameters => parameters.Add(badge => badge.Warn, true).Add(badge => badge.Danger, true).Add(badge => badge.Done, 0).AddChildContent("Te laat")).Find(".cn-badge");

        warned.ClassList.ShouldContain("cn-badge--warn");
        warned.GetAttribute("data-row").ShouldBe("7");
        late.ClassList.ShouldContain("cn-badge--danger");
        late.ClassList.ShouldNotContain("cn-badge--warn");
        late.QuerySelectorAll(".cn-mark").Length.ShouldBe(1);
    }

    [Fact]
    public void Toast_WithMarks_ShowsThatItIsDone_InPlaceOfTheIcon()
    {
        var toasts = new CnToastService();
        Services.AddSingleton(toasts);
        var cut = Render<CnToastHost>(parameters => parameters.Add(host => host.Marks, true));

        cut.InvokeAsync(() => toasts.Success("Bewaard"));
        cut.InvokeAsync(() => toasts.Error("Niet bewaard"));

        cut.WaitForAssertion(() => cut.FindAll(".cn-toast").Count.ShouldBe(2));
        cut.Find(".cn-toast--success .cn-mark").ClassList.ShouldContain("cn-mark--draws");
        cut.FindAll(".cn-toast--error .cn-mark").ShouldBeEmpty();
    }

    [Fact]
    public void Checkbox_ForSomeOfSeveral_IsHalfTicked_AndSaysSo()
    {
        var module = JSInterop.SetupModule("./_content/CretNet.Platform.Blazor.Ui/Components/CnCheckbox.razor.js");
        module.SetupVoid("mixed", _ => true).SetVoidResult();
        var cut = Render<CnCheckbox>(parameters => parameters.Add(box => box.Partly, true));

        cut.Find("input").ClassList.ShouldContain("cn-check--partly");
        cut.WaitForAssertion(() => module.Invocations["mixed"][^1].Arguments[1].ShouldBe(true));

        cut.Render(parameters => parameters.Add(box => box.Value, true));

        cut.Find("input").ClassList.ShouldNotContain("cn-check--partly");
        cut.WaitForAssertion(() => module.Invocations["mixed"][^1].Arguments[1].ShouldBe(false));
    }

    [Fact]
    public void Checkbox_ThatIsOnOrOff_NeedsNoScript()
    {
        var cut = Render<CnCheckbox>(parameters => parameters.Add(box => box.Value, true));
        cut.Render(parameters => parameters.Add(box => box.Value, false));

        JSInterop.Invocations.ShouldBeEmpty();
    }

    [Fact]
    public void StatusPicker_ShowsTheMarkInPlaceOfTheDot_ForAStatusThatKnowsHowFar()
    {
        IReadOnlyList<CnStatusOption<State>> options = [new(State.Open, "Open"), new(State.Paid, "Betaald") { Done = 1 }];
        var cut = Render<CnStatusPicker<State>>(parameters => parameters
            .Add(picker => picker.Value, State.Paid)
            .Add(picker => picker.Options, options)
            .Add(picker => picker.CanChange, true));

        cut.FindAll(".cn-status-picker__trigger .cn-mark").Count.ShouldBe(1);
        cut.FindAll(".cn-status-picker__dot").ShouldBeEmpty();

        cut.Find(".cn-status-picker__trigger").Click();

        cut.FindAll(".cn-status-picker__option .cn-mark").Count.ShouldBe(1);
        cut.FindAll(".cn-status-picker__option-mark").Count.ShouldBe(1);
    }

    [Fact]
    public void FlowRail_WithMarks_ShowsForEveryStepHowFarItIs()
    {
        List<CnFlowStep> steps =
        [
            new("Offerte", null, CnFlowState.Done),
            new("Levering", "2 van 5", CnFlowState.Current) { Done = .4 },
            new("Factuur", null, CnFlowState.Pending),
        ];

        var numbered = Render<CnFlowRail>(parameters => parameters.Add(rail => rail.Steps, steps));
        var marked = Render<CnFlowRail>(parameters => parameters.Add(rail => rail.Steps, steps).Add(rail => rail.Marks, true));

        numbered.FindAll(".cn-flowrail-dot").Count.ShouldBe(3);
        numbered.FindAll(".cn-mark").ShouldBeEmpty();
        marked.FindAll(".cn-flowrail-dot").ShouldBeEmpty();
        marked.FindAll(".cn-mark").Select(mark => mark.GetAttribute("style")).ShouldBe(["--cn-done:1;", "--cn-done:0.4;", "--cn-done:0;"]);
    }

    private enum State
    {
        Open,
        Paid,
    }
}
