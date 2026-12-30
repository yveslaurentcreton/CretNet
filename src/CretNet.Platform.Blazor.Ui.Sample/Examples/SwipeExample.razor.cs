using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class SwipeExample
{
    private static readonly string[] Tasks = ["Offerte nakijken", "Contoso terugbellen", "Rekening indienen"];

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnswipe",
        Controls = [typeof(CnSwipe)],
        Example = typeof(SwipeExample),
        Title = new("Vegen met een vinger", "Swiping with a finger"),
        Purpose = new(
            "Een kortere weg op een aanraakscherm: veeg een rij weg om ze af te werken, of veeg naar de volgende dag. Een muis en een toetsenbord merken er niets van.",
            "A shorter way on a touch screen: swipe a row to finish it, or swipe to the next day. A mouse and a keyboard notice nothing of it."),
        Features =
        [
            new("start", new("Beginnen", "Starting"), new(
                "De rij beweegt mee met je vinger, en erachter komt in beeld wat er zal gebeuren. Laat je hier al los, dan gebeurt er niets.",
                "The row moves along with your finger, and behind it you see what will happen. When you let go here already, nothing happens."))
            { Variant = "near", PointsAt = ".cn-swipe-behind" },
            new("far", new("Ver genoeg", "Far enough"), new(
                "Is het icoon helemaal zichtbaar, dan ben je ver genoeg. Laat los en het gebeurt.",
                "Once the icon is fully visible you are far enough. Let go and it happens."))
            { Variant = "far", PointsAt = ".cn-swipe-behind .cn-icon" },
            new("scroll", new("Scrollen blijft scrollen", "Scrolling stays scrolling"), new(
                "Op en neer vegen verschuift de pagina, zoals altijd. Pas als je duidelijk opzij gaat, beweegt de rij.",
                "Moving up and down scrolls the page, as always. Only when you clearly go sideways does the row move."))
            { PointsAt = ".cn-swipe" },
            new("other", new("Altijd ook anders", "Always another way too"), new(
                "Vegen is een extra. Hetzelfde kan altijd met iets wat je ziet, zoals hier het vakje.",
                "Swiping is an extra. The same is always possible with something you see, such as the box here."))
            { Steps = [GalleryStep.Choose("input[type=checkbox]", "true")], PointsAt = "input[type=checkbox]" },
        ],
    };

    private readonly HashSet<string> _done = [];

    [Parameter] public string? Variant { get; set; }

    private void Toggle(string task)
    {
        if (!_done.Remove(task))
            _done.Add(task);
    }
}
