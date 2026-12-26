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
    private static readonly bool[] _boolValues = [true, false];

    [Theory]
    [InlineData(CSharpObjectType.Record)]
    [InlineData(CSharpObjectType.Class)]
    [InlineData(CSharpObjectType.Struct)]
    internal void CompilationTest(CSharpObjectType type)
    {
        var defaultOptions = new Json2SharpCSharpOptions() { TargetType = type };
        var variants = Enum.GetValues<CSharpAccessibilityLevel>()
            .Select(x => new Json2SharpCSharpOptions() { TargetType = type, AccessibilityLevel = x })
            .SelectMany(_ => _boolValues, (x, y) => x with { IsSealed = y })
            .SelectMany(_ => _boolValues, (x, y) => x with { IsPropertyRequired = y })
            .SelectMany(_ => Enum.GetValues<CSharpSetterType>(), (x, y) => x with { SetterType = y })
            .SelectMany(_ => Enum.GetValues<CSharpSerializationAttribute>(), (x, y) => x with { SerializationAttribute = y })
            .Select(x => (
                $"{x.TargetType}, {x.AccessibilityLevel}, sealed {x.IsSealed}, required {x.IsPropertyRequired}, setter {x.SetterType}, attribute {x.SerializationAttribute}",
                x
            ))
            .Append(($"{type}, merge", defaultOptions with { MergeIdenticalTypes = true }))
            .Append(($"{type}, no dictionaries", defaultOptions with { DetectDictionaries = false }))
            .Append(($"{type}, named dictionaries", defaultOptions with { DictionaryNames = ["named", "named_unknown", "named_empty"] }))
            .Append(($"{type}, no dates", defaultOptions with { DetectDates = false }))
            .Append(($"{type}, no GUIDs", defaultOptions with { DetectGuids = false }))
            .Append(($"{type}, no durations", defaultOptions with { DetectDurations = false }))
            .Append(($"{type}, no special text", defaultOptions with { DetectDates = false, DetectGuids = false, DetectDurations = false }));

        var outputs = GeneratedCode.Generate(variants, static (x, handler) => new() { CSharpOptions = x with { TypeNameHandler = handler } });
        var errors = CSharpCompiler.Compile(outputs.Select(x => ($"{x.Id}.cs", $"namespace {x.Id};\n\n{x.Code}")))
            .GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(x => x.Severity is DiagnosticSeverity.Error)
            .ToArray();

        var result = new CompilerResult(errors.Length is 0, string.Join('\n', errors.AsEnumerable()));
        Assert.True(result.IsSuccess, result.Describe(outputs));
    }
}
