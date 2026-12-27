using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class DateFieldExample
{
    private const string Input = ".example-date input";
    private const string OldInput = ".example-old input";
    private const string CalendarTitle = ".cn-cal-title";
    private const int CalendarHeight = 360;
    private const int ZoomHeight = 390;

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cndatefield",
        Controls = [typeof(CnDateField), typeof(CnCalendarPanel), typeof(CnDateInput)],
        Example = typeof(DateFieldExample),
        Title = new("Datum", "Date"),
        Purpose = new(
            "Eén dag, die je typt of in de kalender aanklikt.",
            "One day, which you type or click in the calendar."),
        Features =
        [
            new("calendar", new("Kalender", "Calendar"), new(
                "Klik in het veld en de kalender opent op de maand van de datum. Klik je op een dag, dan staat die in het veld en gaat de kalender dicht.",
                "Click in the field and the calendar opens on the month of the date. Click a day and it is in the field, and the calendar closes."))
            { Steps = [GalleryStep.Click(Input)], PointsAt = ".cn-date-pop", Height = CalendarHeight, ForMocks = true },
            new("typing", new("Alleen cijfers typen", "Type only the digits"), new(
                "Typ 05102026 en er staat 05/10/2026. De schuine strepen komen vanzelf en de kalender bladert mee.",
                "Type 05102026 and it says 05/10/2026. The slashes come by themselves and the calendar turns to that month."))
            { Steps = [GalleryStep.Click(Input), GalleryStep.Type(Input, "05102026")], PointsAt = $"{Input}, {CalendarTitle}", Height = CalendarHeight },
            new("short", new("Kort typen", "Short typing"), new(
                "Een jaar van twee cijfers volstaat: met 210926 en Enter staat er 21/09/2026. Dag en maand typ je altijd met twee cijfers.",
                "A year of two digits is enough: 210926 and Enter gives 21/09/2026. Day and month always take two digits."))
            { Steps = [GalleryStep.Click(Input), GalleryStep.Type(Input, "210926"), GalleryStep.Press(Input, "Enter")], PointsAt = Input },
            new("partial", new("Half getypt", "Half typed"), new(
                "Wat je niet typt, komt van vandaag zodra je het veld verlaat: 5 is de vijfde van deze maand, 0510 is 5 oktober van dit jaar.",
                "What you do not type comes from today as soon as you leave the field: 5 is the fifth of this month, 0510 is 5 October of this year."))
            { PointsAt = Input },
            new("impossible", new("Dag die niet bestaat", "Impossible day"), new(
                "Het veld neemt dan de dichtstbijzijnde dag die wel bestaat: 31/09/2026 wordt 30/09/2026, en maand 13 wordt december.",
                "The field then takes the nearest day that does exist: 31/09/2026 becomes 30/09/2026, and month 13 becomes December."))
            { Steps = [GalleryStep.Click(Input), GalleryStep.Type(Input, "31092026"), GalleryStep.Press(Input, "Enter")], PointsAt = Input },
            new("opening", new("Opent bij de datum", "Opens at the date"), new(
                "De kalender begint altijd bij de datum in het veld, hoe lang geleden die ook is. Bij een leeg veld begint hij bij deze maand.",
                "The calendar always starts at the date in the field, however long ago that is. For an empty field it starts at this month."))
            { Steps = [GalleryStep.Click(OldInput)], PointsAt = CalendarTitle, Height = CalendarHeight },
            new("months", new("Maanden van een jaar", "Months of a year"), new(
                "Klik in de kalender op de maand en je ziet het hele jaar. De pijltjes gaan nu per jaar in plaats van per maand.",
                "Click the month in the calendar and you see the whole year. The arrows now go by year instead of by month."))
            { Steps = [GalleryStep.Click(OldInput), GalleryStep.Click(CalendarTitle)], PointsAt = ".cn-cal-zoom", Height = ZoomHeight, ForMocks = true },
            new("years", new("Twaalf jaren", "Twelve years"), new(
                "Klik daarna op het jaar en je kiest uit twaalf jaren. Een jaar brengt je terug naar zijn maanden, een maand naar haar dagen.",
                "Then click the year and you choose from twelve years. A year takes you back to its months, a month to its days."))
            {
                Steps = [GalleryStep.Click(OldInput), GalleryStep.Click(CalendarTitle), GalleryStep.Click(CalendarTitle)],
                PointsAt = ".cn-cal-zoom",
                Height = ZoomHeight,
                ForMocks = true,
            },
            new("buttons", new("Vandaag en Wissen", "Today and Clear"), new(
                "De knop Vandaag vult de datum van vandaag in, Wissen maakt het veld leeg. Allebei sluiten ze de kalender.",
                "The Today button fills in today's date, Clear empties the field. Both close the calendar."))
            { Steps = [GalleryStep.Click(Input)], PointsAt = ".cn-cal-action", Height = CalendarHeight },
            new("clear", new("Leegmaken", "Clearing"), new(
                "Het kruisje maakt het veld leeg en zet de cursor erin, zodat je meteen kan typen. Een leeg veld toont dd/mm/yyyy.",
                "The cross empties the field and puts the cursor in it, so you can type at once. An empty field shows dd/mm/yyyy."))
            { Steps = [GalleryStep.Click(".example-date .cn-date-clear")], PointsAt = Input },
            new("limits", new("Eerste en laatste dag", "First and last day"), new(
                "Een scherm kan de keuze begrenzen, hier van 10 tot 25 september. De andere dagen zijn bleek en niet aan te klikken, maar typen kan je ze nog wel.",
                "A screen can limit the choice, here from 10 to 25 September. The other days are pale and cannot be clicked, but you can still type them."))
            { Steps = [GalleryStep.Click(".example-limited input")], PointsAt = $"{Day(10)}, {Day(25)}", Height = CalendarHeight, ForMocks = true },
            new("keys", new("Toetsen", "Keys"), new(
                "Enter en Tab vullen de datum aan en sluiten de kalender. Escape zet de datum terug die er stond toen de kalender openging.",
                "Enter and Tab complete the date and close the calendar. Escape puts back the date that was there when the calendar opened."))
            { PointsAt = Input },
            new("compact", new("Compact", "Compact"), new(
                "Het label staat vóór het veld en het veld is lager, voor een kopregel of een lijn van een document.",
                "The label sits before the field and the field is lower, for a header row or a line of a document."))
            { PointsAt = ".cn-field--compact" },
            new("locked", new("Alleen lezen", "Read-only"), new(
                "Een datum die je niet kan veranderen heeft geen kruisje en opent geen kalender. Een veld dat niet beschikbaar is, is ook bleker.",
                "A date you cannot change has no cross and opens no calendar. A field that is not available is paler as well."))
            { PointsAt = ".example-readonly .cn-date-shell, .example-disabled .cn-date-shell" },
        ],
    };

    private DateTime? _invoiced = new(2026, 9, 14);
    private DateTime? _delivered = new(2026, 9, 18);
    private DateTime? _since = new(1998, 5, 17);
    private DateTime? _reminded;
    private DateTime? _received = new(2026, 9, 24);

    private static string Day(int day) => $".cn-cal-day[aria-label='{day}/09/2026']";
}
