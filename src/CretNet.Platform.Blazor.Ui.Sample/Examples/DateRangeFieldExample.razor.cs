using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class DateRangeFieldExample
{
    private const string FromInput = ".example-period .cn-date-input";
    private const string LeaveInput = ".example-leave .cn-date-input";
    private const string Shell = ".example-period .cn-date-shell";
    private const int CalendarHeight = 360;
    private const int ZoomHeight = 390;

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cndaterangefield",
        Controls = [typeof(CnDateRangeField)],
        Example = typeof(DateRangeFieldExample),
        Title = new("Periode", "Period"),
        Purpose = new(
            "Een begin en een einde in één veld, met een kalender die de dagen ertussen kleurt.",
            "A start and an end in one field, with a calendar that colours the days in between."),
        Features =
        [
            new("calendar", new("Kalender", "Calendar"), new(
                "Klik in het veld en je ziet standaard twee maanden, met de periode in kleur. Onderaan staat hoeveel dagen ze telt, begin en einde meegerekend.",
                "Click in the field and by default you see two months, with the period in colour. Below them is the number of days, start and end included."))
            { Steps = [GalleryStep.Click(FromInput)], PointsAt = ".cn-cal-readout", Height = CalendarHeight, ForMocks = true },
            new("start", new("Eerst het begin", "First the start"), new(
                "Je eerste klik kiest het begin. Daarna kleuren de dagen mee onder je muis, tot je de laatste dag aanklikt.",
                "Your first click chooses the start. Then the days colour along under your mouse, until you click the last day."))
            { Steps = [GalleryStep.Click(FromInput), GalleryStep.Click(Day(21))], PointsAt = $".cn-cal-hint, {FromInput}", Height = CalendarHeight },
            new("end", new("Dan het einde", "Then the end"), new(
                "Je tweede klik kiest het einde en sluit de kalender. Klik je op een dag vóór het begin, dan wisselen de twee van plaats.",
                "Your second click chooses the end and closes the calendar. Click a day before the start and the two change places."))
            { Steps = [GalleryStep.Click(FromInput), GalleryStep.Click(Day(25)), GalleryStep.Click(Day(21))], PointsAt = Shell },
            new("typing", new("Achter elkaar typen", "Typing straight on"), new(
                "Typ de cijfers van de twee datums na elkaar. Is de eerste datum volledig, dan gaat het vanzelf verder in de tweede.",
                "Type the digits of the two dates one after the other. When the first date is complete, it goes on in the second by itself."))
            { Steps = [GalleryStep.Click(FromInput), GalleryStep.Type(FromInput, "1409202625092026")], PointsAt = Shell, Height = CalendarHeight },
            new("presets", new("Snelle keuzes", "Quick choices"), new(
                "Links staan periodes die het scherm zelf bepaalt. Eén klik vult begin en einde in, en als je de kalender weer opent, is je keuze gekleurd.",
                "On the left are periods that the screen itself decides. One click fills in start and end, and when you open the calendar again your choice is coloured."))
            {
                Steps = [GalleryStep.Click(FromInput), GalleryStep.Click(".cn-date-preset"), GalleryStep.Click(FromInput)],
                PointsAt = ".cn-date-presets",
                Height = CalendarHeight,
                ForMocks = true,
            },
            new("clear", new("Leegmaken", "Clearing"), new(
                "Het kruisje maakt begin en einde samen leeg en zet de cursor in de eerste datum. Wissen onder de kalender doet hetzelfde.",
                "The cross empties start and end together and puts the cursor in the first date. Clear below the calendar does the same."))
            { Steps = [GalleryStep.Click(".example-period .cn-date-clear")], PointsAt = Shell },
            new("open", new("Alleen een begin", "Only a start"), new(
                "Je mag een van de twee leeg laten, bijvoorbeeld voor een contract zonder einddatum.",
                "You may leave one of the two empty, for example for a contract without an end date."))
            { PointsAt = ".example-open .cn-date-shell" },
            new("month", new("Eén maand", "One month"), new(
                "Het scherm kiest hoeveel maanden je naast elkaar ziet. Op een smal scherm komen ze onder elkaar, met de snelle keuzes erboven.",
                "The screen chooses how many months you see side by side. On a narrow screen they go below each other, with the quick choices above them."))
            { Steps = [GalleryStep.Click(LeaveInput)], PointsAt = ".cn-cal-month", Height = CalendarHeight, ForMocks = true },
            new("limits", new("Eerste en laatste dag", "First and last day"), new(
                "Het scherm kan de keuze begrenzen, hier van 7 tot 25 september. De andere dagen zijn bleek en niet aan te klikken, maar typen kan je ze nog wel.",
                "The screen can limit the choice, here from 7 to 25 September. The other days are pale and cannot be clicked, but you can still type them."))
            { Steps = [GalleryStep.Click(LeaveInput)], PointsAt = $"{Day(7)}, {Day(25)}", Height = CalendarHeight },
            new("zoom", new("Verder bladeren", "Browsing further"), new(
                "Klik bovenaan op een maand voor het hele jaar, en op het jaar voor twaalf jaren. De pijltjes gaan dan per jaar of per twaalf jaar, hier naar 2025.",
                "Click a month at the top for the whole year, and the year for twelve years. The arrows then go by year or by twelve years, here to 2025."))
            {
                Steps = [GalleryStep.Click(FromInput), GalleryStep.Click(".cn-cal-title"), GalleryStep.Click(".cn-cal-nav")],
                PointsAt = ".cn-cal-head",
                Height = ZoomHeight,
            },
            new("keys", new("Toetsen", "Keys"), new(
                "Enter of Tab brengt je van het begin naar het einde, Backspace in een leeg einde terug naar het begin. Escape zet de hele periode terug.",
                "Enter or Tab takes you from the start to the end, Backspace in an empty end takes you back to the start. Escape puts the whole period back."))
            { PointsAt = Shell },
            new("subtle", new("Zonder rand", "Without a border"), new(
                "In een lijst oogt de periode als gewone tekst. De rand verschijnt als je erover gaat of het veld opent.",
                "In a list the period looks like plain text. The border appears when you point at it or open the field."))
            { PointsAt = ".cn-input--subtle" },
            new("locked", new("Alleen lezen", "Read-only"), new(
                "Een periode die je niet kan veranderen heeft geen kruisje en opent geen kalender. Een veld dat niet beschikbaar is, is ook bleker.",
                "A period you cannot change has no cross and opens no calendar. A field that is not available is paler as well."))
            { PointsAt = ".example-locked .cn-date-shell" },
        ],
    };

    private static readonly CnDateRangePreset[] Presets =
    [
        new("Deze maand", new(2026, 9, 1), new(2026, 9, 30)),
        new("Vorige maand", new(2026, 8, 1), new(2026, 8, 31)),
        new("Dit kwartaal", new(2026, 7, 1), new(2026, 9, 30)),
        new("Dit jaar", new(2026, 1, 1), new(2026, 12, 31)),
    ];

    private DateTime? _from = new(2026, 9, 7);
    private DateTime? _to = new(2026, 9, 18);
    private DateTime? _leaveFrom = new(2026, 9, 14);
    private DateTime? _leaveTo = new(2026, 9, 18);
    private DateTime? _contractFrom = new(2026, 9, 1);
    private DateTime? _contractTo;
    private DateTime? _serviceFrom = new(2026, 9, 1);
    private DateTime? _serviceTo = new(2026, 9, 30);

    private static string Day(int day) => $".cn-cal-day[aria-label='{day}/09/2026']";
}
