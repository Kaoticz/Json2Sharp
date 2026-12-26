using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpTests.DartTests;

/// <summary>
/// Contains helpers shared by the Dart tests.
/// </summary>
internal static partial class DartTestUtils
{
    /// <summary>
    /// Converts JSON data to Dart, with normalized line endings.
    /// </summary>
    public static string Parse(string input, Json2SharpDartOptions? options = null, string objectName = "Root")
        => OutputUtils.Parse(input, ToOptions(options), objectName);

    /// <summary>
    /// Converts an object that has the specified keys.
    /// </summary>
    public static string ParseKeys(Json2SharpDartOptions? options, params string[] keys)
        => Parse($"{{{string.Join(',', keys.Select(x => $"{JsonSerializer.Serialize(x)}:1"))}}}", options);

    /// <summary>
    /// Creates parsing options that target Dart.
    /// </summary>
    public static Json2SharpOptions ToOptions(Json2SharpDartOptions? options = null)
        => new() { TargetLanguage = Language.Dart, DartOptions = options ?? new() };

    /// <summary>
    /// Gets the types and names of all fields, in order.
    /// </summary>
    public static IReadOnlyList<(string Type, string Name)> GetFields(string output)
        => [.. FieldRegex().Matches(output).Select(x => (x.Groups[1].Value, x.Groups[2].Value))];

    /// <summary>
    /// Gets the names of the generated classes and the types and names of their fields.
    /// </summary>
    public static string Summarize(string output)
        => OutputUtils.Summarize(output, ClassRegex(), FieldRegex(), " ");

    [GeneratedRegex(@"^class (\S+)[^\n]* \{\n(.*?)^\}", RegexOptions.Singleline | RegexOptions.Multiline)]
    private static partial Regex ClassRegex();

    [GeneratedRegex(@"^  (?:final )?((?!return )\S[^(=;]*?) (\S+);$", RegexOptions.Multiline)]
    private static partial Regex FieldRegex();
}
