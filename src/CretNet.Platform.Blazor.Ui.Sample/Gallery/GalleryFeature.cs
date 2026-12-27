namespace CretNet.Platform.Blazor.Ui.Sample.Gallery;

/// <summary>Something a control can do: its name and how it works.</summary>
public sealed record GalleryFeature(string Id, GalleryText Title, GalleryText Explanation)
{
    /// <summary>What a person does to see it. Without steps it shows from the start.</summary>
    public GalleryStep[] Steps { get; init; } = [];

    /// <summary>The variant of the example that shows it, when that takes other parameters.</summary>
    public string? Variant { get; init; }

    /// <summary>A CSS selector for the part of the example it is about.</summary>
    public string? PointsAt { get; init; }

    /// <summary>The room in pixels that it needs, for what opens below or over the example.</summary>
    public int Height { get; init; }

    /// <summary>True for an open menu, dialog or panel that a design mock needs as well.</summary>
    public bool ForMocks { get; init; }

    public bool HasOwnState => Steps.Length > 0 || Variant is not null;
}
