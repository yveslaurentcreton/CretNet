using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class HelpLinkExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnhelplink",
        Controls = [typeof(CnHelpLink)],
        Example = typeof(HelpLinkExample),
        Title = new("Hulplink", "Help link"),
        Purpose = new(
            "Een klein vraagteken naast een titel brengt je naar de uitleg in de handleiding. Zo blijft het scherm zelf kort.",
            "A small question mark beside a title takes you to the explanation in the manual. That keeps the screen itself short."),
        Features =
        [
            new("open", new("Handleiding openen", "Opening the manual"), new(
                "Een klik opent de handleiding bij het stuk over deze titel. Dat gebeurt in een nieuw tabblad, dus je scherm blijft staan.",
                "A click opens the manual at the part about this title. That happens in a new tab, so your screen stays as it is."))
            { PointsAt = ".cn-help-link" },
            new("tooltip", new("Tooltip", "Tooltip"), new(
                "Wijs je het vraagteken aan, dan lees je Meer in de handleiding. Een schermlezer leest hetzelfde voor.",
                "Point at the question mark and you read More in the manual. A screen reader reads out the same."))
            { PointsAt = ".example-standard" },
            new("own-text", new("Eigen tooltip", "Own tooltip"), new(
                "De tooltip kan ook zeggen wat je er precies leest.",
                "The tooltip can also say what exactly you will read there."))
            { PointsAt = ".example-own" },
            new("quiet", new("Onopvallend", "Unobtrusive"), new(
                "Het vraagteken is dun en grijs. Het kleurt pas als je het aanwijst of er met Tab op komt.",
                "The question mark is thin and grey. It only takes on colour when you point at it or reach it with Tab."))
            { PointsAt = ".example-standard" },
            new("style", new("Andere icoonstijl", "Other icon style"), new(
                "Een scherm kan het in een andere icoonstijl tonen.",
                "A screen can show it in another icon style."))
            { PointsAt = ".example-own" },
        ],
    };
}
