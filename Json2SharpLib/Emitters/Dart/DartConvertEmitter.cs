using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.Dart;

/// <summary>
/// Parses JSON data into Dart classes that can be converted from and to the maps used by <c>dart:convert</c>, without any packages.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class DartConvertEmitter(Json2SharpDartOptions options) : DartClassEmitter(options)
{
    /// <summary>
    /// The type of decoded JSON objects.
    /// </summary>
    private const string _mapType = "Map<String, dynamic>";

    /// <inheritdoc />
    protected override void AppendMethods(StringBuilder stringBuilder, InferredObject type, IReadOnlyList<(InferredMember Member, string Identifier)> members)
    {
        stringBuilder.AppendLine();
        stringBuilder.AppendIndentedLine($"factory {type.Name}.fromJson({_mapType} json) {{", IndentationPadding, 1);
        stringBuilder.AppendIndentedLine($"return {type.Name}(", IndentationPadding, 2);

        foreach (var (member, identifier) in members)
            stringBuilder.AppendIndentedLine($"{identifier}: {GetReadCode(member.Type, $"json['{Rules.EscapeString(member.JsonName)}']", 1)},", IndentationPadding, 3);

        stringBuilder.AppendIndentedLine(");", IndentationPadding, 2);
        stringBuilder.AppendIndentedLine("}", IndentationPadding, 1);

        stringBuilder.AppendLine();
        stringBuilder.AppendIndentedLine($"{_mapType} toJson() {{", IndentationPadding, 1);
        stringBuilder.AppendIndentedLine("return {", IndentationPadding, 2);

        foreach (var (member, identifier) in members)
            stringBuilder.AppendIndentedLine($"'{Rules.EscapeString(member.JsonName)}': {GetWriteCode(member.Type, identifier, 1)},", IndentationPadding, 3);

        stringBuilder.AppendIndentedLine("};", IndentationPadding, 2);
        stringBuilder.AppendIndentedLine("}", IndentationPadding, 1);
    }

    /// <summary>
    /// Gets the code that converts a decoded JSON value to the type of a field.
    /// </summary>
    /// <param name="type">The type to convert the value to.</param>
    /// <param name="value">The code that gets the value, whose type is "dynamic".</param>
    /// <param name="depth">The amount of containers the value is in, starting from 1.</param>
    /// <returns>The conversion code. It throws if the value has another type.</returns>
    private string GetReadCode(InferredType type, string value, int depth)
    {
        var mark = (type.IsNullable) ? "?" : string.Empty;

        if (type.Element is not null)
        {
            var containerType = (type.IsDictionary) ? _mapType : "List<dynamic>";
            var (parameters, element, suffix) = GetVariables(type, depth);
            var elementCode = GetReadCode(type.Element, element, depth + 1);

            // The elements of decoded containers already have an unknown type.
            return (elementCode == element)
                ? $"{value} as {containerType}{mark}"
                : $"({value} as {containerType}{mark}){mark}.map({parameters} => {string.Format(suffix, elementCode)}";
        }

        if (type.Object is not null)
            return GetNullCheck(type, value) + $"{type.Object.Name}.fromJson({value} as {_mapType})";

        if (type.Scalar == Rules.UnknownType)
            return value;

        return type.Scalar switch
        {
            "DateTime" => GetNullCheck(type, value) + $"DateTime.parse({value} as String)",
            // Numbers without a fraction are decoded as integers, which cannot be cast.
            "double" => $"({value} as num{mark}){mark}.toDouble()",
            _ => $"{value} as {type.Scalar}{mark}"
        };
    }

    /// <summary>
    /// Gets the code that converts a field to a value that can be encoded as JSON.
    /// </summary>
    /// <param name="type">The type of the value.</param>
    /// <param name="value">The code that gets the value.</param>
    /// <param name="depth">The amount of containers the value is in, starting from 1.</param>
    /// <returns>The conversion code. It is the same as <paramref name="value"/> if no conversion is needed.</returns>
    private static string GetWriteCode(InferredType type, string value, int depth)
    {
        var mark = (type.IsNullable) ? "?" : string.Empty;

        if (type.Element is not null)
        {
            var (parameters, element, suffix) = GetVariables(type, depth);
            var elementCode = GetWriteCode(type.Element, element, depth + 1);

            return (elementCode == element)
                ? value
                : $"{value}{mark}.map({parameters} => {string.Format(suffix, elementCode)}";
        }

        return (type.Object is not null) ? $"{value}{mark}.toJson()"
            : (type.Scalar is "DateTime") ? $"{value}{mark}.toIso8601String()"
            : value;
    }

    /// <summary>
    /// Gets the code that avoids the conversion of null.
    /// </summary>
    /// <param name="type">The type of the value.</param>
    /// <param name="value">The code that gets the value.</param>
    /// <returns>The code to add before the conversion.</returns>
    private static string GetNullCheck(InferredType type, string value)
        => (type.IsNullable) ? $"{value} == null ? null : " : string.Empty;

    /// <summary>
    /// Gets the parts of the function that converts the elements of a container.
    /// </summary>
    /// <param name="type">The type of the container.</param>
    /// <param name="depth">The depth of the container. Each depth has its own variables.</param>
    /// <returns>The parameters, the variable that has the element, and the format of the code that comes after the arrow.</returns>
    private static (string Parameters, string Element, string Format) GetVariables(InferredType type, int depth)
    {
        var number = (depth is 1) ? string.Empty : depth.ToString();

        return (type.IsDictionary)
            ? ($"(key{number}, value{number})", $"value{number}", $"MapEntry(key{number}, {{0}}))")
            : ($"(item{number})", $"item{number}", "{0}).toList()");
    }
}
