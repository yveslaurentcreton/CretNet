using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class TabsExample
{
    private const int Documents = 2;

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cntabs",
        Controls = [typeof(CnTabs), typeof(CnTab)],
        Example = typeof(TabsExample),
        Title = new("Tabbladen", "Tabs"),
        Purpose = new(
            "Tabbladen verdelen een pagina in delen, waarvan je er één tegelijk ziet.",
            "Tabs divide a page into parts, of which you see one at a time."),
        Features =
        [
            new("switch", new("Wisselen", "Switching"), new(
                "Een klik op een tabblad toont zijn inhoud. Die wordt pas opgebouwd als je het opent, en opnieuw als je terugkomt.",
                "A click on a tab shows its content. That is only built when you open it, and again when you come back."))
            { Steps = [GalleryStep.Click(".cn-tab:nth-child(2)")], PointsAt = ".cn-tab--active" },
            new("count", new("Aantal", "Count"), new(
                "Naast de naam kan staan hoeveel erin zit, ook als dat nul is.",
                "Beside the name can stand how much is in it, even when that is zero."))
            { Steps = [GalleryStep.Click(".cn-tab:nth-child(3)")], PointsAt = ".cn-tab-count" },
            new("right", new("Rechts van de tabbladen", "Right of the tabs"), new(
                "Rechts is plaats voor iets dat voor elk tabblad geldt, zoals een knop of een periode.",
                "On the right is room for something that applies to every tab, such as a button or a period."))
            { PointsAt = ".cn-tabs-right" },
            new("keyboard", new("Toetsenbord", "Keyboard"), new(
                "De pijltjes openen meteen het vorige of volgende tabblad. Home en End gaan naar het eerste en het laatste.",
                "The arrow keys open the previous or next tab at once. Home and End go to the first and the last."))
            { Steps = [GalleryStep.Press(".cn-tab--active", "End")], PointsAt = ".cn-tab--active" },
            new("pointer", new("Verwijzing", "Pointer"), new(
                "Iets in het ene tabblad kan een ander openen, zoals hier de knop Naar de documenten.",
                "Something in one tab can open another, such as the button Naar de documenten here."))
            { Steps = [GalleryStep.Click(".example-goto")], PointsAt = ".cn-tab--active" },
            new("start", new("Ander tabblad eerst", "Another tab first"), new(
                "Een pagina kan met een ander tabblad beginnen dan het eerste, bijvoorbeeld als je via een link komt.",
                "A page can start with another tab than the first, for example when you arrive through a link."))
            { Variant = "linked", PointsAt = ".cn-tab--active" },
            new("narrow", new("Smal scherm", "Narrow screen"), new(
                "Passen de tabbladen niet naast elkaar, dan lopen ze door op een tweede regel.",
                "When the tabs do not fit beside each other, they continue on a second line."))
            { Variant = "narrow", PointsAt = ".cn-tabs-list" },
        ],
    };

    private CnTabs _tabs = default!;

    [Parameter] public string? Variant { get; set; }
}
