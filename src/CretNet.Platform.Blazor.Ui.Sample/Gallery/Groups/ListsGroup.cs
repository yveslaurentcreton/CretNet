using CretNet.Platform.Blazor.Ui.Sample.Examples;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery.Groups;

internal static class ListsGroup
{
    public static GalleryGroup Group { get; } = new("lists", new("Lijsten en cijfers", "Lists and figures"),
    [
        DataGridExample.Entry,
        StatStripExample.Entry,
        TimelineExample.Entry,
        TimelineNavigatorExample.Entry,
        ProgressBarExample.Entry,
        BadgeExample.Entry,
        MarkExample.Entry,
        AvatarExample.Entry,
        CardExample.Entry,
        ReorderExample.Entry,
        SwipeExample.Entry,
    ]);
}
