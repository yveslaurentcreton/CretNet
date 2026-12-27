using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery;

/// <summary>A control in the gallery, or a few that belong together: what it is for, an example and what it can do.</summary>
public sealed record GalleryEntry
{
    /// <summary>The anchor on the page: the name of the first control in lower case.</summary>
    public required string Id { get; init; }

    /// <summary>The controls it explains, a generic one by its definition. Empty for a style or a convention.</summary>
    public Type[] Controls { get; init; } = [];

    /// <summary>What a person calls it, such as "Button" or "List".</summary>
    public required GalleryText Title { get; init; }

    public required GalleryText Purpose { get; init; }

    /// <summary>The component with the example. It may take a <c>Variant</c>.</summary>
    public required Type Example { get; init; }

    public required GalleryFeature[] Features { get; init; }

    public string Names => string.Join(" · ", Controls.Select(NameOf));

    public static string NameOf(Type control) => control.Name.Split('`')[0];
}

/// <summary>An example that carries its own explanation, so the two change together.</summary>
public interface IGalleryExample : IComponent
{
    static abstract GalleryEntry Entry { get; }
}

public sealed record GalleryGroup(string Id, GalleryText Title, GalleryEntry[] Entries);
