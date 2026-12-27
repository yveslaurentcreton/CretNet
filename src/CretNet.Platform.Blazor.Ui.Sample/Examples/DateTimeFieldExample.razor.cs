using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class DateTimeFieldExample
{
    private const string DateInput = ".example-appointment .cn-date-input";
    private const string TimeInput = ".example-appointment .cn-time-input";
    private const string Shell = ".example-appointment .cn-date-shell";
    private const string ReminderDate = ".example-reminder .cn-date-input";
    private const string MeasuredDate = ".example-measured .cn-date-input";
    private const int PanelHeight = 430;

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cndatetimefield",
        Controls = [typeof(CnDateTimeField)],
        Example = typeof(DateTimeFieldExample),
        Title = new("Datum en uur", "Date and time"),
        Purpose = new(
            "Eén moment, zoals een afspraak: een dag en een uur in hetzelfde veld.",
            "One moment, such as an appointment: a day and a time in the same field."),
        Features =
        [
            new("calendar", new("Eerst de dag", "First the day"), new(
                "Klik in het veld en de kalender opent op de maand van de datum.",
                "Click in the field and the calendar opens on the month of the date."))
            { Steps = [GalleryStep.Click(DateInput)], PointsAt = ".cn-date-pop", Height = PanelHeight, ForMocks = true },
            new("clock", new("Dan het uur", "Then the time"), new(
                "Kies je een dag, dan maakt de kalender plaats voor de klok. Klik je op het uur, dan opent de klok meteen. Na de minuten sluit ze vanzelf.",
                "Choose a day and the calendar makes way for the clock. Click the time and the clock opens at once. After the minutes it closes by itself."))
            { Steps = [GalleryStep.Click(DateInput), GalleryStep.Click(Day(28))], PointsAt = ".cn-date-pop", Height = PanelHeight, ForMocks = true },
            new("back", new("Terug naar de dag", "Back to the day"), new(
                "Onder de klok brengt ◂ Datum je terug naar de kalender. Het uur blijft staan.",
                "Below the clock, ◂ Date takes you back to the calendar. The time stays."))
            { Steps = [GalleryStep.Click(DateInput), GalleryStep.Click(Day(28))], PointsAt = ".cn-cal-action", Height = PanelHeight },
            new("typing", new("Achter elkaar typen", "Typing straight on"), new(
                "Typ de cijfers van de datum en van het uur na elkaar. Is de datum volledig, dan springt de cursor naar het uur en komt de klok.",
                "Type the digits of the date and of the time one after the other. When the date is complete, the cursor jumps to the time and the clock comes."))
            {
                Steps = [GalleryStep.Click(DateInput), GalleryStep.Type(DateInput, "28092026"), GalleryStep.Type(TimeInput, "1400")],
                PointsAt = $"{DateInput}, {TimeInput}",
                Height = PanelHeight,
            },
            new("half", new("Datum zonder uur", "Date without a time"), new(
                "Typ je alleen een datum, dan telt het veld nog als leeg: er hoort een uur bij. Klik je een dag aan, dan vult het standaard 09:00 in.",
                "Type only a date and the field still counts as empty: it needs a time. Click a day and by default it fills in 09:00."))
            { Steps = [GalleryStep.Click(ReminderDate), GalleryStep.Type(ReminderDate, "28092026")], PointsAt = ".example-reminder .cn-date-shell", Height = PanelHeight },
            new("now", new("Nu", "Now"), new(
                "De knop Nu onder de kalender vult de datum en het uur van dit moment in.",
                "The Now button below the calendar fills in the date and the time of this moment."))
            { Steps = [GalleryStep.Click(DateInput)], PointsAt = ".cn-cal-action", Height = PanelHeight },
            new("limits", new("Eerste en laatste dag", "First and last day"), new(
                "Een scherm kan de dagen begrenzen, hier van 14 tot 25 september. De andere dagen zijn bleek en niet aan te klikken, maar typen kan je ze nog wel.",
                "A screen can limit the days, here from 14 to 25 September. The other days are pale and cannot be clicked, but you can still type them."))
            { Steps = [GalleryStep.Click(MeasuredDate)], PointsAt = $"{Day(14)}, {Day(25)}", Height = PanelHeight },
            new("seconds", new("Met seconden", "With seconds"), new(
                "Een veld kan ook seconden vragen. De klok gaat dan van uur naar minuten naar seconden.",
                "A field can ask for seconds as well. The clock then goes from hour to minutes to seconds."))
            {
                Steps = [GalleryStep.Click(MeasuredDate), GalleryStep.Click(Day(23))],
                PointsAt = ".example-measured .cn-time-input--seconds, .cn-clock-head",
                Height = PanelHeight,
            },
            new("clear", new("Leegmaken", "Clearing"), new(
                "Het kruisje maakt datum en uur samen leeg en zet de cursor in de datum.",
                "The cross empties date and time together and puts the cursor in the date."))
            { Steps = [GalleryStep.Click(".example-appointment .cn-date-clear")], PointsAt = Shell },
            new("keys", new("Toetsen", "Keys"), new(
                "Enter of Tab brengt je van de datum naar het uur, Backspace in een leeg uur terug naar de datum. Escape zet het oude moment terug.",
                "Enter or Tab takes you from the date to the time, Backspace in an empty time takes you back to the date. Escape puts the old moment back."))
            { PointsAt = Shell },
            new("locked", new("Alleen lezen", "Read-only"), new(
                "Een moment dat je niet kan veranderen heeft geen kruisje en opent niets. Een veld dat niet beschikbaar is, is ook bleker.",
                "A moment you cannot change has no cross and opens nothing. A field that is not available is paler as well."))
            { PointsAt = ".example-locked .cn-date-shell" },
        ],
    };

    private DateTime? _appointment = new(2026, 9, 24, 9, 15, 0);
    private DateTime? _reminder;
    private DateTime? _measured = new(2026, 9, 22, 14, 32, 5);

    private static string Day(int day) => $".cn-cal-day[aria-label='{day}/09/2026']";
}
