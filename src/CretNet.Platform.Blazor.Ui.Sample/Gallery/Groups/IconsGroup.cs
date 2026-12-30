using CretNet.Platform.Blazor.Ui.Sample.Examples;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery.Groups;

internal static class IconsGroup
{
    public static GalleryGroup Group { get; } = new("icons", new("Iconen", "Icons"),
    [
        IconExample.Entry,
        IconScopeExample.Entry,
        SoftIconExample.Entry,
    ]);
}
