using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class LookExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "look",
        Example = typeof(LookExample),
        Title = new("Een eigen stijl", "A look of your own"),
        Purpose = new(
            "Hoe een onderdeel werkt, is overal hetzelfde. Hoe het eruitziet, kiest elke app of klant zelf, met een lijst waarden.",
            "How a control works is the same everywhere. How it looks is for every application or customer to choose, with a list of values."),
        Features =
        [
            new("list", new("Een stijl is een lijst", "A look is a list"), new(
                "Kleuren, letters, hoeken, hoogtes en beweging hebben elk een naam. Een stijl geeft die namen een waarde, in één bestand.",
                "Colours, letters, corners, heights and movement each have a name. A look gives those names a value, in one file."))
            { PointsAt = ".example-colours" },
            new("switch", new("Twee stijlen", "Two looks"), new(
                "Kies bovenaan Een bakkerij, een verzonnen klant. Alle onderdelen van de galerij veranderen mee, en ze werken nog altijd hetzelfde.",
                "Choose A bakery at the top, an invented customer. Every control of the gallery changes, and they all still work the same."))
            { PointsAt = ".example-parts" },
            new("default", new("Wat je weglaat", "What you leave out"), new(
                "Een stijl noemt alleen wat anders is. Al de rest blijft zoals het zonder stijl is.",
                "A look only names what is different. Everything else stays as it is without a look."))
            { PointsAt = ".example-shape" },
            new("mark", new("Een eigen teken", "A mark of its own"), new(
                "Het teken dat zegt hoe ver iets is, kan elke vorm hebben: een bolletje, een vinkje uit een logo of een brood.",
                "The mark that says how far something is can have any shape: a dot, the tick of a logo or a loaf."))
            { PointsAt = ".example-parts .cn-badge, .example-mark" },
        ],
    };
}
