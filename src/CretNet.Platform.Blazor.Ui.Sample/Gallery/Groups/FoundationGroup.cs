using CretNet.Platform.Blazor.Ui.Sample.Examples;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery.Groups;

internal static class FoundationGroup
{
    public static GalleryGroup Group { get; } = new("foundation", new("Basis", "Foundation"),
    [
        ColoursExample.Entry,
        LookExample.Entry,
        ChipsExample.Entry,
        FormLayoutExample.Entry,
        PageShellExample.Entry,
    ]);
}
