using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpTests.CSharpTests;

public sealed partial class CSharpInferenceTests
{
    private const string _guid = "\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"";
    private const string _date = "\"2024-05-19T01:23:10Z\"";

    private static readonly Json2SharpCSharpOptions _noAttributeOptions = new() { SerializationAttribute = CSharpSerializationAttribute.NoAttribute };
    private static readonly CSharpObjectType[] _objectTypes = Enum.GetValues<CSharpObjectType>();

    [Theory]
    // Nested arrays
    [InlineData("int[][]", "[[1,2],[3,4]]")]
    [InlineData("VItem[][]", """[[{"a":1}]]""")]
    [InlineData("bool[][][]", "[[[true]],[]]")]
    [InlineData("object[][]", "[[],[]]")]
    // Nullability at each level
    [InlineData("int?[][]", "[[1,null]]")]
    [InlineData("int[]?[]", "[[1],null]")]
    [InlineData("int?[]?[]", "[[1,null],null]")]
    [InlineData("VItem?[]?[]", """[[{"a":1},null],null]""")]
    // Integers
    [InlineData("uint[]", "[1,3000000000]")]
    [InlineData("long[]", "[-1,3000000000]")]
    [InlineData("ulong[]", "[1,18446744073709551615]")]
    [InlineData("BigInteger[]", "[-1,18446744073709551615]")]
    [InlineData("BigInteger", "-18446744073709551616")]
    [InlineData("BigInteger", "-9223372036854775809")]
    [InlineData("long", "-9223372036854775808")]
    // Fractions
    [InlineData("double[]", "[1,2.5]")]
    [InlineData("double[]", "[16777217,2.5]")]
    [InlineData("double", "123456.789")]
    [InlineData("double", "-122.41941550")]
    [InlineData("decimal[]", "[9007199254740993,2.5]")]
    [InlineData("decimal", "0.12345678901234567890")]
    [InlineData("double[]", "[1,0.123456789]")]
    [InlineData("decimal[]", "[1,2.5,7.9228162514264337593543950335]")]
    [InlineData("double[]", "[1e300,7.9228162514264337593543950335]")]
    [InlineData("double", "1.23456789012345678901E+300")]
    // Strings
    [InlineData("Guid[]", $"[{_guid},{_guid}]")]
    [InlineData("string[]", $"[{_guid},\"text\"]")]
    [InlineData("string[]", $"[{_guid},{_date}]")]
    [InlineData("DateTimeOffset?[]", $"[null,{_date}]")]
    [InlineData("string", "\"12345\"")]
    [InlineData("string", "\"5551234\"")]
    [InlineData("string", "\"-5\"")]
    [InlineData("string", "\"1.2\"")]
    [InlineData("TimeSpan", "\"00:00:01\"")]
    [InlineData("TimeSpan", "\"01:30:00\"")]
    [InlineData("TimeSpan", "\"23:59:59.9999999\"")]
    [InlineData("TimeSpan", "\"1.02:03:04.5\"")]
    [InlineData("TimeSpan", "\"-01:30:00\"")]
    [InlineData("TimeSpan", "\"-10675199.02:48:05.4775808\"")]
    [InlineData("TimeSpan?[]", "[null,\"01:30:00\"]")]
    [InlineData("string", "\"10:30\"")]
    [InlineData("string", "\"12:30\"")]
    [InlineData("string", "\"16:9\"")]
    [InlineData("string", "\"1:30:00\"")]
    [InlineData("string", "\"01:3:00\"")]
    [InlineData("string", "\"01:60:00\"")]
    [InlineData("string", "\"24:00:00\"")]
    [InlineData("string", "\"1:02:03:04\"")]
    [InlineData("string", "\"1.02:03\"")]
    [InlineData("string", "\"+01:30:00\"")]
    [InlineData("string", "\" 01:30:00\"")]
    [InlineData("string", "\"01:30:00\\n\"")]
    [InlineData("string", "\"01:30:00.\"")]
    [InlineData("string", "\"01:30:00.12345678\"")]
    [InlineData("string", "\"10675199.02:48:05.4775808\"")]
    [InlineData("string", "\"PT1H30M\"")]
    [InlineData("string", "\"P1D\"")]
    [InlineData("string[]", "[\"01:30:00\",\"12:30\"]")]
    // Different kinds
    [InlineData("object?[]", """[1,"a",null]""")]
    [InlineData("object[]", """[{"a":1},[1]]""")]
    // Empty objects
    [InlineData("object[]", "[{},{}]")]
    [InlineData("VItem[]", """[{},{"a":1}]""")]
    internal void TypeTest(string expectedType, string value)
    {
        foreach (var type in _objectTypes)
        {
            Assert.Equal(expectedType, GetMembers(Parse($$"""{"v":{{value}}}""", type), "Root")["V"]);
            Assert.Equal(expectedType, GetMembers(Parse($$"""{"v":{{Reverse(value)}}}""", type), "Root")["V"]);
        }
    }

    [Theory]
    // Nullable, but always present
    [InlineData("""{"xs":[{"id":1,"v":null},{"id":3000000000,"v":"x"}]}""", "uint Id", "string? V", true)]
    // Missing
    [InlineData("""{"xs":[{"id":1},{"id":-3000000000,"v":"x"}]}""", "long Id", "string? V", false)]
    [InlineData("""{"xs":[{"id":1},{"id":2,"v":[1]},{"id":3,"v":null}]}""", "int Id", "int[]? V", false)]
    internal void MergedObjectsTest(string input, string id, string v, bool isPresent)
    {
        Assert.Contains($"    {id},\n    {v}\n);", Parse(input, CSharpObjectType.Record));

        foreach (var type in new[] { CSharpObjectType.Class, CSharpObjectType.Struct })
        {
            var modifier = (isPresent) ? "required " : string.Empty;

            Assert.Contains($"    public required {id} {{ get; init; }}\n\n    public {modifier}{v} {{ get; init; }}\n}}", Parse(input, type));
            Assert.DoesNotContain("required", Parse(input, type, _noAttributeOptions with { IsPropertyRequired = false }));
        }
    }

    [Theory]
    // Different types with the same name
    [InlineData("""{"a":{"item":{"x":1}},"b":{"item":{"y":2}}}""", "Root{A A,B B} A{Item Item} Item{int X} B{BItem Item} BItem{int Y}")]
    [InlineData("""{"item":{"x":1},"a":{"b":{"item":{"y":1}}}}""", "Root{Item Item,A A} Item{int X} A{B B} B{BItem Item} BItem{int Y}")]
    // Identical types are shared
    [InlineData("""{"a":{"item":{"x":1,"y":2}},"b":{"item":{"y":3,"x":4}}}""", "Root{A A,B B} A{Item Item} Item{int X,int Y} B{Item Item}")]
    [InlineData("""{"a":{"item":[{"x":1}]},"b":{"item":[[{"x":2}]]}}""", "Root{A A,B B} A{ItemItem[] Item} ItemItem{int X} B{ItemItem[][] Item}")]
    // Root and reserved names
    [InlineData("""{"string":{"x":1},"root":{"z":1}}""", "Root{RootString String,RootRoot Root2} RootString{int X} RootRoot{int Z}")]
    [InlineData(
        """{"object":{"x":1},"guid":{"x":1},"json_property":{"x":1},"system":{"x":1}}""",
        "Root{RootObject Object,RootGuid Guid,RootJsonProperty JsonProperty,RootSystem System} RootObject{int X} RootGuid{int X} RootJsonProperty{int X} RootSystem{int X}"
    )]
    // Similar keys
    [InlineData("""{"fooBar":1,"foo_bar":2}""", "Root{int FooBar,int FooBar2}")]
    [InlineData("""{"fooBar":1,"foo_bar":2,"foo_bar2":3}""", "Root{int FooBar,int FooBar3,int FooBar2}")]
    // Blank names
    [InlineData("""{"":3,"!!":4}""", "Root{int Field,int Field2}")]
    [InlineData("""{"field":1,"_":{"x":1},"!!":[{"y":1}]}""", "Root{int Field,Type Field2,Item[] Field3} Type{int X} Item{int Y}")]
    [InlineData("""{"1st":[{"x":1}]}""", "Root{_1stItem[] _1st} _1stItem{int X}")]
    // Names that only clash because of the suffix
    [InlineData("""{"cats":[{"a":1}],"catsItem":{"b":1}}""", "Root{CatsItem[] Cats,RootCatsItem CatsItem} CatsItem{int A} RootCatsItem{int B}")]
    [InlineData("""{"cats":[{"a":1}],"catsItem":{"a":1}}""", "Root{CatsItem[] Cats,CatsItem CatsItem} CatsItem{int A}")]
    [InlineData("""{"1st":{"x":1}}""", "Root{_1st _1st} _1st{int X}")]
    // Members named like their type
    [InlineData("""{"a":{"a":1}}""", "Root{A A} A{int A2}")]
    [InlineData("""{"a":{"a":1,"a2":2}}""", "Root{A A} A{int A3,int A2}")]
    [InlineData("""{"root":1}""", "Root{int Root2}")]
    internal void NamingTest(string input, string expectedSummary)
        => Assert.All(_objectTypes, x => Assert.Equal(expectedSummary, Summarize(Parse(input, x))));

    [Theory]
    // Names that break all records
    [InlineData("Clone", true, true)]
    [InlineData("EqualityContract", true, true)]
    [InlineData("Equals", true, true)]
    [InlineData("GetHashCode", true, true)]
    [InlineData("PrintMembers", true, true)]
    [InlineData("ToString", true, true)]
    // Names that only break primary constructors
    [InlineData("Deconstruct", true, false)]
    [InlineData("GetType", true, false)]
    [InlineData("MemberwiseClone", true, false)]
    [InlineData("ReferenceEquals", true, false)]
    // Names that do not break anything
    [InlineData("Finalize", false, false)]
    internal void ReservedMemberNameTest(string name, bool isRenamedInConstructor, bool isRenamedInRecord)
    {
        var input = $$"""{"{{name}}":1}""";
        var constructorName = (isRenamedInConstructor) ? '_' + name : name;
        var recordName = (isRenamedInRecord) ? '_' + name : name;
        var attributeOptions = new Json2SharpCSharpOptions() { SerializationAttribute = CSharpSerializationAttribute.SystemTextJson };

        Assert.Contains($"[property: JsonPropertyName(\"{name}\")] int {constructorName}\n", Parse(input, CSharpObjectType.Record, attributeOptions));
        Assert.Contains(
            $"[JsonPropertyName(\"{name}\")]\n    public required int {recordName} {{ get; set; }}",
            Parse(input, CSharpObjectType.Record, attributeOptions with { SetterType = CSharpSetterType.Set })
        );

        foreach (var type in new[] { CSharpObjectType.Class, CSharpObjectType.Struct })
        {
            Assert.Contains($"int {name} {{ get; init; }}", Parse(input, type));
            Assert.Contains($"int {name} {{ get; set; }}", Parse(input, type, _noAttributeOptions with { SetterType = CSharpSetterType.Set }));
        }
    }

    [Theory]
    // Different spellings of the same name
    [InlineData("""{"to_string":1,"toString":2}""", "Root{int _ToString,int _ToString2}")]
    // Nested types and merged objects
    [InlineData("""{"a":{"equals":1}}""", "Root{A A} A{int _Equals}")]
    [InlineData("""{"xs":[{"clone":1},{"clone":2,"equals":3}]}""", "Root{XsItem[] Xs} XsItem{int _Clone,int? _Equals}")]
    internal void RepeatedReservedMemberNameTest(string input, string expectedSummary)
    {
        Assert.Equal(expectedSummary, Summarize(Parse(input, CSharpObjectType.Record)));
        Assert.Equal(expectedSummary, Summarize(Parse(input, CSharpObjectType.Record, _noAttributeOptions with { SetterType = CSharpSetterType.Set })));
    }

    [Fact]
    internal void MissingKeysAreNotSharedWithNullsTest()
    {
        const string input = """{"a":{"item":[{"x":1},{}]},"b":{"item":[{"x":1},{"x":null}]}}""";

        Assert.Contains("B{BItemItem[] Item} BItemItem{int? X}", Summarize(Parse(input, CSharpObjectType.Class)));
        Assert.Contains("B{ItemItem[] Item}", Summarize(Parse(input, CSharpObjectType.Class, _noAttributeOptions with { IsPropertyRequired = false })));
        Assert.Contains("B{ItemItem[] Item}", Summarize(Parse(input, CSharpObjectType.Record)));
    }

    [Theory]
    [InlineData("""{"a\"b":1}""", """a\"b""")]
    [InlineData("""{"a\\b":1}""", """a\\b""")]
    [InlineData("""{"a\nb\r\t":1}""", """a\nb\r\t""")]
    [InlineData("""{"a\u0001b\u2028":1}""", """a\u0001b\u2028""")]
    [InlineData("""{"a'$b":1}""", "a'$b")]
    internal void EscapingTest(string input, string expectedKey)
    {
        foreach (var type in _objectTypes)
        {
            Assert.Contains($"JsonPropertyName(\"{expectedKey}\")]", Parse(input, type, new() { SerializationAttribute = CSharpSerializationAttribute.SystemTextJson }));
            Assert.Contains($"JsonProperty(\"{expectedKey}\")]", Parse(input, type, new() { SerializationAttribute = CSharpSerializationAttribute.NewtonsoftJson }));
        }
    }

    [Theory]
    [InlineData(true, """{"v":[18446744073709551616]}""")]
    [InlineData(true, """{"v":{"a":-18446744073709551616}}""")]
    [InlineData(true, """{"v":[[{"a":[18446744073709551616]}]]}""")]
    [InlineData(false, """{"v":{"BigInteger":1}}""")]
    internal void BigIntegerImportTest(bool hasImport, string input)
        => Assert.All(_objectTypes, x => Assert.Equal(hasImport, Parse(input, x).StartsWith("using System.Numerics;\n\npublic", StringComparison.Ordinal)));

    /// <summary>
    /// Converts JSON data to C#, with normalized line endings. There are no attributes by default.
    /// </summary>
    private static string Parse(string input, CSharpObjectType type, Json2SharpCSharpOptions? options = null)
        => CSharpTestUtils.Parse(input, (options ?? _noAttributeOptions) with { TargetType = type });

    /// <summary>
    /// Reverses the outermost JSON array, if there is one.
    /// </summary>
    private static string Reverse(string json)
    {
        using var document = JsonDocument.Parse(json);

        return (document.RootElement.ValueKind is JsonValueKind.Array)
            ? $"[{string.Join(',', document.RootElement.EnumerateArray().Reverse().Select(x => x.GetRawText()))}]"
            : json;
    }

    /// <summary>
    /// Gets the types of the members of a generated type.
    /// </summary>
    private static Dictionary<string, string> GetMembers(string output, string typeName)
    {
        return MemberRegex()
            .Matches(TypeRegex().Matches(output).First(x => x.Groups[1].Value == typeName).Groups[2].Value)
            .ToDictionary(x => x.Groups[2].Value, x => x.Groups[1].Value);
    }

    /// <summary>
    /// Gets the names and members of the generated types.
    /// </summary>
    private static string Summarize(string output)
        => string.Join(' ', TypeRegex().Matches(output).Select(x => $"{x.Groups[1].Value}{{{string.Join(',', GetMembers(output, x.Groups[1].Value).Select(y => $"{y.Value} {y.Key}"))}}}"));

    [GeneratedRegex(@"(?:record|class|struct) (\w+)\s*[({]\n(.*?)^[)}]", RegexOptions.Singleline | RegexOptions.Multiline)]
    private static partial Regex TypeRegex();

    [GeneratedRegex(@"^    (?:public )?(?:required )?(\S+) (\w+)(?:,$|$| \{ get)", RegexOptions.Multiline)]
    private static partial Regex MemberRegex();
}
