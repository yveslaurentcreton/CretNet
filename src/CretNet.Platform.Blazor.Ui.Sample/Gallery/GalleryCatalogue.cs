using CretNet.Platform.Blazor.Ui.Sample.Gallery.Groups;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery;

/// <summary>Everything the gallery shows, in the order of the page.</summary>
public static class GalleryCatalogue
{
    public static IReadOnlyList<GalleryGroup> Groups { get; } =
    [
        ActionsGroup.Group,
        InputGroup.Group,
        DateTimeGroup.Group,
        ChoosingGroup.Group,
        ListsGroup.Group,
        NavigationGroup.Group,
        FeedbackGroup.Group,
        TextGroup.Group,
        IconsGroup.Group,
        FoundationGroup.Group,
    ];

    public static IEnumerable<GalleryEntry> Entries => Groups.SelectMany(group => group.Entries);
}
