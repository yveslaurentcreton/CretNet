using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using CretNet.Platform.Blazor.Ui.Toasts;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class FlowRailExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnflowrail",
        Controls = [typeof(CnFlowRail)],
        Example = typeof(FlowRailExample),
        Title = new("Stappen", "Steps"),
        Purpose = new(
            "De stappen tonen hoever iets staat in een vaste reeks, zoals van offerte tot factuur.",
            "The steps show how far something is in a fixed sequence, such as from quote to invoice."),
        Features =
        [
            new("done", new("Klaar", "Done"), new(
                "Een afgewerkte stap heeft een vinkje in een vol bolletje.",
                "A finished step has a tick in a filled circle."))
            { PointsAt = ".cn-flowrail-step--done" },
            new("current", new("Huidige stap", "Current step"), new(
                "De huidige stap heeft een gekleurde rand en achtergrond.",
                "The current step has a coloured border and background."))
            { PointsAt = ".cn-flowrail-step--current" },
            new("pending", new("Nog te doen", "Still to do"), new(
                "Een stap die nog moet komen, is lichter. In het bolletje staat zijn nummer.",
                "A step that is still to come is lighter. The circle holds its number."))
            { PointsAt = ".cn-flowrail-step--pending" },
            new("detail", new("Extra regel", "Extra line"), new(
                "Onder de naam is plaats voor een paar woorden, zoals een bedrag of een aantal.",
                "Below the name is room for a few words, such as an amount or a number."))
            { PointsAt = ".cn-flowrail-text small" },
            new("click", new("Doorklikken", "Clicking through"), new(
                "Een stap kan klikbaar zijn en opent dan bijvoorbeeld het document. De andere stappen reageren niet.",
                "A step can be clickable and then opens the document, for example. The other steps do not respond."))
            { Steps = [GalleryStep.Click(".cn-flowrail-step:first-child")], PointsAt = ".cn-flowrail-step:not([disabled])", Height = 150 },
            new("marks", new("Hoe ver elke stap is", "How far each step is"), new(
                "In plaats van een nummer kan elke stap een teken tonen dat zich vult. Hier is de levering voor twee vijfde gedaan.",
                "Instead of a number, every step can show a mark that fills up. Here two fifths of the delivery is done."))
            { Variant = "marks", PointsAt = ".cn-mark" },
            new("large", new("Groot", "Large"), new(
                "De reeks kan ook groter, bijvoorbeeld bovenaan een pagina.",
                "The sequence can also be larger, for example at the top of a page."))
            { Variant = "large" },
            new("narrow", new("Smal scherm", "Narrow screen"), new(
                "Op een smal scherm staan de stappen onder elkaar, zonder pijltjes.",
                "On a narrow screen the steps stand below each other, without arrows."))
            { PointsAt = ".cn-flowrail" },
        ],
    };

    private List<CnFlowStep> _steps = [];

    [Parameter] public string? Variant { get; set; }

    [Inject] private CnToastService Toasts { get; set; } = default!;

    protected override void OnInitialized() => _steps =
    [
        new("Offerte", "€ 2.662,00", CnFlowState.Done, () => Toasts.Information("Offerte 2026-014 geopend")),
        new("Order", "bevestigd", CnFlowState.Done, () => Toasts.Information("Order 2026-009 geopend")),
        new("Levering", "2 van 5", CnFlowState.Current) { Done = .4 },
        new("Factuur", null, CnFlowState.Pending),
    ];
}
