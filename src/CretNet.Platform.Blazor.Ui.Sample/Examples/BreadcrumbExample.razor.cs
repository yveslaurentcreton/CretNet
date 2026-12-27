using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class BreadcrumbExample
{
    private const string Page = "#cnbreadcrumb";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnbreadcrumb",
        Controls = [typeof(CnBreadcrumb)],
        Example = typeof(BreadcrumbExample),
        Title = new("Kruimelpad", "Breadcrumb"),
        Purpose = new(
            "Een kruimelpad toont waar je bent en brengt je met één klik terug naar een hoger niveau.",
            "A breadcrumb shows where you are and takes you back to a higher level with one click."),
        Features =
        [
            new("here", new("Waar je bent", "Where you are"), new(
                "De laatste stap is de huidige pagina. Die is donkerder en niet klikbaar.",
                "The last step is the current page. It is darker and cannot be clicked."))
            { PointsAt = ".example-short .cnb-here" },
            new("back", new("Terug naar boven", "Back up"), new(
                "Een klik op een vorige stap opent die pagina.",
                "A click on an earlier step opens that page."))
            { PointsAt = ".example-short a" },
            new("folded", new("Ingeklapt midden", "Folded middle"), new(
                "Zijn er meer dan twee niveaus boven de huidige pagina, dan blijven het eerste en het laatste staan. De rest zit achter de drie puntjes.",
                "With more than two levels above the current page, the first and the last stay. The rest is behind the three dots."))
            { PointsAt = ".cnb-more" },
            new("unfold", new("Drie puntjes openen", "Opening the dots"), new(
                "Een klik toont de verborgen niveaus onder elkaar. Een keuze, nog een klik of een klik ernaast sluit ze weer.",
                "A click shows the hidden levels below each other. A choice, another click or a click beside them closes them again."))
            { Steps = [GalleryStep.Click(".cnb-more")], PointsAt = ".cnb-menu", Height = 160, ForMocks = true },
            new("all", new("Meer niveaus zichtbaar", "More levels in view"), new(
                "Een scherm met veel plaats kan meer niveaus tonen vóór het midden inklapt.",
                "A screen with plenty of room can show more levels before the middle folds."))
            { Variant = "all", PointsAt = ".example-deep .cnb" },
            new("no-page", new("Niveau zonder pagina", "Level without a page"), new(
                "Heeft een niveau geen eigen pagina, dan is het gewone tekst.",
                "When a level has no page of its own, it is plain text."))
            { PointsAt = ".example-short .cnb-link" },
            new("long", new("Lange naam", "Long name"), new(
                "Is er te weinig plaats, dan wordt de laatste naam afgekapt. In de tooltip staat ze volledig.",
                "When there is too little room, the last name is cut off. The tooltip shows all of it."))
            { PointsAt = ".example-long .cnb-here" },
        ],
    };

    private static readonly CnBreadcrumbItem[] Short = [new("Instellingen", Page), new("Verkoop"), new("Herinneringen")];

    private static readonly CnBreadcrumbItem[] Deep =
    [
        new("Klanten", Page), new("Contoso", Page), new("Projecten", Page), new("Fietsenstalling", Page), new("Meerwerk"),
    ];

    private static readonly CnBreadcrumbItem[] Long =
    [
        new("Projecten", Page), new("Fietsenstalling met laadpunten voor personeel en bezoekers van het magazijn"),
    ];

    [Parameter] public string? Variant { get; set; }
}
