using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpTests.CompilerTests.Infrastructure;
using Microsoft.CodeAnalysis;

namespace Json2SharpTests.CSharpTests;

/// <summary>
/// Compiles all combinations of options. This does not need an external compiler, so it is never skipped.
/// </summary>
public sealed class CSharpCompilationTests
{
    /// <summary>
    /// Uses all types and attributes that need a using.
    /// </summary>
    private const string _allTypesInput = """
        {
            "guid": "6c33ac26-953b-46bf-8a5d-a34e1b99e5df", "date": "2024-05-19T01:23:10Z", "duration": "01:30:00", "big": 18446744073709551616,
            "map": { "1": [ "2024-05-19" ] }, "child": { "text": "a", "nothing": null }
        }
        """;

    private static readonly bool[] _boolValues = [true, false];

    [Theory]
    [InlineData(CSharpObjectType.Record, false)]
    [InlineData(CSharpObjectType.Record, true)]
    [InlineData(CSharpObjectType.Class, false)]
    [InlineData(CSharpObjectType.Class, true)]
    [InlineData(CSharpObjectType.Struct, false)]
    [InlineData(CSharpObjectType.Struct, true)]
    internal void CompilationTest(CSharpObjectType type, bool addImplicitUsings)
    {
        var defaultOptions = new Json2SharpCSharpOptions() { TargetType = type, AddImplicitUsings = addImplicitUsings };
        var variants = Enum.GetValues<CSharpAccessibilityLevel>()
            .Select(x => defaultOptions with { AccessibilityLevel = x })
            .SelectMany(_ => _boolValues, (x, y) => x with { IsSealed = y })
            .SelectMany(_ => _boolValues, (x, y) => x with { IsPropertyRequired = y })
            .SelectMany(_ => Enum.GetValues<CSharpSetterType>(), (x, y) => x with { SetterType = y })
            .SelectMany(_ => Enum.GetValues<CSharpSerializationAttribute>(), (x, y) => x with { SerializationAttribute = y })
            .Select(x => (
                $"{x.TargetType}, {x.AccessibilityLevel}, sealed {x.IsSealed}, required {x.IsPropertyRequired}, setter {x.SetterType}, attribute {x.SerializationAttribute}",
                x
            ))
            .Concat(
                Enum.GetValues<CSharpSerializationAttribute>()
                    .Select(x => ($"{type}, attribute {x}, namespace", defaultOptions with { SerializationAttribute = x, Namespace = "Company.Some_Product.Models" }))
            )
            .Append(($"{type}, merge", defaultOptions with { MergeIdenticalTypes = true }))
            .Append(($"{type}, no dictionaries", defaultOptions with { DetectDictionaries = false }))
            .Append(($"{type}, named dictionaries", defaultOptions with { DictionaryNames = ["named", "named_unknown", "named_empty"] }))
            .Append(($"{type}, no dates", defaultOptions with { DetectDates = false }))
            .Append(($"{type}, no GUIDs", defaultOptions with { DetectGuids = false }))
            .Append(($"{type}, no durations", defaultOptions with { DetectDurations = false }))
            .Append(($"{type}, no special text", defaultOptions with { DetectDates = false, DetectGuids = false, DetectDurations = false }));

        var outputs = GeneratedCode.Generate(variants, static (x, handler) => new() { CSharpOptions = x with { TypeNameHandler = handler } });
        var result = Compile(outputs.Select(x => ($"{x.Id}.cs", Isolate(x))), !addImplicitUsings);

        Assert.True(result.IsSuccess, result.Describe(outputs));

        if (!addImplicitUsings)
            Assert.All(outputs, x => Assert.False(x.Code.Contains("using System;", StringComparison.Ordinal) || x.Code.Contains("using System.Collections.Generic;", StringComparison.Ordinal), x.Code));
    }

    [Theory]
    // Names that generated types can't have
    [InlineData("String")]
    [InlineData("Object")]
    [InlineData("System")]
    [InlineData("Newtonsoft")]
    [InlineData("Json")]
    [InlineData("record")]
    [InlineData("required")]
    [InlineData("file")]
    [InlineData("scoped")]
    [InlineData("extension")]
    [InlineData("closed")]
    [InlineData("union")]
    [InlineData("field")]
    [InlineData("_")]
    [InlineData("JsonPropertyName")]
    [InlineData("JsonProperty")]
    // Names of generated types
    [InlineData("Root")]
    [InlineData("Child")]
    // Other names
    [InlineData("Models")]
    [InlineData("_1")]
    [InlineData("Caf\u00e9")]
    internal void NamespaceTest(string name)
    {
        // The position of a name defines what it can hide.
        var variants = new[] { name, $"{name}.Models", $"App.{name}", $"App.{name}.Models", $"{name}.{name}" }
            .SelectMany(_ => Enum.GetValues<CSharpSerializationAttribute>(), (x, y) => new Json2SharpCSharpOptions() { Namespace = x, SerializationAttribute = y })
            .SelectMany(_ => _boolValues, (x, y) => x with { AddImplicitUsings = y });

        Assert.All(variants, x =>
        {
            var code = CSharpTestUtils.Parse(_allTypesInput, x);
            var result = Compile([("Generated.cs", code)], !x.AddImplicitUsings);

            Assert.True(result.IsSuccess, $"{result.Log}\n\n{code}");
        });
    }

    /// <summary>
    /// Compiles code.
    /// </summary>
    private static CompilerResult Compile(IEnumerable<(string Path, string Code)> files, bool hasImplicitUsings)
    {
        var errors = CSharpCompiler.Compile(files, hasImplicitUsings)
            .GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(x => x.Severity is DiagnosticSeverity.Error)
            .ToArray();

        return new(errors.Length is 0, string.Join('\n', errors.AsEnumerable()));
    }

    /// <summary>
    /// Puts the types in a namespace that no other code has. If they already are in a namespace, it becomes part of the new one.
    /// </summary>
    private static string Isolate(GeneratedCode output)
    {
        return (output.Code.Contains("\nnamespace ", StringComparison.Ordinal) || output.Code.StartsWith("namespace ", StringComparison.Ordinal))
            ? output.Code.Replace("namespace ", $"namespace {output.Id}.", StringComparison.Ordinal)
            : $"namespace {output.Id};\n\n{output.Code}";
    }
}
