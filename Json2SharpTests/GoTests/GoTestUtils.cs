using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpTests.GoTests;

/// <summary>
/// Contains helpers shared by the Go tests.
/// </summary>
internal static partial class GoTestUtils
{
    /// <summary>
    /// Converts JSON data to Go, with normalized line endings.
    /// </summary>
    public static string Parse(string input, Json2SharpGoOptions? options = null, string objectName = "Root")
        => OutputUtils.Parse(input, ToOptions(options), objectName);

    /// <summary>
    /// Converts an object that has the specified keys.
    /// </summary>
    public static string ParseKeys(params string[] keys)
        => Parse($"{{{string.Join(',', keys.Select(x => $"{JsonSerializer.Serialize(x)}:1"))}}}");

    /// <summary>
    /// Creates parsing options that target Go.
    /// </summary>
    public static Json2SharpOptions ToOptions(Json2SharpGoOptions? options = null)
        => new() { TargetLanguage = Language.Go, GoOptions = options ?? new() };

    /// <summary>
    /// Gets the names, types and tags of all fields, in order.
    /// </summary>
    public static IReadOnlyList<(string Name, string Type, string Tag)> GetFields(string output)
        => [.. FieldRegex().Matches(output).Select(x => (x.Groups[1].Value, x.Groups[2].Value, x.Groups[3].Value))];

    /// <summary>
    /// Gets the names of the generated structs and the names and types of their fields.
    /// </summary>
    public static string Summarize(string output)
        => OutputUtils.Summarize(output, StructRegex(), SummaryFieldRegex(), ":");

    [GeneratedRegex(@"^type (\S+) struct \{\n(.*?)^\}", RegexOptions.Singleline | RegexOptions.Multiline)]
    private static partial Regex StructRegex();

    [GeneratedRegex(@"^\t([^\s/""]+) +([^\s`]+)(?: +`(.*)`)?$", RegexOptions.Multiline)]
    private static partial Regex FieldRegex();

    [GeneratedRegex(@"^\t([^\s/""]+) +([^\s`]+)", RegexOptions.Multiline)]
    private static partial Regex SummaryFieldRegex();
}
