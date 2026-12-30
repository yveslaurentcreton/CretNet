using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class MarkExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnmark",
        Controls = [typeof(CnMark)],
        Example = typeof(MarkExample),
        Title = new("Hoe ver iets is", "How far something is"),
        Purpose = new(
            "Een klein teken dat zich vult: leeg wacht, half is deels, vol is klaar. Je ziet het zonder te lezen.",
            "A small mark that fills up: empty waits, half is partly done, full is done. You see it without reading."),
        Features =
        [
            new("waiting", new("Wacht", "Waiting"), new(
                "Er is nog niets gebeurd.",
                "Nothing has happened yet."))
            { PointsAt = ".example-waiting" },
            new("partly", new("Deels", "Partly"), new(
                "Het teken vult zich van links naar rechts, zo ver als het echt is.",
                "The mark fills from left to right, as far as it really is."))
            { PointsAt = ".example-partly" },
            new("done", new("Klaar", "Done"), new(
                "Vol, in de accentkleur.",
                "Full, in the accent colour."))
            { PointsAt = ".example-done" },
            new("moves", new("Het beweegt mee", "It moves along"), new(
                "Gaat iets vooruit, dan loopt het teken rustig vol. Wie in zijn toestel minder beweging kiest, ziet het meteen op zijn plaats.",
                "When something advances, the mark fills up calmly. Whoever chose less movement on their device sees it in place at once."))
            { Steps = [GalleryStep.Click(".example-next"), GalleryStep.Click(".example-next")], PointsAt = ".example-moves" },
            new("words", new("Altijd met woorden", "Always with words"), new(
                "De tekst ernaast zegt hetzelfde. Staat er geen tekst, dan leest een schermlezer voor wat de app meegeeft.",
                "The text beside it says the same. Without a text, a screen reader reads what the application supplies."))
            { PointsAt = ".cn-mark" },
            new("shape", new("Een eigen vorm", "A shape of its own"), new(
                "Een stijl kan het teken een andere vorm geven. Kies bovenaan Een bakkerij en het wordt een brood.",
                "A look can give the mark another shape. Choose A bakery at the top and it becomes a loaf."))
            { PointsAt = ".cn-mark" },
        ],
    };

    private int _done = 2;
}
