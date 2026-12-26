using Json2SharpLib;
using Json2SharpLib.Emitters.Go;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpTests.CompilerTests.Infrastructure;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Json2SharpTests.CompilerTests;

[Trait("Category", CompilerRequirement.Category)]
public sealed partial class GoCompilerTests : ExternalCompilerTests
{
    /// <summary>
    /// The versions of the JSON package of the standard library.
    /// </summary>
    private static readonly string[] _jsonVersions = ["V1", "V2"];

    /// <summary>
    /// The environment of the Go tools. They only use the local toolchain and the standard library, and ignore the settings of the user.
    /// </summary>
    private static readonly Dictionary<string, string> _environment = new()
    {
        ["GOENV"] = "off",
        ["GOFLAGS"] = string.Empty,
        ["GOWORK"] = "off",
        ["GOEXPERIMENT"] = string.Empty,
        ["GO111MODULE"] = "on",
        ["GOTOOLCHAIN"] = "local",
        ["GOPROXY"] = "off",
        ["CGO_ENABLED"] = "0",
        ["GOPATH"] = Path.Combine(LibraryCache.Shared.Folder, "go"),
        ["GOCACHE"] = Path.Combine(LibraryCache.Shared.Folder, "go-build")
    };

    /// <summary>
    /// The functions that read JSON data and write it back with each version of the JSON package.
    /// </summary>
    private const string _conversionCode = """
        package conversion

        import (
        	v1 "encoding/json"
        	v2 "encoding/json/v2"
        )

        func V1[T any](data []byte) ([]byte, error) {
        	var value T
        	if err := v1.Unmarshal(data, &value); err != nil {
        		return nil, err
        	}
        	return v1.Marshal(value)
        }

        func V2[T any](data []byte) ([]byte, error) {
        	var value T
        	if err := v2.Unmarshal(data, &value); err != nil {
        		return nil, err
        	}
        	return v2.Marshal(value)
        }
        """;

    /// <summary>
    /// The start of the program that checks the format of all code and converts the JSON data. <br />
    /// The package that checks the format is the one gofmt is based on.
    /// </summary>
    private const string _checkCode = """
        func main() {
        	failed := false
        	fail := func(id string, message any) {
        		failed = true
        		fmt.Printf("%s: %v\n", id, message)
        	}
        	files, err := filepath.Glob(filepath.Join("code", "*", "code.go"))
        	if err != nil || len(files) == 0 {
        		fail("format", "there is no code")
        	}
        	for _, file := range files {
        		code, _ := os.ReadFile(file)
        		if formatted, err := format.Source(code); err != nil {
        			fail(file, err)
        		} else if !bytes.Equal(code, formatted) {
        			fail(file, "gofmt changes the code to:\n"+string(formatted))
        		}
        	}
        	for _, x := range conversions {
        		input, _ := os.ReadFile(filepath.Join("inputs", x.id+".json"))
        		if output, err := x.convert(input); err != nil {
        			fail(x.id, x.version+": "+err.Error())
        		} else if err := os.WriteFile(filepath.Join("outputs", x.id+x.version+".json"), output, 0o600); err != nil {
        			fail(x.id, err)
        		}
        	}
        	if failed {
        		os.Exit(1)
        	}
        }
        """;

    [Fact]
    internal Task CompilationTest()
    {
        var variants = Enum.GetValues<GoStructTag>()
            .SelectMany(_ => Enum.GetValues<GoVisibility>(), (x, y) => new Json2SharpGoOptions() { StructTag = x, Visibility = y })
            .SelectMany(GetVariants, (x, y) => ($"tags {x.StructTag}, {x.Visibility}, {y.Description}", y.Options));

        return AssertCompilesAsync(
            GeneratedCode.Generate(variants, static (x, handler) => new() { TargetLanguage = Language.Go, GoOptions = x with { TypeNameHandler = handler } })
        );
    }

    /// <summary>
    /// Gets the options to combine with the specified ones. All of them can change the types, and therefore the tags and names.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <returns>The combined options and the text that describes them.</returns>
    private static IEnumerable<(string Description, Json2SharpGoOptions Options)> GetVariants(Json2SharpGoOptions options)
    {
        string[] dictionaryNames = ["named", "named_unknown", "named_empty"];

        return
        [
            ("default", options),
            ("package", options with { PackageName = "models" }),
            ("merge", options with { MergeIdenticalTypes = true }),
            ("no dictionaries", options with { DetectDictionaries = false }),
            ("named dictionaries", options with { DictionaryNames = dictionaryNames }),
            ("merge, only named dictionaries", options with { MergeIdenticalTypes = true, DetectDictionaries = false, DictionaryNames = dictionaryNames }),
            ("no dates", options with { DetectDates = false }),
            ("no GUIDs", options with { DetectGuids = false }),
            ("no special text", options with { DetectDates = false, DetectGuids = false })
        ];
    }

    /// <inheritdoc />
    private protected override async Task<CompilerResult> CompileAsync(IReadOnlyList<GeneratedCode> outputs, string folder, CancellationToken cancellationToken)
    {
        // The "uuid" and "encoding/json/v2" packages were added in Go 1.27.
        var compiler = await Tool.FindAsync(["go"], "version", @"go version go(\d+\.\d+)", new(1, 27), cancellationToken);
        var defaultOptions = new Json2SharpGoOptions();

        // Without tags, the names of the fields don't match the ones in the JSON data. The name of the package makes no difference.
        var convertedOutputs = outputs
            .Where(x => x.Options.GoOptions is { StructTag: GoStructTag.Json, PackageName: Json2SharpGoOptions.DefaultPackageName })
            .ToArray();

        WriteFile("module json2sharp\n\ngo 1.27\n", folder, "go.mod");
        WriteFile(_conversionCode, folder, "conversion", "conversion.go");
        WriteFile(CreateCheckProgram(convertedOutputs), folder, "check", "main.go");
        Directory.CreateDirectory(Path.Combine(folder, "outputs"));

        foreach (var output in outputs)
        {
            WriteFile(output.Code + '\n', folder, "code", output.Id, "code.go");

            // Programs need a function that is not part of the generated code.
            if (output.Options.GoOptions with { TypeNameHandler = defaultOptions.TypeNameHandler } == defaultOptions)
            {
                WriteFile(output.Code + '\n', folder, "programs", output.Id, "code.go");
                WriteFile("package main\n\nfunc main() {}\n", folder, "programs", output.Id, "main.go");
            }
        }

        // Programs cannot be imported, so the packages that convert JSON data need another name.
        foreach (var output in convertedOutputs)
        {
            var options = output.Options with { GoOptions = output.Options.GoOptions with { PackageName = output.Id } };

            WriteFile(GeneratedCode.GenerateCode(output.TestCase, options), folder, "converted", output.Id, "code.go");
            WriteFile(CreateConversion(output), folder, "converted", output.Id, "conversion.go");
            WriteFile(output.TestCase.Input, folder, "inputs", $"{output.Id}.json");
        }

        foreach (var arguments in new string[][] { ["vet", "./code/..."], ["build", "./programs/..."], ["run", "./check"] })
        {
            var (exitCode, log) = await ToolProcess.RunAsync(compiler.Path, arguments, folder, CompilerTimeout, cancellationToken, _environment);

            if (exitCode is not 0)
                return new(false, log);
        }

        var differences = convertedOutputs
            .SelectMany(_ => _jsonVersions, (x, y) => (Output: x, Version: y))
            .SelectMany(x => GetDifferences(x.Output, x.Version, File.ReadAllText(Path.Combine(folder, "outputs", $"{x.Output.Id}{x.Version}.json"))))
            .ToArray();

        return new(differences.Length is 0, string.Join('\n', differences));
    }

    /// <summary>
    /// Creates the code that is added to a package to convert JSON data with its root type, which may be unexported.
    /// </summary>
    /// <param name="output">The code of the package.</param>
    /// <returns>The code to add.</returns>
    private static string CreateConversion(GeneratedCode output)
    {
        using var input = JsonDocument.Parse(output.TestCase.Input);
        var rootName = Json2Sharp.GetLanguageRules(output.Options).GetRootTypeName(GeneratedCode.GetRootName(output.TestCase, output.Options));
        var type = (input.RootElement.ValueKind is JsonValueKind.Array) ? "[]" + rootName : rootName;

        // The names must be different from the ones of the generated types.
        return string.Join(
            '\n',
            _jsonVersions
                .Select(x => $"func Json2SharpConvert{x}(data []byte) ([]byte, error) {{ return json2SharpConversion.{x}[{type}](data) }}")
                .Prepend("import json2SharpConversion \"json2sharp/conversion\"")
                .Prepend($"package {output.Id}")
        );
    }

    /// <summary>
    /// Creates the program that checks the format of all code and converts the JSON data of the specified packages.
    /// </summary>
    /// <param name="outputs">The code of the packages.</param>
    /// <returns>The code of the program.</returns>
    private static string CreateCheckProgram(IReadOnlyList<GeneratedCode> outputs)
    {
        var imports = new[] { "bytes", "fmt", "go/format", "os", "path/filepath" }.Concat(outputs.Select(x => $"json2sharp/converted/{x.Id}"));
        var conversions = outputs.SelectMany(_ => _jsonVersions, (x, y) => $"\t{{\"{x.Id}\", \"{y}\", {x.Id}.Json2SharpConvert{y}}},");

        return $$"""
            package main

            import (
            {{string.Join('\n', imports.Select(x => $"\t\"{x}\""))}}
            )

            var conversions = []struct {
            	id, version string
            	convert     func([]byte) ([]byte, error)
            }{
            {{string.Join('\n', conversions)}}
            }

            {{_checkCode}}
            """;
    }

    /// <summary>
    /// Compares the JSON data written by Go with the original data.
    /// </summary>
    /// <param name="output">The code that was used to convert the data.</param>
    /// <param name="version">The version of the JSON package.</param>
    /// <param name="actualJson">The JSON data written by Go.</param>
    /// <returns>The differences, except for the ones that are caused by limitations of Go.</returns>
    private static IReadOnlyList<string> GetDifferences(GeneratedCode output, string version, string actualJson)
    {
        using var input = JsonDocument.Parse(output.TestCase.Input);
        using var actual = JsonDocument.Parse(actualJson);
        var shape = new JsonShape(Json2Sharp.GetLanguageRules(output.Options));
        var isArray = input.RootElement.ValueKind is JsonValueKind.Array;

        foreach (var sample in (isArray) ? input.RootElement.EnumerateArray().ToArray() : [input.RootElement])
            shape.Add(sample);

        var rootType = new InferredType(null, shape.ToObject("Root"), null, false);
        var expectedNode = GetExpected(input.RootElement, (isArray) ? new(null, null, rootType, false) : rootType, version is "V2");
        var expected = JsonSerializer.SerializeToElement(expectedNode);

        // Go never writes keys that are missing, so none of them can be null.
        return
        [
            .. JsonComparison.GetDifferences(expected, actual.RootElement, new HashSet<string>(), "$", false)
                .Select(x => $"{output.Id}: {version}: {x}")
        ];
    }

    /// <summary>
    /// Gets the JSON data Go should write after reading the specified value.
    /// </summary>
    /// <param name="value">The original value.</param>
    /// <param name="type">The type of the value.</param>
    /// <param name="isV2">Whether the value is written by the second version of the JSON package.</param>
    /// <returns>The value. It is only different from the original where Go cannot preserve it.</returns>
    private static JsonNode? GetExpected(JsonElement value, InferredType type, bool isV2)
    {
        // The second version writes nil slices and maps as if they were empty.
        if (value.ValueKind is JsonValueKind.Null)
            return (!isV2 || type.Element is null) ? null : (type.IsDictionary) ? new JsonObject() : new JsonArray();

        if (type.IsArray)
            return new JsonArray([.. value.EnumerateArray().Select(x => GetExpected(x, type.Element!, isV2))]);

        if (type.IsDictionary)
            return CreateObject(value.EnumerateObject().Select(x => (x.Name, GetExpected(x.Value, type.Element!, isV2))));

        if (type.Object is not null)
        {
            return CreateObject(
                value.EnumerateObject()
                    .Select(x => (x.Name, x.Value, Member: type.Object.Members.First(y => y.JsonName == x.Name)))
                    .Where(x => GoRules.IsTagName(x.Name) && !IsOmitted(x.Value, x.Member))
                    .Select(x => (x.Name, GetExpected(x.Value, x.Member.Type, isV2)))
            );
        }

        return type.Scalar switch
        {
            GoRules.Uuid => value.GetString()!.ToLowerInvariant(),
            GoRules.Time => GetExpectedTime(value.GetString()!),
            "float64" => value.GetDouble(),
            "any" => GetExpectedUnknown(value),
            _ => JsonNode.Parse(value.GetRawText())
        };
    }

    /// <summary>
    /// Gets the JSON data Go should write after reading a value of unknown type.
    /// </summary>
    /// <param name="value">The original value.</param>
    /// <returns>The value, whose numbers are always floating point numbers.</returns>
    private static JsonNode? GetExpectedUnknown(JsonElement value)
    {
        return value.ValueKind switch
        {
            JsonValueKind.Array => new JsonArray([.. value.EnumerateArray().Select(GetExpectedUnknown)]),
            JsonValueKind.Object => CreateObject(value.EnumerateObject().Select(x => (x.Name, GetExpectedUnknown(x.Value)))),
            JsonValueKind.Number => value.GetDouble(),
            _ => JsonNode.Parse(value.GetRawText())
        };
    }

    /// <summary>
    /// Gets the text Go should write after reading a timestamp. The instant and the offset are always preserved.
    /// </summary>
    /// <param name="timestamp">The original timestamp.</param>
    /// <returns>The timestamp, without anything that is redundant.</returns>
    private static string GetExpectedTime(string timestamp)
        => RedundantFractionRegex().Replace(EmptyOffsetRegex().Replace(timestamp, "Z"), "$1");

    /// <summary>
    /// Checks if a value that is in the original data is not written.
    /// </summary>
    /// <param name="value">The original value.</param>
    /// <param name="member">The field that has the value.</param>
    /// <returns><see langword="true"/> if the tag of the field omits the value, <see langword="false"/> otherwise.</returns>
    private static bool IsOmitted(JsonElement value, InferredMember member)
    {
        if (value.ValueKind is JsonValueKind.Null)
            return member.CanBeMissing || member.JsonName is "-";

        // This key always needs the option that omits zero values. Values behind a pointer are never zero.
        return member is { JsonName: "-", Type.IsNullable: false }
            && value.ValueKind switch
            {
                JsonValueKind.Number => value.GetDouble() is 0,
                JsonValueKind.String => value.GetString() is "",
                JsonValueKind.False => true,
                _ => false
            };
    }

    /// <summary>
    /// Creates a JSON object. If a key is repeated, its last value is used.
    /// </summary>
    /// <param name="properties">The keys and values.</param>
    /// <returns>The JSON object.</returns>
    private static JsonObject CreateObject(IEnumerable<(string Name, JsonNode? Value)> properties)
    {
        var result = new JsonObject();

        foreach (var (name, value) in properties)
            result[name] = value;

        return result;
    }

    [GeneratedRegex(@"[+-]00:00\z")]
    private static partial Regex EmptyOffsetRegex();

    // Matches the zeros at the end of a fraction, and its period if there is nothing else.
    [GeneratedRegex(@"(\.[0-9]*[1-9])0+(?=[Z+-])|\.0+(?=[Z+-])")]
    private static partial Regex RedundantFractionRegex();
}
