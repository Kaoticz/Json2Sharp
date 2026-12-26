using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using System.Text.Json;

namespace Json2SharpTests.TypeScriptTests;

/// <summary>
/// Contains helpers shared by the TypeScript tests.
/// </summary>
internal static class TypeScriptTestUtils
{
    /// <summary>
    /// Converts JSON data to TypeScript, with normalized line endings.
    /// </summary>
    public static string Parse(string input, Json2SharpTypeScriptOptions? options = null, string objectName = "Root")
        => OutputUtils.Parse(input, new Json2SharpOptions() { TargetLanguage = Language.TypeScript, TypeScriptOptions = options ?? new() }, objectName);

    /// <summary>
    /// Converts an object that has the specified keys, whose values are booleans.
    /// </summary>
    public static string ParseKeys(IEnumerable<string> keys, Json2SharpTypeScriptOptions? options = null)
        => Parse($"{{{string.Join(',', keys.Select(x => $"{JsonSerializer.Serialize(x)}:true"))}}}", options);

    /// <summary>
    /// Gets the lines that declare the members of the root type, without indentation and the last character.
    /// </summary>
    public static IReadOnlyList<string> GetRootMembers(string output)
    {
        return
        [
            .. output.Split('\n')
                .SkipWhile(x => !x.Contains(" Root ", StringComparison.Ordinal))
                .Skip(1)
                .TakeWhile(x => x.StartsWith(' '))
                .Select(x => x.Trim()[..^1])
        ];
    }
}
