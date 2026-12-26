using Json2SharpLib;
using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpTests.CSharpTests;
using Microsoft.CodeAnalysis;
using System.Text.Json;

namespace Json2SharpTests.InferenceTests;

public sealed class RootNameTests
{
    private const string _input = """{"a":1}""";

    private static readonly Language[] _languages = Enum.GetValues<Language>();

    [Theory]
    [InlineData("Root")]
    [InlineData("my_type")]
    [InlineData("myType")]
    internal void ValidNameTest(string name)
        => Assert.All(_languages, x => Assert.Contains(name, Json2Sharp.Parse(name, _input, x)));

    [Theory]
    [InlineData("_1st")]
    [InlineData("Été")]
    [InlineData("日本")]
    internal void ValidNameExceptInDartTest(string name)
    {
        // Dart identifiers only have ASCII characters, and the ones that start with an underscore are private.
        Assert.All(_languages.Where(x => x is not Language.Dart), x => Assert.Contains(name, Json2Sharp.Parse(name, _input, x)));
        AssertInvalid(Language.Dart, name);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("foo bar")]
    [InlineData("foo-bar")]
    [InlineData("1st")]
    [InlineData("a.b")]
    [InlineData("a\n")]
    [InlineData("a🚀")]
    [InlineData("a\ud83d")]
    [InlineData("\u0301a")]
    [InlineData("List<int>")]
    // Keywords of all languages
    [InlineData("if")]
    [InlineData("for")]
    internal void InvalidNameTest(string name)
        => Assert.All(_languages, x => AssertInvalid(x, name));

    [Theory]
    [InlineData(Language.CSharp, "namespace", "Guid", "record", "System")]
    [InlineData(Language.Java, "package", "UUID", "record", "_", "Integer")]
    [InlineData(Language.Kotlin, "typealias", "Any", "_", "__", "$a", "Uuid")]
    [InlineData(Language.Python, "None", "UUID", "datetime", "Self", "\uff33elf")]
    [InlineData(Language.Rust, "struct", "Uuid", "Self", "_", "i32", "serde")]
    [InlineData(Language.TypeScript, "typeof", "Record", "Readonly", "Date", "z", "string", "undefined", "await", "let", "keyof", "Object", "globalThis")]
    [InlineData(Language.JavaScript, "String", "Number", "BigInt", "Boolean", "Void", "Undefined", "Null", "Function", "array", "promise", "typeof", "Record", "Readonly", "Date", "z", "string", "undefined", "await", "let", "keyof", "Object", "globalThis")]
    [InlineData(Language.Go, "type", "func", "string", "any", "nil", "len", "_", "init", "main", "time", "uuid", "\u2160a", "a\u0301", "a\u203fb", "a$")]
    [InlineData(Language.Dart, "class", "typedef", "Function", "String", "Object", "DateTime", "Type", "int", "dynamic", "JsonKey", "_", "_a", "a\u0301", "a\u0663")]
    internal void ReservedNameTest(Language language, params string[] names)
        => Assert.All(names, x => AssertInvalid(language, x));

    [Theory]
    [InlineData(Language.CSharp, "UUID", "None", "_")]
    [InlineData(Language.Java, "Guid", "None", "$a")]
    [InlineData(Language.Kotlin, "Guid", "None", "record")]
    [InlineData(Language.Python, "String", "Guid", "_", "record")]
    [InlineData(Language.Rust, "Guid", "None", "record")]
    [InlineData(Language.TypeScript, "Guid", "String", "Array", "record", "type", "_", "$a", "a$", "\u2160a")]
    [InlineData(Language.JavaScript, "Promise", "Symbol", "Guid", "Array", "record", "type", "_", "$a", "a$", "\u2160a")]
    [InlineData(Language.Go, "Type", "String", "Time", "UUID", "Main", "class", "record", "a\u0663", "__", "𝒜")]
    [InlineData(Language.Dart, "Guid", "MappableClass", "Class", "type", "async", "await", "$a", "a$", "a_")]
    internal void UnreservedNameTest(Language language, params string[] names)
        => Assert.All(names, x => Assert.Contains(x, Json2Sharp.Parse(x, _input, language)));

    [Fact]
    internal void KotlinxNameTest()
    {
        // This name is only used by the code generated for kotlinx.serialization.
        var options = new Json2SharpOptions() { TargetLanguage = Language.Kotlin, KotlinOptions = new() { SerializationAnnotation = KotlinSerializationAnnotation.Gson } };
        Assert.Contains("data class Uuid(", Json2Sharp.Parse("Uuid", _input, options));
    }

    [Theory]
    [InlineData("_")]
    [InlineData("a\u0301")]
    [InlineData("\u2160a")]
    [InlineData("a\u203fb")]
    [InlineData("a\u0663")]
    [InlineData("a\u00b2")]
    [InlineData("a$")]
    [InlineData("𝒜")]
    internal void CSharpIdentifierTest(string name)
    {
        // The compiler is the reference.
        var isValid = CSharpCompiler.Compile([("Test.cs", $"public class {name} {{ }}")])
            .GetDiagnostics(TestContext.Current.CancellationToken)
            .All(x => x.Severity is not DiagnosticSeverity.Error);

        Assert.Equal(isValid, Json2Sharp.GetLanguageRules(new()).IsValidTypeName(name));
    }

    [Theory]
    // Python considers these names the same identifier
    [InlineData(Language.Python, "\ufb01n", "class \ufb01nfin:", "fin")]
    // The root is never renamed
    [InlineData(Language.CSharp, "Thing", "record ThingThing(", "thing")]
    internal void NestedClashTest(Language language, string rootName, string expectedDeclaration, string key)
    {
        var options = new Json2SharpOptions() { TargetLanguage = language, PythonOptions = new() { TypeNameHandler = static x => x.JsonName } };
        var output = Json2Sharp.Parse(rootName, $$"""{"{{key}}":{"a":1} }""", options);

        Assert.Contains(expectedDeclaration, output);
    }

    [Fact]
    internal void HandlerIsNotCalledForRootTest()
    {
        var options = new Json2SharpOptions() { CSharpOptions = new() { TypeNameHandler = static _ => throw new InvalidOperationException("The handler was called.") } };

        Assert.Contains("record thing(", Json2Sharp.Parse("thing", _input, options));
        Assert.Contains("record thing(", Json2Sharp.Parse("thing", $"[{_input}]", options));
    }

    [Fact]
    internal void CustomEmitterNameTest()
        => Assert.Equal("foo bar", Json2Sharp.Parse("foo bar", _input, new NameEmitter()));

    private static void AssertInvalid(Language language, string name)
    {
        var exception = Assert.Throws<ArgumentException>(() => Json2Sharp.Parse(name, _input, language));

        Assert.Equal("objectName", exception.ParamName);
        Assert.StartsWith($"\"{name}\" is not a valid type name in {((language is Language.CSharp) ? "C#" : language.ToString())}. ", exception.Message);
    }

    private sealed class NameEmitter : ICodeEmitter
    {
        public string Parse(string objectName, JsonElement jsonElement)
            => objectName;
    }
}
