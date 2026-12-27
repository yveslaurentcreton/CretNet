using CretNet.Platform.Blazor.Ui.Sample.Examples;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery.Groups;

internal static class ChoosingGroup
{
    public static GalleryGroup Group { get; } = new("choosing", new("Kiezen", "Choosing"),
    [
        SelectExample.Entry,
        PickerExample.Entry,
        PickerGridDialogExample.Entry,
        ViewSwitchExample.Entry,
        StatusPickerExample.Entry,
    ]);
}
