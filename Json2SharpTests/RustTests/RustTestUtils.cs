using Json2SharpLib;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.RustTests;

/// <summary>
/// Contains helpers shared by the Rust tests.
/// </summary>
internal static class RustTestUtils
{
    /// <summary>
    /// Converts JSON data to Rust, with normalized line endings.
    /// </summary>
    public static string Parse(string input, Json2SharpRustOptions? options = null, string objectName = "Root")
        => Json2Sharp.Parse(objectName, input, ToOptions(options)).ReplaceLineEndings("\n");

    /// <summary>
    /// Creates parsing options that target Rust.
    /// </summary>
    public static Json2SharpOptions ToOptions(Json2SharpRustOptions? options = null)
        => new() { TargetLanguage = Language.Rust, RustOptions = options ?? new() };

    /// <summary>
    /// Asserts that the output is the expected one, regardless of line endings.
    /// </summary>
    public static void AssertOutput(string expectedOutput, string actualOutput)
        => Assert.Equal(expectedOutput.ReplaceLineEndings("\n"), actualOutput.ReplaceLineEndings("\n"));

    /// <summary>
    /// Gets the type of a field of the root struct that is not renamed.
    /// </summary>
    public static string GetFieldType(string output, string fieldName)
    {
        var prefix = $"    pub {fieldName}: ";
        return output.Split('\n').First(x => x.StartsWith(prefix, StringComparison.Ordinal))[prefix.Length..^1];
    }
}
