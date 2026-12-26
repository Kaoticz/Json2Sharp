using Json2SharpLib;
using Json2SharpLib.Emitters.Dart;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpTests.CompilerTests.Infrastructure;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Json2SharpTests.CompilerTests;

[Trait("Category", CompilerRequirement.Category)]
public sealed partial class DartCompilerTests : ExternalCompilerTests
{
    /// <summary>
    /// The name of the files that contain generated code, unless the options define another one.
    /// </summary>
    private const string _fileName = "code";

    /// <summary>
    /// The files that define the packages needed by the generated code and by the tests.
    /// </summary>
    private static readonly string[] _packageFiles = ["pubspec.yaml", "pubspec.lock"];

    /// <summary>
    /// The folder that contains the <see cref="_packageFiles"/>.
    /// </summary>
    private static readonly string _packageFolder = typeof(DartCompilerTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .First(x => x.Key is "DartPackageFolder")
        .Value!;

    /// <summary>
    /// The end of the program that reads JSON data into the generated types and writes it back.
    /// </summary>
    private const string _checkCode = """
        // Models that were not converted to maps are only noticed if the result is not encoded.
        void checkPlain(Object? value, String path) {
          if (value is Map<String, dynamic>) {
            value.forEach((key, item) => checkPlain(item, '$path.$key'));
          } else if (value is List) {
            value.forEach((item) => checkPlain(item, '$path[]'));
          } else if (value is! String && value is! num && value is! bool && value != null) {
            throw StateError('$path is ${value.runtimeType}');
          }
        }

        void main() {
          conversions.forEach((id, convert) {
            try {
              final Object? input = jsonDecode(File('inputs/$id.json').readAsStringSync());
              final Object? output = (input is List)
                  ? [for (final item in input) convert(item as Map<String, dynamic>)]
                  : convert(input as Map<String, dynamic>);

              checkPlain(output, r'$');
              File('outputs/$id.json').writeAsStringSync(jsonEncode(output));
            } catch (error, stackTrace) {
              exitCode = 1;
              print('$id: $error\n$stackTrace');
            }
          });
        }
        """;

    [Fact]
    internal Task CompilationTest()
    {
        var variants = Enum.GetValues<DartSerializationLibrary>()
            .Select(x => new Json2SharpDartOptions() { SerializationLibrary = x, FileName = _fileName })
            // The code of the other libraries is the same with all class styles, and code that is repeated is ignored.
            .SelectMany(_ => Enum.GetValues<DartFreezedClassStyle>(), (x, y) => x with { FreezedClassStyle = y })
            .SelectMany(GetVariants, (x, y) => ($"library {x.SerializationLibrary}, style {x.FreezedClassStyle}, {y.Description}", y.Options));

        // Building the generators takes much longer than running them, so all of the code is in the same package.
        return AssertCompilesAsync(
            GeneratedCode.Generate(variants, static (x, handler) => new() { TargetLanguage = Language.Dart, DartOptions = x with { TypeNameHandler = handler } })
        );
    }

    /// <summary>
    /// Gets the options to combine with the specified ones. All of them can change the types, and therefore the names and the conversions.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <returns>The combined options and the text that describes them.</returns>
    private static IEnumerable<(string Description, Json2SharpDartOptions Options)> GetVariants(Json2SharpDartOptions options)
    {
        string[] dictionaryNames = ["named", "named_unknown", "named_empty"];

        return
        [
            ("default", options),
            ("mutable", options with { IsMutable = true }),
            ("merge", options with { MergeIdenticalTypes = true }),
            ("no dictionaries", options with { DetectDictionaries = false }),
            ("named dictionaries", options with { DictionaryNames = dictionaryNames }),
            ("no dates", options with { DetectDates = false }),
            ("special file name", options with { FileName = "My file-name.v2" })
        ];
    }

    /// <inheritdoc />
    private protected override async Task<CompilerResult> CompileAsync(IReadOnlyList<GeneratedCode> outputs, string folder, CancellationToken cancellationToken)
    {
        // Older versions don't support primary constructors.
        var compiler = await Tool.FindAsync(["dart"], "--version", @"Dart SDK version: (\d+\.\d+)", new(3, 13), cancellationToken);
        var packageFolder = Path.Combine(folder, "package");
        var environment = CreateEnvironment(Path.Combine(folder, "home"));

        // Plain classes discard the keys, so they are only analyzed.
        var convertedOutputs = outputs
            .Where(x => x.Options.DartOptions.SerializationLibrary is not DartSerializationLibrary.None)
            .ToArray();

        foreach (var output in outputs)
        {
            WriteFile(output.Code + '\n', packageFolder, "lib", output.Id, $"{output.Options.DartOptions.FileName}.dart");
            WriteFile(output.TestCase.Input, packageFolder, "inputs", $"{output.Id}.json");
        }

        WriteFile(CreateCheckProgram(outputs, convertedOutputs), packageFolder, "bin", "check.dart");
        Directory.CreateDirectory(Path.Combine(packageFolder, "outputs"));

        foreach (var fileName in _packageFiles)
            File.Copy(Path.Combine(_packageFolder, fileName), Path.Combine(packageFolder, fileName));

        if (await GetPackagesAsync() is { IsSuccess: false } packagesResult)
            return packagesResult;

        if (await RunAsync("run", "build_runner", "build") is { IsSuccess: false } buildResult)
            return buildResult;

        // These are independent, but the errors of the analyzer are easier to understand.
        var analysisTask = RunAsync("analyze", "--no-fatal-warnings", "--format=machine", "lib", "bin");
        var checkTask = RunAsync("run", "bin/check.dart");
        await Task.WhenAll(analysisTask, checkTask);

        // Hints and warnings don't fail, but they would hide the errors.
        if (await analysisTask is { IsSuccess: false } analysis)
        {
            var errors = analysis.Log.Split('\n').Where(x => x.StartsWith("ERROR|", StringComparison.Ordinal)).ToArray();
            return new(false, (errors.Length is 0) ? analysis.Log : string.Join('\n', errors));
        }

        if (await checkTask is { IsSuccess: false } checkResult)
            return checkResult;

        var differences = convertedOutputs
            .SelectMany(x => GetDifferences(x, File.ReadAllText(Path.Combine(packageFolder, "outputs", $"{x.Id}.json"))))
            .ToArray();

        return new(differences.Length is 0, string.Join('\n', differences));

        async Task<CompilerResult> GetPackagesAsync()
        {
            using var _ = await LibraryCache.Shared.LockAsync("dart", cancellationToken);

            if (await RunAsync("pub", "get", "--enforce-lockfile", "--offline") is { IsSuccess: true } offlineResult)
                return offlineResult;

            var result = await RunAsync("pub", "get", "--enforce-lockfile");

            return (result.IsSuccess || result.Log.Contains("content-hash", StringComparison.OrdinalIgnoreCase) || result.Log.Contains("checksum", StringComparison.OrdinalIgnoreCase))
                ? result
                : throw new CompilerUnavailableException($"The packages for \"{compiler.Path}\", version {compiler.Version}, could not be downloaded: {result.Log.Trim()}");
        }

        async Task<CompilerResult> RunAsync(params string[] arguments)
        {
            var (exitCode, log) = await ToolProcess.RunAsync(
                compiler.Path,
                arguments.Prepend("--suppress-analytics"),
                packageFolder,
                CompilerTimeout,
                cancellationToken,
                environment
            );

            return new(exitCode is 0, log);
        }
    }

    /// <summary>
    /// Creates the environment of the Dart tools. They store the settings of the user in the home folder, so they get another one.
    /// </summary>
    /// <param name="homeFolder">The home folder. It is created with analytics disabled, because some of the tools start others.</param>
    /// <returns>The environment variables.</returns>
    private static IReadOnlyDictionary<string, string> CreateEnvironment(string homeFolder)
    {
        WriteFile("reporting=0\n", homeFolder, ".dart-tool", "dart-flutter-telemetry.config");

        return new Dictionary<string, string>()
        {
            ["PUB_CACHE"] = Path.Combine(LibraryCache.Shared.Folder, "pub"),
            ["HOME"] = homeFolder,
            ["USERPROFILE"] = homeFolder,
            ["APPDATA"] = homeFolder,
            ["LOCALAPPDATA"] = homeFolder
        };
    }

    /// <summary>
    /// Creates the program that converts the JSON data of all generated code.
    /// </summary>
    /// <param name="outputs">The generated code.</param>
    /// <param name="convertedOutputs">The code that can convert JSON data.</param>
    /// <returns>The code of the program.</returns>
    private static string CreateCheckProgram(IReadOnlyList<GeneratedCode> outputs, IReadOnlyList<GeneratedCode> convertedOutputs)
    {
        var imports = outputs.Select(x => $"import 'package:json2sharp_tests/{x.Id}/{Uri.EscapeDataString(x.Options.DartOptions.FileName!)}.dart' as {x.Id};");
        var conversions = convertedOutputs.Select(x => $"  '{x.Id}': (json) => {x.Id}.{GetRootName(x)}{GetConversionCode(x)},");

        // This only compiles if the fields can be changed.
        var assignments = outputs
            .Where(x => x.Options.DartOptions.IsMutable)
            .Select(x => $"void change_{x.Id}({x.Id}.{GetRootName(x)} value) {{ {string.Join(' ', GetRootMembers(x).Select(y => $"value.{y} = value.{y};"))} }}");

        return $$"""
            import 'dart:convert';
            import 'dart:io';
            {{string.Join('\n', imports)}}

            final conversions = <String, Object? Function(Map<String, dynamic>)>{
            {{string.Join('\n', conversions)}}
            };

            {{string.Join('\n', assignments)}}

            {{_checkCode}}
            """;
    }

    /// <summary>
    /// Gets the code that reads and writes the root type.
    /// </summary>
    /// <param name="output">The generated code.</param>
    /// <returns>The code that comes after the name of the root type.</returns>
    private static string GetConversionCode(GeneratedCode output)
    {
        return (output.Options.DartOptions.SerializationLibrary is DartSerializationLibrary.DartMappable)
            ? "Mapper.fromMap(json).toMap()"
            : ".fromJson(json).toJson()";
    }

    /// <summary>
    /// Checks if a class has a field for the specified key.
    /// </summary>
    /// <param name="output">The generated code.</param>
    /// <param name="jsonName">The JSON key.</param>
    /// <returns><see langword="true"/> if the key is preserved, <see langword="false"/> if the library does not support it.</returns>
    private static bool HasField(GeneratedCode output, string jsonName)
        => output.Options.DartOptions.SerializationLibrary is not DartSerializationLibrary.DartMappable || DartMappableEmitter.IsMappableKey(jsonName);

    /// <summary>
    /// Gets the name of the root type.
    /// </summary>
    /// <param name="output">The generated code.</param>
    /// <returns>The name of the root type.</returns>
    private static string GetRootName(GeneratedCode output)
        => GeneratedCode.GetRootName(output.TestCase, output.Options);

    /// <summary>
    /// Gets the names of the fields of the root type.
    /// </summary>
    /// <param name="output">The generated code.</param>
    /// <returns>The names of the fields.</returns>
    private static IEnumerable<string> GetRootMembers(GeneratedCode output)
    {
        using var input = JsonDocument.Parse(output.TestCase.Input);
        var rules = new DartRules(output.Options.DartOptions);

        var root = TypeNaming.AssignTypeNames(InferRoot(input.RootElement, rules, GetRootName(output)), rules)[0];

        return root.Members
            .Zip(TypeNaming.GetMemberNames(root, rules))
            .Where(x => HasField(output, x.First.JsonName))
            .Select(x => x.Second);
    }

    /// <summary>
    /// Infers the root type of the specified input.
    /// </summary>
    /// <param name="input">The input.</param>
    /// <param name="rules">The rules of the language.</param>
    /// <param name="rootName">The name of the root type.</param>
    /// <returns>The root type.</returns>
    private static InferredObject InferRoot(JsonElement input, LanguageRules rules, string rootName)
    {
        var shape = new JsonShape(rules);

        foreach (var sample in (input.ValueKind is JsonValueKind.Array) ? input.EnumerateArray().ToArray() : [input])
            shape.Add(sample);

        return shape.ToObject(rootName)!;
    }

    /// <summary>
    /// Compares the JSON data written by Dart with the original data.
    /// </summary>
    /// <param name="output">The code that was used to convert the data.</param>
    /// <param name="actualJson">The JSON data written by Dart.</param>
    /// <returns>The differences, except for the ones that are caused by limitations of Dart.</returns>
    private static IEnumerable<string> GetDifferences(GeneratedCode output, string actualJson)
    {
        using var input = JsonDocument.Parse(output.TestCase.Input);
        using var actual = JsonDocument.Parse(actualJson);

        var rootType = new InferredType(null, InferRoot(input.RootElement, new DartRules(output.Options.DartOptions), "Root"), null, false);
        var expected = JsonSerializer.SerializeToElement(
            GetExpected(output, input.RootElement, (input.RootElement.ValueKind is JsonValueKind.Array) ? new(null, null, rootType, false) : rootType)
        );

        // The keys that can be added are already part of the expected data.
        return
        [
            .. JsonComparison.GetDifferences(expected, actual.RootElement, new HashSet<string>(), "$")
                .Select(x => $"{output.Id}: {x}")
        ];
    }

    /// <summary>
    /// Gets the JSON data Dart should write after reading the specified value.
    /// </summary>
    /// <param name="output">The code that was used to convert the value.</param>
    /// <param name="value">The original value.</param>
    /// <param name="type">The type of the value.</param>
    /// <returns>The value. It is only different from the original where Dart cannot preserve it.</returns>
    private static JsonNode? GetExpected(GeneratedCode output, JsonElement value, InferredType type)
    {
        if (value.ValueKind is JsonValueKind.Null)
            return null;

        if (type.IsArray)
            return new JsonArray([.. value.EnumerateArray().Select(x => GetExpected(output, x, type.Element!))]);

        if (type.IsDictionary)
            return CreateObject(value.EnumerateObject().Select(x => (x.Name, GetExpected(output, x.Value, type.Element!))));

        if (type.Object is not null)
        {
            // Missing keys are written as null.
            return CreateObject(
                type.Object.Members
                    .Where(x => x.CanBeMissing)
                    .Select(x => (Name: x.JsonName, Value: (JsonNode?)null))
                    .Concat(value.EnumerateObject().Select(x => (x.Name, Value: GetExpected(output, x.Value, type.Object.Members.First(y => y.JsonName == x.Name).Type))))
                    .Where(x => HasField(output, x.Name))
            );
        }

        return type.Scalar switch
        {
            // Everything after the microseconds is lost.
            "DateTime" => LostFractionRegex().Replace(value.GetString()!, "$1"),
            "double" => value.GetDouble(),
            "Object?" => GetExpectedUnknown(value),
            _ => JsonNode.Parse(value.GetRawText())
        };
    }

    /// <summary>
    /// Gets the JSON data Dart should write after reading a value of unknown type.
    /// </summary>
    /// <param name="value">The original value.</param>
    /// <returns>The value. Numbers that don't fit in a 64-bit integer are floating point numbers.</returns>
    private static JsonNode? GetExpectedUnknown(JsonElement value)
    {
        return value.ValueKind switch
        {
            JsonValueKind.Array => new JsonArray([.. value.EnumerateArray().Select(GetExpectedUnknown)]),
            JsonValueKind.Object => CreateObject(value.EnumerateObject().Select(x => (x.Name, GetExpectedUnknown(x.Value)))),
            JsonValueKind.Number when !value.TryGetInt64(out _) => value.GetDouble(),
            _ => JsonNode.Parse(value.GetRawText())
        };
    }

    /// <summary>
    /// Creates a JSON object. If a key is repeated, its last value is used.
    /// </summary>
    /// <param name="properties">The keys and values.</param>
    /// <returns>The JSON object.</returns>
    private static JsonObject CreateObject(IEnumerable<(string Name, JsonNode? Value)> properties)
        => new(properties.GroupBy(x => x.Name).Select(x => KeyValuePair.Create(x.Key, x.Last().Value)));

    // Matches the digits of a fraction after the sixth.
    [GeneratedRegex(@"(\.[0-9]{6})[0-9]+")]
    private static partial Regex LostFractionRegex();
}
