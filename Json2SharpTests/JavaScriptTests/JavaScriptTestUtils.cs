using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using System.Text.Json;

namespace Json2SharpTests.JavaScriptTests;

/// <summary>
/// Contains helpers shared by the JavaScript tests.
/// </summary>
internal static class JavaScriptTestUtils
{
    /// <summary>
    /// The text that every line of a JSDoc comment starts with, except for the first and the last ones.
    /// </summary>
    private const string _linePrefix = " * ";

    /// <summary>
    /// Converts JSON data to JavaScript, with normalized line endings.
    /// </summary>
    public static string Parse(string input, Json2SharpJavaScriptOptions? options = null, string objectName = "Root")
        => OutputUtils.Parse(input, new Json2SharpOptions() { TargetLanguage = Language.JavaScript, JavaScriptOptions = options ?? new() }, objectName);

    /// <summary>
    /// Converts an object that has the specified keys, whose values are booleans.
    /// </summary>
    public static string ParseKeys(IEnumerable<string> keys, Json2SharpJavaScriptOptions? options = null)
        => Parse($"{{{string.Join(',', keys.Select(x => $"{JsonSerializer.Serialize(x)}:true"))}}}", options);

    /// <summary>
    /// Gets the lines that declare the members of a JSDoc type definition, without indentation.
    /// </summary>
    public static IReadOnlyList<string> GetDocMembers(string output, string typeName = "Root")
    {
        var lines = output.Split("\n\n")
            .Select(x => x.Split('\n'))
            .Single(x => x.Any(y => y == $" * @typedef {{Object}} {typeName}" || y == $" * }}}} {typeName}"));

        return
        [
            .. lines.Where(x => x.StartsWith(_linePrefix, StringComparison.Ordinal))
                .Select(x => x[_linePrefix.Length..].Trim())
                .Where(x => !x.StartsWith("@typedef ", StringComparison.Ordinal) && x != $"}}}} {typeName}")
        ];
    }
}
