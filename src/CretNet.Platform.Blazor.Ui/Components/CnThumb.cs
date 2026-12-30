namespace CretNet.Platform.Blazor.Ui.Components;

/// <summary>Where a button lies on a phone.</summary>
public enum CnThumb
{
    /// <summary>Where it stands in the page.</summary>
    InPlace,
    /// <summary>In the corner, near the thumb. Only its icon shows; its text stays for who listens.</summary>
    Corner,
    /// <summary>At the bottom, over the whole width, with its text.</summary>
    Wide,
}
