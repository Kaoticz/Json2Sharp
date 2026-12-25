using System.Diagnostics;

namespace Json2SharpTests.CliTests;

/// <summary>
/// Tests the behavior of the CLI that depends on the standard streams and on the exit code of the process.
/// </summary>
public sealed class CliProcessTests : IDisposable
{
    /// <summary>
    /// A file name that is too long for all file systems. It has 300 characters.
    /// </summary>
    private const string _longName = _longNamePart + _longNamePart + _longNamePart + _longNamePart + _longNamePart + _longNamePart;
    private const string _longNamePart = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";

    /// <summary>
    /// How long the CLI is allowed to run. It is only reached if the CLI hangs.
    /// </summary>
    private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(30);

    private readonly string _directory = Directory.CreateTempSubdirectory("json2sharp-tests-").FullName;

    /// <inheritdoc />
    public void Dispose()
        => Directory.Delete(_directory, true);

    [Theory]
    [InlineData("[1,2]")]
    [InlineData("{bad")]
    internal async Task FailedConversionTestAsync(string json)
    {
        var (exitCode, stdout, stderr) = await RunAsync(string.Empty, "-j", json);

        Assert.Equal(1, exitCode);
        Assert.Empty(stdout);
        Assert.NotEmpty(stderr);
    }

    [Fact]
    internal async Task FailedConversionKeepsOutputFileTestAsync()
    {
        var existingFile = Path.Combine(_directory, "Existing.cs");
        await File.WriteAllTextAsync(existingFile, "original", TestContext.Current.CancellationToken);

        var (exitCode, stdout, stderr) = await RunAsync(string.Empty, "-j", "[1,2]", "-o", existingFile);

        Assert.Equal(1, exitCode);
        Assert.Empty(stdout);
        Assert.NotEmpty(stderr);
        Assert.Equal("original", await File.ReadAllTextAsync(existingFile, TestContext.Current.CancellationToken));
    }

    [Fact]
    internal async Task FailedConversionDoesNotCreateOutputTestAsync()
    {
        var (exitCode, _, stderr) = await RunAsync(string.Empty, "-j", "{bad", "-o", Path.Combine(_directory, "folder", "Missing"));

        Assert.Equal(1, exitCode);
        Assert.NotEmpty(stderr);
        Assert.Empty(Directory.EnumerateFileSystemEntries(_directory));
    }

    [Fact]
    internal async Task SuccessfulConversionTestAsync()
    {
        var outputFile = Path.Combine(_directory, "folder", "Thing");
        var (exitCode, stdout, stderr) = await RunAsync(string.Empty, "-j", """{"a":1}""", "-o", outputFile);

        Assert.Equal(0, exitCode);
        Assert.Empty(stdout);
        Assert.Empty(stderr);
        Assert.Contains("record Thing(", await File.ReadAllTextAsync(outputFile + ".cs", TestContext.Current.CancellationToken));
    }

    [Fact]
    internal async Task EmptyObjectTestAsync()
    {
        var (exitCode, stdout, stderr) = await RunAsync(string.Empty, "-j", "{}");

        Assert.Equal(0, exitCode);
        Assert.Empty(stdout.Trim());
        Assert.Empty(stderr);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("""{"piped":1}""")]
    internal async Task InputPriorityTestAsync(string? pipedData)
    {
        var inputFile = await CreateInputFileAsync("""{"file":1}""");

        // If there is no piped data, stdin is left open.
        var both = await RunAsync(pipedData, "-j", """{"json":1}""", "-i", inputFile);
        var fileOnly = await RunAsync(pipedData, "-i", inputFile);
        var blankJson = await RunAsync(pipedData, "-j", " ", "-i", inputFile);

        Assert.Equal((0, string.Empty), (both.ExitCode, both.Stderr));
        Assert.Contains("int Json", both.Stdout);
        Assert.Equal((0, string.Empty), (fileOnly.ExitCode, fileOnly.Stderr));
        Assert.Contains("int File", fileOnly.Stdout);
        Assert.Equal(fileOnly, blankJson);
    }

    [Fact]
    internal async Task BlankFileTestAsync()
    {
        var (exitCode, _, stderr) = await RunAsync(null, "-i", await CreateInputFileAsync(" "));

        Assert.Equal(1, exitCode);
        Assert.Contains("no valid input was provided", stderr);
    }

    [Fact]
    internal async Task PipedDataTestAsync()
    {
        var piped = await RunAsync("""{"piped":1}""");
        var blankJson = await RunAsync("""{"piped":1}""", "-j", " ");
        var blankPipe = await RunAsync(string.Empty);

        Assert.Equal(0, piped.ExitCode);
        Assert.Contains("int Piped", piped.Stdout);
        Assert.Equal(piped, blankJson);
        Assert.Equal(1, blankPipe.ExitCode);
        Assert.Contains("no valid input was provided", blankPipe.Stderr);
    }

    [Theory]
    [InlineData("Missing.json", "Error: the input file \"{0}\" does not exist.")]
    [InlineData("missing/File.json", "Error: the input file \"{0}\" does not exist.")]
    [InlineData("folder", "Error: the input path \"{0}\" is a folder.")]
    [InlineData(_longName, "Error: could not read the input file \"{0}\".")]
    internal async Task UnreadableInputTestAsync(string path, string expectedMessage)
    {
        Directory.CreateDirectory(Path.Combine(_directory, "folder"));

        // The message should have the path as it was typed.
        var inputPath = Path.Combine(_directory, "folder", "..", path);

        AssertError(1, string.Format(expectedMessage, inputPath), await RunAsync(null, "-i", inputPath));
    }

    [Fact]
    internal async Task UnreadableInputIsIgnoredTestAsync()
    {
        var (exitCode, stdout, stderr) = await RunAsync(null, "-j", """{"json":1}""", "-i", Path.Combine(_directory, "Missing.json"));

        Assert.Equal((0, string.Empty), (exitCode, stderr));
        Assert.Contains("int Json", stdout);
    }

    [Theory]
    [InlineData("Bogus", "Error: unknown option \"Bogus\".")]
    [InlineData("pydantic", "Error: the option \"pydantic\" is not valid for C#. It is only valid for: Python.")]
    [InlineData("class struct", "Error: conflicting options for \"Structure\": \"class\", \"struct\".")]
    [InlineData("ind:-1", "Error: invalid indentation \"ind:-1\".")]
    [InlineData("rust derive:Copy", "Error: unknown Rust trait \"Copy\".")]
    [InlineData("struct sealed", "Error: \"sealed\" has no effect with \"struct\"")]
    internal async Task InvalidConfigTestAsync(string config, string expectedMessage)
    {
        // The input is not valid, but the options must be checked first.
        var (exitCode, stdout, stderr) = await RunAsync(null, "-j", "{bad", "-c", config, "-o", Path.Combine(_directory, "folder", "Thing"));

        Assert.Equal(3, exitCode);
        Assert.Empty(stdout);
        Assert.StartsWith(expectedMessage, stderr);
        Assert.DoesNotContain("--help", stderr);
        Assert.Empty(Directory.EnumerateFileSystemEntries(_directory));
    }

    [Fact]
    internal async Task ConfigSpacingAndCasingTestAsync()
    {
        var expected = await RunAsync(null, "-j", """{"a":1}""", "-c", "csharp class internal ntj set");
        var actual = await RunAsync(null, "-j", """{"a":1}""", "-c", "  SET  ntj Class   internal CSharp ");

        Assert.Equal((0, string.Empty), (expected.ExitCode, expected.Stderr));
        Assert.Contains("internal sealed class Root", expected.Stdout);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Folder.cs", "Error: the output path \"{0}\" is a folder.")]
    [InlineData("Folder", "Error: the output path \"{0}\" is a folder.")]
    [InlineData("File.cs/Thing.cs", "Error: could not write to the output path \"{0}\".")]
    [InlineData("File.cs/nested/Thing", "Error: could not write to the output path \"{0}\".")]
    [InlineData(_longName, "Error: could not write to the output path \"{0}\".")]
    internal async Task UnwritableOutputTestAsync(string path, string expectedMessage)
    {
        var existingFile = Path.Combine(_directory, "File.cs");
        var outputPath = Path.Combine(_directory, "Folder.cs", "..", path);

        Directory.CreateDirectory(Path.Combine(_directory, "Folder.cs"));
        await File.WriteAllTextAsync(existingFile, "original", TestContext.Current.CancellationToken);

        AssertError(2, string.Format(expectedMessage, outputPath), await RunAsync(string.Empty, "-j", """{"a":1}""", "-o", outputPath));
        Assert.Equal("original", await File.ReadAllTextAsync(existingFile, TestContext.Current.CancellationToken));
    }

    [Fact]
    internal async Task ReadOnlyOutputTestAsync()
    {
        Assert.SkipWhen(Environment.IsPrivilegedProcess, "Privileged users can ignore permissions.");

        var existingFile = Path.Combine(_directory, "Existing.cs");
        await File.WriteAllTextAsync(existingFile, "original", TestContext.Current.CancellationToken);
        File.SetAttributes(existingFile, FileAttributes.ReadOnly);

        try
        {
            AssertError(2, $"Error: no permission to write to the output path \"{existingFile}\".", await RunAsync(string.Empty, "-j", """{"a":1}""", "-o", existingFile));
            Assert.Equal("original", await File.ReadAllTextAsync(existingFile, TestContext.Current.CancellationToken));
        }
        finally
        {
            // Windows cannot delete read-only files.
            File.SetAttributes(existingFile, FileAttributes.Normal);
        }
    }

    [Fact]
    internal async Task UnixPermissionTestAsync()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Windows does not have Unix file modes.");
        Assert.SkipWhen(Environment.IsPrivilegedProcess, "Privileged users can ignore permissions.");

        // The analyzer does not recognize the assertion above.
        if (OperatingSystem.IsWindows())
            return;

        var inputFile = await CreateInputFileAsync("""{"file":1}""");
        var lockedFolder = Directory.CreateDirectory(Path.Combine(_directory, "locked"), UnixFileMode.UserRead | UnixFileMode.UserExecute).FullName;
        var newFolderFile = Path.Combine(lockedFolder, "folder", "Thing");

        File.SetUnixFileMode(inputFile, UnixFileMode.None);

        AssertError(1, $"Error: no permission to read the input file \"{inputFile}\".", await RunAsync(null, "-i", inputFile));
        AssertError(2, $"Error: no permission to write to the output path \"{newFolderFile}\".", await RunAsync(string.Empty, "-j", """{"a":1}""", "-o", newFolderFile));
        AssertError(2, "No permission to write to output directory.", await RunAsync(string.Empty, "-j", """{"a":1}""", "-o", Path.Combine(lockedFolder, "Thing")));
    }

    /// <summary>
    /// Checks if the CLI only printed the specified error message.
    /// </summary>
    private static void AssertError(int expectedExitCode, string expectedMessage, (int ExitCode, string Stdout, string Stderr) result)
        => Assert.Equal((expectedExitCode, string.Empty, expectedMessage + Environment.NewLine), result);

    /// <summary>
    /// Creates a file with the specified content.
    /// </summary>
    private async Task<string> CreateInputFileAsync(string content)
    {
        var path = Path.Combine(_directory, "input.json");
        await File.WriteAllTextAsync(path, content, TestContext.Current.CancellationToken);

        return path;
    }

    /// <summary>
    /// Runs the CLI and waits for it to exit.
    /// </summary>
    /// <param name="stdin">The data to be piped or <see langword="null"/> to leave stdin open without writing to it.</param>
    /// <param name="arguments">The arguments of the CLI.</param>
    private static async Task<(int ExitCode, string Stdout, string Stderr)> RunAsync(string? stdin, params string[] arguments)
    {
        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        using var process = new Process()
        {
            // The tests may not have been started by the "dotnet" executable, but it sets this variable for its child processes.
            StartInfo = new(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet", [Path.Combine(AppContext.BaseDirectory, "json2sharp.dll"), .. arguments])
            {
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            }
        };

        timeoutSource.CancelAfter(_timeout);
        process.Start();

        try
        {
            if (stdin is not null)
            {
                await process.StandardInput.WriteAsync(stdin);
                process.StandardInput.Close();
            }

            var stdout = process.StandardOutput.ReadToEndAsync(timeoutSource.Token);
            var stderr = process.StandardError.ReadToEndAsync(timeoutSource.Token);

            await process.WaitForExitAsync(timeoutSource.Token);

            return (process.ExitCode, await stdout, await stderr);
        }
        finally
        {
            if (!process.HasExited)
                process.Kill(true);
        }
    }
}
