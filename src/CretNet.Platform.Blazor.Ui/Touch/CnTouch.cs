using Microsoft.JSInterop;

namespace CretNet.Platform.Blazor.Ui.Touch;

/// <summary>
/// What a finger can do with the controls: pull a window down, swipe a row. One script does it for the whole application,
/// and the first control that needs it loads it. Without it everything still works in the ordinary way.
/// </summary>
public sealed class CnTouch(IJSRuntime js)
{
    private Task? _ready;

    /// <summary>Loads the script, once.</summary>
    public Task EnsureAsync() => _ready ??= LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            await using var script = await js.InvokeAsync<IJSObjectReference>("import", "./_content/CretNet.Platform.Blazor.Ui/cn-touch.js");
        }
        catch (Exception exception) when (exception is JSException or JSDisconnectedException or OperationCanceledException or InvalidOperationException)
        {
            // No script, no swiping: a button does the same.
        }
    }
}
