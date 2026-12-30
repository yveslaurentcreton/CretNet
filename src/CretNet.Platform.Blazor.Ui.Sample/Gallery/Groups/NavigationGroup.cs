using CretNet.Platform.Blazor.Ui.Sample.Examples;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery.Groups;

internal static class NavigationGroup
{
    public static GalleryGroup Group { get; } = new("navigation", new("Navigatie", "Navigation"),
    [
        NavGroupExample.Entry,
        BottomBarExample.Entry,
        PageTitleExample.Entry,
        BreadcrumbExample.Entry,
        TabsExample.Entry,
        AccordionExample.Entry,
        FlowRailExample.Entry,
        HelpLinkExample.Entry,
    ]);
}
