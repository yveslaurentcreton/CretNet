using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace CretNet.Platform.Blazor.Ui.Components;

public partial class CnDateField : IAsyncDisposable
{
    [Inject] private IJSRuntime JsRuntime { get; set; } = default!;

    /// <summary>The hint in an empty field. Without it the field shows
    /// <c>DateFormatHint</c>.</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>The accessible name when there is no <c>Label</c>, for a field
    /// in the cell of a list.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>The first day that can be clicked in the calendar; earlier days are
    /// greyed out. It does not limit what a person types, nor the Today button.</summary>
    [Parameter] public DateTime? MinDate { get; set; }

    /// <summary>The last day that can be clicked in the calendar; later days are greyed
    /// out. It does not limit what a person types, nor the Today button.</summary>
    [Parameter] public DateTime? MaxDate { get; set; }

    /// <summary>The dense variant for a dialog's header row and the cells of
    /// its line list: the label before the field instead of above it, a 26px
    /// input with 13px text. Combines with Subtle; off, the field is unchanged.</summary>
    [Parameter] public bool Compact { get; set; }

    private string? CompactClass => Compact ? "cn-field--compact" : null;


    // CretNet resources supply control chrome; hosts can override for their context.
    #pragma warning disable BL0007 // Pure resource fallback stays culture-aware; explicit parameter values remain unchanged.
    /// <summary>The button below the calendar that fills in today. Defaults to
    /// "Today", in the language of the interface.</summary>
    [Parameter] public string TodayLabel { get => field ?? CnLabels.Today; set; } = null!;

    /// <summary>The button below the calendar that empties the field, and the
    /// tooltip of the cross in the field. Defaults to "Clear".</summary>
    [Parameter] public string ClearLabel { get => field ?? CnLabels.Clear; set; } = null!;

    /// <summary>The line below the calendar while the field is empty. Defaults
    /// to "Pick a day".</summary>
    [Parameter] public string PickHint { get => field ?? CnLabels.PickADay; set; } = null!;

    /// <summary>What a screen reader says for the arrow back above the
    /// calendar. Defaults to "Previous month".</summary>
    [Parameter] public string PreviousMonthLabel { get => field ?? CnLabels.PreviousMonth; set; } = null!;

    /// <summary>What a screen reader says for the arrow forward above the
    /// calendar. Defaults to "Next month".</summary>
    [Parameter] public string NextMonthLabel { get => field ?? CnLabels.NextMonth; set; } = null!;
    #pragma warning restore BL0007

    /// <summary>Placeholder shape of the expected input, e.g. dd/mm/yyyy.</summary>
    #pragma warning disable BL0007 // Pure resource fallback stays culture-aware; explicit parameter values remain unchanged.
    [Parameter] public string DateFormatHint { get => field ?? CnLabels.DateFormatHint; set; } = null!;
    #pragma warning restore BL0007


    private ElementReference _anchorRef;
    private ElementReference _popRef;
    private IJSObjectReference? _module;

    // Blur fires before the next focus, so leaving one half for the other
    // would look like leaving the control. A tick of grace tells the two
    // apart without needing relatedTarget, which Blazor does not surface.
    private int _focusDepth;

    private void OnFieldFocused(bool programmatic)
    {
        _focusDepth++;
        if (!programmatic)
            Open();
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

    private CnDateInput? _input;
    private CnCalendarPanel? _calendar;
    private bool _open;
    private DateTime? _committed;

    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        if (!_open)
            _committed = Value;
    }

    private Task OnValueChangedAsync(DateTime? value) => SetValueAsync(value);

    private async Task OnTypingAsync(DateTime? typed)
    {
        if (typed is { } date)
            _calendar?.ShowMonthOf(date);

        await Task.CompletedTask;
    }

    private async Task OnCommittedAsync(DateTime? value)
    {
        _committed = value;
        if (value is { } date)
            _calendar?.ShowMonthOf(date);

        await Task.CompletedTask;
    }

    private void Open()
    {
        if (_open || ReadOnly || Disabled)
            return;

        _committed = Value;
        _open = true;
    }

    private void Close() => _open = false;

    /// <summary>The whole frame acts as the field: a click on the icon or on
    /// the room between the text and the clear button opens the calendar and
    /// puts the caret at the end of the text, ready to retype or append.</summary>
    private async Task OnShellClickAsync()
    {
        if (ReadOnly || Disabled)
            return;

        Open();
        if (_input is not null)
            await _input.FocusAtEndAsync();
    }

    /// <summary>Escape puts back what was there before the popover opened.</summary>
    private async Task RevertAsync()
    {
        _open = false;
        if (Value != _committed)
            await SetValueAsync(_committed);
    }

    private async Task PickAsync(DateTime date)
    {
        _open = false;
        _committed = date;
        await SetValueAsync(date);
        if (_input is not null)
            await _input.FocusAsync(false);
    }

    private Task TodayAsync() => PickAsync(DateTime.Today);

    private async Task ClearAsync()
    {
        _open = false;
        _committed = null;
        await SetValueAsync(null);

        // Clearing is the start of retyping, so the caret belongs in the field.
        if (_input is not null)
            await _input.FocusAsync(false);
    }
}
