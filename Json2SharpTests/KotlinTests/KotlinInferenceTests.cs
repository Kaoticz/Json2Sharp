using Json2SharpLib;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using System.Text.RegularExpressions;

namespace Json2SharpTests.KotlinTests;

public sealed partial class KotlinInferenceTests
{
    private const string _guid = "\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"";
    private const string _date = "\"2024-05-19T01:23:10Z\"";

    [Theory]
    // Nested arrays
    [InlineData("List<List<Int>>", "[[1,2],[3,4]]")]
    [InlineData("List<List<V>>", """[[{"a":1}],[]]""")]
    [InlineData("List<List<Any>>", "[[],[]]")]
    // Nullability at each level
    [InlineData("List<List<Int?>>", "[[1,null]]")]
    [InlineData("List<List<Int>?>", "[[1],null]")]
    [InlineData("List<List<V?>?>", """[null,[{"a":1},null]]""")]
    // Integers
    [InlineData("List<Long>", "[1,3000000000]")]
    [InlineData("List<Long>", "[3000000000,-1]")]
    [InlineData("Long", "9223372036854775807")]
    [InlineData("BigInteger", "9223372036854775808")]
    [InlineData("BigInteger", "18446744073709551615")]
    [InlineData("BigInteger", "-18446744073709551616")]
    // Fractions
    [InlineData("List<Float>", "[1,2.5]")]
    [InlineData("List<Double>", "[2.5,16777217]")]
    [InlineData("List<Double>", "[1,7.9228162514264337593543950335]")]
    // Strings
    [InlineData("List<UUID>", $"[{_guid},{_guid}]")]
    [InlineData("List<String>", $"[{_guid},\"text\"]")]
    [InlineData("List<String>", $"[\"text\",{_date}]")]
    // Different kinds
    [InlineData("List<Any?>", """[1,"a",null]""")]
    // Empty objects
    [InlineData("List<Any>", "[{},{}]")]
    [InlineData("List<V>", """[{},{"a":1}]""")]
    internal void TypeTest(string expectedType, string value)
        => Assert.Contains($"Root{{v:{expectedType}}}", Summarize(Parse($$"""{"v":{{value}}}""")));

    [Theory]
    // Nullable, but always present
    [InlineData("""{"xs":[{"id":1,"v":null},{"id":3000000000,"v":"x"}]}""", "Xs{id:Long,v:String?}")]
    // Missing
    [InlineData("""{"xs":[{"id":3000000000,"v":"x"},{"id":1}]}""", "Xs{id:Long,v:String? = null}")]
    [InlineData("""{"xs":[{"id":1},{"id":1,"v":[1,null]},{"id":1,"v":null}]}""", "Xs{id:Int,v:List<Int?>? = null}")]
    internal void MergedObjectsTest(string input, string expectedType)
        => Assert.EndsWith(expectedType, Summarize(Parse(input)));

    [Theory]
    // Different types with the same name
    [InlineData("""{"a":{"item":{"x":1}},"b":{"item":{"y":2}}}""", "Root{a:A,b:B} A{item:Item} Item{x:Int} B{item:BItem} BItem{y:Int}")]
    // Identical types are shared
    [InlineData("""{"a":{"item":{"x":1,"y":2}},"b":{"item":[{"y":3,"x":4}]}}""", "Root{a:A,b:B} A{item:Item} Item{x:Int,y:Int} B{item:List<Item>}")]
    // Missing keys have a default value, so they are not the same as null
    [InlineData(
        """{"a":{"item":[{"x":1},{}]},"b":{"item":[{"x":1},{"x":null}]}}""",
        "Root{a:A,b:B} A{item:List<Item>} Item{x:Int? = null} B{item:List<BItem>} BItem{x:Int?}"
    )]
    // Root and reserved names
    [InlineData("""{"string":{"x":1},"root":{"z":1}}""", "Root{string:RootString,root:RootRoot} RootString{x:Int} RootRoot{z:Int}")]
    [InlineData("""{"any":{"x":1},"serial_name":[{"x":1}]}""", "Root{any:RootAny,serialName:List<RootSerialName>} RootAny{x:Int} RootSerialName{x:Int}")]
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
    [InlineData("""{"v":[["00:00:01"]]}""", "java.time.Duration")]
    [InlineData("""{"v":[18446744073709551616]}""", "java.math.BigInteger")]
    [InlineData("""{"v":[{},{"a":[[9223372036854775808]]}]}""", "java.math.BigInteger")]
    internal void ArrayImportTest(string input, string expectedImport)
        => Assert.StartsWith($"import {expectedImport}\n\ndata class Root(", Parse(input));

    /// <summary>
    /// Converts JSON data to Kotlin, with normalized line endings. There are no annotations by default.
    /// </summary>
    private static string Parse(string input, KotlinSerializationAnnotation annotation = KotlinSerializationAnnotation.NoAnnotation)
    {
        var options = new Json2SharpOptions()
        {
            TargetLanguage = Language.Kotlin,
            KotlinOptions = new Json2SharpKotlinOptions() { SerializationAnnotation = annotation }
        };

        return Json2Sharp.Parse("Root", input, options).ReplaceLineEndings("\n");
    }

    /// <summary>
    /// Gets the names and members of the generated types.
    /// </summary>
    private static string Summarize(string output)
    {
        return string.Join(
            ' ',
            TypeRegex().Matches(output).Select(x => $"{x.Groups[1].Value}{{{string.Join(',', MemberRegex().Matches(x.Groups[2].Value).Select(y => $"{y.Groups[1].Value}:{y.Groups[2].Value}"))}}}")
        );
    }

    [GeneratedRegex(@"data class (\w+)\(\n(.*?)^\)", RegexOptions.Singleline | RegexOptions.Multiline)]
    private static partial Regex TypeRegex();

    [GeneratedRegex(@"^    val (\S+): ([^,\n]+),?$", RegexOptions.Multiline)]
    private static partial Regex MemberRegex();
}
