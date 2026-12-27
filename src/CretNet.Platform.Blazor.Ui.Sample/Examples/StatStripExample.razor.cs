using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class StatStripExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnstatstrip",
        Controls = [typeof(CnStatStrip), typeof(CnStat)],
        Example = typeof(StatStripExample),
        Title = new("Kerncijfers", "Key figures"),
        Purpose = new(
            "Een rij tegels met de cijfers die je in één oogopslag wilt zien, meestal boven een lijst.",
            "A row of tiles with the figures you want to see at a glance, usually above a list."),
        Features =
        [
            new("figure", new("Naam en cijfer", "Name and figure"), new(
                "Een tegel toont een naam en groot daaronder het cijfer: een bedrag, een aantal of een percentage.",
                "A tile shows a name and, large below it, the figure: an amount, a number or a percentage."))
            { PointsAt = ".cn-stat:first-child" },
            new("sub", new("Regel eronder", "Line below it"), new(
                "Een kleine regel zegt waarover het cijfer gaat, zoals het aantal facturen of de periode. Een tegel kan ook zonder.",
                "A small line says what the figure is about, such as the number of invoices or the period. A tile can do without it."))
            { PointsAt = ".cn-stat .s" },
            new("colour", new("Rood en oker", "Red and ochre"), new(
                "Een cijfer kan rood zijn voor een probleem of oker voor wat aandacht vraagt. De app beslist wanneer.",
                "A figure can be red for a problem or ochre for what needs attention. The application decides when."))
            { PointsAt = ".cn-stat .bad, .cn-stat .warn" },
            new("click", new("Klikken op een tegel", "Clicking a tile"), new(
                "Een tegel kan iets doen, zoals de lijst eronder filteren. Hij krijgt een rand als je er met de muis over gaat; een gewone tegel niet.",
                "A tile can do something, such as filtering the list below it. It gets a border when you move the mouse over it; an ordinary tile does not."))
            { Steps = [GalleryStep.Click(".example-late")], PointsAt = ".example-late, .example-filter" },
            new("width", new("Breed en smal", "Wide and narrow"), new(
                "Er staan vier tegels naast elkaar, op een smaller scherm twee en op een telefoon één. Op een heel breed scherm passen er meer.",
                "Four tiles sit side by side, two on a narrower screen and one on a phone. A very wide screen fits more of them."))
            { PointsAt = ".cn-stats" },
        ],
    };

    private string _filter = "geen";
}
