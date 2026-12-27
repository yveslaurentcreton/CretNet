using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Components;

/// <summary>
/// A plain number: hours, a percentage, a count. Null is "nothing entered".
/// </summary>
/// <remarks>
/// Deliberately not a number input. Those bring spinners nobody asked for,
/// format by the browser's locale rather than the application's, and lose
/// a half-typed comma on re-render. A text field with
/// <see cref="CnAmountParser"/> behind it reads what people type and shows
/// it back in the current culture.
/// </remarks>
public partial class CnNumberField
{
    /// <summary>A suffix inside the field — "%", "h".</summary>
    [Parameter] public string? Unit { get; set; }

    /// <summary>The dense variant for a dialog's header row and the cells of
    /// its line list: the label before the field instead of above it, a 26px
    /// input with 13px text. Combines with Subtle; off, the field is unchanged.</summary>
    [Parameter] public bool Compact { get; set; }

    private string? CompactClass => Compact ? "cn-field--compact" : null;


    /// <summary>Clamped on commit: a percentage stays between 0 and 100
    /// without a spinner to say so.</summary>
    [Parameter] public decimal? Min { get; set; }

    /// <summary>The highest number. A higher one becomes this when the field is
    /// left or Enter is pressed.</summary>
    [Parameter] public decimal? Max { get; set; }

    /// <summary>Decimals shown. A value with more keeps them; the display
    /// rounds.</summary>
    [Parameter] public int MaxDecimals { get; set; } = 2;

    /// <summary>How ambiguous separators are interpreted, independently of display precision.</summary>
    [Parameter] public CnNumberParsingMode ParsingMode { get; set; } = CnNumberParsingMode.Flexible;

    /// <summary>Grey hint in an empty field. It is not a value: the field still
    /// counts as empty.</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>The accessible name when there is no <c>Label</c>, for a field
    /// in the cell of a list.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    private string? UnitClass => string.IsNullOrEmpty(Unit) ? null : "cn-money-input--unit";

    /// <summary>The unit's length in characters, so the input keeps room for
    /// the whole unit before its digits: "dagen" needs more than "%".</summary>
    private string? UnitStyle => string.IsNullOrEmpty(Unit)
        ? null
        : string.Create(CultureInfo.InvariantCulture, $"--cn-unit-chars: {Unit.Length}");

    private string Text => Format(Value, ParsingMode, MaxDecimals);

    private Task OnChangeAsync(ChangeEventArgs args) =>
        SetValueAsync(Clamp(CnAmountParser.Parse(args.Value?.ToString(), ParsingMode), Min, Max));

    /// <summary>The editable text for a number in the current culture; empty
    /// for null. Shared with <see cref="CnQuantityField{TUnit}"/>.</summary>
    internal static string Format(decimal? value, CnNumberParsingMode mode, int maxDecimals)
    {
        if (value is not { } number)
            return string.Empty;

        // A grouped integer (1.234) would read back as a fraction in Decimal
        // mode. Keep its editable representation ungrouped in that mode.
        var format = mode == CnNumberParsingMode.Decimal ? "0" : "#,##0";
        if (maxDecimals > 0)
            format += "." + new string('#', Math.Min(28, maxDecimals));
        return number.ToString(format, CultureInfo.CurrentCulture);
    }

    /// <summary>Clamps a committed number; null stays null.</summary>
    internal static decimal? Clamp(decimal? value, decimal? min, decimal? max)
    {
        if (value is not { } number)
            return null;
        if (min is { } lower && number < lower)
            number = lower;
        if (max is { } upper && number > upper)
            number = upper;
        return number;
    }
}
