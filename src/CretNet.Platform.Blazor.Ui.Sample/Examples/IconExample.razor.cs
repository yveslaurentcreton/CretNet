using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class IconExample
{
    private const string Large = "width:28px;height:28px";

    private static readonly CnIconAppearance Natural = new(CnIconStyle.Natural);
    private static readonly CnIconKind[] Kinds = Enum.GetValues<CnIconKind>();

    private static readonly (string Name, CnIconStyle Style)[] Drawings =
    [
        ("Omlijning", CnIconStyle.Outline),
        ("Natuurlijk", CnIconStyle.Natural),
        ("Porselein", CnIconStyle.Porcelain),
        ("Lijn", CnIconStyle.Line),
        ("Zacht", CnIconStyle.Soft),
    ];

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnicon",
        Controls = [typeof(CnIcon)],
        Example = typeof(IconExample),
        Title = new("Iconen", "Icons"),
        Purpose = new(
            "De iconen in menu's, knoppen, lijsten en titels. Hoe ze eruitzien, hangt af van de gekozen stijl. Die vind je hieronder.",
            "The icons in menus, buttons, lists and titles. What they look like depends on the chosen style, which you find below."),
        Features =
        [
            new("all", new("Alle iconen", "All icons"), new(
                $"{Kinds.Length} iconen, elk met een vaste naam in het Engels. Gebruik die naam als je er een op een scherm wilt.",
                $"{Kinds.Length} icons, each with a fixed name in English. Use that name when you want one on a screen."))
            { PointsAt = ".example-all" },
            new("search", new("Zoeken op naam", "Find by name"), new(
                "Typ een deel van de naam. Hier zie je alles met document in de naam. Ctrl+F in je browser werkt ook.",
                "Type a part of the name. Here is everything with document in its name. Ctrl+F in your browser works too."))
            { Steps = [GalleryStep.Type(".example-search input", "document")], PointsAt = ".example-search input" },
            new("size", new("Grootte", "Size"), new(
                "Gewoonlijk 16 beeldpunten, zo groot als de tekst ernaast. Groter kan ook, bijvoorbeeld bij de titel van een pagina, en elk formaat blijft scherp.",
                "Usually 16 pixels, as large as the text beside it. Larger is possible too, for example with the title of a page, and every size stays sharp."))
            { PointsAt = ".example-sizes svg" },
            new("drawing", new("Vijf tekeningen", "Five drawings"), new(
                "Elk icoon bestaat als omlijning, als natuurlijke tekening, in porselein, als dunne lijn en zacht. De zeven jongste zijn alleen in de laatste vorm getekend en zien er in de andere ook zo uit.",
                "Every icon exists as an outline, as a natural drawing, in porcelain, as a thin line and soft. The seven youngest are drawn in the last form only and look the same in the others."))
            { PointsAt = ".example-drawing" },
            new("shared", new("Zelfde omlijning", "Same outline"), new(
                "In de omlijning delen enkele iconen een tekening. Een vrachtwagen is daar bijvoorbeeld een doos.",
                "As an outline a few icons share a drawing. A truck, for example, is a box there."))
            { PointsAt = ".example-sizes + .example-drawing" },
            new("colour", new("Kleur", "Colour"), new(
                "Een omlijning en een lijn nemen de kleur van de tekst over. De andere houden hun eigen kleuren.",
                "An outline and a line take the colour of the text. The others keep their own colours."))
            { PointsAt = ".example-coloured" },
            new("reader", new("Voor een schermlezer", "For a screen reader"), new(
                "Een schermlezer slaat iconen over. De betekenis staat dus altijd in de tekst ernaast, of in de titel van een knop zonder tekst.",
                "A screen reader skips icons. So the meaning is always in the text beside it, or in the title of a button without text."))
            { PointsAt = ".example-buttons .cn-btn" },
        ],
    };

    private string? _search;

    private IEnumerable<CnIconKind> Found =>
        Kinds.Where(kind => string.IsNullOrWhiteSpace(_search) || kind.ToString().Contains(_search.Trim(), StringComparison.OrdinalIgnoreCase));
}
