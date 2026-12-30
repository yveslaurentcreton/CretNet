using System.Text.RegularExpressions;
using Shouldly;

namespace CretNet.Tests.Component;

public sealed class PickerWithAddAlignmentContractTests
{
    [Fact]
    public void PickerCreateAction_UsesTheSameHeightAsTheFieldControl()
    {
        var css = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "cn-ui.css"));
        var inputHeight = ReadProperty(css, @"\.cn-input\s*\{", "height");
        var pickerActionHeight = ReadProperty(css, @"\.cn-picker-with-add\s*>\s*\.cn-btn--icononly\s*\{", "height");

        pickerActionHeight.ShouldBe(inputHeight);
    }

    private static string ReadProperty(string css, string selectorPattern, string property)
    {
        var match = Regex.Match(
            css,
            $@"{selectorPattern}(?<body>[^}}]*)}}",
            RegexOptions.CultureInvariant);

        match.Success.ShouldBeTrue($"CSS selector '{selectorPattern}' should exist.");

        var propertyMatch = Regex.Match(
            match.Groups["body"].Value,
            $@"\b{Regex.Escape(property)}\s*:\s*(?<value>[^;]+);",
            RegexOptions.CultureInvariant);

        propertyMatch.Success.ShouldBeTrue($"CSS property '{property}' should be set.");
        return propertyMatch.Groups["value"].Value.Trim();
    }
}
