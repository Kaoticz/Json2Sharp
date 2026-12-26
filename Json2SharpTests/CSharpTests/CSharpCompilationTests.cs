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
        var variants =
            from accessibility in Enum.GetValues<CSharpAccessibilityLevel>()
            from isSealed in _boolValues
            from isRequired in _boolValues
            from setter in Enum.GetValues<CSharpSetterType>()
            from attribute in Enum.GetValues<CSharpSerializationAttribute>()
            select (
                $"{type}, {accessibility}, sealed {isSealed}, required {isRequired}, setter {setter}, attribute {attribute}",
                new Json2SharpCSharpOptions()
                {
                    TargetType = type,
                    AccessibilityLevel = accessibility,
                    IsSealed = isSealed,
                    IsPropertyRequired = isRequired,
                    SetterType = setter,
                    SerializationAttribute = attribute
                }
            );

        var outputs = GeneratedCode.Generate(variants, static (x, handler) => new() { CSharpOptions = x with { TypeNameHandler = handler } });
        var errors = CSharpCompiler.Compile(outputs.Select(x => (x.Id, Isolate(x))))
            .GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(x => x.Severity is DiagnosticSeverity.Error)
            .ToArray();

        var result = new CompilerResult(errors.Length is 0, string.Join('\n', errors.AsEnumerable()));
        Assert.True(result.IsSuccess, result.Describe(outputs));
    }

    /// <summary>
    /// Puts code in its own namespace and class. Some accessibility levels are only valid inside of other types.
    /// </summary>
    /// <param name="output">The code.</param>
    /// <returns>The isolated code.</returns>
    private static string Isolate(GeneratedCode output)
    {
        var start = output.Code.LastIndexOf("using ", StringComparison.Ordinal) is var lastUsing and not -1
            ? output.Code.IndexOf('\n', lastUsing) + 1
            : 0;

        return $"namespace {output.Id};\n{output.Code[..start]}\npublic class Json2SharpContainer\n{{\n{output.Code[start..]}\n}}";
    }
}
