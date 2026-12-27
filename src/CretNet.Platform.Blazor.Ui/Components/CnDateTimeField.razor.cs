using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace CretNet.Platform.Blazor.Ui.Components;

public partial class CnDateTimeField : IAsyncDisposable
{
    [Inject] private IJSRuntime JsRuntime { get; set; } = default!;

    /// <summary>The moment. Null as long as the date or the time is missing.</summary>
    [Parameter] public DateTime? Value { get; set; }

    /// <summary>Raised when the date and the time together form another moment,
    /// with null when one of them is missing.</summary>
    [Parameter] public EventCallback<DateTime?> ValueChanged { get; set; }

    /// <summary>Ask for seconds and the time half becomes hh:mm:ss.</summary>
    [Parameter] public bool Seconds { get; set; }

    /// <summary>The text above the field. Empty leaves it out.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>An extra CSS class on the outer element, around the label and the
    /// field.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>An inline style on the outer element. Without a width the field
    /// fills the room it gets.</summary>
    [Parameter] public string? Style { get; set; }

    /// <summary>Shows the moment without letting a person change it: no
    /// calendar, no clock and no clear button.</summary>
    [Parameter] public bool ReadOnly { get; set; }

    /// <summary>Dims the field and turns it off: it cannot be clicked into
    /// and Tab skips it.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>The first day that can be clicked in the calendar; its time of day does
    /// not count. It does not limit what a person types, nor the Now button.</summary>
    [Parameter] public DateTime? MinDate { get; set; }

    /// <summary>The last day that can be clicked in the calendar; its time of day does
    /// not count. It does not limit what a person types, nor the Now button.</summary>
    [Parameter] public DateTime? MaxDate { get; set; }

    /// <summary>Time used when a date is picked before any time was given.</summary>
    [Parameter] public TimeOnly DefaultTime { get; set; } = new(9, 0);

    // Resource-backed defaults; hosts may override wording.
    #pragma warning disable BL0007 // Pure resource fallback stays culture-aware; explicit parameter values remain unchanged.
    /// <summary>The button below the clock that goes back to the calendar, and
    /// what a screen reader says for the date. Defaults to "Date".</summary>
    [Parameter] public string DateLabel { get => field ?? CnLabels.Date; set; } = null!;

    /// <summary>What a screen reader says for the time. Defaults to "Time".</summary>
    [Parameter] public string TimeLabel { get => field ?? CnLabels.Time; set; } = null!;

    /// <summary>The button below the calendar that fills in the current date
    /// and time. Defaults to "Now".</summary>
    [Parameter] public string NowLabel { get => field ?? CnLabels.Now; set; } = null!;

    /// <summary>The tooltip of the cross that empties the date and the time.
    /// Defaults to "Clear".</summary>
    [Parameter] public string ClearLabel { get => field ?? CnLabels.Clear; set; } = null!;

    /// <summary>The line below the calendar while there is no moment yet.
    /// Defaults to "Pick a day".</summary>
    [Parameter] public string PickHint { get => field ?? CnLabels.PickADay; set; } = null!;

    /// <summary>The line below the clock while it asks for the hour. Defaults
    /// to "Pick the hour".</summary>
    [Parameter] public string HourHint { get => field ?? CnLabels.PickTheHour; set; } = null!;

    /// <summary>The line below the clock while it asks for the minutes.
    /// Defaults to "Pick the minutes".</summary>
    [Parameter] public string MinuteHint { get => field ?? CnLabels.PickTheMinutes; set; } = null!;

    /// <summary>The line below the clock while it asks for the seconds.
    /// Defaults to "Pick the seconds".</summary>
    [Parameter] public string SecondHint { get => field ?? CnLabels.PickTheSeconds; set; } = null!;

    /// <summary>What a screen reader says for the arrow back above the
    /// calendar. Defaults to "Previous month".</summary>
    [Parameter] public string PreviousMonthLabel { get => field ?? CnLabels.PreviousMonth; set; } = null!;

    /// <summary>What a screen reader says for the arrow forward above the
    /// calendar. Defaults to "Next month".</summary>
    [Parameter] public string NextMonthLabel { get => field ?? CnLabels.NextMonth; set; } = null!;

    /// <summary>The hint while there is no date. Defaults to dd/mm/yyyy.</summary>
    [Parameter] public string DateFormatHint { get => field ?? CnLabels.DateFormatHint; set; } = null!;
    #pragma warning restore BL0007

    private ElementReference _anchorRef;
    private ElementReference _popRef;
    private IJSObjectReference? _module;

    private CnDateInput? _dateInput;
    private CnTimeInput? _timeInput;
    private CnCalendarPanel? _calendar;
    private CnClockPanel? _clock;

    private bool _open;
    private bool _showClock;
    private bool _inTime;
    private int _focusDepth;
    private DateTime? _committed;

    // The two halves of the value. A date without a time is still worth
    // holding on to while the user is halfway through filling the pair in.
    private DateTime? _date;
    private TimeOnly? _time;

    private DateTime? DatePart => _date;

    private TimeOnly? TimePart => _time;

    protected override void OnParametersSet()
    {
        if (_open)
            return;

        _committed = Value;
        _date = Value?.Date;
        _time = Value is { } value ? TimeOnly.FromDateTime(value) : null;
    }

    private string Formatted(DateTime value) =>
        CnDateMask.Format(value.Date) + " " + CnTimeMask.Format(TimeOnly.FromDateTime(value), Seconds);

    /// <summary>Both halves make one value; a date on its own waits for a time
    /// rather than guessing one.</summary>
    private async Task PushAsync()
    {
        var next = _date is { } date && _time is { } time ? date.Date + time.ToTimeSpan() : (DateTime?)null;
        if (next == Value)
            return;

        await ValueChanged.InvokeAsync(next);
    }

    // ----- focus and opening -----

    private void OnDateFocused(bool programmatic)
    {
        _focusDepth++;
        _inTime = false;
        if (!programmatic)
            OpenCalendar();
    }

    private void OnTimeFocused(bool programmatic)
    {
        _focusDepth++;
        _inTime = true;
        if (!programmatic)
            OpenClock();
    }

    private async Task OnFieldBlurredAsync()
    {
        _focusDepth = Math.Max(0, _focusDepth - 1);
        await Task.Delay(120);
        if (_focusDepth > 0 || !_open)
            return;

        Close();
        StateHasChanged();
    }

    /// <summary>A click in one of the halves opens what belongs to it. A click
    /// on the rest of the frame starts with the date, with the caret in it.</summary>
    private async Task OnShellClickAsync()
    {
        if (_focusDepth > 0 && _inTime)
        {
            if (!_showClock)
                OpenClock();
            return;
        }

        OpenCalendar();
        if (_focusDepth == 0 && _dateInput is not null)
            await _dateInput.FocusAtEndAsync();
    }

    private void OpenCalendar()
    {
        if (ReadOnly || Disabled)
            return;

        if (!_open)
            _committed = Value;

        _open = true;
        _showClock = false;
    }

    private void OpenClock()
    {
        if (ReadOnly || Disabled)
            return;

        if (!_open)
            _committed = Value;

        _open = true;
        _showClock = true;
        _clock?.Open(_time ?? DefaultTime);
    }

    private void BackToCalendar() => _showClock = false;

    private void Close()
    {
        _open = false;
        _showClock = false;
    }

    private async Task RevertAsync()
    {
        Close();
        if (Value != _committed)
            await ValueChanged.InvokeAsync(_committed);
    }

    // ----- typing -----

    private async Task OnDateChangedAsync(DateTime? date)
    {
        _date = date;
        await PushAsync();
    }

    private Task OnDateTypingAsync(DateTime? typed)
    {
        if (typed is { } date)
            _calendar?.ShowMonthOf(date);

        return Task.CompletedTask;
    }

    /// <summary>A finished date has nothing left to type: the caret moves on to
    /// the time and the popover turns into the clock, exactly as picking a day
    /// in the calendar does.</summary>
    private async Task OnDateFilledAsync()
    {
        if (_timeInput is null)
            return;

        await _timeInput.FocusAsync(true);
        OpenClock();
    }

    private async Task OnTimeChangedAsync(TimeOnly? time)
    {
        _time = time;
        await PushAsync();
    }

    private async Task FocusTimeAsync()
    {
        if (_timeInput is not null)
            await _timeInput.FocusAsync(true);
    }

    private async Task FocusDateAsync()
    {
        if (_dateInput is null)
            return;

        await _dateInput.FocusAsync(false);
        OpenCalendar();
    }

    // ----- picking -----

    private async Task PickDateAsync(DateTime date)
    {
        _date = date;
        _time ??= DefaultTime;
        await PushAsync();

        // The date is settled; move on to the time rather than closing on a
        // half-finished value.
        if (_timeInput is not null)
            await _timeInput.FocusAsync(true);

        OpenClock();
    }

    private async Task OnDialledAsync(TimeOnly time)
    {
        _time = time;
        await PushAsync();
    }

    private async Task OnDialDoneAsync(TimeOnly time)
    {
        _time = time;
        await PushAsync();
        Close();
        _committed = Value;

        if (_timeInput is not null)
            await _timeInput.FocusAsync(false);
    }

    private async Task NowAsync()
    {
        var now = DateTime.Now;
        _date = now.Date;
        _time = Seconds
            ? TimeOnly.FromDateTime(now)
            : new TimeOnly(now.Hour, now.Minute);

        await PushAsync();
        Close();
        _committed = Value;
    }

    private async Task ClearAsync()
    {
        Close();
        _date = null;
        _time = null;
        _committed = null;
        await ValueChanged.InvokeAsync(null);

        if (_dateInput is not null)
            await _dateInput.FocusAsync(false);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!_open)
            return;

        try
        {
            _module ??= await JsRuntime.InvokeAsync<IJSObjectReference>(
                "import", "./_content/CretNet.Platform.Blazor.Ui/Components/CnDateInput.razor.js");
            await _module.InvokeVoidAsync("placePanel", _popRef, _anchorRef);
        }
        catch (JSDisconnectedException)
        {
        }
        catch (JSException)
        {
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is null)
            return;

        try
        {
            await _module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
        }
    }
}
