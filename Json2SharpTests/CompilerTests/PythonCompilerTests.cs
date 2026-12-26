using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpTests.CompilerTests.Infrastructure;
using System.Text.Json;

namespace Json2SharpTests.CompilerTests;

[Trait("Category", CompilerRequirement.Category)]
public sealed class PythonCompilerTests : ExternalCompilerTests
{
    /// <summary>
    /// The packages needed by the generated code and by the packages themselves.
    /// </summary>
    private static readonly string[] _packages = ["annotated-types==0.8.0", "pydantic==2.14.4", "pydantic_core==2.50.5", "typing-inspection==0.4.5", "typing_extensions==4.16.0"];

    /// <summary>
    /// Imports all modules of a folder, creates objects with the original JSON data, and compares their values with the type hints. <br />
    /// Type hints are not evaluated on import since Python 3.14, so they are evaluated explicitly.
    /// </summary>
    private const string _checkScript = """
        import importlib, inspect, json, pathlib, sys, traceback, types, typing, unicodedata

        folder = pathlib.Path(sys.argv[1])
        sys.path[:0] = [str(folder / 'modules'), str(folder / 'references')]
        has_failed = False

        def check(value, hint, path):
            origin = typing.get_origin(hint)

            if hint is object:
                return
            elif origin in (typing.Union, types.UnionType):
                if value is not None:
                    [inner] = [x for x in typing.get_args(hint) if x is not type(None)]
                    check(value, inner, path)
            elif origin is list:
                assert type(value) is list, f'{path}: {value!r} is not a list'

                for index, item in enumerate(value):
                    check(item, typing.get_args(hint)[0], f'{path}[{index}]')
            elif origin is dict:
                assert type(value) is dict, f'{path}: {value!r} is not a dict'

                for key, item in value.items():
                    check(key, str, path)
                    check(item, typing.get_args(hint)[1], f'{path}[{key!r}]')
            elif hasattr(hint, 'from_json'):
                # Classes without type hints are compared with the same class of another module.
                assert type(value).__name__ == hint.__name__, f'{path}: {value!r} is not {hint}'
                assert hasattr(type(value), 'from_json'), f'{path}: {value!r} was not generated'
                hints = get_hints(hint)
                assert vars(value).keys() == hints.keys(), f'{path}: expected {hints.keys()}, got {vars(value).keys()}'

                for name, member_hint in hints.items():
                    check(vars(value)[name], member_hint, f'{path}.{name}')
            else:
                # Numbers without a fraction are integers in the JSON data, even if others in the same place have one.
                assert type(value) is hint or (hint is float and type(value) is int), f'{path}: {value!r} is not {hint}'

        def get_hints(value):
            hints = typing.get_type_hints(value) or typing.get_type_hints(value.__init__)
            return {name: hint for name, hint in hints.items() if name != 'return'}

        for path in sorted((folder / 'modules').glob('*.py')):
            try:
                module = importlib.import_module(path.stem)

                for name, value in inspect.getmembers(module, inspect.isclass):
                    if value.__module__ == path.stem:
                        typing.get_type_hints(value)

                        for method in ('__init__', 'from_json'):
                            typing.get_type_hints(getattr(value, method, None) or (lambda: None))

                data = json.loads((folder / 'inputs' / f'{path.stem}.json').read_text(encoding='utf-8'))
                root_name = unicodedata.normalize('NFKC', data['root'])
                root = getattr(module, root_name)
                has_reference = (folder / 'references' / f'{path.stem}_reference.py').exists()
                reference = getattr(importlib.import_module(f'{path.stem}_reference'), root_name) if has_reference else root

                for sample in data['input'] if isinstance(data['input'], list) else [data['input']]:
                    if hasattr(root, 'model_validate'):
                        root.model_validate(sample)
                    else:
                        check(root.from_json(sample), reference, root_name)
            except Exception:
                has_failed = True
                print(path.stem)
                traceback.print_exc(limit=-2, file=sys.stdout)

        sys.exit(has_failed)
        """;

    /// <summary>
    /// Code that is added to the end of a module, to check how its classes handle null and missing values.
    /// </summary>
    private const string _nullChecks = """


        def load(**changes):
            valid = {
                'at': '2024-05-19', 'child': {'x': 1}, 'dates': ['2024-05-19'], 'text': 'a', 'texts': ['a'], 'map': {'1': '2024-05-19'},
                'null_at': '2024-05-19', 'null_child': {'x': 1}, 'null_dates': ['2024-05-19'], 'null_map': {'1': '2024-05-19'}
            }

            return Root.from_json({'xs': [{key: value for key, value in {**valid, **changes}.items() if value != 'missing'}]}).xs[0]


        def assert_raises(error, **changes):
            try:
                load(**changes)
            except error:
                return

            raise AssertionError(f'{changes} did not raise {error}')


        date = datetime(2024, 5, 19)
        value = load()
        assert (value.at, value.child.x, value.dates, value.map) == (date, 1, [date], {'1': date})
        assert (value.null_at, value.null_child.x, value.null_dates, value.null_map) == (date, 1, [date], {'1': date})
        assert (value.missing_at, value.missing_child, value.missing_dates, value.missing_text) == (None, None, None, None)

        value = load(null_at=None, null_child=None, null_dates=None, null_map=None, missing_at=None, missing_child=None, missing_dates=None)
        assert (value.null_at, value.null_child, value.null_dates, value.null_map) == (None, None, None, None)
        assert (value.missing_at, value.missing_child, value.missing_dates) == (None, None, None)

        value = load(null_dates=[None, '2024-05-19'], null_map={'1': None, '2': '2024-05-19'}, missing_at='2024-05-19', missing_child={'x': 2}, missing_dates=['2024-05-19'])
        assert (value.null_dates, value.null_map) == ([None, date], {'1': None, '2': date})
        assert (value.missing_at, value.missing_child.x, value.missing_dates) == (date, 2, [date])

        # Nothing guards against null where it was not inferred.
        assert_raises(TypeError, at=None)
        assert_raises(TypeError, child=None)
        assert_raises(TypeError, dates=None)
        assert_raises(TypeError, dates=[None])
        assert_raises(AttributeError, map=None)
        assert_raises(TypeError, map={'1': None})
        assert_raises(KeyError, at='missing')
        assert_raises(KeyError, null_at='missing')
        assert_raises(KeyError, null_child='missing')
        assert_raises(ValueError, at='text')

        # Values that are not converted are not checked.
        assert load(text=None, texts=None).text is None

        """;

    /// <summary>
    /// The JSON data the classes that are checked by <see cref="_nullChecks"/> are inferred from.
    /// </summary>
    private const string _nullInput = """
        {
            "xs": [
                {
                    "at": "2024-05-19", "child": { "x": 1 }, "dates": [ "2024-05-19" ], "text": "a", "texts": [ "a" ], "map": { "1": "2024-05-19" },
                    "null_at": "2024-05-19", "null_child": { "x": 1 }, "null_dates": [ "2024-05-19", null ], "null_map": { "1": "2024-05-19", "2": null },
                    "missing_at": "2024-05-19", "missing_child": { "x": 1 }, "missing_dates": [ "2024-05-19" ], "missing_text": "a"
                },
                {
                    "at": "2024-05-19", "child": { "x": 1 }, "dates": [], "text": "a", "texts": [], "map": { "1": "2024-05-19" },
                    "null_at": null, "null_child": null, "null_dates": null, "null_map": null
                }
            ]
        }
        """;

    [Fact]
    internal Task NullTest()
    {
        var testCase = TestCase.FromJson("Null and missing values", _nullInput);
        var outputs = new Json2SharpPythonOptions[]
            {
                new() { TargetType = PythonObjectType.DataClass },
                new() { TargetType = PythonObjectType.Class },
                new() { TargetType = PythonObjectType.Class, AddTypeHints = false }
            }
            .Select(x => new Json2SharpOptions() { TargetLanguage = Language.Python, PythonOptions = x })
            .Select((x, index) => new GeneratedCode(
                $"{GeneratedCode.IdPrefix}{index}",
                $"{x.PythonOptions.TargetType}, type hints {x.PythonOptions.AddTypeHints}",
                GeneratedCode.GenerateCode(testCase, x) + _nullChecks.ReplaceLineEndings("\n"),
                testCase,
                x
            ))
            .ToArray();

        return AssertCompilesAsync(outputs);
    }

    [Fact]
    internal Task FromJsonTest()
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
        var script = WriteFile(_checkScript, folder, "check_all.py");

        foreach (var output in outputs)
        {
            var rootName = JsonSerializer.Serialize(GeneratedCode.GetRootName(output.TestCase, output.Options));

            WriteFile(output.Code, folder, "modules", $"{output.Id}.py");
            WriteFile($$"""{"root":{{rootName}},"input":{{output.TestCase.Input}}}""", folder, "inputs", $"{output.Id}.json");

            if (output.Options.PythonOptions.AddTypeHints)
                continue;

            // Only regular classes can have no type hints, so they are used even if the options have another structure.
            var referenceOptions = output.Options with { PythonOptions = output.Options.PythonOptions with { TargetType = PythonObjectType.Class, AddTypeHints = true } };
            WriteFile(GeneratedCode.GenerateCode(output.TestCase, referenceOptions), folder, "references", $"{output.Id}_reference.py");
        }

        var (exitCode, log) = await ToolProcess.RunAsync(
            python,
            ["-B", "-X", "utf8", script, folder],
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
