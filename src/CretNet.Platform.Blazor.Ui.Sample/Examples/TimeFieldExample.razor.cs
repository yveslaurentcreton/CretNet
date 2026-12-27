using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class TimeFieldExample
{
    private const string Input = ".example-start input";
    private const int ClockHeight = 430;

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cntimefield",
        Controls = [typeof(CnTimeField), typeof(CnClockPanel), typeof(CnTimeInput)],
        Example = typeof(TimeFieldExample),
        Title = new("Uur", "Time"),
        Purpose = new(
            "Een uur van de dag, dat je typt of op een klok aanwijst.",
            "A time of day, which you type or point out on a clock."),
        Features =
        [
            new("clock", new("Klok", "Clock"), new(
                "Klik in het veld en er opent een klok, eerst voor het uur. De buitenste ring telt van 1 tot 12, de binnenste van 13 tot 00.",
                "Click in the field and a clock opens, for the hour first. The outer ring counts from 1 to 12, the inner one from 13 to 00."))
            { Steps = [GalleryStep.Click(Input)], PointsAt = ".cn-date-pop", Height = ClockHeight, ForMocks = true },
            new("minutes", new("Dan de minuten", "Then the minutes"), new(
                "Klik of sleep op de klok. Na het uur komen vanzelf de minuten, daarna sluit ze. Bovenaan klik je zelf op het uur of de minuten.",
                "Click or drag on the clock. After the hour the minutes come by themselves, and then it closes. At the top you can click the hour or the minutes yourself."))
            { Steps = [GalleryStep.Click(Input), GalleryStep.Click(".cn-clock-part:last-child")], PointsAt = ".cn-clock-head", Height = ClockHeight, ForMocks = true },
            new("typing", new("Alleen cijfers typen", "Type only the digits"), new(
                "Typ 930 en Enter, en er staat 09:30. Een eerste cijfer vanaf 3 is meteen het hele uur, want een uur 30 bestaat niet.",
                "Type 930 and Enter, and it says 09:30. A first digit of 3 or more is the whole hour, because there is no hour 30."))
            { Steps = [GalleryStep.Click(Input), GalleryStep.Type(Input, "930"), GalleryStep.Press(Input, "Enter")], PointsAt = Input },
            new("partial", new("Alleen het uur", "Only the hour"), new(
                "Wat je niet typt, wordt nul: 8 is 08:00 zodra je op Enter drukt of het veld verlaat.",
                "What you do not type becomes zero: 8 is 08:00 as soon as you press Enter or leave the field."))
            { Steps = [GalleryStep.Click(Input), GalleryStep.Type(Input, "8"), GalleryStep.Press(Input, "Enter")], PointsAt = Input },
            new("impossible", new("Uur dat niet bestaat", "Impossible time"), new(
                "Het veld neemt dan het dichtstbijzijnde uur dat wel bestaat: 25:70 wordt 23:59.",
                "The field then takes the nearest time that does exist: 25:70 becomes 23:59."))
            { Steps = [GalleryStep.Click(Input), GalleryStep.Type(Input, "2570"), GalleryStep.Press(Input, "Enter")], PointsAt = Input },
            new("empty", new("Leeg veld", "Empty field"), new(
                "Een leeg veld toont hh:mm. De klok staat dan standaard op 9 uur, maar het veld blijft leeg tot je iets kiest.",
                "An empty field shows hh:mm. The clock then stands at 9 o'clock by default, but the field stays empty until you choose something."))
            { Steps = [GalleryStep.Click(".example-end input")], PointsAt = ".example-end input, .cn-clock-head", Height = ClockHeight },
            new("seconds", new("Met seconden", "With seconds"), new(
                "Een veld kan ook seconden vragen. De klok gaat dan van uur naar minuten naar seconden, en typen gaat net zo: 143205 is 14:32:05.",
                "A field can ask for seconds as well. The clock then goes from hour to minutes to seconds, and so does typing: 143205 is 14:32:05."))
            {
                Steps = [GalleryStep.Click(".example-measured input"), GalleryStep.Click(".cn-clock-part:last-child")],
                PointsAt = ".cn-clock-head",
                Height = ClockHeight,
                ForMocks = true,
            },
            new("now", new("Nu", "Now"), new(
                "De knop Nu vult het uur van dit moment in en sluit de klok.",
                "The Now button fills in the time of this moment and closes the clock."))
            { Steps = [GalleryStep.Click(Input)], PointsAt = ".cn-cal-action", Height = ClockHeight },
            new("clear", new("Leegmaken", "Clearing"), new(
                "Het kruisje maakt het veld leeg en zet de cursor erin, zodat je meteen kan typen.",
                "The cross empties the field and puts the cursor in it, so you can type at once."))
            { Steps = [GalleryStep.Click(".example-start .cn-date-clear")], PointsAt = Input },
            new("keys", new("Toetsen", "Keys"), new(
                "Enter en Tab vullen het uur aan en sluiten de klok. Escape zet het uur terug dat er stond toen de klok openging.",
                "Enter and Tab complete the time and close the clock. Escape puts back the time that was there when the clock opened."))
            { PointsAt = Input },
            new("locked", new("Alleen lezen", "Read-only"), new(
                "Een uur dat je niet kan veranderen heeft geen kruisje en opent geen klok. Een veld dat niet beschikbaar is, is ook bleker.",
                "A time you cannot change has no cross and opens no clock. A field that is not available is paler as well."))
            { PointsAt = ".example-locked .cn-date-shell" },
        ],
    };

    private TimeOnly? _start = new(9, 15);
    private TimeOnly? _end;
    private TimeOnly? _measured = new(14, 32, 5);
}
