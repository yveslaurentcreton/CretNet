using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class ChipsExample
{
    private static readonly string[] Statuses = ["Alle", "Concept", "Verstuurd", "Betaald"];
    private static readonly string[] Kinds = ["Offerte", "Order", "Levering", "Factuur", "Creditnota"];

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "chips",
        Example = typeof(ChipsExample),
        Title = new("Filterknoppen", "Filter buttons"),
        Purpose = new(
            "Om snel een deel te tonen, bijvoorbeeld alleen wat betaald is. Ze staan meestal boven een lijst, naast het zoekveld.",
            "To quickly show a part, for example only what is paid. They usually stand above a list, beside the search field."),
        Features =
        [
            new("one", new("Eén keuze", "One choice"), new(
                "Wat je aanklikt gaat aan, en de vorige keuze gaat uit. De eerste knop, Alle, brengt alles terug.",
                "What you click goes on, and the previous choice goes off. The first button, Alle, brings everything back."))
            { Steps = [GalleryStep.Click(".example-one .cn-chip:nth-child(3)")], PointsAt = ".example-one .cn-chip--on" },
            new("several", new("Meerdere tegelijk", "Several at once"), new(
                "Elke knop gaat apart aan en uit, zodat je kunt combineren.",
                "Each button goes on and off by itself, so you can combine them."))
            { Steps = [GalleryStep.Click(".example-several .cn-chip:nth-child(2)")], PointsAt = ".example-several .cn-chip--on" },
            new("on", new("Aan of uit", "On or off"), new(
                "Aan heeft een rand, tekst en lichte achtergrond in de accentkleur. Uit is grijs, en wordt donkerder als je erover beweegt.",
                "On has a border, text and light background in the accent colour. Off is grey, and turns darker when you move over it."))
            { PointsAt = ".cn-chip--on" },
            new("wrap", new("Te weinig plaats", "Not enough room"), new(
                "Passen ze niet naast elkaar, dan gaan ze verder op de volgende regel.",
                "When they do not fit side by side, they continue on the next line."))
            { PointsAt = ".example-several" },
            new("keyboard", new("Toetsenbord", "Keyboard"), new(
                "Tab gaat naar de volgende knop, de spatiebalk of Enter zet ze aan of uit. Een schermlezer zegt welke aan staan.",
                "Tab goes to the next button, the space bar or Enter switches it. A screen reader says which ones are on."))
            { PointsAt = ".example-one .cn-chip" },
        ],
    };

    private readonly HashSet<string> _kinds = ["Factuur"];
    private string _status = Statuses[0];

    private static string ClassOf(bool on) => on ? "cn-chip cn-chip--on" : "cn-chip";

    private static string Pressed(bool on) => on ? "true" : "false";

    private void Toggle(string kind)
    {
        if (!_kinds.Remove(kind))
        {
            _kinds.Add(kind);
        }
    }
}
