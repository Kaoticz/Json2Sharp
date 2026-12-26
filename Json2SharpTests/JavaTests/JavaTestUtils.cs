using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.JavaTests;

/// <summary>
/// Contains helpers shared by the Java tests.
/// </summary>
internal static class JavaTestUtils
{
    /// <summary>
    /// Converts JSON data to Java, with normalized line endings.
    /// </summary>
    public static string Parse(string input, Json2SharpJavaOptions? options = null, string objectName = "Root")
        => OutputUtils.Parse(input, new Json2SharpOptions() { TargetLanguage = Language.Java, JavaOptions = options ?? new() }, objectName);
}
