using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class AccordionExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnaccordion",
        Controls = [typeof(CnAccordion), typeof(CnAccordionItem)],
        Example = typeof(AccordionExample),
        Title = new("Uitklapblokken", "Accordion"),
        Purpose = new(
            "Uitklapblokken verdelen een lange pagina in stukken, die je elk apart open- en dichtklapt.",
            "An accordion divides a long page into sections, each of which you open and close on its own."),
        Features =
        [
            new("open", new("Openklappen", "Opening"), new(
                "Een klik op de titel opent het blok. De andere blokken blijven zoals ze zijn, dus er kunnen er meer open staan.",
                "A click on the title opens the section. The others stay as they are, so more than one can be open."))
            {
                Steps = [GalleryStep.Click(".cn-accordion__item:nth-child(2) .cn-accordion__header")],
                PointsAt = ".cn-accordion__item:nth-child(2)",
            },
            new("close", new("Dichtklappen", "Closing"), new(
                "Nog een klik op de titel sluit het blok. De inhoud is er alleen zolang het open is.",
                "Another click on the title closes the section. Its content only exists while it is open."))
            {
                // Only the first one is open, so closing it and closing them all come to the same.
                Steps = [GalleryStep.Click(".example-collapse, .cn-accordion__item:nth-child(1) .cn-accordion__header")],
                PointsAt = ".cn-accordion__item:nth-child(1)",
            },
            new("start", new("Open bij het begin", "Open at the start"), new(
                "Een scherm kiest welke blokken al open staan als je het opent.",
                "A screen decides which sections are open when you arrive."))
            { PointsAt = ".cn-accordion__item.is-open .cn-accordion__header" },
            new("count", new("Aantal", "Count"), new(
                "Rechts kan staan hoeveel erin zit, zodat je het blok daarvoor niet moet openen.",
                "On the right can stand how much is in it, so you do not have to open the section for that."))
            { PointsAt = ".cn-accordion__count" },
            new("dimmed", new("Grijze titel", "Grey title"), new(
                "Een blok waar nu niets in zit, kan grijs zijn. Openen gaat nog altijd.",
                "A section with nothing in it right now can be grey. It still opens."))
            {
                Steps = [GalleryStep.Click(".cn-accordion__item--dimmed .cn-accordion__header")],
                PointsAt = ".cn-accordion__item--dimmed",
            },
            new("all", new("Alles tegelijk", "All at once"), new(
                "Een scherm kan knoppen tonen die alle blokken samen openen of sluiten.",
                "A screen can show buttons that open or close all sections together."))
            { Steps = [GalleryStep.Click(".example-expand")], PointsAt = ".example-expand, .example-collapse" },
            new("keyboard", new("Toetsenbord", "Keyboard"), new(
                "Met Tab ga je van titel naar titel. Enter of de spatiebalk opent en sluit.",
                "Tab takes you from title to title. Enter or the space bar opens and closes."))
            { PointsAt = ".cn-accordion__header" },
        ],
    };

    private static readonly (string Title, (string Name, string Quantity)[] Lines)[] Sections =
    [
        ("Producten", [("Fietsenrek", "3 stuks"), ("Laadpunt", "2 stuks")]),
        ("Diensten", [("Plaatsing", "6 uur"), ("Afvoer van de oude rekken", "1 rit")]),
        ("Abonnementen", []),
    ];

    private CnAccordion _accordion = default!;
}
