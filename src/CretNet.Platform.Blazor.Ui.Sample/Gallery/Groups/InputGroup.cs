using CretNet.Platform.Blazor.Ui.Sample.Examples;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery.Groups;

internal static class InputGroup
{
    public static GalleryGroup Group { get; } = new("input", new("Invoer", "Input"),
    [
        TextFieldExample.Entry,
        CheckboxExample.Entry,
        NumberFieldExample.Entry,
        QuantityFieldExample.Entry,
        InputCheckExample.Entry,
    ]);
}
