using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class ViewSwitchExample
{
    private const string Chosen = ".example-view .cn-view-switch__option--active";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnviewswitch",
        Controls = [typeof(CnViewSwitch<>)],
        Example = typeof(ViewSwitchExample),
        Title = new("Weergave kiezen", "Choosing a view"),
        Purpose = new(
            "Een paar weergaven van hetzelfde scherm naast elkaar, zoals dag, week en maand. Er staat er één tegelijk aan.",
            "A few views of the same screen side by side, such as day, week and month. One of them is on at a time."),
        Features =
        [
            new("choose", new("Kiezen", "Choosing"), new(
                "Klik op een weergave. Ze krijgt een kleur en het scherm eronder verandert mee.",
                "Click a view. It gets a colour and the screen below it changes with it."))
            { Steps = [GalleryStep.Click(".example-view .cn-view-switch__option:first-child")], PointsAt = Chosen },
            new("keyboard", new("Met de pijltjes", "With the arrow keys"), new(
                "Pijl links en rechts kiezen meteen de vorige of de volgende weergave. Na de laatste komt weer de eerste.",
                "Arrow left and right pick the previous or the next view at once. After the last comes the first again."))
            { Steps = [GalleryStep.Press(Chosen, "ArrowRight")], PointsAt = Chosen },
            new("ends", new("Begin en einde", "Start and end"), new(
                "Home kiest de eerste weergave en End de laatste.",
                "Home picks the first view and End the last one."))
            { Steps = [GalleryStep.Press(Chosen, "End")], PointsAt = Chosen },
            new("tab", new("Eén keer Tab", "One press of Tab"), new(
                "Met Tab kom je op de gekozen weergave. Nog een keer Tab en je bent voorbij de hele rij.",
                "Tab takes you to the chosen view. Another Tab and you are past the whole row."))
            { PointsAt = ".example-view" },
            new("touch", new("Met je vinger", "With your finger"), new(
                "Op een telefoon of tablet zijn de knoppen hoger, zodat je ze makkelijk raakt.",
                "On a phone or tablet the buttons are taller, so they are easy to hit."))
            { PointsAt = ".example-view" },
        ],
    };

    private SampleView _view = SampleView.Week;

    private static string NameOf(SampleView view) => view switch
    {
        SampleView.Day => "Dag",
        SampleView.Week => "Week",
        SampleView.Month => "Maand",
        _ => "Lijst",
    };

    private static string PeriodOf(SampleView view) => view switch
    {
        SampleView.Day => "Donderdag 24 september 2026",
        SampleView.Week => "21 tot 27 september 2026",
        SampleView.Month => "September 2026",
        _ => "Alle afspraken vanaf 24 september 2026",
    };

    private enum SampleView
    {
        Day,
        Week,
        Month,
        List,
    }
}
