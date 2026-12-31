using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using CretNet.Platform.Blazor.Ui.Components;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Gallery;

/// <summary>An option of a control as the code declares it.</summary>
public sealed record GalleryOption(string Name, string Type, string Default, string Explanation, bool Required);

/// <summary>Reads the options of a control from the library itself, so the list is always complete and current.</summary>
public static partial class GalleryOptions
{
    private static readonly Dictionary<string, string> Explanations = ReadExplanations();

    /// <summary>The options that every input has, listed once.</summary>
    public static IReadOnlyList<GalleryOption> OfEveryInput { get; } = Of(typeof(CnInputBase<>), typeof(CnTextField));

    public static bool IsInput(Type control) => InputBaseOf(control) is not null;

    /// <summary>The control's own options, without those that every input has.</summary>
    public static IReadOnlyList<GalleryOption> Of(Type control) => Of(control, control);

    private static IReadOnlyList<GalleryOption> Of(Type declaring, Type control)
    {
        var closed = Close(control);
        var instance = TryCreate(closed);
        return [.. closed.GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.IsDefined(typeof(ParameterAttribute)))
            // What a control has from Blazor itself is explained there.
            .Where(property => property.DeclaringType!.Assembly == typeof(CnButton).Assembly)
            .Where(property => DefinitionOf(property.DeclaringType!) == typeof(CnInputBase<>) == (declaring == typeof(CnInputBase<>)))
            .OrderByDescending(property => property.IsDefined(typeof(EditorRequiredAttribute)))
            .ThenBy(property => property.MetadataToken)
            .Select(property => new GalleryOption(
                property.Name,
                NameOf(property, control),
                DefaultOf(property, instance),
                Explanations.GetValueOrDefault($"{DefinitionOf(property.DeclaringType!).FullName}.{property.Name}", string.Empty),
                property.IsDefined(typeof(EditorRequiredAttribute))))];
    }

    private static Type DefinitionOf(Type type) => type.IsGenericType ? type.GetGenericTypeDefinition() : type;

    private static Type? InputBaseOf(Type? type)
    {
        while (type is not null && DefinitionOf(type) != typeof(CnInputBase<>))
        {
            type = type.BaseType;
        }

        return type;
    }

    /// <summary>A generic control is read with a value type that satisfies its constraints.</summary>
    private static Type Close(Type control) => control.IsGenericTypeDefinition
        ? control.MakeGenericType([.. control.GetGenericArguments().Select(_ => typeof(DayOfWeek))])
        : control;

    private static object? TryCreate(Type control)
    {
        try
        {
            return Activator.CreateInstance(control);
        }
        catch (Exception exception) when (exception is TargetInvocationException or MissingMethodException)
        {
            return null;
        }
    }

    private static string DefaultOf(PropertyInfo property, object? instance)
    {
        if (instance is null || property.IsDefined(typeof(EditorRequiredAttribute)))
        {
            return string.Empty;
        }

        return property.GetValue(instance) switch
        {
            null or MulticastDelegate or DayOfWeek => string.Empty,
            string text => text,
            bool flag => flag ? "true" : "false",
            Enum or int or decimal or double => Convert.ToString(property.GetValue(instance), CultureInfo.InvariantCulture)!,
            TimeSpan time => time.ToString("c", CultureInfo.InvariantCulture),
            _ => string.Empty,
        };
    }

    private static string NameOf(PropertyInfo property, Type control)
    {
        var parameter = control.IsGenericTypeDefinition ? control.GetGenericArguments()[0].Name : nameof(DayOfWeek);
        var type = property.PropertyType;
        var nullable = Nullable.GetUnderlyingType(type) is not null
            || (!type.IsValueType && new NullabilityInfoContext().Create(property).WriteState == NullabilityState.Nullable);
        type = Nullable.GetUnderlyingType(type) ?? type;
        var name = type is { IsEnum: true } && type != typeof(DayOfWeek)
            ? string.Join(" · ", Enum.GetNames(type).Take(12)) + (Enum.GetNames(type).Length > 12 ? " · …" : string.Empty)
            : NameOf(type);
        return name.Replace(nameof(DayOfWeek), parameter, StringComparison.Ordinal) + (nullable && !type.IsEnum ? "?" : string.Empty);
    }

    private static string NameOf(Type type)
    {
        if (Nullable.GetUnderlyingType(type) is { } value)
        {
            return NameOf(value) + "?";
        }

        if (type.IsGenericType)
        {
            return $"{type.Name.Split('`')[0]}<{string.Join(", ", type.GetGenericArguments().Select(NameOf))}>";
        }

        return type.Name switch
        {
            nameof(String) => "string",
            nameof(Boolean) => "bool",
            nameof(Int32) => "int",
            nameof(Decimal) => "decimal",
            nameof(Double) => "double",
            nameof(Object) => "object",
            _ => type.IsArray ? NameOf(type.GetElementType()!) + "[]" : type.Name,
        };
    }

    private static Dictionary<string, string> ReadExplanations()
    {
        using var options = typeof(GalleryOptions).Assembly.GetManifestResourceStream("options.xml")!;
        return XDocument.Load(options).Descendants("member")
            .Where(member => member.Attribute("name")!.Value.StartsWith("P:", StringComparison.Ordinal) && member.Element("summary") is not null)
            .ToDictionary(member => member.Attribute("name")!.Value[2..], member => TextOf(member.Element("summary")!));
    }

    private static string TextOf(XElement summary)
    {
        foreach (var reference in summary.Descendants().Where(element => element.IsEmpty).ToList())
        {
            var target = (reference.Attribute("cref") ?? reference.Attribute("name") ?? reference.Attribute("langword"))?.Value ?? string.Empty;
            reference.ReplaceWith(target.Split('.')[^1].Split('`', '(')[0].Split(':')[^1]);
        }

        return WhiteSpace().Replace(summary.Value, " ").Trim();
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhiteSpace();
}
