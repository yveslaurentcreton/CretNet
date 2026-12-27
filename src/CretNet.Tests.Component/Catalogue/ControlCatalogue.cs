using System.Globalization;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Bunit;
using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Extensions;
using CretNet.Platform.Blazor.Ui.Notifications;
using CretNet.Platform.Blazor.Ui.Sample;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace CretNet.Tests.Component.Catalogue;

/// <summary>
/// The sample page as one static file: every control with its real markup and
/// styles, and beside it what opens on a click. A design mock starts from this
/// file, so it never has to draw a control again.
/// </summary>
internal sealed partial class ControlCatalogue
{
    private static readonly Lazy<ControlCatalogue> Rendered = new(Create);

    // Only what opens on a click needs an entry here; everything else is on the page already.
    private static readonly OpenState[] OpenStates =
    [
        new("cnactionmenu", "#cnactionmenu .cn-action-menu:last-child", 240, "#cnactionmenu .cn-action-menu:last-child .cn-btn"),
        new("cnconfirmdialog", ".cn-overlay", 230, "#cnconfirmdialog .cn-btn:first-child"),
        new("cnconfirmdialog", ".cn-overlay", 230, "#cnconfirmdialog .cn-btn--danger"),
        new("cndialogfooter", ".cn-overlay", 290, "#cndialogfooter .cn-btn"),
        new("cndatefield", "#cndatefield .demo-fields > :nth-child(1) .cn-field", 350, "#cndatefield .demo-fields > :nth-child(1) .cn-date-shell"),
        new("cndatefield", "#cndatefield .demo-fields > :nth-child(2)", 430, "#cndatefield .demo-fields > :nth-child(2) .cn-date-shell"),
        new("cndatefield", "#cndatefield .demo-fields > :nth-child(4)", 350, "#cndatefield .demo-fields > :nth-child(4) .cn-date-shell"),
        new("cnpicker", "#cnpicker .cn-picker", 340, "#cnpicker .cn-picker-input"),
        new("cnpicker", ".cn-overlay", 430, "#cnpicker .cn-picker-btn"),
        new("cnstatuspicker", "#cnstatuspicker .cn-status-picker:first-child", 290, "#cnstatuspicker .cn-status-picker__trigger"),
        new("cntoasthost", ".cn-toast-host", 330, "#cntoasthost .cn-btn"),
    ];

    private ControlCatalogue(string html, IReadOnlySet<Type> controls)
    {
        Html = html;
        Controls = controls;
    }

    public static ControlCatalogue Current => Rendered.Value;

    public string Html { get; }

    /// <summary>The controls that the page shows, a generic one by its definition.</summary>
    public IReadOnlySet<Type> Controls { get; }

    private static ControlCatalogue Create()
    {
        var (culture, uiCulture) = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("nl-BE");
        try
        {
            using var context = CreateContext();
            var page = context.Render<Demo>();
            var document = new HtmlParser().ParseDocument(page.Markup);
            ShowEditorContent(document, page);
            foreach (var state in OpenStates)
            {
                document.GetElementById(state.Section)!.AppendChild(Open(state, page, document));
            }

            return new ControlCatalogue(ToFile(document), ControlsOn(page));
        }
        finally
        {
            (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = (culture, uiCulture);
        }
    }

    /// <summary>Opens on the same page as the states before it; a dialog that opens last is the last one there.</summary>
    private static IElement Open(OpenState state, IRenderedComponent<Demo> page, IDocument document)
    {
        var triggers = page.FindAll(state.Trigger).Count;
        for (var index = 0; index < triggers; index++)
        {
            page.FindAll(state.Trigger)[index].Click();
        }

        var frame = document.CreateElement("div");
        frame.ClassName = "catalogue-open";
        frame.SetAttribute("style", $"min-height:{state.Height}px");
        frame.InnerHtml = page.FindAll(state.Shows)[^1].OuterHtml;
        return frame;
    }

    private static BunitContext CreateContext()
    {
        var context = new BunitContext();
        context.Services.AddSingleton<IJSRuntime>(new CatalogueJsRuntime());
        context.Services.AddScoped<ICnNotificationClient, SampleNotifications>();
        context.Services.AddCretNetBlazorUi();
        return context;
    }

    private static HashSet<Type> ControlsOn(IRenderedComponent<Demo> page) =>
        [.. page.FindComponents<IComponent>()
            .Select(component => component.Instance.GetType())
            .Select(type => type.IsGenericType ? type.GetGenericTypeDefinition() : type)];

    /// <summary>The browser module of the rich-text editor fills it in; without a browser that happens here.</summary>
    private static void ShowEditorContent(IDocument document, IRenderedComponent<Demo> page)
    {
        var values = page.FindComponents<CnRichTextEditor>().Select(editor => editor.Instance.Value);
        foreach (var (editor, value) in document.QuerySelectorAll(".rte-editor").Zip(values))
        {
            editor.InnerHtml = value ?? string.Empty;
        }
    }

    private static string ToFile(IDocument document)
    {
        RemoveWhatNeedsTheServer(document);
        ShowInputValues(document);
        var body = OnSeparateLines().Replace(document.Body!.InnerHtml, "\n$0");

        return $"""
            <!DOCTYPE html>
            <!--
              Every Cn control as static HTML, for design mocks. Generated from the sample page; do not edit.
              Start a mock from a copy of this file: keep the style blocks, take the markup of a control from
              its section (the id is the name of the control in lower case) and delete the rest.
              To improve a control, change the control itself, not a copy of it.
              Renew this file with: CN_UPDATE_CATALOGUE=1 dotnet test src/CretNet.Tests.Component
            -->
            <html lang="nl">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>CretNet · Cn</title>
            <style>
            {Style("cn-ui.css")}
            </style>
            <style>
            {Style("cn-shell.css")}
            </style>
            <style>
            {Style("cn-ui.scoped.css")}
            </style>
            <style>
            {Style("sample.scoped.css")}
            /* What opens on a click stays inside its own frame: the transform makes a fixed position relative to it. */
            .catalogue-open {"{"} position: relative; transform: translateZ(0); {"}"}
            .catalogue-open > .cn-field {"{"} max-width: 420px; {"}"}
            .catalogue-open > .cn-action-menu, .catalogue-open > .cn-status-picker {"{"} margin-left: 180px; {"}"}
            @media (max-width: 620px) {"{"} .catalogue-open {"{"} overflow-x: auto; {"}"} {"}"}
            </style>
            </head>
            <body style="margin:0;background:var(--cn-ground);color:var(--cn-text);font-family:var(--cn-font)">
            {WithStableIds(body).Trim()}
            </body>
            </html>

            """.ReplaceLineEndings("\n");
    }

    private static string Style(string file) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, file)).Trim();

    private static void RemoveWhatNeedsTheServer(IDocument document)
    {
        foreach (var element in document.QuerySelectorAll(".demo-head select, .demo-head a").ToList())
        {
            element.Remove();
        }

        foreach (var link in document.QuerySelectorAll("a[href^='/']"))
        {
            link.SetAttribute("href", "#");
        }

        foreach (var element in document.All)
        {
            foreach (var attribute in element.Attributes.Where(attribute => attribute.Name.StartsWith("blazor:", StringComparison.Ordinal)).ToList())
            {
                element.RemoveAttribute(attribute.Name);
            }
        }
    }

    /// <summary>Blazor sets the value of a list or a text area from script; in a file it has to be in the markup.</summary>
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

    [GeneratedRegex("<(section|h2|h3|thead|tbody|tr|th|td|div)[ >]")]
    private static partial Regex OnSeparateLines();

    /// <summary>What to click, every match in turn, the element to show afterwards and the room it needs.</summary>
    private sealed record OpenState(string Section, string Shows, int Height, string Trigger);
}
