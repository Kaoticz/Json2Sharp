using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.PythonTests;

/// <summary>
/// Contains helpers shared by the Python tests.
/// </summary>
internal static class PythonTestUtils
{
    /// <summary>
    /// Converts JSON data to Python, with normalized line endings.
    /// </summary>
    public static string Parse(string input, Json2SharpPythonOptions? options = null, string objectName = "Root")
        => OutputUtils.Parse(input, new Json2SharpOptions() { TargetLanguage = Language.Python, PythonOptions = options ?? new() }, objectName);
}
