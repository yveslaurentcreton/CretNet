using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class NavGroupExample
{
    private static readonly (string Name, CnIconKind Icon, (string Name, CnIconKind Icon)[] Places)[] Groups =
    [
        ("Verkoop", CnIconKind.Bag, [("Klanten", CnIconKind.People), ("Offertes", CnIconKind.DocumentTag), ("Facturen", CnIconKind.InvoiceArrowRight)]),
        ("Aankoop", CnIconKind.Cart, [("Leveranciers", CnIconKind.Shop), ("Ontvangsten", CnIconKind.BoxCheck)]),
    ];

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnnavgroup",
        Controls = [typeof(CnNavGroup)],
        Example = typeof(NavGroupExample),
        Title = new("Inklapbare groep in het menu", "Folding group of the menu"),
        Purpose = new(
            "Een groep in het menu met een eigen icoon. Ze klapt open en dicht, zodat een lang menu kort blijft.",
            "A group of the menu with an icon of its own. It opens and folds, so a long menu stays short."),
        Features =
        [
            new("open", new("Open en dicht", "Open and folded"), new(
                "Een klik op de naam opent de groep, en nog een klik sluit ze. De app kiest welke open staat, zoals die van de huidige pagina.",
                "A click on the name opens the group, and another one folds it. The application chooses which one is open, such as the one of the present page."))
            { PointsAt = ".cn-nav-fold.is-open" },
            new("fold", new("Een andere openen", "Opening another one"), new(
                "In dit voorbeeld is er één groep tegelijk open.",
                "In this example one group is open at a time."))
            { Steps = [GalleryStep.Click(".cn-nav-fold:nth-of-type(2) > button")], PointsAt = ".cn-nav-fold.is-open" },
            new("current", new("Waar je bent", "Where you are"), new(
                "Is de groep dicht en is de huidige pagina erin, dan valt de groep zelf op.",
                "When the group is folded and the present page is in it, the group itself stands out."))
            { Steps = [GalleryStep.Click(".cn-nav-fold:first-of-type > button")], PointsAt = ".cn-nav-item.active" },
            new("rail", new("In het smalle menu", "In the narrow menu"), new(
                "Daar is alleen plaats voor het icoon. De plaatsen openen ernaast, tot je er een kiest, ernaast klikt of op Escape drukt.",
                "There is only room for the icon there. The places open beside it, until you pick one, click elsewhere or press Escape."))
            { Variant = "rail", PointsAt = ".cn-nav-fold__places", Height = 230 },
        ],
    };

    private string? _open = "Verkoop";

    [Parameter] public string? Variant { get; set; }
}
