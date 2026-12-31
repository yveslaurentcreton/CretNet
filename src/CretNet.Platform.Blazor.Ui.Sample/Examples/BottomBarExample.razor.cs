using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class BottomBarExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnbottombar",
        Controls = [typeof(CnBottomBar), typeof(CnBottomBarItem)],
        Example = typeof(BottomBarExample),
        Title = new("Balk onderaan op een telefoon", "Bar at the bottom of a phone"),
        Purpose = new(
            "De plaatsen waar je het vaakst heen gaat, onderaan op een telefoon en dus bij je duim. Op een breder scherm staat het menu naast de pagina en is deze balk er niet.",
            "The places you go to most, at the bottom of a phone and so near your thumb. On a wider screen the menu stands beside the page and this bar is not there."),
        Features =
        [
            new("current", new("Waar je bent", "Where you are"), new(
                "De plaats waar je bent, ligt op een eigen vlak en is vetter. Zo hangt het niet alleen van een kleur af.",
                "The place you are at lies on a patch of its own and is bolder, so it does not depend on a colour alone."))
            { PointsAt = ".cn-bottombar-item.active" },
            new("count", new("Hoeveel er wacht", "How much waits"), new(
                "Een aantal zegt hoeveel dingen er op je wachten. Is het nul, dan staat er niets.",
                "A number says how many things wait for you. When it is zero, there is nothing."))
            { PointsAt = ".cn-bottombar-count" },
            new("button", new("Een knop ertussen", "A button among them"), new(
                "Een plaats is een link. Zonder adres is het een knop, bijvoorbeeld om het hele menu te openen.",
                "A place is a link. Without an address it is a button, for example to open the whole menu."))
            { Steps = [GalleryStep.Click(".cn-bottombar-item:last-child")], PointsAt = ".cn-bottombar-item:last-child" },
            new("away", new("Een brede knop in de plaats", "A wide button in its place"), new(
                "Heeft een pagina een brede knop onderaan, zoals \"Factuur versturen\", dan schuift de balk weg en staat die knop daar.",
                "When a page has a wide button at the bottom, such as \"Send invoice\", the bar slides away and that button stands there."))
            { PointsAt = ".cn-bottombar" },
        ],
    };

    private string _at = "Start";
}
