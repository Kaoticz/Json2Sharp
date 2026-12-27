using Json2SharpLib.Enums;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpTests.KotlinTests;

public sealed partial class KotlinInferenceTests
{
    private const string _guid = "\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"";
    private const string _date = "\"2024-05-19T01:23:10Z\"";

    [Theory]
    // Nested arrays
    [InlineData("List<List<Int>>", "[[1,2],[3,4]]")]
    [InlineData("List<List<VItem>>", """[[{"a":1}],[]]""")]
    [InlineData("List<List<Any>>", "[[],[]]")]
    // Nullability at each level
    [InlineData("List<List<Int?>>", "[[1,null]]")]
    [InlineData("List<List<Int>?>", "[[1],null]")]
    [InlineData("List<List<VItem?>?>", """[null,[{"a":1},null]]""")]
    // Integers
    [InlineData("List<Long>", "[1,3000000000]")]
    [InlineData("List<Long>", "[3000000000,-1]")]
    [InlineData("Long", "9223372036854775807")]
    [InlineData("BigInteger", "9223372036854775808")]
    [InlineData("BigInteger", "18446744073709551615")]
    [InlineData("BigInteger", "-18446744073709551616")]
    // Fractions
    [InlineData("List<Double>", "[1,2.5]")]
    [InlineData("List<Double>", "[2.5,16777217]")]
    [InlineData("List<Double>", "[1,7.9228162514264337593543950335]")]
    // Strings
    [InlineData("List<UUID>", $"[{_guid},{_guid}]")]
    [InlineData("List<String>", $"[{_guid},\"text\"]")]
    [InlineData("List<String>", $"[\"text\",{_date}]")]
    [InlineData("String", "\"12345\"")]
    [InlineData("String", "\"5551234\"")]
    [InlineData("String", "\"-5\"")]
    [InlineData("String", "\"1.2\"")]
    [InlineData("List<LocalDate?>", "[null,\"2024-05-19\"]")]
    [InlineData("List<LocalDateTime>", "[\"2024-05-19T01:23\",\"2024-05-19T01:23:10.5\"]")]
    [InlineData("List<Duration>", "[\"PT1H\",\"P1D\"]")]
    // Different kinds of dates and durations
    [InlineData("List<String>", "[\"2024-05-19\",\"2024-05-19T01:23:10\"]")]
    [InlineData("List<String>", $"[\"2024-05-19T01:23:10\",{_date}]")]
    [InlineData("List<String>", $"[\"2024-05-19\",{_date}]")]
    [InlineData("List<String?>", "[\"PT1H\",\"01:30:00\",null]")]
    [InlineData("List<String>", "[\"PT1H\",\"text\"]")]
    // Dictionaries
    [InlineData("Map<String, LocalDate?>", """{"1":"2024-05-19","2":null}""")]
    [InlineData("Map<String, Duration>", """{"1":"PT1H"}""")]
    // Different kinds
    [InlineData("List<Any?>", """[1,"a",null]""")]
    // Empty objects
    [InlineData("List<Any>", "[{},{}]")]
    [InlineData("List<VItem>", """[{},{"a":1}]""")]
    internal void TypeTest(string expectedType, string value)
        => Assert.Contains($"Root{{v:{expectedType}}}", Summarize(Parse($$"""{"v":{{value}}}""")));

    [Theory]
    [MemberData(nameof(JvmTextSamples.Data), MemberType = typeof(JvmTextSamples))]
    internal void SpecialTextTest(string text, string expectedType)
    {
        var input = $$"""{"v":{{JsonSerializer.Serialize(text)}}}""";
        var output = Parse(input);

        Assert.Equal($"Root{{v:{expectedType}}}", Summarize(output));
        Assert.Equal(expectedType is not "String", output.StartsWith($"import java.time.{expectedType}\n\ndata", StringComparison.Ordinal));
    }

    [Theory]
    // Nullable, but always present
    [InlineData("""{"xs":[{"id":1,"v":null},{"id":3000000000,"v":"x"}]}""", "XsItem{id:Long,v:String?}")]
    // Missing
    [InlineData("""{"xs":[{"id":3000000000,"v":"x"},{"id":1}]}""", "XsItem{id:Long,v:String? = null}")]
    [InlineData("""{"xs":[{"id":1},{"id":1,"v":[1,null]},{"id":1,"v":null}]}""", "XsItem{id:Int,v:List<Int?>? = null}")]
    internal void MergedObjectsTest(string input, string expectedType)
        => Assert.EndsWith(expectedType, Summarize(Parse(input)));

    [Theory]
    // Different types with the same name
    [InlineData("""{"a":{"item":{"x":1}},"b":{"item":{"y":2}}}""", "Root{a:A,b:B} A{item:Item} Item{x:Int} B{item:BItem} BItem{y:Int}")]
    // Identical types are shared
    [InlineData("""{"a":{"item":{"x":1,"y":2}},"b":{"item":{"y":3,"x":4}}}""", "Root{a:A,b:B} A{item:Item} Item{x:Int,y:Int} B{item:Item}")]
    // Missing keys have a default value, so they are not the same as null
    [InlineData(
        """{"a":{"item":[{"x":1},{}]},"b":{"item":[{"x":1},{"x":null}]}}""",
        "Root{a:A,b:B} A{item:List<ItemItem>} ItemItem{x:Int? = null} B{item:List<BItemItem>} BItemItem{x:Int?}"
    )]
    // Root and reserved names
    [InlineData("""{"string":{"x":1},"root":{"z":1}}""", "Root{string:RootString,root:RootRoot} RootString{x:Int} RootRoot{z:Int}")]
    [InlineData("""{"any":{"x":1},"serial_name":{"x":1}}""", "Root{any:RootAny,serialName:RootSerialName} RootAny{x:Int} RootSerialName{x:Int}")]
    [InlineData(
        """{"local_date":{"x":1},"local_date_time":{"x":1},"duration":{"x":1}}""",
        "Root{localDate:RootLocalDate,localDateTime:RootLocalDateTime,duration:RootDuration} RootLocalDate{x:Int} RootLocalDateTime{x:Int} RootDuration{x:Int}"
    )]
    // Similar keys
    [InlineData("""{"fooBar":1,"foo_bar":2,"foo_bar2":3}""", "Root{fooBar:Int,fooBar3:Int,fooBar2:Int}")]
    [InlineData("""{"class":1,"Class":2}""", "Root{`class`:Int,class2:Int}")]
    // Blank names
    [InlineData("""{"":3,"!!":{"x":1}}""", "Root{`field`:Int,field2:Type} Type{x:Int}")]
    internal void NamingTest(string input, string expectedSummary)
        => Assert.Equal(expectedSummary, Summarize(Parse(input)));

    [Theory]
    [InlineData("""{"a\"b":1}""", """a\"b""")]
    [InlineData("""{"a\\b":1}""", """a\\b""")]
    [InlineData("""{"a$b":1}""", """a\$b""")]
    [InlineData("""{"${a}":1}""", """\${a}""")]
    [InlineData("""{"a\nb\r\t":1}""", """a\nb\r\t""")]
    [InlineData("""{"a\u0001b\u2028":1}""", """a\u0001b\u2028""")]
    internal void EscapingTest(string input, string expectedKey)
    {
        Assert.Contains($"@SerialName(\"{expectedKey}\")", Parse(input, KotlinSerializationAnnotation.Kotlinx));
        Assert.Contains($"@JsonProperty(\"{expectedKey}\")", Parse(input, KotlinSerializationAnnotation.Jackson));
        Assert.Contains($"@SerializedName(\"{expectedKey}\")", Parse(input, KotlinSerializationAnnotation.Gson));
        Assert.Contains($"@Json(name = \"{expectedKey}\")", Parse(input, KotlinSerializationAnnotation.Moshi));
    }

    [Theory]
    [InlineData($$"""{"v":[{{_date}}]}""", "java.time.OffsetDateTime")]
    [InlineData($$"""{"v":[{{_guid}},null]}""", "java.util.UUID")]
    [InlineData("""{"v":[["2024-05-19"]]}""", "java.time.LocalDate")]
    [InlineData("""{"v":[["2024-05-19T01:23:10"]]}""", "java.time.LocalDateTime")]
    [InlineData("""{"v":[["PT1S"]]}""", "java.time.Duration")]
    [InlineData("""{"v":[18446744073709551616]}""", "java.math.BigInteger")]
    [InlineData("""{"v":[{},{"a":[[9223372036854775808]]}]}""", "java.math.BigInteger")]
    internal void ArrayImportTest(string input, string expectedImport)
        => Assert.StartsWith($"import {expectedImport}\n\ndata class Root(", Parse(input));

    [Theory]
    [InlineData(_guid, "UUID", "java.util.UUID", "Uuid", "kotlin.uuid.Uuid")]
    [InlineData(_date, "OffsetDateTime", "java.time.OffsetDateTime", "String", null)]
    [InlineData("\"2024-05-19\"", "LocalDate", "java.time.LocalDate", "String", null)]
    [InlineData("\"2024-05-19T01:23:10\"", "LocalDateTime", "java.time.LocalDateTime", "String", null)]
    [InlineData("\"PT1S\"", "Duration", "java.time.Duration", "String", null)]
    [InlineData("18446744073709551616", "BigInteger", "java.math.BigInteger", "JsonPrimitive", "kotlinx.serialization.json.JsonPrimitive")]
    [InlineData("{}", "Any", null, "JsonElement", "kotlinx.serialization.json.JsonElement")]
    [InlineData("[1,\"a\"]", "List<Any>", null, "List<JsonElement>", "kotlinx.serialization.json.JsonElement")]
    internal void KotlinxTypeHandlingTest(string value, string type, string? import, string builtInType, string? builtInImport)
    {
        var contextualType = (type is "List<Any>") ? "List<@Contextual Any>" : $"@Contextual {type}";
        string[] contextualImports = [.. new[] { import }.OfType<string>(), "kotlinx.serialization.Contextual"];
        string[] builtInImports = [.. new[] { builtInImport }.OfType<string>()];

        AssertTypes(contextualType, contextualImports, KotlinxTypeHandling.Contextual);
        AssertTypes(builtInType, builtInImports, KotlinxTypeHandling.BuiltIn);

        void AssertTypes(string expectedType, string[] expectedImports, KotlinxTypeHandling typeHandling)
        {
            foreach (var (input, member) in new[]
            {
                ($$"""{"v":{{value}}}""", $"val v: {expectedType}\n"),
                ($$"""{"v":[{{value}}]}""", $"val v: List<{expectedType}>\n"),
                ($$"""{"v":[[[{{value}}]]]}""", $"val v: List<List<List<{expectedType}>>>\n"),
                ($$"""{"v":[[{{value}},null],null]}""", $"val v: List<List<{expectedType}?>?>\n"),
                ($$"""[{"v":{{value}}},{"v":null}]""", $"val v: {expectedType}?\n"),
                ($$"""[{"v":{{value}}},{}]""", $"val v: {expectedType}? = null\n"),
                ($$"""[{"v":[{{value}}]},{}]""", $"val v: List<{expectedType}>? = null\n")
            })
            {
                var output = Parse(input, KotlinSerializationAnnotation.Kotlinx, typeHandling);

                Assert.Contains($"    @SerialName(\"v\") {member}", output);
                Assert.Equal(
                    expectedImports.Concat(["kotlinx.serialization.SerialName", "kotlinx.serialization.Serializable"]).Order(StringComparer.Ordinal),
                    ImportRegex().Matches(output).Select(x => x.Groups[1].Value).Order(StringComparer.Ordinal)
                );
            }
        }
    }

    [Theory]
    [InlineData("null", "@Contextual Any?", "JsonElement?")]
    [InlineData("[]", "List<@Contextual Any>", "List<JsonElement>")]
    [InlineData("[null]", "List<@Contextual Any?>", "List<JsonElement?>")]
    [InlineData($"[{_guid},\"text\"]", "List<String>", "List<String>")]
    [InlineData($"[{_guid},{_date}]", "List<String>", "List<String>")]
    [InlineData("""{"a":1}""", "V", "V")]
    [InlineData("1", "Int", "Int")]
    internal void KotlinxValueTest(string value, string contextualType, string builtInType)
    {
        var input = $$"""{"v":{{value}}}""";
        var contextualOutput = Parse(input, KotlinSerializationAnnotation.Kotlinx);

        Assert.Contains($"val v: {contextualType}\n", contextualOutput);
        Assert.Contains($"val v: {builtInType}\n", Parse(input, KotlinSerializationAnnotation.Kotlinx, KotlinxTypeHandling.BuiltIn));
        Assert.Equal(contextualType.Contains('@'), contextualOutput.Contains("import kotlinx.serialization.Contextual\n", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(KotlinSerializationAnnotation.NoAnnotation)]
    [InlineData(KotlinSerializationAnnotation.Jackson)]
    [InlineData(KotlinSerializationAnnotation.Gson)]
    [InlineData(KotlinSerializationAnnotation.Moshi)]
    internal void KotlinxTypeHandlingIsIgnoredTest(KotlinSerializationAnnotation annotation)
    {
        const string input = $$"""{"a":{{_guid}},"b":[{{_date}}],"c":"PT1S","d":18446744073709551616,"e":null,"uuid":{"x":1},"contextual":{"x":1} }""";
        var output = Parse(input, annotation);

        Assert.Equal(output, Parse(input, annotation, KotlinxTypeHandling.BuiltIn));
        Assert.Contains("val a: UUID,", output);
        Assert.Contains("val uuid: Uuid,", output);
        Assert.Contains("val contextual: Contextual\n", output);
        Assert.DoesNotContain("@Contextual", output);
    }

    [Theory]
    [InlineData(KotlinxTypeHandling.Contextual)]
    [InlineData(KotlinxTypeHandling.BuiltIn)]
    internal void KotlinxReservedTypeNameTest(KotlinxTypeHandling typeHandling)
    {
        const string input = """{"contextual":{"a":1},"uuid":{"b":1},"json_primitive":{"c":1},"json_element":{"d":1}}""";
        var output = Parse(input, KotlinSerializationAnnotation.Kotlinx, typeHandling);

        foreach (var name in new[] { "Contextual", "Uuid", "JsonPrimitive", "JsonElement" })
            Assert.Contains($"data class Root{name}(\n", output);
    }

    /// <summary>
    /// Converts JSON data to Kotlin, with normalized line endings. There are no annotations by default.
    /// </summary>
    private static string Parse(
        string input,
        KotlinSerializationAnnotation annotation = KotlinSerializationAnnotation.NoAnnotation,
        KotlinxTypeHandling typeHandling = KotlinxTypeHandling.Contextual
    )
        => KotlinTestUtils.Parse(input, new() { SerializationAnnotation = annotation, KotlinxTypeHandling = typeHandling });

    /// <summary>
    /// Gets the names and members of the generated types.
    /// </summary>
    private static string Summarize(string output)
        => OutputUtils.Summarize(output, TypeRegex(), MemberRegex(), ":");

    [GeneratedRegex(@"^import (\S+)$", RegexOptions.Multiline)]
    private static partial Regex ImportRegex();

    [GeneratedRegex(@"data class (\w+)\(\n(.*?)^\)", RegexOptions.Singleline | RegexOptions.Multiline)]
    private static partial Regex TypeRegex();

    [GeneratedRegex(@"^    val (\S+): ((?:Map<String, )?[^,\n]+),?$", RegexOptions.Multiline)]
    private static partial Regex MemberRegex();
}
