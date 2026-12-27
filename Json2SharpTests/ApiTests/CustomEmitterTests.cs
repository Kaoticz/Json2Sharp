using Json2SharpLib;
using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpTests.CSharpTests;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;

namespace Json2SharpTests.ApiTests;

/// <summary>
/// Tests emitters defined outside of the library.
/// </summary>
public sealed class CustomEmitterTests
{
    /// <summary>
    /// The code of the emitters. The test project can see the internal members of the library, so they are compiled to another assembly.
    /// </summary>
    private const string _emitters = """
        using Json2SharpLib.Emitters.Abstractions;
        using System.Collections.Generic;
        using System.Linq;
        using System.Text.Json;

        public class SingleEmitter : ICodeEmitter
        {
            public string Parse(string objectName, JsonElement jsonElement)
                => $"{objectName} single {jsonElement.GetRawText()}";
        }

        public sealed class MultiEmitter : SingleEmitter, IMultiSampleCodeEmitter
        {
            public string Parse(string objectName, IEnumerable<JsonElement> samples)
                => $"{objectName} {samples.Count()} samples {string.Join(' ', samples.Select(x => x.GetRawText()))}";
        }
        """;

    private static readonly Assembly _assembly = LoadEmitters();

    [Theory]
    [InlineData("""{"a":1}""", """Thing single {"a":1}""", """Thing single {"a":1}""")]
    [InlineData("""[{"a":1}]""", """Thing single {"a":1}""", """Thing 1 samples {"a":1}""")]
    [InlineData("""[{},{"a":1},{"b":2}]""", "Thing single {}", """Thing 3 samples {} {"a":1} {"b":2}""")]
    [InlineData("""{} {"a":1}{ "b": 2 }""", "Thing single {}", """Thing 3 samples {} {"a":1} { "b": 2 }""")]
    internal void ReceivedElementsTest(string input, string expectedSingleOutput, string expectedMultiOutput)
    {
        Assert.Equal(expectedSingleOutput, Json2Sharp.Parse("Thing", input, CreateEmitter("SingleEmitter")));
        Assert.Equal(expectedMultiOutput, Json2Sharp.Parse("Thing", input, CreateEmitter("MultiEmitter")));

        // The result is the same if the emitter is in the options.
        Assert.Equal(expectedSingleOutput, Json2Sharp.Parse("Thing", input, new Json2SharpOptions() { CSharpOptions = new() { CustomEmitter = CreateEmitter("SingleEmitter") } }));
        Assert.Equal(expectedMultiOutput, Json2Sharp.Parse("Thing", input, new Json2SharpOptions() { CSharpOptions = new() { CustomEmitter = CreateEmitter("MultiEmitter") } }));
    }

    [Theory]
    [InlineData("""Thing single {"a":1}""", """Thing single {"a":1}""", """{"a":1}""")]
    [InlineData("""Thing single {"a":1}""", """Thing 1 samples {"a":1}""", """[{"a":1}]""")]
    [InlineData("""Thing single {"a":1}""", """Thing 2 samples {"a":1} {"b":2}""", """{"a":1}""", """{"b":2}""")]
    [InlineData("Thing single {}", """Thing 4 samples {} {"a":1} {"b":2} {}""", """[{},{"a":1}]""", """{"b":2}{}""")]
    // Documents without properties are skipped
    [InlineData("""Thing single {"a":1}""", """Thing 1 samples {"a":1}""", "{}", """{"a":1}""")]
    [InlineData("""Thing single {"a":1}""", """Thing 1 samples {"a":1}""", """{"a":1}""", "[{},{}]")]
    [InlineData("""Thing single {"a":1}""", """Thing 2 samples {"a":1} {"b":2}""", "[{}]", """{"a":1}""", "{}{}", """{"b":2}""")]
    internal void ReceivedDocumentsTest(string expectedSingleOutput, string expectedMultiOutput, params string[] inputs)
    {
        Assert.Equal(expectedSingleOutput, Json2Sharp.Parse("Thing", inputs, CreateEmitter("SingleEmitter")));
        Assert.Equal(expectedMultiOutput, Json2Sharp.Parse("Thing", inputs, CreateEmitter("MultiEmitter")));

        // The result is the same if the emitter is in the options.
        Assert.Equal(expectedSingleOutput, Json2Sharp.Parse("Thing", inputs, new Json2SharpOptions() { CSharpOptions = new() { CustomEmitter = CreateEmitter("SingleEmitter") } }));
        Assert.Equal(expectedMultiOutput, Json2Sharp.Parse("Thing", inputs, new Json2SharpOptions() { CSharpOptions = new() { CustomEmitter = CreateEmitter("MultiEmitter") } }));
    }

    [Theory]
    [InlineData(Language.CSharp)]
    [InlineData(Language.Python)]
    [InlineData(Language.Java)]
    [InlineData(Language.Kotlin)]
    [InlineData(Language.Rust)]
    [InlineData(Language.TypeScript)]
    [InlineData(Language.Go)]
    [InlineData(Language.Dart)]
    [InlineData(Language.JavaScript)]
    internal void TargetLanguageTest(Language language)
    {
        const string input = """{"a":1}""";
        var customOutput = $"Root single {input}";

        foreach (var x in Enum.GetValues<Language>())
        {
            // The emitters of the other languages are ignored.
            var options = CreateOptions(x, CreateEmitter("SingleEmitter")) with { TargetLanguage = language };

            Assert.Equal((x == language) ? customOutput : Json2Sharp.Parse(input, language), Json2Sharp.Parse(input, options));

            // Names are always validated with the rules of the language.
            Assert.False(Json2Sharp.GetLanguageRules(options).IsValidTypeName("a b"));
        }
    }

    [Fact]
    internal void InputSettingsTest()
    {
        var options = new Json2SharpOptions() { MaxDepth = 100, CSharpOptions = new() { CustomEmitter = CreateEmitter("MultiEmitter") } };
        var input = $"{{\"a\":{new string('[', 99)}{new string(']', 99)}}}";

        Assert.Equal($"Root single {input}", Json2Sharp.Parse(input, options));
        Assert.Equal($"Root 2 samples {input} {{}}", Json2Sharp.Parse(input + "{}", options));

        Assert.ThrowsAny<JsonException>(() => { _ = Json2Sharp.Parse(input, options with { MaxDepth = 99 }); });
        Assert.ThrowsAny<JsonException>(() => { _ = Json2Sharp.Parse(input + "{}", options with { MergeRootObjects = false }); });
        Assert.ThrowsAny<JsonException>(() => { _ = Json2Sharp.Parse(input, options.CSharpOptions.CustomEmitter!); });
    }

    [Fact]
    internal void BuiltInOptionChecksTest()
    {
        // These options are not valid for the built-in emitter.
        var options = new Json2SharpOptions()
        {
            TargetLanguage = Language.JavaScript,
            JavaScriptOptions = new() { JsDocLayout = JsDocLayout.Property, IsReadOnly = true, CustomEmitter = CreateEmitter("SingleEmitter") }
        };

        Assert.Equal("""Any name single {"a":1}""", Json2Sharp.Parse("Any name", """{"a":1}""", options));
        Assert.Throws<ArgumentException>(() => { _ = Json2Sharp.Parse("""{"a":1}""", options with { JavaScriptOptions = options.JavaScriptOptions with { CustomEmitter = null } }); });
    }

    [Fact]
    internal void BuiltInEmittersAreInternalTest()
    {
        Assert.Equal(
            [typeof(ICodeEmitter), typeof(IMultiSampleCodeEmitter)],
            typeof(ICodeEmitter).Assembly.GetExportedTypes().Where(x => x.IsAssignableTo(typeof(ICodeEmitter))).OrderBy(x => x.Name, StringComparer.Ordinal)
        );
    }

    /// <summary>
    /// Creates options where only the specified language has a custom emitter.
    /// </summary>
    private static Json2SharpOptions CreateOptions(Language language, ICodeEmitter emitter)
    {
        return language switch
        {
            Language.CSharp => new() { CSharpOptions = new() { CustomEmitter = emitter } },
            Language.Python => new() { PythonOptions = new() { CustomEmitter = emitter } },
            Language.Java => new() { JavaOptions = new() { CustomEmitter = emitter } },
            Language.Kotlin => new() { KotlinOptions = new() { CustomEmitter = emitter } },
            Language.Rust => new() { RustOptions = new() { CustomEmitter = emitter } },
            Language.TypeScript => new() { TypeScriptOptions = new() { CustomEmitter = emitter } },
            Language.Go => new() { GoOptions = new() { CustomEmitter = emitter } },
            Language.Dart => new() { DartOptions = new() { CustomEmitter = emitter } },
            Language.JavaScript => new() { JavaScriptOptions = new() { CustomEmitter = emitter } },
            _ => throw new UnreachableException()
        };
    }

    private static ICodeEmitter CreateEmitter(string typeName)
        => (ICodeEmitter)Activator.CreateInstance(_assembly.GetType(typeName, true)!)!;

    private static Assembly LoadEmitters()
    {
        using var stream = new MemoryStream();
        var result = CSharpCompiler.Compile([("Emitters.cs", _emitters)]).Emit(stream);

        Assert.True(result.Success, string.Join('\n', result.Diagnostics));
        return Assembly.Load(stream.ToArray());
    }
}
