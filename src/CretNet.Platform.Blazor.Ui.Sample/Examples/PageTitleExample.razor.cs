using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Navigation;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class PageTitleExample
{
    private const string NameField = ".cn-input";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnpagetitle",
        Controls = [typeof(CnPageTitle)],
        Example = typeof(PageTitleExample),
        Title = new("Paginatitel", "Page title"),
        Purpose = new(
            "De naam van de pagina staat op drie plaatsen tegelijk: als titel, in het kruimelpad en op het tabblad van de browser.",
            "The name of the page stands in three places at once: as the title, in the breadcrumb and on the browser tab."),
        Features =
        [
            new("browser", new("Tabblad van de browser", "Browser tab"), new(
                "Dezelfde naam komt op het tabblad van je browser, zodat je de pagina terugvindt tussen andere.",
                "The same name appears on the tab of your browser, so you can find the page among others."))
            { PointsAt = ".cn-page-title > span" },
            new("trail", new("Kruimelpad", "Breadcrumb"), new(
                "De naam sluit vanzelf aan bij het kruimelpad, achter de pagina waar je vandaan komt.",
                "The name joins the breadcrumb by itself, after the page you came from."))
            { PointsAt = ".cnb-here" },
            new("main", new("Hoofdpagina", "Main page"), new(
                "Een hoofdpagina, zoals een lijst, begint een nieuw kruimelpad.",
                "A main page, such as a list, starts a new breadcrumb."))
            { Variant = "main", PointsAt = ".cnb-here" },
            new("rename", new("Andere naam", "Another name"), new(
                "Verandert de naam, dan volgen de titel, het kruimelpad en het tabblad meteen.",
                "When the name changes, the title, the breadcrumb and the browser tab follow at once."))
            { Steps = [GalleryStep.Type(NameField, "Fietsenstalling")], PointsAt = ".cn-page-title > span, .cnb-here" },
            new("empty", new("Nog geen naam", "No name yet"), new(
                "Zolang de naam nog niet gekend is, blijft het kruimelpad zoals het was.",
                "As long as the name is not known yet, the breadcrumb stays as it was."))
            { Steps = [GalleryStep.Type(NameField, "")], PointsAt = ".cnb-here" },
            new("icon", new("Icoon", "Icon"), new(
                "Vóór de titel kan een icoon staan. Het volgt de icoonstijl van de app.",
                "An icon can stand before the title. It follows the icon style of the application."))
            { PointsAt = ".cn-page-title > .cn-icon" },
            new("long", new("Lange naam", "Long name"), new(
                "Een lange naam loopt door op de volgende regel, naast het icoon.",
                "A long name continues on the next line, beside the icon."))
            {
                Steps =
                [
                    GalleryStep.Type(NameField, "Fietsenstalling met laadpunten, camera's en verlichting voor personeel en bezoekers "
                        + "van het magazijn, fase twee"),
                ],
                PointsAt = ".cn-page-title > span",
            },
            new("own-head", new("Eigen kop", "Own heading"), new(
                "Een pagina die haar kop zelf tekent, bijvoorbeeld met een status en een knop, geeft enkel de naam door.",
                "A page that draws its own heading, for example with a status and a button, only passes on the name."))
            { Variant = "own-head", PointsAt = ".cn-page-head" },
        ],
    };

    private string? _name = "Offerte 2026-014";
    private string? _started;

    [Parameter] public string? Variant { get; set; }

    [Inject] private CnBreadcrumbService Breadcrumbs { get; set; } = default!;

    protected override void OnInitialized() => Breadcrumbs.Changed += Redraw;

    protected override void OnParametersSet()
    {
        var variant = Variant ?? string.Empty;
        if (_started == variant)
        {
            return;
        }

        // The page a person comes from, as an earlier page title left it.
        _started = variant;
        Breadcrumbs.Clear();
        Breadcrumbs.Set(new CnBreadcrumbItem("Offertes", "#cnpagetitle"));
    }

    public void Dispose() => Breadcrumbs.Changed -= Redraw;

    private void Redraw() => _ = InvokeAsync(StateHasChanged);
}
