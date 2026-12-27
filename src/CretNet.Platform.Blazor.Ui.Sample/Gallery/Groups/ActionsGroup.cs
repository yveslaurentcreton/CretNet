using CretNet.Platform.Blazor.Ui.Sample.Examples;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery.Groups;

internal static class ActionsGroup
{
    public static GalleryGroup Group { get; } = new("actions", new("Acties", "Actions"),
    [
        ButtonExample.Entry,
        ActionMenuExample.Entry,
        DialogExample.Entry,
        ConfirmDialogExample.Entry,
    ]);
}
