using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpTests.JavaTests;

public sealed partial class JavaInferenceTests
{
    private const string _guid = "\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"";
    private const string _date = "\"2024-05-19T01:23:10Z\"";

    private static readonly Json2SharpJavaOptions _noAnnotationOptions = new() { SerializationAnnotation = JavaSerializationAnnotation.NoAnnotation };
    private static readonly bool[] _boolValues = [true, false];

    [Theory]
    // Nested arrays
    [InlineData("List<List<Integer>>", "[[1,2],[3,4]]")]
    [InlineData("List<List<VItem>>", """[[{"a":1}],[],null]""")]
    [InlineData("List<List<Object>>", "[[],[]]")]
    // Integers
    [InlineData("List<Long>", "[1,3000000000]")]
    [InlineData("List<Long>", "[3000000000,-1]")]
    [InlineData("Long", "9223372036854775807")]
    [InlineData("BigInteger", "9223372036854775808")]
    [InlineData("BigInteger", "18446744073709551615")]
    [InlineData("BigInteger", "-18446744073709551616")]
    [InlineData("List<BigInteger>", "[1,9223372036854775808]")]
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
    [InlineData("List<LocalDate>", "[null,\"2024-05-19\"]")]
    [InlineData("List<LocalDateTime>", "[\"2024-05-19T01:23\",\"2024-05-19T01:23:10.5\"]")]
    [InlineData("List<Duration>", "[\"PT1H\",\"P1D\"]")]
    // Different kinds of dates and durations
    [InlineData("List<String>", "[\"2024-05-19\",\"2024-05-19T01:23:10\"]")]
    [InlineData("List<String>", $"[\"2024-05-19T01:23:10\",{_date}]")]
    [InlineData("List<String>", $"[\"2024-05-19\",{_date}]")]
    [InlineData("List<String>", "[\"PT1H\",\"01:30:00\",null]")]
    [InlineData("List<String>", "[\"PT1H\",\"text\"]")]
    // Dictionaries
    [InlineData("Map<String, LocalDate>", """{"1":"2024-05-19","2":null}""")]
    [InlineData("Map<String, Duration>", """{"1":"PT1H"}""")]
    // Different kinds
    [InlineData("List<Object>", """[1,"a"]""")]
    // Empty objects
    [InlineData("List<Object>", "[{},{}]")]
    [InlineData("List<VItem>", """[{},{"a":1}]""")]
    internal void TypeTest(string expectedType, string value)
    {
        foreach (var useRecord in _boolValues)
            Assert.Contains($"{expectedType} v", Summarize(Parse($$"""{"v":{{value}}}""", useRecord)));
    }

    [Theory]
    [MemberData(nameof(JvmTextSamples.Data), MemberType = typeof(JvmTextSamples))]
    internal void SpecialTextTest(string text, string expectedType)
    {
        var input = $$"""{"v":{{JsonSerializer.Serialize(text)}}}""";

        foreach (var useRecord in _boolValues)
        {
            var output = Parse(input, useRecord);

            Assert.Equal($"Root{{{expectedType} v}}", Summarize(output));
            Assert.Equal(expectedType is not "String", output.StartsWith($"import java.time.{expectedType};\n\npublic", StringComparison.Ordinal));
        }
    }

    [Theory]
    [InlineData("""{"xs":[{"id":1,"v":null},{"id":3000000000,"v":"x"}]}""")]
    [InlineData("""{"xs":[{"id":3000000000,"v":"x"},{"id":1}]}""")]
    internal void MergedObjectsTest(string input)
    {
        var options = _noAnnotationOptions with { NullabilityAnnotation = JavaNullabilityAnnotation.JSpecify };

        Assert.Contains("    @NonNull Long id,\n    @Nullable String v\n)", Parse(input, true, options));
        Assert.Contains("    @NonNull\n    private Long id;\n\n    @Nullable\n    private String v;\n", Parse(input, false, options));
    }

    [Theory]
    [InlineData("@NonNull List<List<Integer>> v", "[[1,null]]")]
    [InlineData("@Nullable List<List<Integer>> v", "[[1],null]")]
    [InlineData("@Nullable List<Integer> v", "[1,null]")]
    internal void NullableListTest(string expectedComponent, string value)
        => Assert.Contains($"    {expectedComponent}\n", Parse($$"""{"v":{{value}}}""", true, _noAnnotationOptions with { NullabilityAnnotation = JavaNullabilityAnnotation.JSpecify }));

    [Fact]
    internal void SharedTypesTest()
    {
        const string input = """{"a":{"item":[{"x":1}]},"b":{"item":[{"x":1},{"x":null}]}}""";

        foreach (var useRecord in _boolValues)
        {
            // Without annotations, there is no difference between the types.
            Assert.Contains("B{List<ItemItem> item}", Summarize(Parse(input, useRecord)));
            Assert.Contains("private List<BItemItem> item", Parse(input, false, _noAnnotationOptions with { NullabilityAnnotation = JavaNullabilityAnnotation.Lombok }));
        }
    }

    [Theory]
    // Different types with the same name
    [InlineData("""{"a":{"item":{"x":1}},"b":{"item":{"y":2}}}""", "Root{A a,B b} A{Item item} Item{Integer x} B{BItem item} BItem{Integer y}")]
    // Root and reserved names
    [InlineData("""{"string":{"x":1},"root":{"z":1}}""", "Root{RootString string,RootRoot root} RootString{Integer x} RootRoot{Integer z}")]
    [InlineData(
        """{"list":{"x":1},"json_property":{"x":1},"data":{"x":1}}""",
        "Root{RootList list,RootJsonProperty jsonProperty,Data data} RootList{Integer x} RootJsonProperty{Integer x} Data{Integer x}"
    )]
    [InlineData(
        """{"local_date":{"x":1},"local_date_time":{"x":1},"duration":{"x":1}}""",
        "Root{RootLocalDate localDate,RootLocalDateTime localDateTime,RootDuration duration} RootLocalDate{Integer x} RootLocalDateTime{Integer x} RootDuration{Integer x}"
    )]
    // Similar keys
    [InlineData("""{"fooBar":1,"foo_bar":2,"foo_bar2":3}""", "Root{Integer fooBar,Integer fooBar3,Integer fooBar2}")]
    [InlineData("""{"class":1,"Class":2}""", "Root{Integer classValue,Integer classValue2}")]
    // Blank names
    [InlineData("""{"":3,"!!":{"x":1}}""", "Root{Integer field,Type field2} Type{Integer x}")]
    // Members can be named like their type
    [InlineData("""{"a":{"a":1}}""", "Root{A a} A{Integer a}")]
    internal void NamingTest(string input, string expectedSummary)
        => Assert.All(_boolValues, x => Assert.Equal(expectedSummary, Summarize(Parse(input, x))));

    [Theory]
    [InlineData("clone")]
    [InlineData("finalize")]
    [InlineData("getClass")]
    [InlineData("hashCode")]
    [InlineData("notify")]
    [InlineData("notifyAll")]
    [InlineData("toString")]
    [InlineData("wait")]
    internal void ReservedMemberNameTest(string name)
    {
        var input = $$"""{"{{name}}":1}""";

        Assert.Contains($"@JsonProperty(\"{name}\") Integer {name}Value\n", Parse(input, true, new() { SerializationAnnotation = JavaSerializationAnnotation.Jackson }));
        Assert.Equal($"Root{{Integer {name}}}", Summarize(Parse(input, false)));
    }

    [Theory]
    // Different spellings of the same name
    [InlineData("""{"hash_code":1,"hashCode":2}""", "Root{Integer hashCodeValue,Integer hashCodeValue2}")]
    // The new name is also produced by another key
    [InlineData("""{"hashCode":1,"hashCodeValue":2}""", "Root{Integer hashCodeValue,Integer hashCodeValue2}")]
    [InlineData("""{"hash_code":1,"hashCode":2,"hashCodeValue2":3}""", "Root{Integer hashCodeValue,Integer hashCodeValue3,Integer hashCodeValue2}")]
    // Nested types and merged objects
    [InlineData("""{"a":{"wait":1}}""", "Root{A a} A{Integer waitValue}")]
    [InlineData("""{"xs":[{"wait":1},{"notify":2}]}""", "Root{List<XsItem> xs} XsItem{Integer waitValue,Integer notifyValue}")]
    // Valid names
    [InlineData("""{"equals":1,"root":2}""", "Root{Integer equals,Integer root}")]
    internal void RepeatedReservedMemberNameTest(string input, string expectedSummary)
        => Assert.Equal(expectedSummary, Summarize(Parse(input, true)));

    [Fact]
    internal void RepeatedReservedMemberKeyTest()
    {
        var output = Parse("""{"hashCode":1,"hashCodeValue":2}""", true, new() { SerializationAnnotation = JavaSerializationAnnotation.Jackson });

        Assert.Contains("@JsonProperty(\"hashCode\") Integer hashCodeValue,\n", output);
        Assert.Contains("@JsonProperty(\"hashCodeValue\") Integer hashCodeValue2\n", output);
    }

    [Theory]
    [InlineData("get", """{"fooBar":1,"foo_bar":2}""", "FooBar", "FooBar2")]
    [InlineData("set", """{"fooBar":1,"foo_bar":2}""", "FooBar", "FooBar2")]
    // These fields are different, but their accessors would have the same name
    [InlineData("get", """{"fooBAR":1,"foobar":2,"foobar2":3}""", "Foobar", "Foobar3", "Foobar2")]
    // "getClass" is a method of all objects
    [InlineData("get", """{"cLASS":1}""", "Class2")]
    internal void AccessorTest(string prefix, string input, params string[] expectedNames)
        => Assert.Equal(expectedNames, Regex.Matches(Parse(input, false), $@" {prefix}(\w+)\(").Select(x => x.Groups[1].Value));

    [Theory]
    [InlineData("""{"a\"b":1}""", """a\"b""")]
    [InlineData("""{"a\\u0041":1}""", """a\\u0041""")]
    [InlineData("""{"a\nb\r\t":1}""", """a\nb\r\t""")]
    [InlineData("""{"a\u0001b\u2028":1}""", """a\u0001b\u2028""")]
    internal void EscapingTest(string input, string expectedKey)
    {
        foreach (var useRecord in _boolValues)
        {
            Assert.Contains($"@JsonProperty(\"{expectedKey}\")", Parse(input, useRecord, new() { SerializationAnnotation = JavaSerializationAnnotation.Jackson }));
            Assert.Contains($"@SerializedName(\"{expectedKey}\")", Parse(input, useRecord, new() { SerializationAnnotation = JavaSerializationAnnotation.Gson }));
            Assert.Contains($"@Json(name = \"{expectedKey}\")", Parse(input, useRecord, new() { SerializationAnnotation = JavaSerializationAnnotation.Moshi }));
        }
    }

    [Theory]
    [InlineData("""{"v":[[18446744073709551616]]}""", "java.math.BigInteger")]
    [InlineData($$"""{"v":[{{_date}}]}""", "java.time.OffsetDateTime")]
    [InlineData("""{"v":[["2024-05-19"]]}""", "java.time.LocalDate")]
    [InlineData("""{"v":[["2024-05-19T01:23:10"]]}""", "java.time.LocalDateTime")]
    [InlineData("""{"v":[["PT1S"]]}""", "java.time.Duration")]
    [InlineData($$"""{"v":[{},{"a":[[{{_guid}}]]}]}""", "java.util.UUID")]
    internal void ArrayImportTest(string input, string expectedImport)
    {
        foreach (var useRecord in _boolValues)
        {
            var output = Parse(input, useRecord);

            Assert.Contains($"import {expectedImport};\n", output);
            Assert.Contains("import java.util.List;\n", output);
            Assert.Equal(!useRecord, output.Contains("import java.util.ArrayList;\n", StringComparison.Ordinal));
        }
    }

    [Fact]
    internal void UnusedImportTest()
        => Assert.DoesNotContain("import java.util.UUID", Parse($$"""{"v":[{{_guid}},"text"]}""", true));

    [Theory]
    [InlineData("""{"data":{"x":1}}""", true)]
    [InlineData("""{"a":{"data":{"x":1}},"b":1}""", true)]
    [InlineData("""{"data":[{}]}""", false)]
    internal void LombokDataTest(string input, bool usesFullName)
    {
        var output = Parse(input, false, _noAnnotationOptions with { NullabilityAnnotation = JavaNullabilityAnnotation.Lombok });

        Assert.Equal(usesFullName, output.Contains("@lombok.Data\n", StringComparison.Ordinal));
        Assert.Equal(!usesFullName, output.Contains("import lombok.Data;\n", StringComparison.Ordinal));
        Assert.Equal(!usesFullName, output.Contains("@Data\n", StringComparison.Ordinal));
    }

    /// <summary>
    /// Converts JSON data to Java, with normalized line endings. There are no annotations by default.
    /// </summary>
    private static string Parse(string input, bool useRecord, Json2SharpJavaOptions? options = null)
        => JavaTestUtils.Parse(input, (options ?? _noAnnotationOptions) with { UseRecord = useRecord });

    /// <summary>
    /// Gets the names and members of the generated types.
    /// </summary>
    private static string Summarize(string output)
        => OutputUtils.Summarize(output, TypeRegex(), MemberRegex(), " ");

    [GeneratedRegex(@"(?:record|class) (\w+) ?[({]\n(.*?)^[)}]", RegexOptions.Singleline | RegexOptions.Multiline)]
    private static partial Regex TypeRegex();

    [GeneratedRegex(@"^    (?:private )?((?:Map<String, \S+|\S+) \w+)(?:,$|$|;$| = new)", RegexOptions.Multiline)]
    private static partial Regex MemberRegex();
}
