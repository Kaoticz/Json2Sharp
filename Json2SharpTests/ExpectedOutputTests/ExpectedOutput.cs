namespace Json2SharpTests.ExpectedOutputTests;

/// <summary>
/// Compares generated code with the source files that contain the expected outputs.
/// </summary>
internal static class ExpectedOutput
{
    /// <summary>
    /// Asserts that generated code is equal to the contents of a file, or rewrites the file if that was requested.
    /// </summary>
    /// <param name="path">The path to the file.</param>
    /// <param name="actualOutput">The generated code.</param>
    /// <param name="isUpdating">Whether the file should be rewritten.</param>
    /// <param name="isContinuousIntegration">Whether the tests are running in a continuous integration service.</param>
    public static void Verify(string path, string actualOutput, bool isUpdating, bool isContinuousIntegration)
    {
        if (isUpdating)
            Update(path, actualOutput, isContinuousIntegration);

        const string help = $"If this is intentional, run the tests with {TestEnvironment.UpdateExpectedVariable} set to 1 and review the changes.";

        if (!File.Exists(path))
            Assert.Fail($"The expected output \"{path}\" does not exist. {help}");

        var expectedLines = Normalize(File.ReadAllText(path)).Split('\n');
        var actualLines = Normalize(actualOutput).Split('\n');

        for (var index = 0; index < Math.Max(expectedLines.Length, actualLines.Length); index++)
        {
            var expectedLine = expectedLines.ElementAtOrDefault(index);
            var actualLine = actualLines.ElementAtOrDefault(index);

            if (expectedLine != actualLine)
            {
                Assert.Fail(
                    $"""
                    The output is different from "{path}", starting at line {index + 1}.
                    Expected: {Quote(expectedLine)}
                    Actual:   {Quote(actualLine)}
                    {help}
                    """
                );
            }
        }
    }

    /// <summary>
    /// Rewrites a file. The current test is skipped because nothing was compared.
    /// </summary>
    /// <param name="path">The path to the file.</param>
    /// <param name="actualOutput">The generated code.</param>
    /// <param name="isContinuousIntegration">Whether the tests are running in a continuous integration service.</param>
    private static void Update(string path, string actualOutput, bool isContinuousIntegration)
    {
        if (isContinuousIntegration)
            Assert.Fail($"The expected outputs cannot be updated in continuous integration. Remove {TestEnvironment.UpdateExpectedVariable}.");

        File.WriteAllText(path, Normalize(actualOutput) + '\n');
        Assert.Skip($"\"{path}\" was rewritten, not compared, because {TestEnvironment.UpdateExpectedVariable} is enabled.");
    }

    /// <summary>
    /// Removes the differences that do not matter: the style of the line breaks and a single line break at the end.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The normalized text.</returns>
    private static string Normalize(string text)
    {
        text = text.ReplaceLineEndings("\n");
        return (text.EndsWith('\n')) ? text[..^1] : text;
    }

    /// <summary>
    /// Makes the whitespace of a line visible.
    /// </summary>
    /// <param name="line">The line or <see langword="null"/> if the text has fewer lines.</param>
    /// <returns>The line within quotation marks.</returns>
    private static string Quote(string? line)
        => (line is null) ? "end of the text" : $"\"{line.Replace("\t", "\\t")}\"";
}
