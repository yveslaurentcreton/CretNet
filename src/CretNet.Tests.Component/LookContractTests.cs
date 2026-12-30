using System.Text.RegularExpressions;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Shouldly;

namespace CretNet.Tests.Component;

/// <summary>
/// How a control works is the library's; how it looks is a list of values that every host fills in. So a control never
/// has a colour, a letter, a corner or a shadow of its own in the style sheet: it reads a value, and today's look is its default.
/// </summary>
public sealed partial class LookContractTests
{
    // What a document shows is not a control: Markdown keeps its own proportions, and a sheet of paper is white by night too.
    // The others are glass: a little black or white over whatever colour lies below.
    private static readonly string[] Free = [".cn-md-doc", ".cn-md-paper", ".cn-timerw-stop", ".cn-palette__swatch"];

    // Not a matter of taste: a control or the layout of a host fills these in.
    private static readonly string[] Measured =
    [
        "--cn-bar-pct", "--cn-below", "--cn-over-bar", "--cn-over-thumb", "--cn-keyboard", "--cn-in-sight", "--cn-done", "--cn-gantt-", "--cn-nav-icon-size", "--cn-nc-tone", "--cn-page-", "--cn-toast-tone", "--cn-unit-chars", "--cn-swatch", "--cn-icon-",
        // Colours with one meaning, on the page about colours: what happened, a calendar, Markdown. The rest are older names of a value.
        "--cn-lane-", "--cn-md-", "--cn-surface", "--cn-bg", "--cn-border", "--cn-text-muted", "--cn-accent-strong", "--cn-radius", "--cn-shadow",
    ];

    [Fact]
    public void Control_HasNoColourLetterOrCornerOfItsOwn()
    {
        var own = Rules()
            .Where(rule => !rule.Selector.StartsWith('@') && !rule.Selector.StartsWith(":root") && !Free.Any(rule.Selector.Contains))
            .SelectMany(rule => rule.Declarations.Select(declaration => (rule.Selector, declaration.Property, declaration.Value)))
            .Where(line => IsFixed(line.Property, WithoutValues(line.Value)))
            .Select(line => $"{line.Selector} {{ {line.Property}: {line.Value} }}")
            .ToList();

        own.ShouldBeEmpty("Write var(--cn-…, today's value), with a name from LookValues, so that every look can change it. See docs/docs/cn-look.md.");
    }

    [Fact]
    public void EveryValueTheStyleSheetsRead_IsInTheList()
    {
        var used = Rules().SelectMany(rule => rule.Declarations).SelectMany(declaration => Value().Matches(declaration.Value))
            .Select(match => match.Groups["name"].Value)
            .Where(name => !Measured.Any(name.StartsWith))
            .ToHashSet();
        var listed = LookValues.Groups.SelectMany(group => group.Values).Select(value => value.Name).ToList();

        used.Except(listed).Order().ShouldBeEmpty("The gallery lists every value of a look. Add it to LookValues, or to Measured when it is not a matter of taste.");
        listed.Except(used).Order().ShouldBeEmpty("Nothing reads this value any more.");
        listed.ShouldBeUnique();
    }

    [Fact]
    public void ALook_NamesOnlyValuesThatExist()
    {
        var listed = LookValues.Groups.SelectMany(group => group.Values).Select(value => value.Name).ToHashSet();

        Read("look-bakery.css").SelectMany(rule => rule.Declarations).Select(declaration => declaration.Property)
            .Where(name => name != "color-scheme" && !listed.Contains(name))
            .ShouldBeEmpty();
    }

    [Fact]
    public void TheNight_WeighsNoMoreThanTheDay_SoALookWinsOverBoth()
    {
        var themed = Read("cn-ui.css").Select(rule => rule.Selector).Where(selector => selector.StartsWith(":root") && selector.Contains("data-cn-theme")).ToList();

        themed.Count.ShouldBe(2);
        themed.ShouldAllBe(selector => selector.StartsWith(":root:where("));
    }

    private static bool IsFixed(string property, string value) => property switch
    {
        "font" or "font-size" or "font-weight" => Letter().IsMatch(value),
        "text-transform" => value.Contains("uppercase"),
        _ when property.Contains("radius") => Length().IsMatch(value),
        _ when !property.StartsWith("--") => Colour().IsMatch(value),
        _ => false,
    };

    private static IEnumerable<Rule> Rules() => new[] { "cn-ui.css", "cn-shell.css", "cn-ui.scoped.css" }.SelectMany(Read);

    private static List<Rule> Read(string file) => Block().Matches(Comment().Replace(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, file)), string.Empty))
        .Select(match => new Rule(
            Space().Replace(match.Groups["selector"].Value.TrimStart('\uFEFF'), " ").Trim(),
            [.. Declaration().Matches(match.Groups["body"].Value).Select(line => (line.Groups["property"].Value, Space().Replace(line.Groups["value"].Value, " ").Trim()))]))
        .ToList();

    /// <summary>The declaration with every value it reads taken out, a default included.</summary>
    private static string WithoutValues(string text)
    {
        while (text.IndexOf("var(", StringComparison.Ordinal) is >= 0 and var start)
        {
            var (end, depth) = (start + 4, 1);
            while (depth > 0)
            {
                depth += text[end++] switch { '(' => 1, ')' => -1, _ => 0 };
            }

            text = text.Remove(start, end - start);
        }

        return text;
    }

    private sealed record Rule(string Selector, IReadOnlyList<(string Property, string Value)> Declarations);

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex Comment();

    [GeneratedRegex(@"(?<selector>[^{};]+)\{(?<body>[^{}]*)\}")]
    private static partial Regex Block();

    [GeneratedRegex("""(?<property>[\w-]+)\s*:\s*(?<value>(?:[^;"]|"[^"]*")+)""")]
    private static partial Regex Declaration();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Space();

    [GeneratedRegex(@"var\((?<name>--cn-[\w-]+)")]
    private static partial Regex Value();

    [GeneratedRegex(@"#[0-9a-fA-F]{3,8}\b|rgba?\(")]
    private static partial Regex Colour();

    [GeneratedRegex(@"(?<!/)\b\d*\.?\d+(px|rem|pt)\b|\b[5-9]\d0\b")]
    private static partial Regex Letter();

    [GeneratedRegex(@"\d(px|rem)")]
    private static partial Regex Length();
}
