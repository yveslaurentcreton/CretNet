using System.Globalization;
using Bunit;
using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Dialogs;
using CretNet.Platform.Blazor.Ui.Errors;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace CretNet.Tests.Component;

/// <summary>An error stays in the place it happens in: a page, a part of a bar, a window, a list or a picker.</summary>
public sealed class CnErrorBoundaryTests : CnTestContext
{
    private static readonly HttpRequestException NoAnswer = new("Failed to fetch");

    public CnErrorBoundaryTests() => CultureInfo.CurrentUICulture = new CultureInfo("en-US");

    [Fact]
    public void Page_ThatBreaks_SaysSo_AndOpensAgain()
    {
        var page = new Fragile { OnLoad = new InvalidOperationException("no such row") };
        var cut = Boundary(page, boundary => boundary.Add(b => b.Page, true));

        cut.WaitForElement(".cn-broke--page[role=alert] h1").TextContent.ShouldBe("Something went wrong");
        cut.Find("code").TextContent.ShouldBe("InvalidOperationException: no such row");

        page.OnLoad = null;
        cut.Find(".cn-broke .cn-btn").Click();

        cut.WaitForElement("#fine");
        cut.FindAll(".cn-broke").ShouldBeEmpty();
    }

    [Fact]
    public void GoingElsewhere_OpensItAgain()
    {
        var page = new Fragile { OnLoad = NoAnswer };
        var cut = Boundary(page);
        cut.WaitForElement(".cn-broke h2").TextContent.ShouldBe("There is no answer");

        page.OnLoad = null;
        Services.GetRequiredService<NavigationManager>().NavigateTo("elsewhere");

        cut.WaitForElement("#fine");
    }

    [Fact]
    public void TwoErrorsAtOnce_SayTheSameAsOne()
    {
        var broken = new Fragile { OnShown = NoAnswer };

        var cut = Render<CnErrorBoundary>(parameters => parameters.AddChildContent(builder =>
        {
            broken.Render(builder);
            builder.OpenRegion(9);
            broken.Render(builder);
            builder.CloseRegion();
        }));

        cut.WaitForAssertion(() => cut.FindAll(".cn-broke").Count.ShouldBe(1));
    }

    [Fact]
    public void InABar_ThereIsOnlyAnIcon_ThatSaysWhichPart()
    {
        CultureInfo.CurrentUICulture = new CultureInfo("nl");
        var timer = new Fragile { OnLoad = new InvalidOperationException() };
        var cut = Boundary(timer, boundary => boundary.Add(b => b.Compact, true).Add(b => b.Part, "Timer"));

        cut.WaitForElement("button.cn-broke-sign").GetAttribute("title").ShouldBe("Timer: er ging iets mis. Opnieuw proberen");
        cut.FindAll(".cn-broke").ShouldBeEmpty();

        timer.OnLoad = null;
        cut.Find("button.cn-broke-sign").Click();
        cut.WaitForElement("#fine");
    }

    [Fact]
    public void Host_HearsOfTheError_AndChoosesTheWords()
    {
        var host = new Host();
        Services.AddSingleton<ICnErrorHandler>(host);
        var cut = Boundary(new Fragile { OnLoad = NoAnswer }, boundary => boundary.Add(b => b.Part, "Orders"));

        cut.WaitForElement(".cn-broke-title").TextContent.ShouldBe("Orders: the office is closed");
        cut.Render();
        host.Heard.ShouldBe([NoAnswer]);
    }

    [Fact]
    public void Host_CanOfferSomethingBetterThanTryingAgain()
    {
        var signedIn = 0;
        Services.AddSingleton<ICnErrorHandler>(new Host { Action = new("Sign in", () => { signedIn++; return Task.CompletedTask; }) });
        var page = Boundary(new Fragile { OnLoad = NoAnswer });
        var list = Render<CnDataGrid<string>>(parameters => parameters.Add(grid => grid.Provider, _ => throw NoAnswer));

        page.WaitForElement(".cn-broke .cn-btn").TextContent.Trim().ShouldBe("Sign in");
        page.Find(".cn-broke .cn-btn").Click();
        list.WaitForElement(".cn-grid-failed .cn-btn").Click();

        page.WaitForAssertion(() => signedIn.ShouldBe(2));
    }

    [Fact]
    public async Task Window_ThatBreaks_StaysOpen_AndItsCrossClosesIt()
    {
        var dialogs = Services.GetRequiredService<CnDialogService>();
        var cut = Render<CnDialogHost>();
        var first = cut.InvokeAsync(() => dialogs.ShowAsync<Page, bool>("First", new() { [nameof(Page.How)] = new Fragile() }));
        var second = cut.InvokeAsync(() => dialogs.ShowAsync<Page, bool>("Second", new() { [nameof(Page.How)] = new Fragile { OnLoad = NoAnswer } }));

        cut.WaitForElement(".cn-overlay + .cn-overlay .cn-broke");
        cut.FindAll(".cn-dialog #fine").Count.ShouldBe(1);

        cut.Find(".cn-overlay + .cn-overlay .cn-dialog-close").Click();
        (await second).ShouldBeFalse();
        cut.WaitForAssertion(() => cut.FindAll(".cn-dialog").Count.ShouldBe(1));
        cut.Find(".cn-dialog #fine");
        first.IsCompleted.ShouldBeFalse();
    }

    [Fact]
    public void List_WithoutAnAnswer_SaysSo_KeepsItsRows_AndTriesAgain()
    {
        var answers = new Queue<Func<CnGridPage<string>>>([() => new(["one"], 40), () => throw NoAnswer, () => new(["two"], 40)]);
        var cut = Render<CnDataGrid<string>>(parameters => parameters
            .Add(grid => grid.Provider, _ => Task.FromResult(answers.Dequeue()()))
            .Add(grid => grid.ItemsTemplate, items => builder => builder.AddContent(0, string.Join(",", items))));
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("one"));

        cut.Find(".cn-grid-footer .cn-btn:last-child").Click();

        cut.WaitForElement(".cn-grid-failed[role=alert]").TextContent.ShouldContain("There is no answer.");
        cut.Markup.ShouldContain("one");
        cut.Find(".cn-card-hint").TextContent.ShouldBe("1/2 — 40");
        cut.FindAll(".cn-grid-empty").ShouldBeEmpty();

        cut.Find(".cn-grid-failed .cn-btn").Click();
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("two"));
        cut.FindAll(".cn-grid-failed").ShouldBeEmpty();
    }

    [Fact]
    public void List_AtItsFirstQuestion_NeverSaysThatThereIsNothing()
    {
        var cut = Render<CnDataGrid<string>>(parameters => parameters.Add(grid => grid.Provider, _ => throw NoAnswer));

        cut.WaitForElement(".cn-grid-failed");
        cut.FindAll(".cn-grid-empty").ShouldBeEmpty();
    }

    [Fact]
    public async Task List_KeepsTheNewestAnswer_WhenAnOlderOneComesLater()
    {
        var slow = new TaskCompletionSource<CnGridPage<string>>();
        var asked = 0;
        var cut = Render<CnDataGrid<string>>(parameters => parameters
            .Add(grid => grid.Provider, _ => asked++ == 0 ? slow.Task : Task.FromResult(new CnGridPage<string>(["fresh"], 1)))
            .Add(grid => grid.ItemsTemplate, items => builder => builder.AddContent(0, string.Join(",", items))));

        await cut.InvokeAsync(cut.Instance.ResetAsync);
        await cut.InvokeAsync(() => slow.SetResult(new(["stale"], 1)));

        cut.Markup.ShouldContain("fresh");
        cut.Markup.ShouldNotContain("stale");
    }

    [Fact]
    public void Picker_WithoutAnAnswer_SaysSo_AndSearchesAgain()
    {
        var asked = 0;
        var cut = Render<CnPicker>(parameters => parameters.Add(picker => picker.Provider, _ => asked++ == 0
            ? throw NoAnswer
            : Task.FromResult<IReadOnlyList<CnPickerItem>>([new(Guid.NewGuid(), "Contoso")])));

        cut.Find("input").Focus();
        cut.WaitForElement(".cn-picker-failed").TextContent.ShouldStartWith("There is no answer.");
        cut.Markup.ShouldNotContain("Nothing found");

        cut.Find("input").Input("con");
        cut.WaitForElement(".cn-picker-option", TimeSpan.FromSeconds(3)).TextContent.ShouldContain("Contoso");
        cut.FindAll(".cn-picker-failed").ShouldBeEmpty();
    }

    private IRenderedComponent<CnErrorBoundary> Boundary(Fragile content, Action<ComponentParameterCollectionBuilder<CnErrorBoundary>>? more = null) =>
        Render<CnErrorBoundary>(parameters =>
        {
            parameters.AddChildContent(content.Render);
            more?.Invoke(parameters);
        });

    private sealed class Host : ICnErrorHandler
    {
        public List<Exception> Heard { get; } = [];
        public CnErrorAction? Action { get; init; }

        public CnErrorWords Handle(Exception exception, string? part)
        {
            Heard.Add(exception);
            return new($"{part}: the office is closed", "Come back tomorrow.") { Action = Action };
        }
    }

    /// <summary>Something that breaks when it is told to.</summary>
    private sealed class Fragile
    {
        public Exception? OnLoad { get; set; }
        public Exception? OnShown { get; init; }

        public void Render(RenderTreeBuilder builder)
        {
            builder.OpenComponent<Page>(0);
            builder.AddAttribute(1, nameof(Page.How), this);
            builder.CloseComponent();
        }
    }

    private sealed class Page : ComponentBase
    {
        [Parameter] public Fragile How { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            await Task.Yield();
            if (How.OnLoad is { } exception)
                throw exception;
        }

        protected override Task OnAfterRenderAsync(bool firstRender) =>
            firstRender && How.OnShown is { } exception ? Task.FromException(exception) : Task.CompletedTask;

        protected override void BuildRenderTree(RenderTreeBuilder builder) => builder.AddMarkupContent(0, "<p id=\"fine\">Fine</p>");
    }
}
