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

    [Theory]
    [InlineData("{}")]
    [InlineData("[{}]")]
    [InlineData("[{},{}]")]
    internal async Task EmptyRootTestAsync(string json)
    {
        const string expectedMessage = "Input has no properties, so there is nothing to infer a type from.";

        var existingFile = Path.Combine(_directory, "Existing.cs");
        await File.WriteAllTextAsync(existingFile, "original", TestContext.Current.CancellationToken);

        AssertError(1, expectedMessage, await RunAsync(string.Empty, "-j", json));
        AssertError(1, expectedMessage, await RunAsync(string.Empty, "-j", json, "-o", existingFile));
        AssertError(1, expectedMessage, await RunAsync(string.Empty, "-j", json, "-o", Path.Combine(_directory, "folder", "New")));

        Assert.Equal("original", await File.ReadAllTextAsync(existingFile, TestContext.Current.CancellationToken));
        Assert.Equal([existingFile], Directory.EnumerateFileSystemEntries(_directory));
    }

    [Theory]
    [InlineData("foo bar", "cs", "C#")]
    [InlineData("class", "java", "Java")]
    [InlineData("1st", "kt", "Kotlin")]
    [InlineData("my-file", "py", "Python")]
    [InlineData("String", "rs", "Rust")]
    [InlineData("Record", "ts", "TypeScript")]
    [InlineData("String", "js", "JavaScript")]
    [InlineData("Record", "js zod", "JavaScript")]
    [InlineData("string", "go", "Go")]
    [InlineData("String", "go unexported", "Go")]
    [InlineData("JsonKey", "dart", "Dart")]
    [InlineData("_a", "dart", "Dart")]
    [InlineData("item", "dart convert", "Dart")]
    [InlineData("when", "dart freezed", "Dart")]
    [InlineData("Class", "dart dartmappable", "Dart")]
    internal async Task InvalidNameTestAsync(string name, string config, string languageName)
    {
        // The input is not valid, but the name must be checked first.
        AssertError(
            3,
            $"Error: \"{name}\" is not a valid type name in {languageName}. It must be an identifier that is neither a keyword nor used by the generated code.",
            await RunAsync(null, "-j", "{bad", "-c", config, "-n", name)
        );
    }

    [Fact]
    internal async Task InvalidNameIsReportedWithOtherProblemsTestAsync()
    {
        var (exitCode, stdout, stderr) = await RunAsync(null, "-j", "{}", "-n", "foo bar", "-o", Path.Combine(_directory, "Thing.py"), "-c", "java ind:x");
        var conflict = await RunAsync(null, "-j", "{}", "-n", "foo bar", "-c", "java py");

        Assert.Equal((3, string.Empty), (exitCode, stdout));
        Assert.Collection(
            stderr.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries),
            x => Assert.Contains("\".py\"", x),
            x => Assert.Contains("\"foo bar\"", x),
            x => Assert.Contains("\"ind:x\"", x)
        );

        // There is no way to know which names are valid if the language is not known.
        Assert.Equal((3, string.Empty), (conflict.ExitCode, conflict.Stdout));
        Assert.DoesNotContain("foo bar", conflict.Stderr);
    }

    [Theory]
    [InlineData("rs", "Box")]
    [InlineData("rs miniserde", "Box")]
    [InlineData("rs noann", "RootBox")]
    internal async Task RustFrameworkNameTestAsync(string config, string expectedName)
    {
        var inputFile = Path.Combine(_directory, "box.json");
        await File.WriteAllTextAsync(inputFile, """{"a":null}""", TestContext.Current.CancellationToken);

        var (exitCode, stdout, stderr) = await RunAsync(null, "-i", inputFile, "-c", config);

        Assert.Equal((0, string.Empty), (exitCode, stderr));
        Assert.Contains($"pub struct {expectedName} {{", stdout);
    }

    [Theory]
    // The name of the file is used exactly as it was typed, except for its extension
    [InlineData("my-file", null, "my-file.dart", "part 'my-file.g.dart';", "class MyFile {")]
    [InlineData("My.Model.dart", null, "My.Model.dart", "part 'My.Model.g.dart';", "class MyModel {")]
    [InlineData("person.dart", "Human", "person.dart", "part 'person.g.dart';", "class Human {")]
    [InlineData("thing.DART", null, "thing.DART.dart", "part 'thing.DART.g.dart';", "class Thing {")]
    [InlineData("it's $5.dart", null, "it's $5.dart", "part 'it\\'s \\$5.g.dart';", "class ItS5 {")]
    internal async Task DartOutputNameTestAsync(string fileName, string? name, string expectedFileName, string expectedPart, string expectedClass)
    {
        string[] nameArguments = (name is null) ? [] : ["-n", name];
        var (exitCode, _, stderr) = await RunAsync(null, ["-j", """{"a":1}""", "-c", "dart", "-o", Path.Combine(_directory, "folder", fileName), .. nameArguments]);
        var output = await File.ReadAllTextAsync(Path.Combine(_directory, "folder", expectedFileName), TestContext.Current.CancellationToken);

        Assert.Equal((0, string.Empty), (exitCode, stderr));
        Assert.Contains(expectedPart, output);
        Assert.Contains(expectedClass, output);
    }

    [Fact]
    internal async Task DartInputTestAsync()
    {
        var inputFile = Path.Combine(_directory, "my-input.json");
        await File.WriteAllTextAsync(inputFile, """{"a":1}""", TestContext.Current.CancellationToken);

        // Without an output file, the name comes from the root type, never from the input file.
        Assert.Contains("part 'root.g.dart';", (await RunAsync("""{"a":1}""", "-c", "dart")).Stdout);
        Assert.Contains("part 'root.g.dart';", (await RunAsync(null, "-j", """{"a":1}""", "-c", "dart")).Stdout);
        Assert.Contains("part 'my_input.g.dart';", (await RunAsync(null, "-i", inputFile, "-c", "dart")).Stdout);
        Assert.Contains("part 'some_name.g.dart';", (await RunAsync(null, "-i", inputFile, "-c", "dart", "-n", "SomeName")).Stdout);
    }

    [Fact]
    internal async Task NameSourceTestAsync()
    {
        var inputFile = Path.Combine(_directory, "my-input.json");
        var outputFile = Path.Combine(_directory, "my-output.cs");
        await File.WriteAllTextAsync(inputFile, """{"a":1}""", TestContext.Current.CancellationToken);

        Assert.Contains("record Root(", (await RunAsync("""{"a":1}""")).Stdout);
        Assert.Contains("record MyInput(", (await RunAsync(null, "-i", inputFile)).Stdout);
        Assert.Contains("record my_type(", (await RunAsync(null, "-i", inputFile, "-n", "my_type")).Stdout);

        Assert.Equal(0, (await RunAsync(null, "-i", inputFile, "-o", outputFile)).ExitCode);
        Assert.Contains("record MyOutput(", await File.ReadAllTextAsync(outputFile, TestContext.Current.CancellationToken));

        Assert.Equal(0, (await RunAsync(null, "-i", inputFile, "-o", outputFile, "-n", "my_type")).ExitCode);
        Assert.Contains("record my_type(", await File.ReadAllTextAsync(outputFile, TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("""{"piped":1}""")]
    internal async Task InputSourceTestAsync(string? pipedData)
    {
        var inputFile = await CreateInputFileAsync("""{"file":1}""");

        // If there is no piped data, stdin is left open.
        var jsonOnly = await RunAsync(pipedData, "-j", """{"json":1}""");
        var fileOnly = await RunAsync(pipedData, "-i", inputFile);

        Assert.Equal((0, string.Empty), (jsonOnly.ExitCode, jsonOnly.Stderr));
        Assert.Contains("int Json", jsonOnly.Stdout);
        Assert.Equal((0, string.Empty), (fileOnly.ExitCode, fileOnly.Stderr));
        Assert.Contains("int File", fileOnly.Stdout);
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
        var blankPipe = await RunAsync(string.Empty);

        Assert.Equal(0, piped.ExitCode);
        Assert.Contains("int Piped", piped.Stdout);
        Assert.Equal(1, blankPipe.ExitCode);
        Assert.Contains("no valid input was provided", blankPipe.Stderr);
        Assert.Contains("--help", blankPipe.Stdout);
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

    [Theory]
    [InlineData("input.json")]
    [InlineData("Missing.json")]
    internal async Task ConflictingInputsTestAsync(string fileName)
    {
        await CreateInputFileAsync("""{"file":1}""");

        AssertError(
            3,
            "Error: \"--json\" and \"--input\" cannot be used together.",
            await RunAsync(null, "-j", """{"json":1}""", "-i", Path.Combine(_directory, fileName))
        );
    }

    [Theory]
    [InlineData("--json", "")]
    [InlineData("--json", " ")]
    [InlineData("--name", "")]
    [InlineData("--name", " \t")]
    [InlineData("--output", "")]
    [InlineData("--output", " ")]
    [InlineData("--config", "")]
    [InlineData("--config", "  ")]
    [InlineData("--max-depth", "")]
    [InlineData("--max-depth", " ")]
    internal async Task BlankFlagTestAsync(string flag, string value)
    {
        string[] input = (flag is "--json") ? [] : ["-j", """{"a":1}"""];

        AssertError(3, $"Error: the value of \"{flag}\" cannot be blank.", await RunAsync("""{"piped":1}""", [.. input, flag, value]));
    }

    [Theory]
    // Missing values
    [InlineData("'--input'", "-j", """{"a":1}""", "--input")]
    [InlineData("'--output'", "-j", """{"a":1}""", "--output")]
    [InlineData("'--name'", "-j", """{"a":1}""", "--name")]
    [InlineData("'--json'", "--json")]
    [InlineData("'-c'", "-j", """{"a":1}""", "-c")]
    [InlineData("'--max-depth'", "-j", """{"a":1}""", "--max-depth")]
    [InlineData("Required argument missing for option: '-i'.", "-i", "a.json", "-i")]
    [InlineData("Required argument missing for option: '-i'.", "-i", "a.json", "-i", "b.json", "--input")]
    [InlineData("Required argument missing for option: '-i'.", "-i", "--help")]
    [InlineData("Required argument missing for option: '-i'.", "-i", "a.json", "-i", "--name")]
    [InlineData("Required argument missing for option: '--input'.", "--input", "--name", "Thing")]
    [InlineData("Required argument missing for option: '--output'.", "-j", """{"a":1}""", "--output", "--single")]
    [InlineData("Required argument missing for option: '-n'.", "-j", """{"a":1}""", "-n", "-c")]
    [InlineData("Required argument missing for option: '-j'.", "-j", "-?")]
    [InlineData("Required argument missing for option: '--config'.", "-j", """{"a":1}""", "--config", "-h")]
    [InlineData("Required argument missing for option: '--max-depth'.", "-j", """{"a":1}""", "--max-depth", "--version")]
    // The library uses the next flag as the value, so what comes after it is also reported
    [InlineData("'a.json'", "-i", "-i", "a.json")]
    [InlineData("'Thing'", "--input", "a.json", "--input", "--name", "Thing")]
    // Repeated values
    [InlineData("'--json'", "--json", "{}", "--json", "{}")]
    [InlineData("'--config'", "-j", """{"a":1}""", "--config", "cs", "--config", "class")]
    [InlineData("'--max-depth'", "-j", """{"a":1}""", "--max-depth", "5", "--max-depth", "6")]
    // Unknown
    [InlineData("'--unknown'", "-j", """{"a":1}""", "--unknown")]
    [InlineData("'extra'", "-j", """{"a":1}""", "extra")]
    [InlineData("'b.json'", "-i", "a.json", "b.json")]
    [InlineData("'b.json'", "-i", "a.json", "-i", "a.json", "b.json")]
    [InlineData("'--unknown'", "-i", "a.json", "--unknown")]
    internal async Task MalformedFlagsTestAsync(string expectedText, params string[] arguments)
    {
        // The input is left open, so the CLI would hang if it tried to read it.
        var (exitCode, stdout, stderr) = await RunAsync(null, arguments);

        Assert.Equal(3, exitCode);
        Assert.Contains(expectedText, stderr);
        Assert.DoesNotContain("record Root", stdout);
    }

    [Fact]
    internal async Task UnreadPipeTestAsync()
    {
        // The data does not fit in the buffer of the pipe, so it is still being written when the CLI exits.
        var input = $"{{\"a\":\"{new string('a', 1024 * 1024)}\"}}";

        AssertError(3, "Error: the value of \"--output\" cannot be blank.", await RunAsync(input, "--output", ""));
    }

    [Fact]
    internal async Task BlankInputPathTestAsync()
    {
        var empty = await RunAsync(null, "-i", "");
        var whitespace = await RunAsync(null, "-i", " ");

        Assert.Equal(3, empty.ExitCode);
        Assert.StartsWith("Cannot parse argument '' for option '--input'", empty.Stderr);

        // Windows does not accept blank paths, so they are rejected while the arguments are parsed.
        if (OperatingSystem.IsWindows())
        {
            Assert.Equal(3, whitespace.ExitCode);
            Assert.StartsWith("Cannot parse argument ' ' for option '--input'", whitespace.Stderr);
        }
        else
            AssertError(3, "Error: the value of \"--input\" cannot be blank.", whitespace);
    }

    [Theory]
    [InlineData("Thing.py", ".py", null, "C#")]
    [InlineData("Thing.JAVA", ".JAVA", "cs", "C#")]
    [InlineData("Thing.kt", ".kt", "java", "Java")]
    [InlineData("Thing.rs", ".rs", "kt", "Kotlin")]
    [InlineData("Thing.Cs", ".Cs", "py", "Python")]
    [InlineData(".py", ".py", "rs", "Rust")]
    [InlineData("Thing.ts", ".ts", "cs", "C#")]
    [InlineData("Thing.cs", ".cs", "ts", "TypeScript")]
    [InlineData("Thing.go", ".go", "cs", "C#")]
    [InlineData("Thing.rs", ".rs", "golang", "Go")]
    [InlineData("Thing.dart", ".dart", "cs", "C#")]
    [InlineData("Thing.go", ".go", "dart", "Dart")]
    [InlineData("Thing.js", ".js", "ts", "TypeScript")]
    [InlineData("Thing.ts", ".ts", "js", "JavaScript")]
    internal async Task MismatchedExtensionTestAsync(string fileName, string extension, string? config, string languageName)
    {
        var outputPath = Path.Combine(_directory, "folder", fileName);
        string[] configArguments = (config is null) ? [] : ["-c", config];

        AssertError(
            3,
            $"Error: the extension \"{extension}\" of the output path \"{outputPath}\" does not match the selected language, {languageName}.",
            await RunAsync(null, ["-j", """{"a":1}""", "-o", outputPath, .. configArguments])
        );

        Assert.Empty(Directory.EnumerateFileSystemEntries(_directory));
    }

    [Theory]
    [InlineData("My.Model", "My.Model.cs", "cs")]
    [InlineData("Foo", "Foo.py", "py")]
    [InlineData("Foo", "Foo.ts", "ts")]
    [InlineData("Foo.ts", "Foo.ts", "ts type")]
    [InlineData("Foo", "Foo.go", "go")]
    [InlineData("Foo.go", "Foo.go", "golang")]
    [InlineData("Foo", "Foo.dart", "dart")]
    [InlineData("Foo.dart", "Foo.dart", "dart")]
    [InlineData("Foo", "Foo.js", "js")]
    [InlineData("Foo.js", "Foo.js", "javascript property")]
    [InlineData("Foo.cs", "Foo.cs", "cs")]
    [InlineData("Foo.CS", "Foo.CS.cs", "cs")]
    internal async Task AcceptedExtensionTestAsync(string fileName, string expectedFileName, string config)
    {
        var (exitCode, stdout, stderr) = await RunAsync(null, "-j", """{"a":1}""", "-c", config, "-o", Path.Combine(_directory, fileName));

        Assert.Equal((0, string.Empty, string.Empty), (exitCode, stdout, stderr));
        Assert.Equal(expectedFileName, Path.GetFileName(Assert.Single(Directory.EnumerateFiles(_directory))));
    }

    [Fact]
    internal async Task AllProblemsAreReportedTestAsync()
    {
        var existingFile = Path.Combine(_directory, "Existing.py");
        await File.WriteAllTextAsync(existingFile, "original", TestContext.Current.CancellationToken);

        var (exitCode, stdout, stderr) = await RunAsync(null, "-j", "", "-i", "Missing.json", "-n", " ", "-o", existingFile, "-c", "java record class ind:x");
        var lines = stderr.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal((3, string.Empty), (exitCode, stdout));
        Assert.Collection(
            lines,
            x => Assert.Contains("\"--name\"", x),
            x => Assert.Contains("\"--json\"", x),
            x => Assert.Contains("\"--json\" and \"--input\"", x),
            x => Assert.Contains("\".py\"", x),
            x => Assert.Contains("\"ind:x\"", x),
            x => Assert.Contains("\"record\", \"class\"", x)
        );
        Assert.Equal("original", await File.ReadAllTextAsync(existingFile, TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("", "the value of \"--config\" cannot be blank", "does not match the selected language, C#")]
    [InlineData("py java", "conflicting options for \"Language\"")]
    internal async Task ExtensionCheckLanguageTestAsync(string config, params string[] expectedErrors)
    {
        var (exitCode, stdout, stderr) = await RunAsync(null, "-j", "{}", "-c", config, "-o", Path.Combine(_directory, "Thing.rs"));
        var lines = stderr.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal((3, string.Empty), (exitCode, stdout));
        Assert.Equal(expectedErrors.Length, lines.Length);
        Assert.All(expectedErrors.Zip(lines), x => Assert.Contains(x.First, x.Second));
    }

    [Theory]
    [InlineData("Bogus", "Error: unknown option \"Bogus\".")]
    [InlineData("pydantic", "Error: the option \"pydantic\" is not valid for C#. It is only valid for: Python.")]
    [InlineData("class struct", "Error: conflicting options for \"Structure\": \"class\", \"struct\".")]
    [InlineData("ind:-1", "Error: invalid indentation \"ind:-1\".")]
    [InlineData("ind:17", "Error: invalid indentation \"ind:17\". The amount must be a whole number from 0 to 16.")]
    [InlineData("rust derive:Copy", "Error: unknown Rust trait \"Copy\".")]
    [InlineData("go package:my-models", "Error: \"my-models\" is not a valid package name in Go.")]
    [InlineData("namespace:App.class", "Error: \"App.class\" is not a valid namespace in C#.")]
    [InlineData("java package:a.b.", "Error: \"a.b.\" is not a valid package name in Java.")]
    [InlineData("kt package:in", "Error: \"in\" is not a valid package name in Kotlin.")]
    [InlineData("rs miniserde nodate", "Error: \"nodate\" has no effect with \"miniserde\"")]
    [InlineData("struct sealed", "Error: \"sealed\" has no effect with \"struct\"")]
    [InlineData("ts nodate", "Error: \"nodate\" has no effect on interfaces and type aliases")]
    [InlineData("ts zod nodate jsdate", "Error: \"jsdate\" has no effect with \"nodate\"")]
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

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    [InlineData("")]
    internal async Task SeveralRootsTestAsync(string separator)
    {
        var input = string.Join(separator, """{"a":1}""", """{"a":null,"b":"x"}""", string.Empty);
        var inputFile = await CreateInputFileAsync(input);

        foreach (var arguments in new string[][] { [], ["-j", input], ["-i", inputFile] })
        {
            var stdin = (arguments.Length is 0) ? input : null;
            var (exitCode, stdout, stderr) = await RunAsync(stdin, [.. arguments, "-n", "Thing"]);
            var single = await RunAsync(stdin, [.. arguments, "-o", Path.Combine(_directory, "folder", "Thing"), "--single"]);

            Assert.Equal((0, string.Empty), (exitCode, stderr));
            Assert.Contains("record Thing(", stdout);
            Assert.Contains("int? A", stdout);
            Assert.Contains("string? B", stdout);

            Assert.Equal((1, string.Empty), (single.ExitCode, single.Stdout));
            Assert.NotEmpty(single.Stderr);
            Assert.DoesNotContain("--max-depth", single.Stderr);
            Assert.Equal([inputFile], Directory.EnumerateFileSystemEntries(_directory));
        }
    }

    [Theory]
    [InlineData("""{"a":1}""")]
    [InlineData("""[{"a":1},{"a":2}]""")]
    internal async Task SingleRootTestAsync(string json)
    {
        var expected = await RunAsync(null, "-j", json);

        Assert.Equal(0, expected.ExitCode);
        Assert.Equal(expected, await RunAsync(null, "-j", json, "--single"));
    }

    [Theory]
    // The deepest input that is accepted runs in the main thread, whose stack depends on the system
    [InlineData(512, "512", true)]
    [InlineData(513, "512", false)]
    [InlineData(64, null, true)]
    [InlineData(65, null, false)]
    [InlineData(65, "65", true)]
    [InlineData(2, "1", false)]
    internal async Task MaxDepthTestAsync(int depth, string? maxDepth, bool isAccepted)
    {
        var inputs = new[]
        {
            string.Concat(Enumerable.Repeat("{\"a\":", depth)) + "1" + new string('}', depth),
            $"{{\"a\":{new string('[', depth - 1)}{new string(']', depth - 1)}}}"
        };

        foreach (var input in inputs)
        {
            var inputFile = await CreateInputFileAsync(input);
            string[] depthArguments = (maxDepth is null) ? [] : ["--max-depth", maxDepth];

            foreach (var arguments in new string[][] { [], ["-j", input], ["-i", inputFile] })
            {
                var stdin = (arguments.Length is 0) ? input : null;
                string[] outputArguments = (isAccepted) ? [] : ["-o", Path.Combine(_directory, "folder", "Thing")];
                var (exitCode, stdout, stderr) = await RunAsync(stdin, [.. arguments, .. depthArguments, .. outputArguments]);

                if (isAccepted)
                {
                    Assert.Equal((0, string.Empty), (exitCode, stderr));
                    Assert.NotEmpty(stdout);
                    continue;
                }

                Assert.Equal((1, string.Empty), (exitCode, stdout));
                Assert.Contains($"maximum configured depth of {maxDepth ?? "64"}", stderr);
                Assert.Equal(maxDepth is not "512", stderr.Contains("Use \"--max-depth\" to change the limit, up to 512.", StringComparison.Ordinal));
                Assert.Equal([inputFile], Directory.EnumerateFileSystemEntries(_directory));
            }
        }
    }

    [Theory]
    [InlineData("0")]
    [InlineData("513")]
    [InlineData("-1")]
    [InlineData("+5")]
    [InlineData("1.5")]
    [InlineData("abc")]
    [InlineData("99999999999")]
    internal async Task InvalidMaxDepthTestAsync(string maxDepth)
    {
        // The input is not valid, but the flags must be checked first.
        AssertError(
            3,
            $"Error: invalid maximum depth \"{maxDepth}\". It must be a whole number from 1 to 512.",
            await RunAsync(null, "-j", "{bad", "--max-depth", maxDepth)
        );
    }

    [Fact]
    internal async Task InvalidMaxDepthIsReportedWithOtherProblemsTestAsync()
    {
        var (exitCode, stdout, stderr) = await RunAsync(null, "--max-depth", "x", "-c", "class struct ind:x");

        Assert.Equal((3, string.Empty), (exitCode, stdout));
        Assert.Collection(
            stderr.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries),
            x => Assert.Contains("maximum depth \"x\"", x),
            x => Assert.Contains("\"ind:x\"", x),
            x => Assert.Contains("\"class\", \"struct\"", x)
        );
    }

    [Theory]
    [InlineData("Conversion options:", "--help")]
    [InlineData("Conversion options:", "-h", "-c", "bogus")]
    [InlineData("Conversion options:", "-?", "--config", "java kt")]
    [InlineData("Conversion options:", "--help", "-c", "")]
    [InlineData("Conversion options:", "--help", "-c")]
    [InlineData("Conversion options:", "--help", "-c", "go", "-c", "rs")]
    [InlineData("Valid options for Kotlin:", "--help", "--config", "kotlin")]
    [InlineData("Valid options for Kotlin:", "--config", "kt nodate", "--help")]
    [InlineData("Valid options for Go:", "-c", "golang", "-?")]
    [InlineData("Valid options for Go:", "-h", "-c", "go")]
    [InlineData("Valid options for C#:", "-c", "class", "-h")]
    // The other flags are ignored, even if they are not valid
    [InlineData("Valid options for Rust:", "-j", "{bad", "-i", "Missing.json", "--max-depth", "x", "-c", "rs", "--help")]
    [InlineData("Valid options for Rust:", "-c", "rs", "--help", "--unknown")]
    internal async Task HelpTestAsync(string expectedTitle, params string[] arguments)
    {
        // The input is left open, so the CLI would hang if it tried to read it.
        var (exitCode, stdout, stderr) = await RunAsync(null, arguments);
        var lines = stdout.Split(Environment.NewLine);

        Assert.Equal((0, string.Empty), (exitCode, stderr));
        Assert.Contains("Usage:", lines);
        Assert.Contains(lines, x => x.Contains("--max-depth <depth>", StringComparison.Ordinal));
        Assert.Equal(expectedTitle, Assert.Single(lines, x => x is "Conversion options:" || x.StartsWith("Valid options for ", StringComparison.Ordinal)));
    }

    [Fact]
    internal async Task NoInputHelpTestAsync()
    {
        var (exitCode, stdout, stderr) = await RunAsync(string.Empty, "-c", "kotlin");

        Assert.Equal(1, exitCode);
        Assert.Contains("no valid input was provided", stderr);
        Assert.Contains("Conversion options:", stdout);
        Assert.DoesNotContain("Valid options for", stdout);
    }

    [Fact]
    internal async Task SeveralFilesTestAsync()
    {
        await CreateInputFileAsync("""{"a":1}""", "a.json");
        await CreateInputFileAsync("""[{"a":null,"b":"x"},{"a":2,"b":"y"}]""", "b.json");
        await CreateInputFileAsync("{\"a\":1.5,\"c\":1}\n{\"a\":1}", "c.json");
        await CreateInputFileAsync("{}", "empty.json");

        var expected = await RunAsync(null, "-j", """[{"a":1},{"a":null,"b":"x"},{"a":2,"b":"y"},{"a":1.5,"c":1},{"a":1}]""");

        Assert.Equal((0, string.Empty), (expected.ExitCode, expected.Stderr));
        Assert.Contains("record Root(", expected.Stdout);
        Assert.Contains("double? A", expected.Stdout);

        Assert.Equal(expected, await RunWithFilesAsync("-i", "a.json", "-i", "b.json", "--input", "c.json"));
        Assert.Equal(expected, await RunWithFilesAsync("-i", "a.json b.json c.json"));
        Assert.Equal(expected, await RunWithFilesAsync("-i", " a.json\r\n\tb.json  c.json\n"));
        Assert.Equal(expected, await RunWithFilesAsync("-i", "a.json b.json", "-i", "c.json"));
        Assert.Equal(expected, await RunWithFilesAsync("-i", "empty.json a.json b.json", "-i", "c.json", "-i", "empty.json"));

        // Piped data is ignored.
        Assert.Equal(expected, await RunInFolderAsync(_directory, """{"piped":1}""", ["-i", "a.json b.json c.json"]));

        // The order of the files defines the order of the properties.
        var reversed = await RunWithFilesAsync("-i", "c.json b.json a.json");
        Assert.Equal(await RunAsync(null, "-j", """[{"a":1.5,"c":1},{"a":1},{"a":null,"b":"x"},{"a":2,"b":"y"},{"a":1}]"""), reversed);
        Assert.NotEqual(expected, reversed);
    }

    [Fact]
    internal async Task SeveralFilesNameTestAsync()
    {
        await CreateInputFileAsync("""{"a":1}""", "a.json");
        await CreateInputFileAsync("""{"a":2}""", "b.json");

        Assert.Contains("record Root(", (await RunWithFilesAsync("-i", "a.json b.json")).Stdout);
        Assert.Contains("record Root(", (await RunWithFilesAsync("-i", "a.json", "-i", "a.json")).Stdout);
        Assert.Contains("record Thing(", (await RunWithFilesAsync("-i", "a.json b.json", "-n", "Thing")).Stdout);
        Assert.Contains("record A(", (await RunWithFilesAsync("-i", "a.json")).Stdout);

        Assert.Equal((0, string.Empty, string.Empty), await RunWithFilesAsync("-i", "a.json b.json", "-o", "my-output"));
        Assert.Contains("record MyOutput(", await File.ReadAllTextAsync(Path.Combine(_directory, "my-output.cs"), TestContext.Current.CancellationToken));
    }

    [Fact]
    internal async Task PathWithSpacesTestAsync()
    {
        await CreateInputFileAsync("""{"a":1}""", "my file.json");
        await CreateInputFileAsync("""{"b":1}""", "other.json");

        // These files would be used if the paths were split.
        await CreateInputFileAsync("""{"wrong":1}""", "my");
        await CreateInputFileAsync("""{"wrong":1}""", "file.json");

        var single = await RunWithFilesAsync("-i", "my file.json");
        var several = await RunWithFilesAsync("-i", "my file.json", "-i", "other.json");

        Assert.Equal((0, string.Empty), (single.ExitCode, single.Stderr));
        Assert.Contains("record MyFile(", single.Stdout);
        Assert.Contains("int A", single.Stdout);
        Assert.Equal(await RunAsync(null, "-j", """[{"a":1},{"b":1}]"""), several);
    }

    [Fact]
    internal async Task FlagLikePathTestAsync()
    {
        await CreateInputFileAsync("""{"a":1}""", "-i");

        var (exitCode, stdout, stderr) = await RunWithFilesAsync("-i", "./-i");

        Assert.Equal((0, string.Empty), (exitCode, stderr));
        Assert.Contains("int A", stdout);
    }

    [Fact]
    internal async Task FolderWithSpacesTestAsync()
    {
        Directory.CreateDirectory(Path.Combine(_directory, "my folder"));

        AssertError(1, "Error: the input path \"my folder\" is a folder.", await RunWithFilesAsync("-i", "my folder"));
    }

    [Fact]
    internal async Task SeveralFileProblemsTestAsync()
    {
        await CreateInputFileAsync("""{"a":1}""", "valid.json");
        await CreateInputFileAsync("{bad", "malformed.json");
        await CreateInputFileAsync(" \n", "blank.json");
        await CreateInputFileAsync("[1]", "number.json");
        await CreateInputFileAsync($"{{\"a\":{new string('[', 64)}{new string(']', 64)}}}", "deep.json");
        await CreateInputFileAsync("original", "Existing.cs");
        Directory.CreateDirectory(Path.Combine(_directory, "folder"));

        var malformedReason = (await RunAsync(null, "-j", "{bad")).Stderr.TrimEnd();
        var numberReason = (await RunAsync(null, "-j", "[1]")).Stderr.TrimEnd();
        var files = Directory.EnumerateFileSystemEntries(_directory).Order(StringComparer.Ordinal).ToArray();

        string[] arguments = ["-i", "malformed.json", "-i", "valid.json", "-i", "missing.json", "-i", "folder", "-i", "blank.json", "-i", "number.json", "-i", "deep.json"];

        foreach (var output in new[] { "Existing.cs", "new/New.cs" })
        {
            var (exitCode, stdout, stderr) = await RunWithFilesAsync([.. arguments, "-o", output]);

            Assert.Equal((1, string.Empty), (exitCode, stdout));
            Assert.Collection(
                stderr.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries),
                x => Assert.Equal($"Error: the input file \"malformed.json\" is not valid. {malformedReason}", x),
                x => Assert.Equal("Error: the input file \"missing.json\" does not exist.", x),
                x => Assert.Equal("Error: the input path \"folder\" is a folder.", x),
                x => Assert.Equal("Error: the input file \"blank.json\" is not valid. It is blank.", x),
                x => Assert.Equal($"Error: the input file \"number.json\" is not valid. {numberReason}", x),
                x =>
                {
                    Assert.StartsWith("Error: the input file \"deep.json\" is not valid. ", x);
                    Assert.EndsWith("Use \"--max-depth\" to change the limit, up to 512.", x);
                }
            );

            Assert.Equal("original", await File.ReadAllTextAsync(Path.Combine(_directory, "Existing.cs"), TestContext.Current.CancellationToken));
            Assert.Equal(files, Directory.EnumerateFileSystemEntries(_directory).Order(StringComparer.Ordinal));
        }

        Assert.Equal(0, (await RunWithFilesAsync("-i", "valid.json deep.json", "--max-depth", "65")).ExitCode);
    }

    [Fact]
    internal async Task FilesWithoutPropertiesTestAsync()
    {
        const string expectedMessage = "Input has no properties, so there is nothing to infer a type from.";

        await CreateInputFileAsync("{}", "a.json");
        await CreateInputFileAsync("[{}]", "b.json");

        AssertError(1, expectedMessage, await RunWithFilesAsync("-i", "a.json b.json"));
        AssertError(1, "Error: the input file \"missing.json\" does not exist.", await RunWithFilesAsync("-i", "a.json", "-i", "missing.json"));
    }

    [Theory]
    // The hint is shown once, after all problems
    [InlineData(true, new[] { "my", "input.json" }, "-i", "my input.json input2.json")]
    [InlineData(true, new[] { "no", "file.json" }, "-i", "no file.json")]
    [InlineData(true, new[] { "x", "y", "z" }, "-i", "x y", "-i", "a.json z")]
    [InlineData(true, new[] { "x", "y" }, "-i", "x a.json", "-i", "y")]
    // The missing files were not in a list
    [InlineData(false, new[] { "missing.json" }, "-i", "a.json", "-i", "missing.json")]
    [InlineData(false, new[] { "missing.json" }, "-i", "a.json input2.json", "-i", "missing.json")]
    [InlineData(false, new[] { "*.json" }, "-i", "*.json")]
    internal async Task MissingFilesTestAsync(bool hasHint, string[] missingFiles, params string[] arguments)
    {
        await CreateInputFileAsync("""{"a":1}""", "a.json");
        await CreateInputFileAsync("""{"a":1}""", "input2.json");
        await CreateInputFileAsync("""{"a":1}""", "my input.json");

        var (exitCode, stdout, stderr) = await RunWithFilesAsync(arguments);
        var lines = stderr.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        string[] hint = (hasHint) ? ["Paths with spaces must be in their own \"--input\", such as: -i \"my file.json\" -i other.json"] : [];

        Assert.Equal((1, string.Empty), (exitCode, stdout));

        // Windows does not accept asterisks in paths, so the reason is not the same.
        if (missingFiles is ["*.json"])
            Assert.Contains("\"*.json\"", Assert.Single(lines));
        else
            Assert.Equal([.. missingFiles.Select(x => $"Error: the input file \"{x}\" does not exist."), .. hint], lines);
    }

    [Fact]
    internal async Task InvalidFileInListTestAsync()
    {
        await CreateInputFileAsync("""{"a":1}""", "a.json");
        await CreateInputFileAsync("", "blank.json");

        AssertError(1, "Error: the input file \"blank.json\" is not valid. It is blank.", await RunWithFilesAsync("-i", "a.json blank.json"));
    }

    [Fact]
    internal async Task SeveralFilesFlagProblemsTestAsync()
    {
        const string singleMessage = "Error: \"--single\" cannot be used with more than one input file.";

        await CreateInputFileAsync("""{"a":1}""", "a.json");

        AssertError(3, singleMessage, await RunWithFilesAsync("-i", "a.json missing.json", "--single"));
        AssertError(3, singleMessage + Environment.NewLine + "Error: invalid maximum depth \"x\". It must be a whole number from 1 to 512.", await RunWithFilesAsync("-i", "a.json", "-i", "a.json", "--single", "--max-depth", "x"));
        AssertError(3, "Error: \"--json\" and \"--input\" cannot be used together.", await RunWithFilesAsync("-i", "a.json a.json", "-j", "{}"));
        Assert.Equal(0, (await RunWithFilesAsync("-i", "a.json", "--single")).ExitCode);

        // Blank values have the same message as when they are the only one.
        foreach (var value in new[] { string.Empty, " " })
        {
            var expected = await RunAsync(null, "-i", value);

            Assert.Equal(3, expected.ExitCode);
            Assert.Equal(expected, await RunWithFilesAsync("-i", "a.json", "-i", value));
            Assert.Equal(expected, await RunWithFilesAsync("-i", value, "-i", "a.json"));
        }
    }

    /// <summary>
    /// Checks if the CLI only printed the specified error message.
    /// </summary>
    private static void AssertError(int expectedExitCode, string expectedMessage, (int ExitCode, string Stdout, string Stderr) result)
        => Assert.Equal((expectedExitCode, string.Empty, expectedMessage + Environment.NewLine), result);

    /// <summary>
    /// Creates a file with the specified content.
    /// </summary>
    private async Task<string> CreateInputFileAsync(string content, string fileName = "input.json")
    {
        var path = Path.Combine(_directory, fileName);
        await File.WriteAllTextAsync(path, content, TestContext.Current.CancellationToken);

        return path;
    }

    /// <summary>
    /// Runs the CLI and waits for it to exit.
    /// </summary>
    /// <param name="stdin">The data to be piped or <see langword="null"/> to leave stdin open without writing to it.</param>
    /// <param name="arguments">The arguments of the CLI.</param>
    private static Task<(int ExitCode, string Stdout, string Stderr)> RunAsync(string? stdin, params string[] arguments)
        => RunInFolderAsync(string.Empty, stdin, arguments);

    /// <summary>
    /// Runs the CLI in the folder of the test, so that its files can be provided without their folder, whose path could have spaces.
    /// </summary>
    /// <param name="arguments">The arguments of the CLI.</param>
    private Task<(int ExitCode, string Stdout, string Stderr)> RunWithFilesAsync(params string[] arguments)
        => RunInFolderAsync(_directory, null, arguments);

    /// <summary>
    /// Runs the CLI in the specified folder and waits for it to exit.
    /// </summary>
    /// <param name="folder">The working folder or an empty string to use the current one.</param>
    /// <param name="stdin">The data to be piped or <see langword="null"/> to leave stdin open without writing to it.</param>
    /// <param name="arguments">The arguments of the CLI.</param>
    private static async Task<(int ExitCode, string Stdout, string Stderr)> RunInFolderAsync(string folder, string? stdin, string[] arguments)
    {
        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        using var process = new Process()
        {
            // The tests may not have been started by the "dotnet" executable, but it sets this variable for its child processes.
            StartInfo = new(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet", [Path.Combine(AppContext.BaseDirectory, "json2sharp.dll"), .. arguments])
            {
                WorkingDirectory = folder,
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
                try
                {
                    await process.StandardInput.WriteAsync(stdin);
                    process.StandardInput.Close();
                }
                catch (IOException)
                {
                    // The CLI can exit without reading the data, such as when the options are not valid.
                }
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
