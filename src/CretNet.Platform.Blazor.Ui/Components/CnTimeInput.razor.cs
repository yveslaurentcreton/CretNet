using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace CretNet.Platform.Blazor.Ui.Components;

public partial class CnTimeInput : IAsyncDisposable
{
    private const string ModulePath = "./_content/CretNet.Platform.Blazor.Ui/Components/CnDateInput.razor.js";

    [Inject] private IJSRuntime JsRuntime { get; set; } = default!;

    /// <summary>The time, shown as hh:mm or hh:mm:ss. The text is only written
    /// again when the time changes from outside, so typing is left alone.</summary>
    [Parameter] public TimeOnly? Value { get; set; }

    /// <summary>Raised on every keystroke, with the time once the digits form one that
    /// exists and null until then, and once more when the field is left.</summary>
    [Parameter] public EventCallback<TimeOnly?> ValueChanged { get; set; }

    /// <summary>Ask for seconds and the field becomes hh:mm:ss — mask, typing
    /// rules and completion all follow.</summary>
    [Parameter] public bool Seconds { get; set; }

    /// <summary>The hint while the field is empty. Without it hh:mm, or
    /// hh:mm:ss with <c>Seconds</c>.</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>The accessible name. The visible label belongs to the control
    /// around this input.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Shows the time without letting a person change it; the text can
    /// still be selected and copied.</summary>
    [Parameter] public bool ReadOnly { get; set; }

    /// <summary>Turns the input off: it cannot be clicked into and Tab skips it.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>An extra CSS class on the input.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>An inline style on the input.</summary>
    [Parameter] public string? Style { get; set; }

    /// <summary>Any other attribute, such as <c>autofocus</c> or <c>data-*</c>.
    /// It goes on the input itself.</summary>
    [Parameter(CaptureUnmatchedValues = true)] public Dictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>Raised while typing, with the time so far or null while it is
    /// incomplete.</summary>
    [Parameter] public EventCallback<TimeOnly?> OnTyping { get; set; }

    /// <summary>Raised when the field is left (Tab, Enter, blur) with whatever
    /// the typed digits complete to.</summary>
    [Parameter] public EventCallback<TimeOnly?> OnCommitted { get; set; }

    /// <summary>Raised the moment the time is complete, so a host can move on
    /// to whatever comes after it.</summary>
    [Parameter] public EventCallback OnFilled { get; set; }

    /// <summary>Raised on every focus, carrying whether the code moved it
    /// rather than the user. Hosts count focus either way — otherwise moving
    /// the caret themselves looks like the control being left — but only open
    /// their popover when the user did it.</summary>
    [Parameter] public EventCallback<bool> OnFocused { get; set; }

    /// <summary>Raised after the field lost focus and its time was completed,
    /// so a host can close its clock.</summary>
    [Parameter] public EventCallback OnBlurred { get; set; }

    /// <summary>Raised after Enter has completed the time, so a host can
    /// close its clock.</summary>
    [Parameter] public EventCallback OnEnter { get; set; }

    /// <summary>Raised on Escape. The input itself changes nothing; putting
    /// back the old time is up to the host.</summary>
    [Parameter] public EventCallback OnEscape { get; set; }

    /// <summary>Backspace at the very start of an empty field: the caller can
    /// carry on in whatever sits to the left of it.</summary>
    [Parameter] public EventCallback OnBackspaceAtStart { get; set; }

    public ElementReference Element { get; private set; }

    private IJSObjectReference? _module;
    private string _text = string.Empty;
    private TimeOnly? _pushed;
    private bool _programmaticFocus;
    private bool _disposed;

    protected override void OnParametersSet()
    {
        if (Value == _pushed)
            return;

        _pushed = Value;
        _text = CnTimeMask.Format(Value, Seconds);
    }

    private async Task<IJSObjectReference> ModuleAsync() =>
        _module ??= await JsRuntime.InvokeAsync<IJSObjectReference>("import", ModulePath);

    public Task FocusAsync(bool selectAll) => MoveFocusAsync("focus", Element, selectAll);

    /// <summary>Puts the caret at the end of the text, unless the field already
    /// has focus (a click into the text itself placed the caret where the user
    /// wanted it). Used when the frame around the field is clicked.</summary>
    public Task FocusAtEndAsync() =>
        ReadOnly || Disabled ? Task.CompletedTask : MoveFocusAsync("focusAtEnd", Element);

    private async Task MoveFocusAsync(string function, params object[] args)
    {
        if (_disposed)
            return;

        _programmaticFocus = true;
        try
        {
            var module = await ModuleAsync();
            if (!_disposed)
                await module.InvokeVoidAsync(function, args);
        }
        catch (JSDisconnectedException)
        {
        }
        finally
        {
            _programmaticFocus = false;
        }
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
        var digits = CnTimeMask.Digits(raw, Seconds);

        _text = CnTimeMask.Mask(digits);
        _pushed = CnTimeMask.Strict(digits, Seconds);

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

        // A finished time has nothing left to type.
        if (_pushed is not null && digits.Length == (Seconds ? 6 : 4))
            await OnFilled.InvokeAsync();
    }

    private async Task OnBlurAsync()
    {
        await CompleteAsync();
        await OnBlurred.InvokeAsync();
    }

    private Task OnFocusAsync() => OnFocused.InvokeAsync(_programmaticFocus);

    /// <summary>Fills in what was not typed and pulls impossible values back to
    /// the nearest time that exists — see <see cref="CnTimeMask.Complete"/>.</summary>
    private async Task CompleteAsync()
    {
        var digits = CnTimeMask.Digits(_text, Seconds);
        var completed = CnTimeMask.Complete(digits);

        _pushed = completed;
        _text = CnTimeMask.Format(completed, Seconds);
        await WriteAsync(_text);

        await ValueChanged.InvokeAsync(completed);
        await OnCommitted.InvokeAsync(completed);
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs args)
    {
        switch (args.Key)
        {
            case "Tab":
                await CompleteAsync();
                break;
            case "Enter":
                await CompleteAsync();
                await OnEnter.InvokeAsync();
                break;
            case "Escape":
                await OnEscape.InvokeAsync();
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
