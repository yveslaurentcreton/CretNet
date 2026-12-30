using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class BadgeExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnbadge",
        Controls = [typeof(CnBadge)],
        Example = typeof(BadgeExample),
        Title = new("Label", "Badge"),
        Purpose = new(
            "Een klein label dat in een woord of twee zegt hoe het met iets staat. Je ziet het in lijsten, naast titels en in zoekresultaten.",
            "A small label that says in a word or two how something stands. You see it in lists, beside titles and in search results."),
        Features =
        [
            new("neutral", new("Grijs", "Grey"), new(
                "De gewone vorm, voor alles wat geen aandacht hoeft te trekken.",
                "The ordinary form, for everything that does not have to draw attention."))
            { PointsAt = ".cn-badge:first-child" },
            new("accent", new("Accentkleur", "Accent colour"), new(
                "De vorm die opvalt, in de kleur van de app.",
                "The form that stands out, in the colour of the application."))
            { PointsAt = ".cn-badge--accent" },
            new("content", new("Tekst, cijfer of icoon", "Text, number or icon"), new(
                "Er past een korte tekst in, een aantal of een icoon. De tekst blijft altijd op één regel.",
                "It holds a short text, a number or an icon. The text always stays on one line."))
            { PointsAt = ".cn-badge:nth-child(3), .example-icon" },
            new("done", new("Hoe ver het is", "How far it is"), new(
                "Een teken vóór de tekst vult zich: half voor deels, vol voor klaar.",
                "A mark before the text fills up: half for partly, full for done."))
            { PointsAt = ".example-done" },
            new("alert", new("Opgelet en te laat", "Attention and late"), new(
                "Twee vormen vragen aandacht: een voor wat je moet nakijken, en een rode voor wat te laat of fout is.",
                "Two forms ask for attention: one for what you have to look at, and a red one for what is late or wrong."))
            { PointsAt = ".cn-badge--warn, .cn-badge--danger" },
            new("plain", new("Geen knop", "Not a button"), new(
                "Een label toont alleen iets. Erop klikken doet niets.",
                "A badge only shows something. Clicking it does nothing."))
            { PointsAt = ".cn-badge" },
        ],
    };
}
