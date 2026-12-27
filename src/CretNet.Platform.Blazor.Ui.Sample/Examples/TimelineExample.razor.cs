using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class TimelineExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cntimeline",
        Controls = [typeof(CnTimeline)],
        Example = typeof(TimelineExample),
        Title = new("Tijdlijn", "Timeline"),
        Purpose = new(
            "Periodes onder elkaar op dezelfde tijdas, met cijfers ernaast. Je ziet wat wanneer loopt en waar er een gat zit.",
            "Periods below each other on the same time axis, with figures beside them. You see what runs when and where there is a gap."),
        Features =
        [
            new("bar", new("Balk met voortgang", "Bar with progress"), new(
                "Een balk loopt van de eerste tot de laatste dag. Het volle deel zegt hoeveel er al op is, zoals de uren van een fase.",
                "A bar runs from the first day to the last. The solid part says how much is used, such as the hours of a phase."))
            { PointsAt = ".example-phases > :nth-child(10) .cn-gantt-bar" },
            new("over", new("Over het budget", "Over budget"), new(
                "Is er meer op dan voorzien, dan is de balk rood. Hoeveel het erover gaat, zie je aan de cijfers en niet aan de balk.",
                "When more is used than planned, the bar is red. The figures tell how far it goes over, not the bar."))
            { PointsAt = ".cn-gantt-bar.cn-gantt--over" },
            new("pending", new("Nog niet begonnen", "Not started"), new(
                "Wat nog moet beginnen, is een lege balk met een stippellijn.",
                "What still has to start is an empty bar with a dashed line."))
            { PointsAt = ".cn-gantt-bar.cn-gantt--pending" },
            new("without", new("Rij zonder balk", "Row without a bar"), new(
                "Zonder datums is er geen balk, maar de naam en de cijfers staan er wel. Een rij die niet meetelt, staat cursief en krijgt ook geen balk.",
                "Without dates there is no bar, but the name and the figures are there. A row that does not count is in italics and gets no bar either."))
            { PointsAt = ".example-phases > :nth-child(21), .example-phases > :nth-child(25)" },
            new("axis", new("Maanden en vandaag", "Months and today"), new(
                "Bovenaan staan de maanden, met het jaartal bij januari. De lijn van boven naar onder is vandaag.",
                "The months are at the top, with the year at January. The line from top to bottom is today."))
            { PointsAt = ".example-phases .cn-gantt-mo--year, .example-phases .cn-gantt-today" },
            new("figures", new("Cijfers ernaast", "Figures beside it"), new(
                "Rechts is plaats voor twee kolommen met cijfers, en een cijfer kan rood zijn. Een app kan de tweede kolom weglaten, of beide.",
                "The right has room for two columns of figures, and a figure can be red. An application can leave out the second column, or both."))
            { PointsAt = ".example-phases .cn-gantt-h--r" },
            new("notes", new("Kleine toelichting", "Small note"), new(
                "Naast een naam en onder een cijfer kan in het klein iets extra staan, zoals een code of het budget.",
                "Beside a name and below a figure there can be something extra in small print, such as a code or the budget."))
            { PointsAt = ".example-phases > :nth-child(9) .cn-gantt-note, .example-phases > :nth-child(11) small" },
            new("group", new("Groepen", "Groups"), new(
                "Een groep is een titelrij met haar eigen cijfers. De rijen eronder horen erbij.",
                "A group is a title row with figures of its own. The rows below belong to it."))
            { PointsAt = ".cn-gantt-row--group" },
            new("lanes", new("Sporen", "Lanes"), new(
                "Een rij kan meerdere sporen onder elkaar hebben, elk met een letter: hier aankoop, verkoop en prijs. Een spoor kan ook dunner zijn.",
                "A row can have several lanes below each other, each with a letter: here purchase (A), sales (V) and price (P). A lane can also be thinner."))
            { PointsAt = ".example-services .cn-gantt-row:nth-child(6) .cn-gantt-lane-tags" },
            new("states", new("Stand van een periode", "State of a period"), new(
                "Licht gekleurd is klaar, met een stippellijn is het een concept en vol gekleurd vraagt nu iets. Leeg met een stippellijn is voor later, rood gestreept is een gat.",
                "Lightly coloured is done, with a dashed line it is a draft and solid needs something now. Empty with a dashed line is for later, red stripes are a gap."))
            { PointsAt = ".example-services .cn-gantt-lane:nth-child(2)" },
            new("colours", new("Andere kleuren", "Other colours"), new(
                "Blauw is voor een ander spoor, zoals aankoop, en wordt donkerder waar twee periodes overlappen. Grijs is gewoon, oker is een uitzondering.",
                "Blue is for another lane, such as purchase, and turns darker where two periods overlap. Grey is ordinary, ochre is an exception."))
            { PointsAt = ".example-services .cn-gantt-lane:nth-child(1), .example-services .cn-gantt-lane:nth-child(3)" },
            new("text", new("Tekst in een blok", "Text in a block"), new(
                "In een blok past een korte tekst, zoals een prijs; in een smal blok wordt hij afgekapt. Ga erover met de muis voor de volledige uitleg.",
                "A block can hold a short text, such as a price; in a narrow block it is cut off. Move the mouse over it for the full explanation."))
            { PointsAt = ".cn-gantt-seg--text" },
            new("ends", new("Zonder begin of einde", "Without a start or end"), new(
                "Een periode zonder begin of einde heeft daar een rand van puntjes. Loopt ze gewoon verder dan de tijdlijn, dan is ze recht afgesneden.",
                "A period without a start or an end has a dotted edge there. When it simply runs past the timeline, it is cut off straight."))
            { PointsAt = ".cn-gantt-seg--open-l, .cn-gantt-seg--open-r" },
            new("segment", new("Klikken op een blok", "Clicking a block"), new(
                "Een klik op een blok kan iets openen over die periode. Het gekozen blok krijgt een donkere rand.",
                "A click on a block can open something about that period. The chosen block gets a dark border."))
            { Steps = [GalleryStep.Click(".example-services .cn-gantt-seg--due")], PointsAt = ".cn-gantt-lane:has(.cn-gantt-seg--selected)" },
            new("row", new("Klikken op een rij", "Clicking a row"), new(
                "Ook een hele rij kan iets openen, met het toetsenbord via haar naam. De gekozen rij krijgt een lichte kleur.",
                "A whole row can open something as well, with the keyboard through its name. The chosen row gets a light colour."))
            {
                Steps = [GalleryStep.Click(".example-services .cn-gantt-row:nth-child(7) .cn-gantt-name, .example-services .cn-gantt-row:nth-child(7) .cn-gantt-n")],
                PointsAt = ".cn-gantt-row--selected",
            },
        ],
    };

    private object? _chosen;
}
