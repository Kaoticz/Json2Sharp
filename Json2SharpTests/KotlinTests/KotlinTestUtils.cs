using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.KotlinTests;

/// <summary>
/// Contains helpers shared by the Kotlin tests.
/// </summary>
internal static class KotlinTestUtils
{
    /// <summary>
    /// Converts JSON data to Kotlin, with normalized line endings.
    /// </summary>
    public static string Parse(string input, Json2SharpKotlinOptions? options = null, string objectName = "Root")
        => OutputUtils.Parse(input, new Json2SharpOptions() { TargetLanguage = Language.Kotlin, KotlinOptions = options ?? new() }, objectName);
}
