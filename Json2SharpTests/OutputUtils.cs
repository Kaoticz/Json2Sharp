using Json2SharpLib;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using System.Text.RegularExpressions;

namespace Json2SharpTests;

/// <summary>
/// Contains helpers shared by the tests of all languages.
/// </summary>
internal static class OutputUtils
{
    /// <summary>
    /// The indentation options to test and the text that should come before members.
    /// </summary>
    public static TheoryData<IndentationCharacterType, int, string> Indentations => new()
    {
        { IndentationCharacterType.Space, 2, "  " },
        { IndentationCharacterType.Space, 0, "" },
        { IndentationCharacterType.Tab, 1, "\t" }
    };

    /// <summary>
    /// Converts JSON data to code, with normalized line endings.
    /// </summary>
    public static string Parse(string input, Json2SharpOptions options, string objectName = "Root")
        => Json2Sharp.Parse(objectName, input, options).ReplaceLineEndings("\n");

    /// <summary>
    /// Asserts that the output is the expected one, regardless of line endings.
    /// </summary>
    public static void AssertOutput(string expectedOutput, string actualOutput)
        => Assert.Equal(expectedOutput.ReplaceLineEndings("\n"), actualOutput.ReplaceLineEndings("\n"));

    /// <summary>
    /// Gets the names and members of the generated types.
    /// </summary>
    /// <param name="output">The generated code.</param>
    /// <param name="typeRegex">Matches a type, with its name in the first group and its members in the second.</param>
    /// <param name="memberRegex">Matches a member, with its parts in groups.</param>
    /// <param name="separator">The text between the parts of a member.</param>
    public static string Summarize(string output, Regex typeRegex, Regex memberRegex, string separator)
    {
        return string.Join(
            ' ',
            typeRegex.Matches(output).Select(x => $"{x.Groups[1].Value}{{{string.Join(',', memberRegex.Matches(x.Groups[2].Value).Select(SummarizeMember))}}}")
        );

        string SummarizeMember(Match match)
            => string.Join(separator, match.Groups.Values.Skip(1).Select(x => x.Value));
    }
}
