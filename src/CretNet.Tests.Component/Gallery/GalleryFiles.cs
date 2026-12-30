using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Bunit;
using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Extensions;
using CretNet.Platform.Blazor.Ui.Notifications;
using CretNet.Platform.Blazor.Ui.Sample.Examples;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace CretNet.Tests.Component.Gallery;

/// <summary>
/// Makes the two static pages from the running controls: the gallery for
/// people, and the control catalogue that a design mock starts from. Every
/// state on them is the result of doing the steps to the real control.
/// </summary>
internal sealed partial class GalleryFiles
{
    // The search of a list and of a picker waits until a person stops typing.
    private static readonly TimeSpan TypingPause = TimeSpan.FromMilliseconds(400);

    // A dialog closes just after the click that closes it.
    private static readonly TimeSpan ClosingPause = TimeSpan.FromMilliseconds(50);

    private static readonly Lazy<GalleryFiles> Made = new(Make);

    private GalleryFiles(string gallery, string catalogue, IReadOnlySet<Type> shown)
    {
        Gallery = gallery;
        Catalogue = catalogue;
        Shown = shown;
    }

    public static GalleryFiles Current => Made.Value;

    public string Gallery { get; }

    public string Catalogue { get; }

    /// <summary>The controls that appear somewhere in an example, a generic one by its definition.</summary>
    public IReadOnlySet<Type> Shown { get; }

    private static GalleryFiles Make()
    {
        // The recorders below sleep on a pool thread each; what a control does after a pause needs another one.
        ThreadPool.SetMinThreads(Environment.ProcessorCount * 4, Environment.ProcessorCount);

        var (culture, uiCulture) = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("nl-BE");
        try
        {
            var states = GalleryCatalogue.Entries
                .SelectMany(entry => entry.Features.Where(feature => feature.HasOwnState).Prepend(null).Select(feature => (entry, feature)))
                .AsParallel().AsOrdered()
                .Select(state => Record(state.entry, state.feature))
                .ToList();

            return new GalleryFiles(MakeGallery(states), MakeCatalogue(states), states.SelectMany(state => state.Shown).ToHashSet());
        }
        finally
        {
            (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = (culture, uiCulture);
        }
    }

    /// <summary>The example at its start, or after the steps of one feature.</summary>
    private static State Record(GalleryEntry entry, GalleryFeature? feature)
    {
        using var context = CreateContext();
        var stage = context.Render<GalleryStage>(parameters => parameters
            .Add(stage => stage.Entry, entry)
            .Add(stage => stage.Variant, feature?.Variant)
            .Add(stage => stage.WithHosts, true));
        foreach (var step in feature?.Steps ?? [])
        {
            Do(stage, step, entry, feature!);
        }

        var shown = stage.FindComponents<IComponent>()
            .Select(component => component.Instance.GetType())
            .Select(type => type.IsGenericType ? type.GetGenericTypeDefinition() : type)
            .ToHashSet();
        return new State(entry, feature, Clean(stage), shown);
    }

    private static void Do(IRenderedComponent<GalleryStage> stage, GalleryStep step, GalleryEntry entry, GalleryFeature feature)
    {
        var elements = stage.FindAll(step.Selector);
        if (elements.Count == 0)
        {
            throw new InvalidOperationException($"{entry.Id}, feature '{feature.Id}': nothing matches '{step.Selector}'.");
        }

        switch (step.Action)
        {
            case GalleryAction.Click:
                elements[0].Click();
                Thread.Sleep(ClosingPause);
                break;
            case GalleryAction.Type:
                elements[0].Input(step.Value!);
                Thread.Sleep(TypingPause);
                break;
            case GalleryAction.Choose:
                elements[0].Change(elements[0].GetAttribute("type") == "checkbox" ? (object)bool.Parse(step.Value!) : step.Value!);
                break;
            case GalleryAction.Press:
                elements[0].KeyDown(step.Value!);
                break;
        }
    }

    private static BunitContext CreateContext()
    {
        var context = new BunitContext();
        context.Services.AddSingleton<IJSRuntime>(new GalleryJsRuntime());
        context.Services.AddScoped<ICnNotificationClient, SampleNotifications>();
        context.Services.AddCretNetBlazorUi();
        return context;
    }

    /// <summary>The page for people: the running gallery with the recorded states beside each example.</summary>
    private static string MakeGallery(IReadOnlyList<State> states)
    {
        using var context = CreateContext();
        var page = context.Render<GalleryPage>();
        var document = new HtmlParser().ParseDocument(page.Markup);
        RemoveBlazorAttributes(document);
        foreach (var state in states)
        {
            var section = document.GetElementById(state.Entry.Id)!;
            if (state.Feature is null)
            {
                section.QuerySelector(".gallery-stage")!.InnerHtml = state.Html;
                continue;
            }

            var template = document.CreateElement("template");
            template.SetAttribute("data-state", state.Feature.Id);
            template.SetAttribute("data-height", RoomFor(state.Feature).ToString(CultureInfo.InvariantCulture));
            template.InnerHtml = state.Html;
            section.AppendChild(template);
        }

        return ToFile(
            """
              Every Cn control: what it is for, an example, what it can do and its options.
              Generated from the running controls; do not edit. Open it in a browser, no server needed.
              Renew this file with: CN_UPDATE_GALLERY=1 dotnet test src/CretNet.Tests.Component
            """,
            [Asset("look-bakery.css"), Asset("gallery.css")],
            $"<body data-static class=\"cn-body\">\n{document.Body!.InnerHtml}\n<script>\n{Asset("gallery.js")}\n</script>\n{Clock()}\n</body>");
    }

    /// <summary>The page for design mocks: only the markup, with what opens on a click beside it.</summary>
    private static string MakeCatalogue(IReadOnlyList<State> states)
    {
        var body = new StringBuilder("<main class=\"catalogue\">\n");
        foreach (var entry in states.GroupBy(state => state.Entry))
        {
            var name = entry.Key.Controls.Length > 0 ? entry.Key.Names : entry.Key.Title.English;
            body.Append(CultureInfo.InvariantCulture, $"<section id=\"{entry.Key.Id}\" class=\"catalogue-entry\">\n<h2>{name}</h2>\n");
            foreach (var state in entry.Where(state => state.Feature is null or { ForMocks: true }))
            {
                var title = state.Feature is null ? string.Empty : $"<h3>{state.Feature.Title.English}</h3>\n";
                var height = state.Feature is { Height: > 0 } feature ? $" style=\"min-height:{RoomFor(feature)}px\"" : string.Empty;
                body.Append(CultureInfo.InvariantCulture, $"{title}<div class=\"catalogue-stage\"{height}>\n{state.Html}\n</div>\n");
            }

            body.Append("</section>\n");
        }

        body.Append("</main>");
        return ToFile(
            """
              Every Cn control as static HTML, for design mocks. Generated from the running controls; do not edit.
              Start a mock from a copy of this file: keep the style blocks, take the markup of a control from
              its section (the id is the name of the control in lower case) and delete the rest. The script at
              the end makes the clock of a time field work; keep it when the mock has one.
              To improve a control, change the control itself, not a copy of it. What a control can do: gallery.html.
              Renew this file with: CN_UPDATE_GALLERY=1 dotnet test src/CretNet.Tests.Component
            """,
            [
                """
                .catalogue { display: grid; gap: 14px; max-width: 1000px; margin: auto; padding: 20px 16px 48px; }
                .catalogue-entry { display: grid; grid-template-columns: minmax(0, 1fr); gap: 10px; padding: 14px; border: 1px solid var(--cn-stroke-soft); border-radius: var(--cn-radius); background: var(--cn-card); }
                .catalogue-entry > h2 { margin: 0; font: 600 13px ui-monospace, Consolas, monospace; }
                .catalogue-entry > h3 { margin: 6px 0 0; color: var(--cn-text-2); font: 12px var(--cn-font); }
                /* A dialog, a menu and a toast stay in their own frame: the transform makes a fixed position relative to it. */
                .catalogue-stage { display: grid; grid-template-columns: minmax(0, 1fr); align-content: start; gap: 12px; position: relative; transform: translateZ(0); min-width: 0; }
                """,
                ExampleLayout(),
            ],
            $"<body class=\"cn-body\">\n{body}\n{Clock()}\n</body>");
    }

    private static string ToFile(string comment, string[] styles, string body) =>
        WithStableIds($"""
            <!DOCTYPE html>
            <!--
            {comment}
            -->
            <html lang="nl">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>CretNet · Cn</title>
            {string.Join('\n', new[] { Asset("cn-ui.css"), Asset("cn-shell.css"), Asset("cn-ui.scoped.css") }.Concat(styles).Append(Body).Select(style => $"<style>\n{style}\n</style>"))}
            </head>
            {OnSeparateLines().Replace(body, "\n$0")}
            </html>

            """).ReplaceLineEndings("\n");

    // An application brings a reset and a base size of its own; these pages stand alone.
    private const string Body =
        """
        *, *::before, *::after { box-sizing: border-box; }
        .cn-body { margin: 0; background: var(--cn-ground); color: var(--cn-text); font: 14px/1.45 var(--cn-font); }
        """;

    private static string Asset(string file) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, file)).Trim();

    private static string Clock() => $"<script type=\"module\">\n{Asset("static-clock.js")}\n</script>";

    /// <summary>The height a feature asks for, with some air below what opens.</summary>
    private static int RoomFor(GalleryFeature feature) => feature.Height == 0 ? 0 : feature.Height + 24;

    /// <summary>The part of gallery.css that the examples need for their own layout.</summary>
    private static string ExampleLayout() => Asset("gallery.css").Split("/* Layout inside an example. */")[1].Split("@media")[0].Trim();

    private static string Clean(IRenderedComponent<GalleryStage> stage)
    {
        var document = new HtmlParser().ParseDocument(stage.Markup);
        RemoveBlazorAttributes(document);
        ShowInputValues(document);

        // The browser module of the rich-text editor fills it in; without a browser that happens here.
        var texts = stage.FindComponents<CnRichTextEditor>().Select(editor => editor.Instance.Value);
        foreach (var (editor, text) in document.QuerySelectorAll(".rte-editor").Zip(texts))
        {
            editor.InnerHtml = text ?? string.Empty;
        }

        foreach (var host in document.QuerySelectorAll(".cn-toast-host").Where(host => host.ChildElementCount == 0).ToList())
        {
            host.Remove();
        }

        return OutsideTextAreas().Replace(document.Body!.InnerHtml, part => part.Value.StartsWith("<textarea", StringComparison.Ordinal)
            ? part.Value
            : BlankLines().Replace(part.Value, "\n")).Trim();
    }

    private static void RemoveBlazorAttributes(IDocument document)
    {
        foreach (var element in document.All)
        {
            foreach (var attribute in element.Attributes.Where(attribute => attribute.Name.StartsWith("blazor:", StringComparison.Ordinal)).ToList())
            {
                element.RemoveAttribute(attribute.Name);
            }
        }
    }

    /// <summary>Blazor sets the value of a text area or a list from script; in a file it has to be in the markup.</summary>
    private static void ShowInputValues(IDocument document)
    {
        foreach (var textArea in document.QuerySelectorAll("textarea[value]"))
        {
            textArea.TextContent = textArea.GetAttribute("value")!;
            textArea.RemoveAttribute("value");
        }

        foreach (var list in document.QuerySelectorAll("select[value]"))
        {
            var value = list.GetAttribute("value");
            list.RemoveAttribute("value");
            list.QuerySelectorAll("option").FirstOrDefault(option => option.GetAttribute("value") == value)?.SetAttribute("selected", string.Empty);
        }
    }

    /// <summary>Ids differ on every run; numbering them keeps the file the same until a control changes.</summary>
    private static string WithStableIds(string html)
    {
        var numbers = new Dictionary<string, int>();
        return ChangingId().Replace(html, match =>
        {
            if (!numbers.TryGetValue(match.Value, out var number))
            {
                number = numbers.Count + 1;
                numbers.Add(match.Value, number);
            }

            return $"{match.Groups["name"].Value}{number}";
        });
    }

    [GeneratedRegex("(?<name>cn-icon-)[0-9]+|(?<name>cn-dialog-title-)[0-9a-f]+|(?<=-)[0-9a-f]{32}")]
    private static partial Regex ChangingId();

    [GeneratedRegex("<(section|h2|h3|thead|tbody|tr|th|td|div|li|details|template)[ >]")]
    private static partial Regex OnSeparateLines();

    [GeneratedRegex(@"(\s*\n)+")]
    private static partial Regex BlankLines();

    [GeneratedRegex("<textarea.*?</textarea>|.+?(?=<textarea|$)", RegexOptions.Singleline)]
    private static partial Regex OutsideTextAreas();

    private sealed record State(GalleryEntry Entry, GalleryFeature? Feature, string Html, IReadOnlySet<Type> Shown);
}
