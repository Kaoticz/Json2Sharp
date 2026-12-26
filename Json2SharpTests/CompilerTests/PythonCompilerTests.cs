using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpTests.CompilerTests.Infrastructure;

namespace Json2SharpTests.CompilerTests;

[Trait("Category", CompilerRequirement.Category)]
public sealed class PythonCompilerTests : ExternalCompilerTests
{
    /// <summary>
    /// The packages needed by the generated code and by the packages themselves.
    /// </summary>
    private static readonly string[] _packages = ["annotated-types==0.8.0", "pydantic==2.14.4", "pydantic_core==2.50.5", "typing-inspection==0.4.5", "typing_extensions==4.16.0"];

    /// <summary>
    /// Imports all modules of a folder. Type hints are not evaluated on import since Python 3.14, so they are evaluated explicitly.
    /// </summary>
    private const string _importScript = """
        import importlib, inspect, pathlib, sys, traceback, typing

        folder = sys.argv[1]
        sys.path.insert(0, folder)
        has_failed = False

        for path in sorted(pathlib.Path(folder).glob('*.py')):
            try:
                module = importlib.import_module(path.stem)

                for name, value in inspect.getmembers(module, inspect.isclass):
                    if value.__module__ == path.stem:
                        typing.get_type_hints(value)

                        for method in ('__init__', 'from_json'):
                            typing.get_type_hints(getattr(value, method, None) or (lambda: None))
            except Exception:
                has_failed = True
                print(path.stem)
                traceback.print_exc(limit=-2, file=sys.stdout)

        sys.exit(has_failed)
        """;

    [Fact]
    internal Task ImportTest()
    {
        var variants = Enum.GetValues<PythonObjectType>()
            .Select(x => new Json2SharpPythonOptions() { TargetType = x })
            .SelectMany(_ => new[] { true, false }, (x, y) => x with { AddTypeHints = y })
            .SelectMany(_ => new[] { true, false }, (x, y) => x with { UseOptional = y })
            // The command-line interface rejects the other combinations.
            .Where(x => x.AddTypeHints || x is { TargetType: PythonObjectType.Class, UseOptional: false })
            .Select(x => ($"{x.TargetType}, type hints {x.AddTypeHints}, optional {x.UseOptional}", x))
            .Append(("merge", new() { MergeIdenticalTypes = true }))
            .Append(("Pydantic, merge", new() { TargetType = PythonObjectType.Pydantic, MergeIdenticalTypes = true }))
            .Append(("no dictionaries", new() { DetectDictionaries = false }))
            .Append(("named dictionaries", new() { DictionaryNames = ["named", "named_unknown", "named_empty"] }))
            .Append(("Pydantic, named dictionaries", new() { TargetType = PythonObjectType.Pydantic, DictionaryNames = ["named", "named_unknown", "named_empty"] }))
            .Append(("Class, no type hints, named dictionaries", new() { AddTypeHints = false, DictionaryNames = ["named", "named_unknown", "named_empty"] }))
            .Append(("no dates", new() { DetectDates = false }))
            .Append(("no GUIDs", new() { DetectGuids = false }))
            .Append(("no special text", new() { DetectDates = false, DetectGuids = false }))
            .Append(("Class, no type hints, no special text", new() { AddTypeHints = false, DetectDates = false, DetectGuids = false }))
            .Append(("Pydantic, no special text", new() { TargetType = PythonObjectType.Pydantic, DetectDates = false, DetectGuids = false }));

        return AssertCompilesAsync(
            GeneratedCode.Generate(variants, static (x, handler) => new() { TargetLanguage = Language.Python, PythonOptions = x with { TypeNameHandler = handler } })
        );
    }

    /// <inheritdoc />
    private protected override async Task<CompilerResult> CompileAsync(IReadOnlyList<GeneratedCode> outputs, string folder, CancellationToken cancellationToken)
    {
        // "typing.Self" was added in Python 3.11.
        var systemPython = await Tool.FindAsync(["python3", "python"], "--version", @"Python (\d+\.\d+)", new(3, 11), cancellationToken);
        var python = await GetEnvironmentAsync(systemPython, cancellationToken);
        var script = WriteFile(_importScript, folder, "import_all.py");

        foreach (var output in outputs)
            WriteFile(output.Code, folder, "modules", $"{output.Id}.py");

        var (exitCode, log) = await ToolProcess.RunAsync(
            python,
            ["-B", "-X", "utf8", script, Path.Combine(folder, "modules")],
            folder,
            CompilerTimeout,
            cancellationToken
        );

        return new(exitCode is 0, log);
    }

    /// <summary>
    /// Gets a virtual environment that has the packages needed by the generated code. It is created if it is not in the cache.
    /// </summary>
    /// <param name="python">The Python installation the environment is based on. It is not modified.</param>
    /// <param name="cancellationToken">The token that stops the operation.</param>
    /// <returns>The path to the Python interpreter of the environment.</returns>
    /// <exception cref="CompilerUnavailableException">Occurs when the environment cannot be created.</exception>
    private static async Task<string> GetEnvironmentAsync(Tool python, CancellationToken cancellationToken)
    {
        using var _ = await LibraryCache.Shared.LockAsync("python", cancellationToken);

        var folder = Path.Combine(LibraryCache.Shared.Folder, $"python-{python.Version}");
        var environmentPython = (OperatingSystem.IsWindows())
            ? Path.Combine(folder, "Scripts", "python.exe")
            : Path.Combine(folder, "bin", "python");

        // This file is only written when the environment is complete. It also identifies what the environment was created with.
        var markerPath = Path.Combine(folder, "json2sharp.txt");
        var marker = string.Join('\n', _packages.Prepend(python.Path));

        // The environment stops working if the installation it is based on is removed.
        if (File.Exists(markerPath)
            && await File.ReadAllTextAsync(markerPath, cancellationToken) == marker
            && File.Exists(environmentPython))
            return environmentPython;

        if (Directory.Exists(folder))
            Directory.Delete(folder, true);

        await RunAsync(python.Path, ["-m", "venv", folder]);
        await RunAsync(environmentPython, ["-m", "pip", "install", "--disable-pip-version-check", "--no-deps", "--only-binary", ":all:", .. _packages]);
        await File.WriteAllTextAsync(markerPath, marker, cancellationToken);

        return environmentPython;

        async Task RunAsync(string path, string[] arguments)
        {
            var (exitCode, log) = await ToolProcess.RunAsync(path, arguments, LibraryCache.Shared.Folder, CompilerTimeout, cancellationToken);

            if (exitCode is not 0)
                throw new CompilerUnavailableException($"The packages for \"{python.Path}\", version {python.Version}, could not be installed: {log.Trim()}");
        }
    }
}
