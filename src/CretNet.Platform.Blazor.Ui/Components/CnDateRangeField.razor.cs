using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace CretNet.Platform.Blazor.Ui.Components;

/// <summary>One entry in the quick-pick column of a <see cref="CnDateRangeField"/>.</summary>
public sealed record CnDateRangePreset(string Label, DateTime From, DateTime To);

public partial class CnDateRangeField : IAsyncDisposable
{
    [Inject] private IJSRuntime JsRuntime { get; set; } = default!;

    /// <summary>The first day of the period, or null while there is none.</summary>
    [Parameter] public DateTime? From { get; set; }

    /// <summary>Raised with the new first day, or null while it is incomplete.
    /// Leaving a date while the two are in the wrong order swaps them, which
    /// raises both.</summary>
    [Parameter] public EventCallback<DateTime?> FromChanged { get; set; }

    /// <summary>The last day of the period, or null for a period without an end.</summary>
    [Parameter] public DateTime? To { get; set; }

    /// <summary>Raised with the new last day, or null while it is
    /// incomplete. The first click in the calendar gives null: the last day
    /// is then still to come.</summary>
    [Parameter] public EventCallback<DateTime?> ToChanged { get; set; }

    /// <summary>The text above the field. Empty leaves it out.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>An extra CSS class on the outer element, around the label and the
    /// field.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>An inline style on the outer element. Without a width the field
    /// fills the room it gets.</summary>
    [Parameter] public string? Style { get; set; }

    /// <summary>Shows the period without letting a person change it: no
    /// calendar and no clear button.</summary>
    [Parameter] public bool ReadOnly { get; set; }

    /// <summary>Dims the field and turns it off: it cannot be clicked into
    /// and Tab skips it.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Borderless until hover or focus — the in-grid variant, the
    /// same switch the single-date fields have.</summary>
    [Parameter] public bool Subtle { get; set; }

    private string? SubtleClass => Subtle ? "cn-input--subtle" : null;

    /// <summary>The number of months side by side in the calendar. On a narrow
    /// screen they go below each other.</summary>
    [Parameter] public int MonthCount { get; set; } = 2;

    /// <summary>The first day that can be clicked in the calendar; earlier days are
    /// greyed out. It does not limit what a person types, nor the presets.</summary>
    [Parameter] public DateTime? MinDate { get; set; }

    /// <summary>The last day that can be clicked in the calendar; later days are
    /// greyed out. It does not limit what a person types, nor the presets.</summary>
    [Parameter] public DateTime? MaxDate { get; set; }

    /// <summary>Quick picks down the left of the calendar. Empty hides the column.</summary>
    [Parameter] public IReadOnlyList<CnDateRangePreset> Presets { get; set; } = [];

    // Resource-backed defaults; hosts may override wording.
    #pragma warning disable BL0007 // Pure resource fallback stays culture-aware; explicit parameter values remain unchanged.
    /// <summary>What a screen reader says for the first date. Defaults to "From".</summary>
    [Parameter] public string FromLabel { get => field ?? CnLabels.From; set; } = null!;

    /// <summary>What a screen reader says for the last date. Defaults to "To".</summary>
    [Parameter] public string ToLabel { get => field ?? CnLabels.To; set; } = null!;

    /// <summary>The button below the calendar that empties both dates, and the
    /// tooltip of the cross in the field. Defaults to "Clear".</summary>
    [Parameter] public string ClearLabel { get => field ?? CnLabels.Clear; set; } = null!;

    /// <summary>The line below the calendar while there is no date yet.
    /// Defaults to "Pick a first day".</summary>
    [Parameter] public string PickStartHint { get => field ?? CnLabels.PickAFirstDay; set; } = null!;

    /// <summary>The words behind the period after the first click, until the
    /// last day is chosen. Defaults to "(pick the last day)".</summary>
    [Parameter] public string PickEndHint { get => field ?? CnLabels.PickTheLastDay; set; } = null!;

    /// <summary>The word behind the length of a period of one day. Defaults to "day".</summary>
    [Parameter] public string DayLabel { get => field ?? CnLabels.Day; set; } = null!;

    /// <summary>The word behind the length of a longer period, as in "12 days".
    /// Defaults to "days".</summary>
    [Parameter] public string DaysLabel { get => field ?? CnLabels.Days; set; } = null!;

    /// <summary>What a screen reader says for the arrow back above the
    /// calendar. Defaults to "Previous month".</summary>
    [Parameter] public string PreviousMonthLabel { get => field ?? CnLabels.PreviousMonth; set; } = null!;

    /// <summary>What a screen reader says for the arrow forward above the
    /// calendar. Defaults to "Next month".</summary>
    [Parameter] public string NextMonthLabel { get => field ?? CnLabels.NextMonth; set; } = null!;

    /// <summary>The hint in a date that is still empty. Defaults to dd/mm/yyyy.</summary>
    [Parameter] public string DateFormatHint { get => field ?? CnLabels.DateFormatHint; set; } = null!;
    #pragma warning restore BL0007


    private ElementReference _anchorRef;
    private ElementReference _popRef;
    private IJSObjectReference? _module;

    // Blur fires before the next focus, so leaving one half for the other
    // would look like leaving the control. A tick of grace tells the two
    // apart without needing relatedTarget, which Blazor does not surface.
    private int _focusDepth;

    private void OnFromFocused(bool programmatic) => OnFieldFocused(programmatic, null);

    /// <summary>Opening from the second half brings its day into view, even
    /// when it lies further out than the months shown from the start.</summary>
    private void OnToFocused(bool programmatic) => OnFieldFocused(programmatic, To);

    private void OnFieldFocused(bool programmatic, DateTime? focus)
    {
        _focusDepth++;
        if (!programmatic)
            OpenOn(focus);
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

    /// <summary>Inside a dialog the popover would be clipped by the scrolling
    /// body, so while it is open it is promoted to fixed viewport coordinates.</summary>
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
            // Placement is a nicety; the popover still renders in place.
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

    private CnDateInput? _fromInput;
    private CnDateInput? _toInput;
    private CnCalendarPanel? _calendar;

    private bool _open;

    // The day the half the popover was opened from holds, if that was the
    // second half. The calendar is mounted on opening and reads it then.
    private DateTime? _openFocus;

    // The mouse flow: the day of the first click, and the day under the
    // cursor while the second is being chosen.
    private DateTime? _anchor;
    private DateTime? _hover;

    // What Escape puts back.
    private DateTime? _committedFrom;
    private DateTime? _committedTo;

    /// <summary>What the calendar paints: the range being dragged out with the
    /// mouse, otherwise whatever the two fields hold right now — so typing
    /// previews straight away.</summary>
    private DateTime? BandFrom => Band()?.From;

    private DateTime? BandTo => Band()?.To;

    private (DateTime From, DateTime To)? Band()
    {
        if (_anchor is { } anchor)
        {
            var other = _hover ?? anchor;
            return anchor <= other ? (anchor, other) : (other, anchor);
        }

        return (From, To) switch
        {
            ({ } from, { } to) => from <= to ? (from, to) : (to, from),
            ({ } from, null) => (from, from),
            (null, { } to) => (to, to),
            _ => null,
        };
    }

    private string DayCountText(DateTime from, DateTime to)
    {
        var days = (to.Date - from.Date).Days + 1;
        return $"{days} {(days == 1 ? DayLabel : DaysLabel)}";
    }

    protected override void OnParametersSet()
    {
        if (_open)
            return;

        _committedFrom = From;
        _committedTo = To;
    }

    private void Open() => OpenOn(null);

    /// <summary>The calendar is mounted as the popover opens, so it starts on
    /// the month of the range by itself — or of <paramref name="focus"/>.</summary>
    private void OpenOn(DateTime? focus)
    {
        if (_open || ReadOnly || Disabled)
            return;

        _committedFrom = From;
        _committedTo = To;
        _openFocus = focus;
        _open = true;
    }

    private void Close()
    {
        _open = false;
        _anchor = null;
        _hover = null;
    }

    private async Task RevertAsync()
    {
        Close();
        if (From != _committedFrom)
            await FromChanged.InvokeAsync(_committedFrom);
        if (To != _committedTo)
            await ToChanged.InvokeAsync(_committedTo);
    }

    // ----- typing -----

    private Task OnFromChangedAsync(DateTime? value) => FromChanged.InvokeAsync(value);

    private Task OnToChangedAsync(DateTime? value) => ToChanged.InvokeAsync(value);

    private Task OnFromTypingAsync(DateTime? typed)
    {
        _anchor = null;
        if (typed is { } date)
            _calendar?.ShowMonthOf(date);
        return Task.CompletedTask;
    }

    private Task OnToTypingAsync(DateTime? typed)
    {
        _anchor = null;
        if (typed is { } date)
            _calendar?.ShowMonthOf(date);
        return Task.CompletedTask;
    }

    private Task OnFromCommittedAsync(DateTime? value) => NormaliseAsync(value, To);

    private Task OnToCommittedAsync(DateTime? value) => NormaliseAsync(From, value);

    /// <summary>A pair typed the wrong way round is still a period: the
    /// earliest day becomes the start.</summary>
    private async Task NormaliseAsync(DateTime? from, DateTime? to)
    {
        if (from is not { } start || to is not { } end || start <= end)
            return;

        await FromChanged.InvokeAsync(end);
        await ToChanged.InvokeAsync(start);
    }

    /// <summary>A ninth digit belongs to the second half of the range.</summary>
    private async Task OnOverflowAsync(string digits)
    {
        if (_toInput is null)
            return;

        await _toInput.FocusAsync(false);
        await _toInput.TakeOverflowAsync(digits);
    }

    private async Task FocusToAsync()
    {
        if (_toInput is not null)
            await _toInput.FocusAsync(true);
    }

    private async Task FocusFromAsync()
    {
        if (_fromInput is not null)
            await _fromInput.FocusAsync(false);
    }

    // ----- mouse -----

    private async Task PickAsync(DateTime date)
    {
        if (_anchor is null)
        {
            _anchor = date;
            _hover = date;
            await FromChanged.InvokeAsync(date);
            await ToChanged.InvokeAsync(null);
            if (_toInput is not null)
                await _toInput.FocusAsync(false);
            return;
        }

        var start = _anchor.Value <= date ? _anchor.Value : date;
        var end = _anchor.Value <= date ? date : _anchor.Value;

        Close();
        _committedFrom = start;
        _committedTo = end;
        await FromChanged.InvokeAsync(start);
        await ToChanged.InvokeAsync(end);
    }

    private Task HoverAsync(DateTime date)
    {
        if (_anchor is not null)
            _hover = date;

        return Task.CompletedTask;
    }

    private async Task ApplyPresetAsync(CnDateRangePreset preset)
    {
        Close();
        _committedFrom = preset.From.Date;
        _committedTo = preset.To.Date;
        await FromChanged.InvokeAsync(preset.From.Date);
        await ToChanged.InvokeAsync(preset.To.Date);
        _calendar?.ShowMonthOf(preset.From.Date);
    }

    private async Task ClearAsync()
    {
        Close();
        _committedFrom = null;
        _committedTo = null;
        await FromChanged.InvokeAsync(null);
        await ToChanged.InvokeAsync(null);

        // Clearing is the start of retyping, so the caret belongs in the
        // first half — not nowhere, which is where the button click left it.
        if (_fromInput is not null)
            await _fromInput.FocusAsync(false);
    }
}
