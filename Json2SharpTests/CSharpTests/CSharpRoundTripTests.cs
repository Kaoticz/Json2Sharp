using Json2SharpLib.Enums;
using Newtonsoft.Json;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Json2SharpTests.CSharpTests;

/// <summary>
/// Reads JSON data with the generated types, writes it back, and compares the result with the original data.
/// </summary>
/// <remarks>Types without serialization attributes are not tested, because their names don't match the ones in the JSON data.</remarks>
public sealed class CSharpRoundTripTests
{
    private static readonly JsonSerializerOptions _serializerOptions = new() { Converters = { new BigIntegerConverter() } };

    /// <summary>
    /// Inputs that are not in the test data.
    /// </summary>
    private static readonly Dictionary<string, string> _extraInputs = new()
    {
        ["MissingKeys"] = """{"xs":[{"id":1,"tag":{"x":1},"at":"2024-05-19T01:23:10+02:00"},{"id":2,"list":[1,null]},{}],"y":{"id":3}}""",
        ["NullKeys"] = """{"xs":[{"id":1,"tag":{"x":1},"list":null},{"id":null,"tag":null,"list":[{"a":null},null]}],"y":null}""",
        ["MissingAndNullKeys"] = """[{"id":1,"name":null},{"id":null},{"name":"a","ratio":0.5},{"flag":true}]""",
        ["NestedArrays"] = """{"grid":[[1,2],[]],"objects":[[{"a":1}],[{"a":null},null],null],"mixed":[1,"a",[true],{"b":2.5}]}""",
        ["Values"] = """{"negative":-18446744073709551616,"huge":123456789012345678901234567890123456789012,"duration":"-1.02:03:04.5000000","text":"a\"b\\c\n\u00e9","small":1E-7}""",
        ["Fractions"] = """{"a":123456.789,"b":1234567.89,"c":-122.41941550,"d":0.12345678901234567890,"e":[9007199254740993,0.5],"f":1.5e-7}""",
        ["DigitTexts"] = """{"zip":"12345","phone":"5551234","negative":"-5","version":"1.2","time":"12:30:00","long":"1.02:03:04.5000000"}""",
        ["Durations"] = """{"min":"-10675199.02:48:05.4775808","max":"10675199.02:48:05.4775807","tick":"00:00:00.0000001","day":"23:59:59.9999999","zero":"00:00:00","days":["1.00:00:00",null],"clock":"10:30","ratio":"16:9","long":"24:00:00","iso":"PT1H30M"}""",
        ["Dictionaries"] = """{"a":{"2024-05-19":{"x":1,"y":null},"2024-05-20T10:00:00+02:00":{"x":2}},"b":[{"1":[1,null]},null,{"-2":[]}],"c":{"1":{"2":{"3":"2024-05-19T01:23:10Z"}},"2":null},"d":[{"e":{"1":1.5}},{"e":null},{}]}""",
        ["EscapedNames"] = """{"a\"b":1,"c\\d":{"e\nf":2},"\u00e9":3,"":4}"""
    };

    public static MatrixTheoryData<string, CSharpObjectType, CSharpSetterType, CSharpSerializationAttribute> Data
        => new(
            TestCase.ReadAll().Select(x => x.Name).Concat(_extraInputs.Keys),
            Enum.GetValues<CSharpObjectType>(),
            Enum.GetValues<CSharpSetterType>(),
            [CSharpSerializationAttribute.SystemTextJson, CSharpSerializationAttribute.NewtonsoftJson]
        );

    [Theory]
    [MemberData(nameof(Data))]
    internal void RoundTripTest(string name, CSharpObjectType type, CSharpSetterType setter, CSharpSerializationAttribute attribute)
    {
        var testCase = _extraInputs.TryGetValue(name, out var input) ? TestCase.FromJson(name, input) : TestCase.Read(name);
        var code = CSharpTestUtils.Parse(
            testCase.Input,
            new() { TargetType = type, SetterType = setter, SerializationAttribute = attribute, TypeNameHandler = testCase.TypeNameHandler },
            testCase.ObjectName
        );

        using var expected = JsonDocument.Parse(testCase.Input);
        var rootType = Load(code).GetType(testCase.ObjectName, true)!;

        if (expected.RootElement.ValueKind is JsonValueKind.Array)
            rootType = rootType.MakeArrayType();

        var output = (attribute is CSharpSerializationAttribute.SystemTextJson)
            ? System.Text.Json.JsonSerializer.Serialize(System.Text.Json.JsonSerializer.Deserialize(testCase.Input, rootType, _serializerOptions), rootType, _serializerOptions)
            : JsonConvert.SerializeObject(JsonConvert.DeserializeObject(testCase.Input, rootType));

        // The comparison below reads numbers as decimals, which would hide the loss of the digits they don't have.
        if (name is "Fractions")
            Assert.All(["123456.789", "1234567.89", "-122.4194155", "0.1234567890123456789", "9007199254740993"], x => Assert.Contains(x, output));

        using var actual = JsonDocument.Parse(output);
        var differences = JsonComparison.GetDifferences(expected.RootElement, actual.RootElement, GetKeys(expected.RootElement).ToHashSet(), "$").ToArray();

        Assert.True(differences.Length is 0, $"{string.Join('\n', differences)}\n\n{output}\n\n{code}");
    }

    [Theory]
    // These are not written back with the same text
    [InlineData("01:30:00.5")]
    [InlineData("0.01:30:00")]
    [InlineData("00000001.01:30:00.123456")]
    [InlineData("-00:00:00")]
    internal void DurationTest(string text)
    {
        var input = $$"""{"v":"{{text}}"}""";
        var expected = TimeSpan.Parse(text, CultureInfo.InvariantCulture);

        Assert.Equal(expected, Read(CSharpSerializationAttribute.SystemTextJson, x => System.Text.Json.JsonSerializer.Deserialize(input, x)));
        Assert.Equal(expected, Read(CSharpSerializationAttribute.NewtonsoftJson, x => JsonConvert.DeserializeObject(input, x)));

        object? Read(CSharpSerializationAttribute attribute, Func<Type, object?> deserialize)
        {
            var type = Load(CSharpTestUtils.Parse(input, new() { SerializationAttribute = attribute })).GetType("Root", true)!;
            return type.GetProperty("V")!.GetValue(deserialize(type));
        }
    }

    [Theory]
    [InlineData("""{"a":1,"b":[1.0,"x"]}""", """{ "b": [1, "x"], "a": 1e0 }""", true)]
    [InlineData("""{"a":"2024-05-19T01:23:10Z"}""", """{"a":"2024-05-19T03:23:10+02:00"}""", true)]
    [InlineData("""[{"a":1,"b":2},{"a":1}]""", """[{"a":1,"b":2},{"a":1,"b":null}]""", true)]
    [InlineData("""[{"a":1,"b":2},{"a":1}]""", """[{"a":1,"b":2},{"a":1,"b":0}]""", false)]
    [InlineData("""{"a":1}""", """{"a":1,"A":null}""", false)]
    [InlineData("""{"a":1}""", """{"A":1}""", false)]
    [InlineData("""{"a":null}""", "{}", false)]
    [InlineData("""{"a":null}""", """{"a":0}""", false)]
    [InlineData("""{"a":[1,2]}""", """{"a":[1]}""", false)]
    [InlineData("""{"a":[1,2]}""", """{"a":[2,1]}""", false)]
    [InlineData("""{"a":18446744073709551616}""", """{"a":18446744073709551617}""", false)]
    [InlineData("""{"a":"x"}""", """{"a":"y"}""", false)]
    [InlineData("""{"a":true}""", """{"a":false}""", false)]
    internal void ComparisonTest(string expectedJson, string actualJson, bool areEqual)
    {
        using var expected = JsonDocument.Parse(expectedJson);
        using var actual = JsonDocument.Parse(actualJson);

        Assert.Equal(areEqual, !JsonComparison.GetDifferences(expected.RootElement, actual.RootElement, GetKeys(expected.RootElement).ToHashSet(), "$").Any());
    }

    [Fact]
    internal void DateTextComparisonTest()
    {
        using var expected = JsonDocument.Parse("\"2024-05-19T01:23:10Z\"");
        using var actual = JsonDocument.Parse("\"2024-05-19T03:23:10+02:00\"");

        Assert.Empty(JsonComparison.GetDifferences(expected.RootElement, actual.RootElement, new HashSet<string>(), "$"));
        Assert.Single(JsonComparison.GetDifferences(expected.RootElement, actual.RootElement, new HashSet<string>(), "$", false));
    }

    /// <summary>
    /// Compiles and loads code.
    /// </summary>
    private static Assembly Load(string code)
    {
        using var stream = new MemoryStream();
        var result = CSharpCompiler.Compile([("Generated.cs", code)]).Emit(stream, cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(result.Success, $"{string.Join('\n', result.Diagnostics)}\n\n{code}");
        return Assembly.Load(stream.ToArray());
    }

    /// <summary>
    /// Gets all keys used in the JSON data.
    /// </summary>
    private static IEnumerable<string> GetKeys(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Object => element.EnumerateObject().SelectMany(x => GetKeys(x.Value).Prepend(x.Name)),
            JsonValueKind.Array => element.EnumerateArray().SelectMany(GetKeys),
            _ => []
        };
    }

    /// <summary>
    /// Reads and writes big integers as JSON numbers.
    /// </summary>
    /// <remarks>
    /// System.Text.Json has no built-in support for <see cref="BigInteger"/>, so users need a converter like this one.
    /// It is only a limitation of the serializer. The type itself is the right one for the value.
    /// </remarks>
    private sealed class BigIntegerConverter : System.Text.Json.Serialization.JsonConverter<BigInteger>
    {
        public override BigInteger Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            return BigInteger.Parse(document.RootElement.GetRawText(), CultureInfo.InvariantCulture);
        }

        public override void Write(Utf8JsonWriter writer, BigInteger value, JsonSerializerOptions options)
            => writer.WriteRawValue(value.ToString(CultureInfo.InvariantCulture));
    }
}
