using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Components;

public partial class CnCalendarPanel
{
    private enum Level { Days, Months, Years }

    private const int YearBlockSize = 12;

    /// <summary>Both ends of the band to paint. A single date passes the same
    /// day twice; <c>null</c> paints nothing.</summary>
    [Parameter] public DateTime? From { get; set; }

    /// <summary>The other end of the band. The two may come in either order;
    /// without one of them there is no band.</summary>
    [Parameter] public DateTime? To { get; set; }

    /// <summary>A day to bring into view on opening when it is not the start
    /// of the band — the end of a range, say, when that is the half the user
    /// opened. <c>null</c> opens on the band alone.</summary>
    [Parameter] public DateTime? Focus { get; set; }

    /// <summary>The number of months side by side. On a narrow screen they go
    /// below each other.</summary>
    [Parameter] public int MonthCount { get; set; } = 1;

    /// <summary>The first day that can be clicked; earlier days are greyed out.
    /// Browsing to other months stays possible.</summary>
    [Parameter] public DateTime? MinDate { get; set; }

    /// <summary>The last day that can be clicked; later days are greyed out.
    /// Browsing to other months stays possible.</summary>
    [Parameter] public DateTime? MaxDate { get; set; }

    /// <summary>Raised with the day that is clicked. The calendar does not change
    /// <c>From</c> and <c>To</c> itself; that is up to the host.</summary>
    [Parameter] public EventCallback<DateTime> OnPick { get; set; }

    /// <summary>Raised with the day under the pointer, so a host can show the
    /// period that a click would give.</summary>
    [Parameter] public EventCallback<DateTime> OnHover { get; set; }

    /// <summary>Line under the calendar: the resolved range, a hint, whatever
    /// the host wants to say.</summary>
    [Parameter] public RenderFragment? Readout { get; set; }

    /// <summary>Buttons at the right end of the line below the calendar, such
    /// as Today and Clear.</summary>
    [Parameter] public RenderFragment? FooterActions { get; set; }

    #pragma warning disable BL0007 // Pure resource fallback stays culture-aware; explicit parameter values remain unchanged.
    /// <summary>What a screen reader says for the arrow back. Defaults to
    /// "Previous", because it steps by a month, a year or twelve years.</summary>
    [Parameter] public string PreviousLabel { get => field ?? CnLabels.Previous; set; } = null!;

    /// <summary>What a screen reader says for the arrow forward. Defaults to
    /// "Next", because it steps by a month, a year or twelve years.</summary>
    [Parameter] public string NextLabel { get => field ?? CnLabels.Next; set; } = null!;
    #pragma warning restore BL0007

    private Level _level = Level.Days;
    private DateTime _view = FirstOfMonth(DateTime.Today);

    private static DateTime Today => DateTime.Today;

    private static CultureInfo Culture => CultureInfo.CurrentCulture;

    private int YearBlockStart => _view.Year / YearBlockSize * YearBlockSize;

    /// <summary>Day names starting on the culture's first day of the week.</summary>
    private IEnumerable<string> DayNames
    {
        get
        {
            var first = (int)Culture.DateTimeFormat.FirstDayOfWeek;
            for (var i = 0; i < 7; i++)
            {
                var day = (DayOfWeek)((first + i) % 7);
                var name = Culture.DateTimeFormat.GetShortestDayName(day);
                yield return name.Length > 2 ? name[..2] : name;
            }
        }
    }

    /// <summary>The popover must not resize when zooming, so the body keeps
    /// the width of its months and the height of six week rows.</summary>
    private string BodyStyle =>
        $"min-width: {224 * MonthCount + 22 * (MonthCount - 1)}px;";

    private int LeadingBlanks(DateTime month)
    {
        var first = new DateTime(month.Year, month.Month, 1);
        var offset = (int)first.DayOfWeek - (int)Culture.DateTimeFormat.FirstDayOfWeek;
        return (offset + 7) % 7;
    }

    /// <summary>The hosts mount the panel afresh each time their popover
    /// opens, so this is where it decides what to show first: the month of
    /// the value, with <see cref="Focus"/> brought into view when it falls
    /// outside, and today's month only when there is no value at all.</summary>
    protected override void OnInitialized() => _view = OpeningMonth(Focus);

    private DateTime OpeningMonth(DateTime? focus)
    {
        var view = FirstOfMonth(From ?? To ?? Today);
        if (focus is { } day && !IsShown(day, view))
            view = FirstOfMonth(day).AddMonths(1 - Math.Max(1, MonthCount));
        return view;
    }

    private static DateTime FirstOfMonth(DateTime date) => new(date.Year, date.Month, 1);

    private bool IsShown(DateTime date, DateTime view) =>
        date.Date >= view && date.Date < view.AddMonths(Math.Max(1, MonthCount));

    /// <summary>Shows the month a value lives in, and drops back to the day
    /// level: a zoom level is a way to navigate, not a state worth keeping.</summary>
    public void ShowMonthOf(DateTime date)
    {
        if (_level != Level.Days || !IsShown(date, _view))
        {
            _view = FirstOfMonth(date);
            _level = Level.Days;
            StateHasChanged();
        }
    }

    /// <summary>Goes back to what the panel shows on opening — the days of the
    /// value's month — for a host that keeps the panel mounted.</summary>
    public void Reset(DateTime? focus)
    {
        _level = Level.Days;
        _view = OpeningMonth(focus ?? Focus);
        StateHasChanged();
    }

    /// <summary>The arrows step by whatever the current level shows: a month,
    /// a year, or a whole block of years.</summary>
    private void Shift(int delta) => _view = _level switch
    {
        Level.Days => _view.AddMonths(delta),
        Level.Months => _view.AddYears(delta),
        _ => _view.AddYears(delta * YearBlockSize),
    };

    private void ZoomOut(DateTime shown)
    {
        _view = new DateTime(shown.Year, shown.Month, 1);
        _level = Level.Months;
    }

    private void ZoomIn(DateTime month)
    {
        _view = month;
        _level = Level.Days;
    }

    private bool IsDisabled(DateTime date) =>
        (MinDate is { } min && date < min.Date) || (MaxDate is { } max && date > max.Date);

    private bool IsEnd(DateTime date) =>
        (From is { } from && date == from.Date) || (To is { } to && date == to.Date);

    /// <summary>The band is drawn per cell so the tint runs on uninterrupted
    /// across a week while every day stays a circle. Cells round off where the
    /// band actually stops: at the ends, and at the edges of each week row.</summary>
    private string? BandClass(DateTime date)
    {
        if (From is not { } from || To is not { } to)
            return null;

        var start = from.Date <= to.Date ? from.Date : to.Date;
        var end = from.Date <= to.Date ? to.Date : from.Date;
        if (date < start || date > end)
            return null;

        if (start == end)
            return "cn-cal-cell--in cn-cal-cell--solo";

        var classes = "cn-cal-cell--in";
        var column = ((int)date.DayOfWeek - (int)Culture.DateTimeFormat.FirstDayOfWeek + 7) % 7;
        var lastOfMonth = DateTime.DaysInMonth(date.Year, date.Month);

        if (date == start || column == 0 || date.Day == 1)
            classes += " cn-cal-cell--edge-start";
        if (date == end || column == 6 || date.Day == lastOfMonth)
            classes += " cn-cal-cell--edge-end";

        return classes;
    }

    private bool IsSelectedMonth(int year, int month) =>
        From is { } from && from.Year == year && from.Month == month;

    private bool IsCurrentMonth(int year, int month) =>
        Today.Year == year && Today.Month == month;

    private bool IsSelectedYear(int year) => From is { } from && from.Year == year;
}
