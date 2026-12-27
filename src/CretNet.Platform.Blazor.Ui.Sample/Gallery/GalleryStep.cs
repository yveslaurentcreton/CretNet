namespace CretNet.Platform.Blazor.Ui.Sample.Gallery;

public enum GalleryAction
{
    Click,
    Type,
    Choose,
    Press,
}

/// <summary>One thing a person does in an example. The running gallery does it in front of the reader; the static file stores the result.</summary>
public sealed record GalleryStep(GalleryAction Action, string Selector, string? Value = null)
{
    public static GalleryStep Click(string selector) => new(GalleryAction.Click, selector);

    /// <summary>Types a text into a field, letter by letter as far as the control is concerned.</summary>
    public static GalleryStep Type(string selector, string text) => new(GalleryAction.Type, selector, text);

    /// <summary>Picks a value in a native list or checkbox.</summary>
    public static GalleryStep Choose(string selector, string value) => new(GalleryAction.Choose, selector, value);

    /// <summary>Presses a key, such as <c>ArrowDown</c>.</summary>
    public static GalleryStep Press(string selector, string key) => new(GalleryAction.Press, selector, key);
}
