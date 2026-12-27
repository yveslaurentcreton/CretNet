using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Toasts;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

/// <summary>
/// A toast host with toasts of its own that do not run out, to show them on
/// the page. An application has one host, in its layout.
/// </summary>
public sealed class SampleToastHost : CnToastHost
{
    private static readonly TimeSpan Long = TimeSpan.FromDays(1);

    /// <summary>Raises the toasts it shows.</summary>
    [Parameter, EditorRequired] public Action<CnToastService> Fill { get; set; } = default!;

    protected override void OnInitialized()
    {
        Toasts = new CnToastService { DefaultDuration = Long, ErrorDuration = Long };
        Fill(Toasts);
        base.OnInitialized();
    }
}
