using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.CSharpTests;

/// <summary>
/// Contains helpers shared by the C# tests.
/// </summary>
internal static class CSharpTestUtils
{
    /// <summary>
    /// Converts JSON data to C#, with normalized line endings.
    /// </summary>
    public static string Parse(string input, Json2SharpCSharpOptions? options = null, string objectName = "Root")
        => OutputUtils.Parse(input, new Json2SharpOptions() { TargetLanguage = Language.CSharp, CSharpOptions = options ?? new() }, objectName);
}
