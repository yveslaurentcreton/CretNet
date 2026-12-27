using CretNet.Platform.Blazor.Ui.Sample.Examples;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery.Groups;

internal static class TextGroup
{
    public static GalleryGroup Group { get; } = new("text", new("Tekst met opmaak", "Rich text"),
    [
        MarkdownEditorExample.Entry,
        RichTextEditorExample.Entry,
        RichTextBoxExample.Entry,
    ]);
}
