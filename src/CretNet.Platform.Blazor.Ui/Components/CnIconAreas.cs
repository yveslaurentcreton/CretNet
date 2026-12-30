namespace CretNet.Platform.Blazor.Ui.Components;

/// <summary>
/// To which part of an application each kind of icon belongs, for example sales or stock. A soft icon has the colour
/// of that part, so it says where a thing belongs before one reads it. The look gives the colours, by day and by
/// night, as <c>--cn-area-&lt;name&gt;</c>.
/// </summary>
public sealed class CnIconAreas(IReadOnlyDictionary<CnIconKind, string> areas)
{
    /// <summary>The name of the part a kind belongs to, or null when it belongs to none.</summary>
    public string? For(CnIconKind kind) => areas.GetValueOrDefault(kind);
}
