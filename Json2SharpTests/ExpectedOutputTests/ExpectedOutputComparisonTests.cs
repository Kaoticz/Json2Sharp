using Xunit.Sdk;

namespace Json2SharpTests.ExpectedOutputTests;

/// <summary>
/// Tests how generated code is compared with the expected outputs.
/// </summary>
public sealed class ExpectedOutputComparisonTests : IDisposable
{
    private readonly string _path = Path.GetTempFileName();

    /// <inheritdoc />
    public void Dispose()
        => File.Delete(_path);

    [Theory]
    [InlineData("a\nb", "a\nb")]
    [InlineData("a\nb\n", "a\nb")]
    [InlineData("a\r\nb\r\n", "a\nb")]
    [InlineData("a\nb", "a\r\nb\r\n")]
    internal void MatchTest(string expectedOutput, string actualOutput)
        => Assert.Null(Verify(expectedOutput, actualOutput));

    [Theory]
    [InlineData("a\nb", "a\nc", "line 2", "\"b\"", "\"c\"")]
    [InlineData("a\nb", "a", "line 2", "\"b\"", "end of the text")]
    [InlineData("a\n\n", "a\n", "line 2", "\"\"", "end of the text")]
    [InlineData("a", "a ", "line 1", "\"a\"", "\"a \"")]
    [InlineData("    a", "\ta", "line 1", "\"    a\"", "\"\\ta\"")]
    internal void MismatchTest(string expectedOutput, string actualOutput, params string[] expectedDetails)
    {
        var exception = Assert.IsType<FailException>(Verify(expectedOutput, actualOutput));

        Assert.All(expectedDetails, x => Assert.Contains(x, exception.Message));
        Assert.Contains(_path, exception.Message);
        Assert.Contains(TestEnvironment.UpdateExpectedVariable, exception.Message);
    }

    [Fact]
    internal void MissingFileTest()
    {
        File.Delete(_path);
        Assert.Contains("does not exist", Assert.IsType<FailException>(Verify(null, "a")).Message);
    }

    [Fact]
    internal void UpdateTest()
    {
        var exception = Assert.IsType<SkipException>(Verify("old", "a\r\nb", true));

        Assert.Contains("was rewritten, not compared", exception.Message);
        Assert.Equal("a\nb\n", File.ReadAllText(_path));
    }

    [Fact]
    internal void ContinuousIntegrationUpdateTest()
    {
        Assert.IsType<FailException>(Verify("old", "new", true, true));
        Assert.Equal("old", File.ReadAllText(_path));
    }

    /// <summary>
    /// Compares code with a temporary file. "Record.Exception()" cannot be used because it does not catch the exception that skips tests.
    /// </summary>
    private Exception? Verify(string? expectedOutput, string actualOutput, bool isUpdating = false, bool isContinuousIntegration = false)
    {
        if (expectedOutput is not null)
            File.WriteAllText(_path, expectedOutput);

        try
        {
            ExpectedOutput.Verify(_path, actualOutput, isUpdating, isContinuousIntegration);
            return null;
        }
        catch (Exception exception)
        {
            return exception;
        }
    }
}
