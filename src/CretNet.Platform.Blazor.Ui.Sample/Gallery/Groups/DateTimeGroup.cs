using CretNet.Platform.Blazor.Ui.Sample.Examples;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery.Groups;

internal static class DateTimeGroup
{
    public static GalleryGroup Group { get; } = new("date-time", new("Datum en uur", "Date and time"),
    [
        DateFieldExample.Entry,
        DateRangeFieldExample.Entry,
        TimeFieldExample.Entry,
        DateTimeFieldExample.Entry,
    ]);
}
