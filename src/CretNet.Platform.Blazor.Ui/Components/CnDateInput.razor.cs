using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace CretNet.Platform.Blazor.Ui.Components;

public partial class CnDateInput : IAsyncDisposable
{
    private const string ModulePath = "./_content/CretNet.Platform.Blazor.Ui/Components/CnDateInput.razor.js";

    [Inject] private IJSRuntime JsRuntime { get; set; } = default!;

    /// <summary>The date, shown as dd/mm/yyyy. The text is only written again
    /// when the date changes from outside, so typing is left alone.</summary>
    [Parameter] public DateTime? Value { get; set; }

    /// <summary>Raised on every keystroke, with the date once eight digits form one
    /// that exists and null until then, and once more when the field is left.</summary>
    [Parameter] public EventCallback<DateTime?> ValueChanged { get; set; }

    /// <summary>The hint while the field is empty, usually the date format.</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>The accessible name. The visible label belongs to the control
    /// around this input.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Shows the date without letting a person change it; the text can
    /// still be selected and copied.</summary>
    [Parameter] public bool ReadOnly { get; set; }

    /// <summary>Turns the input off: it cannot be clicked into and Tab skips it.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Tells assistive technology that the date is wrong
    /// (<c>aria-invalid</c>). It changes nothing about how the input looks.</summary>
    [Parameter] public bool Invalid { get; set; }

    /// <summary>An extra CSS class on the input.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>An inline style on the input.</summary>
    [Parameter] public string? Style { get; set; }

    /// <summary>Any other attribute, such as <c>autofocus</c> or <c>data-*</c>.
    /// It goes on the input itself.</summary>
    [Parameter(CaptureUnmatchedValues = true)] public Dictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>Raised while typing: the date so far (null while it is still
    /// incomplete), so a calendar can follow along.</summary>
    [Parameter] public EventCallback<DateTime?> OnTyping { get; set; }

    /// <summary>Raised when the field is left (Tab, Enter, blur) with whatever
    /// the half-typed digits complete to.</summary>
    [Parameter] public EventCallback<DateTime?> OnCommitted { get; set; }

    /// <summary>Digits typed past the end of this date — the caller decides
    /// where they go (the second half of a range, usually).</summary>
    [Parameter] public EventCallback<string> OnOverflow { get; set; }

    /// <summary>Raised the moment the date is complete and real, so a host can
    /// move on to whatever comes after it without waiting for Tab.</summary>
    [Parameter] public EventCallback OnFilled { get; set; }

    /// <summary>Raised on every focus, carrying whether the code moved it
    /// rather than the user. Hosts count focus either way — otherwise moving
    /// the caret themselves looks like the control being left — but only open
    /// their popover when the user did it.</summary>
    [Parameter] public EventCallback<bool> OnFocused { get; set; }

    /// <summary>Raised after the field lost focus, so the host can decide
    /// whether the whole control was left (and its popover should close).</summary>
    [Parameter] public EventCallback OnBlurred { get; set; }

    /// <summary>Raised after Enter has completed the date, so a host can close
    /// its calendar or move on.</summary>
    [Parameter] public EventCallback OnEnter { get; set; }

    /// <summary>Raised on Escape. The input itself changes nothing; putting
    /// back the old date is up to the host.</summary>
    [Parameter] public EventCallback OnEscape { get; set; }

    /// <summary>Raised on the arrow down. The input itself does nothing with that
    /// key.</summary>
    [Parameter] public EventCallback OnArrowDown { get; set; }

    /// <summary>Backspace at the very start of an empty field: the caller can
    /// hop to whatever sits before it.</summary>
    [Parameter] public EventCallback OnBackspaceAtStart { get; set; }

    public ElementReference Element { get; private set; }

    private IJSObjectReference? _module;
    private string _text = string.Empty;
    private DateTime? _pushed;
    private bool _suppressFocusCallback;
    private bool _disposed;

    protected override void OnParametersSet()
    {
        // Only follow the value when it changed outside this field; otherwise
        // the text the user is typing would be overwritten on every render.
        if (Value == _pushed)
            return;

        _pushed = Value;
        _text = CnDateMask.Format(Value);
    }

    private async Task<IJSObjectReference> ModuleAsync() =>
        _module ??= await JsRuntime.InvokeAsync<IJSObjectReference>("import", ModulePath);

    /// <summary>Puts the caret in this field. <paramref name="selectAll"/>
    /// makes typing replace what is there.</summary>
    public async Task FocusAsync(bool selectAll)
    {
        if (_disposed)
            return;

        _suppressFocusCallback = true;
        try
        {
            var module = await ModuleAsync();
            if (!_disposed)
                await module.InvokeVoidAsync("focus", Element, selectAll);
        }
        catch (JSDisconnectedException)
        {
        }
        finally
        {
            _suppressFocusCallback = false;
        }
    }

    /// <summary>Puts the caret at the end of the text, unless the field already
    /// has focus (a click into the text itself placed the caret where the user
    /// wanted it). Used when the frame around the field is clicked.</summary>
    public async Task FocusAtEndAsync()
    {
        if (_disposed || ReadOnly || Disabled)
            return;

        _suppressFocusCallback = true;
        try
        {
            var module = await ModuleAsync();
            if (!_disposed)
                await module.InvokeVoidAsync("focusAtEnd", Element);
        }
        catch (JSDisconnectedException)
        {
        }
        finally
        {
            _suppressFocusCallback = false;
        }
    }

    /// <summary>Seeds this field with digits that overflowed from another one:
    /// they start it over rather than appending to what stood here.</summary>
    public async Task TakeOverflowAsync(string digits)
    {
        if (string.IsNullOrEmpty(digits))
            return;

        var capped = digits.Length > CnDateMask.MaxDigits ? digits[..CnDateMask.MaxDigits] : digits;
        _text = CnDateMask.Mask(capped);
        _pushed = CnDateMask.Strict(capped);
        await WriteAsync(_text);
        await ValueChanged.InvokeAsync(_pushed);
        await OnTyping.InvokeAsync(_pushed);
    }

    private async Task WriteAsync(string text)
    {
        try
        {
            var module = await ModuleAsync();
            await module.InvokeVoidAsync("setText", Element, text);
        }
        catch (JSDisconnectedException)
        {
        }
    }

    private async Task OnInputAsync(ChangeEventArgs args)
    {
        var raw = args.Value?.ToString() ?? string.Empty;
        var digits = CnDateMask.Digits(raw);

        // A separator typed straight after a single digit means "0x" — the
        // shortcut everybody reaches for ("1/" is the first of the month).
        if (raw.Length > 0 && !char.IsAsciiDigit(raw[^1]))
            digits = CnDateMask.PadStartedSegment(digits);

        var overflow = new string(raw.Where(char.IsAsciiDigit).Skip(CnDateMask.MaxDigits).ToArray());

        _text = CnDateMask.Mask(digits);
        _pushed = CnDateMask.Strict(digits);

        try
        {
            var module = await ModuleAsync();
            await module.InvokeVoidAsync("applyMask", Element, _text);
        }
        catch (JSDisconnectedException)
        {
        }

        await ValueChanged.InvokeAsync(_pushed);
        await OnTyping.InvokeAsync(_pushed);

        if (overflow.Length > 0)
            await OnOverflow.InvokeAsync(overflow);
        else if (_pushed is not null && digits.Length == CnDateMask.MaxDigits)
            await OnFilled.InvokeAsync();
    }

    private async Task OnBlurAsync()
    {
        await CompleteAsync();
        await OnBlurred.InvokeAsync();
    }

    private Task OnFocusAsync() => OnFocused.InvokeAsync(_suppressFocusCallback);

    /// <summary>Fills in what was not typed and pulls impossible values back to
    /// the nearest day that exists — see <see cref="CnDateMask.Complete"/>.</summary>
    private async Task CompleteAsync()
    {
        var digits = CnDateMask.Digits(_text);
        var completed = CnDateMask.Complete(digits, DateTime.Today);

        _pushed = completed;
        _text = CnDateMask.Format(completed);
        await WriteAsync(_text);

        await ValueChanged.InvokeAsync(completed);
        await OnCommitted.InvokeAsync(completed);
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs args)
    {
        switch (args.Key)
        {
            case "Tab":
                // The browser moves focus right after this; completing first
                // means Tab both finishes the date and steps on.
                await CompleteAsync();
                break;
            case "Enter":
                await CompleteAsync();
                await OnEnter.InvokeAsync();
                break;
            case "Escape":
                await OnEscape.InvokeAsync();
                break;
            case "ArrowDown":
                await OnArrowDown.InvokeAsync();
                break;
            case "Backspace" when _text.Length == 0 && OnBackspaceAtStart.HasDelegate:
                await OnBackspaceAtStart.InvokeAsync();
                break;
        }
    }

    public async ValueTask DisposeAsync()
    {
        _disposed = true;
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
