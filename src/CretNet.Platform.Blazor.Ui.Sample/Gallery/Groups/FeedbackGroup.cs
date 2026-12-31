using CretNet.Platform.Blazor.Ui.Sample.Examples;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery.Groups;

internal static class FeedbackGroup
{
    public static GalleryGroup Group { get; } = new("feedback", new("Meldingen", "Feedback"),
    [
        MessageBarExample.Entry,
        ToastExample.Entry,
        LoadingExample.Entry,
        ErrorBoundaryExample.Entry,
        NotificationsExample.Entry,
    ]);
}
