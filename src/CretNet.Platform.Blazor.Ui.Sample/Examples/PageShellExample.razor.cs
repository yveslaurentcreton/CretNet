using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class PageShellExample
{
    private static readonly (string? Group, (string Name, CnIconKind Icon)[] Screens)[] Menu =
    [
        (null, [("Start", CnIconKind.Home)]),
        ("Verkoop", [("Klanten", CnIconKind.People), ("Offertes", CnIconKind.DocumentSpark), ("Facturen", CnIconKind.InvoiceArrowRight)]),
        ("Aankoop", [("Leveranciers", CnIconKind.Shop), ("Ontvangsten", CnIconKind.BoxCheck)]),
    ];

    private static readonly CnBreadcrumbItem[] Trail = [new("Klanten", "#page-shell"), new("Fabrikam")];

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "page-shell",
        Example = typeof(PageShellExample),
        Title = new("Pagina en navigatiebalk", "Page and shell"),
        Purpose = new(
            "Het kader rond elk scherm: links het menu, bovenaan een balk, en daaronder de pagina zelf. Hier staat het in het klein.",
            "The frame around every screen: the menu on the left, a bar at the top and the page itself below it. Here it is in a small version."),
        Features =
        [
            new("menu", new("Navigatiebalk", "Navigation bar"), new(
                "Alle schermen, in groepen met een kleine titel. Het scherm waar je bent, heeft de accentkleur.",
                "All screens, in groups with a small title. The screen you are on has the accent colour."))
            { PointsAt = ".cn-nav-item.active, .cn-nav-group" },
            new("rail", new("Ingeklapt", "Collapsed"), new(
                "Alleen de iconen blijven over, zodat de pagina meer plaats krijgt. Dezelfde knop klapt het menu weer open.",
                "Only the icons remain, so the page gets more room. The same button opens the menu again."))
            { Steps = [GalleryStep.Click(".example-rail")], PointsAt = ".example-rail" },
            new("topbar", new("Bovenbalk", "Top bar"), new(
                "Waar je bent, zoeken, en de knoppen die je overal nodig hebt. De balk blijft staan als je naar beneden gaat.",
                "Where you are, search, and the buttons you need everywhere. The bar stays in place when you move down."))
            { PointsAt = ".cn-topbar .cnb, .cn-topbar-search, .cn-topbar-right" },
            new("search", new("Zoeken", "Search"), new(
                "Op een breed scherm staat het zoekveld in het midden, en het verspringt niet als je het menu inklapt. Op een telefoon is het er niet.",
                "On a wide screen the search field stands in the middle, and it does not move when you collapse the menu. On a phone it is not there."))
            { PointsAt = ".cn-topbar-search" },
            new("counter", new("Teller", "Counter"), new(
                "Een klein getal op een knop, bijvoorbeeld voor nieuwe meldingen.",
                "A small number on a button, for example for new notifications."))
            { PointsAt = ".cn-tb-badge" },
            new("head", new("Titel en acties", "Title and actions"), new(
                "De naam van de pagina met een korte regel eronder, en rechts de knoppen. Is er te weinig plaats, dan gaan die naar de volgende regel.",
                "The name of the page with a short line below it, and the buttons on the right. When there is not enough room they move to the next line."))
            { PointsAt = ".cn-page-head" },
            new("columns", new("Twee kolommen", "Two columns"), new(
                "Kaarten staan naast elkaar, en op een tablet of telefoon onder elkaar.",
                "Cards stand side by side, and below each other on a tablet or a phone."))
            { PointsAt = ".cn-two-col .cn-card" },
            new("details", new("Gegevens en stappen", "Details and steps"), new(
                "Gegevens hebben links een naam en rechts de waarde. Een lijst met stappen begint elke regel met de datum.",
                "Details have a name on the left and the value on the right. A list of steps starts every line with the date."))
            { PointsAt = ".cn-kv, .cn-timeline" },
            new("width", new("Breedte", "Width"), new(
                "De pagina staat in het midden en wordt niet breder dan 1240 beeldpunten. Op een heel breed scherm mag het 1480 of 1720 zijn.",
                "The page stands in the middle and is no wider than 1240 pixels. On a very wide screen that becomes 1480 or 1720."))
            { PointsAt = ".cn-page" },
            new("phone", new("Op een telefoon", "On a phone"), new(
                "Het menu verdwijnt en links bovenaan komt een knop met drie streepjes. Kaarten staan onder elkaar.",
                "The menu disappears and a button with three lines appears at the top left. Cards stand below each other."))
            { Variant = "phone", PointsAt = ".cn-hamburger" },
            new("phone-menu", new("Menu op een telefoon", "Menu on a phone"), new(
                "Het menu schuift over de pagina, die donkerder wordt. Een tik ernaast sluit het weer.",
                "The menu slides over the page, which turns darker. A tap beside it closes it again."))
            { Variant = "phone", Steps = [GalleryStep.Click(".cn-hamburger")], PointsAt = ".cn-nav-item.active" },
        ],
    };

    private bool _isCollapsed;
    private bool _menuOpen;

    [Parameter] public string? Variant { get; set; }

    private bool IsCollapsed => _isCollapsed && Variant is null;

    private string MenuOnPhone => $"position:absolute;inset:0 auto 0 0;width:226px;transform:{(_menuOpen ? "none" : "translateX(-100%)")}";

    protected override void OnParametersSet()
    {
        if (Variant != "phone")
        {
            _menuOpen = false;
        }
    }

    /// <summary>What cn-shell.css does on a phone, so it also shows on a wide screen.</summary>
    private string? Phone(string style) => Variant == "phone" ? style : null;
}
