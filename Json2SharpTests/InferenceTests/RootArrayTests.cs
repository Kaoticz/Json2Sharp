using Json2SharpLib;
using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using System.Text.Json;

namespace Json2SharpTests.InferenceTests;

public sealed class RootArrayTests
{
    private static readonly Dictionary<string, Json2SharpOptions> _options = new()
    {
        ["C# record"] = new() { CSharpOptions = new() { SerializationAttribute = CSharpSerializationAttribute.NoAttribute } },
        ["C# class"] = new() { CSharpOptions = new() { SerializationAttribute = CSharpSerializationAttribute.NoAttribute, TargetType = CSharpObjectType.Class } },
        ["C# struct"] = new() { CSharpOptions = new() { SerializationAttribute = CSharpSerializationAttribute.NoAttribute, TargetType = CSharpObjectType.Struct } },
        ["Java record"] = new() { TargetLanguage = Language.Java, JavaOptions = new() { NullabilityAnnotation = JavaNullabilityAnnotation.JSpecify } },
        ["Java class"] = new() { TargetLanguage = Language.Java, JavaOptions = new() { SerializationAnnotation = JavaSerializationAnnotation.NoAnnotation, UseRecord = false } },
        ["Kotlin"] = new() { TargetLanguage = Language.Kotlin },
        ["Python class"] = new() { TargetLanguage = Language.Python, PythonOptions = new() { TargetType = PythonObjectType.Class } },
        ["Python data class"] = new() { TargetLanguage = Language.Python },
        ["Pydantic"] = new() { TargetLanguage = Language.Python, PythonOptions = new() { TargetType = PythonObjectType.Pydantic } },
        ["Rust"] = new() { TargetLanguage = Language.Rust },
        ["Rust miniserde"] = new() { TargetLanguage = Language.Rust, RustOptions = new() { SerializationFramework = RustSerializationFramework.Miniserde } },
        ["Rust plain"] = new() { TargetLanguage = Language.Rust, RustOptions = new() { SerializationFramework = RustSerializationFramework.None } },
        ["TypeScript interface"] = new() { TargetLanguage = Language.TypeScript },
        ["TypeScript type alias"] = new() { TargetLanguage = Language.TypeScript, TypeScriptOptions = new() { TargetType = TypeScriptObjectType.TypeAlias } },
        ["Zod"] = new() { TargetLanguage = Language.TypeScript, TypeScriptOptions = new() { TargetType = TypeScriptObjectType.Zod } },
        ["Go"] = new() { TargetLanguage = Language.Go },
        ["Go without tags"] = new() { TargetLanguage = Language.Go, GoOptions = new() { StructTag = GoStructTag.None } },
        ["Dart"] = new() { TargetLanguage = Language.Dart },
        ["JSDoc"] = new() { TargetLanguage = Language.JavaScript },
        ["JSDoc properties"] = new() { TargetLanguage = Language.JavaScript, JavaScriptOptions = new() { JsDocLayout = JsDocLayout.Property } },
        ["JavaScript Zod"] = new() { TargetLanguage = Language.JavaScript, JavaScriptOptions = new() { TargetType = JavaScriptObjectType.Zod } }
    };

    public static TheoryData<string> Targets
        => new(_options.Keys);

    [Theory]
    [InlineData("C# record", "int Id", "bool? Extra")]
    [InlineData("C# class", "public required int Id", "public bool? Extra")]
    [InlineData("C# struct", "public required int Id", "public bool? Extra")]
    [InlineData("Java record", "@NonNull Integer id", "@Nullable Boolean extra")]
    [InlineData("Java class", "private Integer id;", "private Boolean extra;")]
    [InlineData("Kotlin", "val id: Int", "val extra: Boolean? = null")]
    [InlineData("Python class", "id: int", "extra: bool | None", "json_dict.get('extra')")]
    [InlineData("Python data class", "id: int", "extra: bool | None", "json_dict.get('extra')")]
    [InlineData("Pydantic", "id: Annotated[int, Field(alias='id')]\n", "extra: Annotated[bool | None, Field(alias='extra')] = None")]
    [InlineData("Rust", "pub id: i32", "pub extra: Option<bool>")]
    [InlineData("Rust miniserde", "pub id: i32", "pub extra: Option<bool>")]
    [InlineData("Rust plain", "pub id: i32", "pub extra: Option<bool>")]
    [InlineData("TypeScript interface", "    id: number;", "    extra?: boolean;")]
    [InlineData("TypeScript type alias", "    id: number;", "    extra?: boolean;")]
    [InlineData("Zod", "    id: z.int(),", "    extra: z.boolean().optional(),")]
    [InlineData("Go", "\tID    int   `json:\"id\"`", "\tExtra *bool `json:\"extra,omitzero\"`")]
    [InlineData("Go without tags", "\tID    int\n", "\tExtra *bool\n")]
    [InlineData("Dart", "  final int id;", "  final bool? extra;", "    required this.id,", "    this.extra,")]
    [InlineData("JSDoc", " *     id: number;", " *     extra?: boolean;")]
    [InlineData("JSDoc properties", " * @property {number} id\n", " * @property {boolean} [extra]\n")]
    [InlineData("JavaScript Zod", "    id: z.int(),", "    extra: z.boolean().optional(),")]
    internal void UnevenObjectsTest(string target, params string[] expectedMembers)
    {
        var output = Parse("""[{"id":1},{"id":2,"extra":true}]""", target) + '\n';
        var reversedOutput = Parse("""[{"id":2,"extra":true},{"id":1}]""", target) + '\n';

        Assert.All(expectedMembers, x => Assert.Contains(x, output));
        Assert.All(expectedMembers, x => Assert.Contains(x, reversedOutput));
        Assert.Equal(output, reversedOutput);
    }

    [Theory]
    [InlineData("C# record", "int? Id", "string? Name")]
    [InlineData("C# class", "public int? Id", "public string? Name")]
    [InlineData("C# struct", "public int? Id", "public string? Name")]
    [InlineData("Java record", "@Nullable Integer id", "@Nullable String name")]
    [InlineData("Java class", "private Integer id;", "private String name;")]
    [InlineData("Kotlin", "val id: Int? = null", "val name: String? = null")]
    [InlineData("Python class", "id: int | None", "name: str | None", "json_dict.get('id')", "json_dict.get('name')")]
    [InlineData("Python data class", "id: int | None", "name: str | None", "json_dict.get('id')", "json_dict.get('name')")]
    [InlineData("Pydantic", "id: Annotated[int | None, Field(alias='id')] = None", "name: Annotated[str | None, Field(alias='name')] = None")]
    [InlineData("Rust", "pub id: Option<i32>", "pub name: Option<String>")]
    [InlineData("Rust miniserde", "pub id: Option<i32>", "pub name: Option<String>")]
    [InlineData("Rust plain", "pub id: Option<i32>", "pub name: Option<String>")]
    [InlineData("TypeScript interface", "    id?: number;", "    name?: string;")]
    [InlineData("TypeScript type alias", "    id?: number;", "    name?: string;")]
    [InlineData("Zod", "    id: z.int().optional(),", "    name: z.string().optional(),")]
    [InlineData("Go", "\tID   *int    `json:\"id,omitzero\"`", "\tName *string `json:\"name,omitzero\"`")]
    [InlineData("Go without tags", "\tID   *int\n", "\tName *string\n")]
    [InlineData("Dart", "  final int? id;", "  final String? name;", "    this.id,", "    this.name,")]
    [InlineData("JSDoc", " *     id?: number;", " *     name?: string;")]
    [InlineData("JSDoc properties", " * @property {number} [id]\n", " * @property {string} [name]\n")]
    [InlineData("JavaScript Zod", "    id: z.int().optional(),", "    name: z.string().optional(),")]
    internal void NoSharedKeysTest(string target, params string[] expectedMembers)
    {
        var output = Parse("""[{"id":1},{"name":"blep"}]""", target);
        Assert.All(expectedMembers, x => Assert.Contains(x, output));
    }

    [Theory]
    // All values of a key are taken into account
    [InlineData("C# record", "string[] A", "double N", "uint M", "string? V")]
    [InlineData("C# class", "string[] A", "double N", "uint M", "string? V")]
    [InlineData("C# struct", "string[] A", "double N", "uint M", "string? V")]
    [InlineData("Java record", "@NonNull List<String> a", "@NonNull Double n", "@NonNull Long m", "@Nullable String v")]
    [InlineData("Java class", "List<String> a", "Double n", "Long m", "String v")]
    [InlineData("Kotlin", "a: List<String>", "n: Double", "m: Long", "v: String?")]
    [InlineData("Python class", "a: list[str]", "n: float", "m: int", "v: str | None")]
    [InlineData("Python data class", "a: list[str]", "n: float", "m: int", "v: str | None")]
    [InlineData("Pydantic", "a: Annotated[list[str],", "n: Annotated[float,", "m: Annotated[int,", "v: Annotated[str | None,")]
    [InlineData("Rust", "a: Vec<String>", "n: f64", "m: u32", "v: Option<String>")]
    [InlineData("Rust miniserde", "a: Vec<String>", "n: f64", "m: u32", "v: Option<String>")]
    [InlineData("Rust plain", "a: Vec<String>", "n: f64", "m: u32", "v: Option<String>")]
    [InlineData("TypeScript interface", "    a: string[];", "    n: number;", "    m: number;", "    v: string | null;")]
    [InlineData("TypeScript type alias", "    a: string[];", "    n: number;", "    m: number;", "    v: string | null;")]
    [InlineData("Zod", "    a: z.array(z.string()),", "    n: z.number(),", "    m: z.int(),", "    v: z.string().nullable(),")]
    [InlineData("Go", "\tA []string `json:\"a\"`", "\tN float64  `json:\"n\"`", "\tM int      `json:\"m\"`", "\tV *string  `json:\"v\"`")]
    [InlineData("Go without tags", "\tA []string\n", "\tN float64\n", "\tM int\n", "\tV *string\n")]
    [InlineData("Dart", "  final List<String> a;", "  final double n;", "  final int m;", "  final String? v;", "    required this.v,")]
    [InlineData("JSDoc", " *     a: string[];", " *     n: number;", " *     m: number;", " *     v: string | null;")]
    [InlineData("JSDoc properties", " * @property {string[]} a\n", " * @property {number} n\n", " * @property {number} m\n", " * @property {string | null} v\n")]
    [InlineData("JavaScript Zod", "    a: z.array(z.string()),", "    n: z.number(),", "    m: z.int(),", "    v: z.string().nullable(),")]
    internal void MergedValuesTest(string target, params string[] expectedMembers)
    {
        const string first = """{"a":["6c33ac26-953b-46bf-8a5d-a34e1b99e5df"],"n":1,"m":1,"v":null}""";
        const string second = """{"a":["text"],"n":2.5,"m":3000000000,"v":"x"}""";

        var output = Parse($"[{first},{second}]", target);

        Assert.All(expectedMembers, x => Assert.Contains(x, output));
        Assert.Equal(output, Parse($"[{second},{first}]", target));
    }

    [Theory]
    [MemberData(nameof(Targets))]
    internal void EmptyObjectsTest(string target)
    {
        foreach (var input in new[] { "{}", "[{}]", "[{},{}]" })
        {
            var exception = Assert.Throws<InvalidOperationException>(() => Parse(input, target));
            Assert.Equal("Input has no properties, so there is nothing to infer a type from.", exception.Message);
        }

        Assert.Equal(Parse("""[{"a":1},{}]""", target), Parse("""[{},{"a":1}]""", target));
    }

    [Theory]
    [MemberData(nameof(Targets))]
    internal void InvalidRootTest(string target)
    {
        foreach (var input in new[] { "1", "null", "[]", "[1,2]", "[null]", """[{"id":1},null]""", """[null,{"id":1}]""", """[{"id":1},1]""", """[{"id":1},[{"id":1}]]""" })
        {
            var exception = Assert.Throws<InvalidOperationException>(() => Parse(input, target));
            Assert.Equal("The root of the input must be a JSON object, an array of objects, or several objects. Otherwise, there is nothing to create a type from.", exception.Message);
        }
    }

    [Theory]
    [InlineData("""[{"id":1},{"id":2}]""")]
    [InlineData("""[{"id":1},{"id":2,"extra":true}]""")]
    [InlineData("""[{"id":1},{"name":"a"}]""")]
    internal void CustomEmitterReceivesFirstObjectTest(string input)
        => Assert.Equal("""Root: {"id":1}""", Json2Sharp.Parse(input, new RawTextEmitter()));

    /// <summary>
    /// Converts JSON data to the specified target, with normalized line endings.
    /// </summary>
    private static string Parse(string input, string target)
        => Json2Sharp.Parse(input, _options[target]).ReplaceLineEndings("\n");

    private sealed class RawTextEmitter : ICodeEmitter
    {
        public string Parse(string objectName, JsonElement jsonElement)
            => $"{objectName}: {jsonElement.GetRawText()}";
    }
}
