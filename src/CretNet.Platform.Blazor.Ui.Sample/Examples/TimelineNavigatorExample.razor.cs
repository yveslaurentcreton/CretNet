using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class TimelineNavigatorExample
{
    private const string ChosenZoom = ".cn-gantt-zoom .cn-view-switch__option--active";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cntimelinenavigator",
        Controls = [typeof(CnTimelineNavigator)],
        Example = typeof(TimelineNavigatorExample),
        Title = new("Tijdlijn die schuift", "Scrolling timeline"),
        Purpose = new(
            "Dezelfde tijdlijn, voor een periode van jaren. Je ziet er een stuk van en schuift door de tijd.",
            "The same timeline, for a period of years. You see a part of it and scroll through time."),
        Features =
        [
            new("range", new("Wat je ziet", "What you see"), new(
                "Linksboven staan de eerste en de laatste maand die in beeld zijn. Ze veranderen terwijl je schuift.",
                "The top left shows the first and the last month in view. They change while you scroll."))
            { PointsAt = ".cn-gantt-range" },
            new("arrows", new("Eerder en later", "Earlier and later"), new(
                "Elke pijl schuift het beeld een halve breedte op. Ben je aan het begin of het einde, dan is die pijl uit.",
                "Each arrow moves the view by half its width. At the start or the end, that arrow is off."))
            { PointsAt = "[data-cn-gantt-go='-1'], [data-cn-gantt-go='1']" },
            new("today", new("Vandaag", "Today"), new(
                "Brengt je terug naar vandaag, op een derde van links. Zo opent de tijdlijn ook.",
                "Takes you back to today, a third from the left. That is also how the timeline opens."))
            { PointsAt = "[data-cn-gantt-go='0'], .cn-gantt-today" },
            new("zoom", new("Zoomen", "Zoom"), new(
                "Kies hoeveel er in beeld is: een half jaar, een jaar of drie jaar. Hoe meer maanden, hoe minder maandnamen er staan.",
                "Choose how much is in view: half a year, a year or three years. The more months, the fewer month names there are."))
            { Steps = [GalleryStep.Click(".cn-gantt-zoom .cn-view-switch__option:nth-child(3)")], PointsAt = ChosenZoom },
            new("all", new("Alles ineens", "Everything at once"), new(
                "Met \"Alles\" past de hele tijdlijn in de breedte. Dan valt er niets te schuiven en zijn beide pijlen uit.",
                "With \"Alles\" (All) the whole timeline fits the width. There is nothing to scroll then, and both arrows are off."))
            { Steps = [GalleryStep.Click(".cn-gantt-zoom .cn-view-switch__option:nth-child(4)")], PointsAt = ChosenZoom },
            new("drag", new("Slepen", "Dragging"), new(
                "Sleep de tijdlijn opzij met de muis, veeg met je vinger of draai aan het wieltje terwijl je Shift ingedrukt houdt. Slepen opent niets.",
                "Drag the timeline sideways with the mouse, swipe with your finger or turn the wheel while you hold Shift. Dragging opens nothing."))
            { PointsAt = ".cn-gantt-scroll" },
            new("keyboard", new("Met het toetsenbord", "With the keyboard"), new(
                "Ga met Tab naar de tijdlijn. De pijltjes schuiven een maand op, Home en End gaan naar het begin en het einde.",
                "Go to the timeline with Tab. The arrows move one month, Home and End go to the start and the end."))
            { PointsAt = ".cn-gantt-scroll" },
            new("fixed", new("Vaste kolommen", "Fixed columns"), new(
                "Links blijven de namen staan en rechts de cijfers, terwijl de tijd eronderdoor schuift. Op een telefoon valt de tweede kolom met cijfers weg.",
                "The names stay at the left and the figures at the right, while time slides underneath. On a phone the second column of figures is left out."))
            { PointsAt = ".cn-gantt-row:nth-child(6) .cn-gantt-label, .cn-gantt-row:nth-child(6) .cn-gantt-n > span" },
            new("months", new("Jaar en maand", "Year and month"), new(
                "Het jaartal blijft links staan zolang je iets van dat jaar ziet. De maand van vandaag is oker.",
                "The year stays at the left as long as you see something of it. The month of today is ochre."))
            { PointsAt = ".cn-gantt-yr > span, .cn-gantt-mo--now" },
            new("remember", new("Je zoom blijft", "Your zoom stays"), new(
                "De browser kan je zoom onthouden voor een volgende keer. De plaats onthoudt hij niet: je begint altijd bij vandaag.",
                "The browser can remember your zoom for the next time. It does not remember the place: you always start at today."))
            { PointsAt = ".cn-gantt-zoom" },
        ],
    };

    private object? _chosen;
}
