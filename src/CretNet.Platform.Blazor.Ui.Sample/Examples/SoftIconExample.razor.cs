using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class SoftIconExample
{
    private static readonly (string Name, CnIconKind Icon)[] Menu =
    [
        ("Klanten", CnIconKind.People),
        ("Verkoopfacturen", CnIconKind.InvoiceArrowRight),
        ("Leveranciers", CnIconKind.Shop),
        ("Aankoopfacturen", CnIconKind.InvoiceArrowLeft),
        ("Voorraad", CnIconKind.Boxes),
        ("Bank", CnIconKind.Bank),
        ("Instellingen", CnIconKind.Settings),
    ];

    private static readonly CnIconAreas Areas = new(new Dictionary<CnIconKind, string>
    {
        [CnIconKind.People] = "sales",
        [CnIconKind.InvoiceArrowRight] = "sales",
        [CnIconKind.Shop] = "purchase",
        [CnIconKind.InvoiceArrowLeft] = "purchase",
        [CnIconKind.Boxes] = "stock",
        [CnIconKind.Bank] = "money",
    });

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "soft-icons",
        Example = typeof(SoftIconExample),
        Title = new("Zachte iconen per onderdeel", "Soft icons by area"),
        Purpose = new(
            "Zachte iconen krijgen de kleur van het deel van de app waar ze bij horen. Zo zie je waar iets thuishoort voor je het leest.",
            "Soft icons take the colour of the part of the application they belong to. So you see where something belongs before you read it."),
        Features =
        [
            new("area", new("Een kleur per onderdeel", "A colour per area"), new(
                "Verkoop is hier blauw, aankoop oranje, voorraad bruin en geld goud. De app zegt één keer welk icoon waarbij hoort.",
                "Here sales is blue, purchase orange, stock brown and money gold. The application says once which icon belongs where."))
            { PointsAt = ".example-menu .cn-icon" },
            new("everywhere", new("Overal hetzelfde", "The same everywhere"), new(
                "In het menu, boven een pagina en naast een verwijzing staat hetzelfde icoon in dezelfde kleur.",
                "In the menu, above a page and beside a reference stands the same icon in the same colour."))
            { PointsAt = ".example-references .cn-icon" },
            new("tile", new("Op een tegel", "On a tile"), new(
                "Boven een pagina ligt het icoon op een tegel in een lichte tint van zijn kleur, naast de titel en wat eronder staat.",
                "Above a page the icon lies on a tile in a light shade of its colour, beside the title and what stands below it."))
            { PointsAt = ".cn-icon--tile" },
            new("none", new("Zonder onderdeel", "Without an area"), new(
                "Hoort een icoon nergens bij, dan is het grijs.",
                "An icon that belongs nowhere is grey."))
            { PointsAt = ".example-menu a:last-child .cn-icon" },
        ],
    };
}
