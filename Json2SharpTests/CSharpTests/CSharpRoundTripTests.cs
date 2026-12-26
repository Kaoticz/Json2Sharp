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
        var differences = GetDifferences(expected.RootElement, actual.RootElement, GetKeys(expected.RootElement).ToHashSet(), "$").ToArray();

        Assert.True(differences.Length is 0, $"{string.Join('\n', differences)}\n\n{output}\n\n{code}");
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

        Assert.Equal(areEqual, !GetDifferences(expected.RootElement, actual.RootElement, GetKeys(expected.RootElement).ToHashSet(), "$").Any());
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
    /// Compares JSON data by its meaning. The order of the keys and the format of the values are ignored.
    /// </summary>
    /// <param name="expected">The original data.</param>
    /// <param name="actual">The data written by the generated types.</param>
    /// <param name="keys">All keys in the original data. They can be written as <see langword="null"/> by objects that don't have them.</param>
    /// <param name="path">The location of the data.</param>
    /// <returns>The differences.</returns>
    private static IEnumerable<string> GetDifferences(JsonElement expected, JsonElement actual, IReadOnlySet<string> keys, string path)
    {
        if (expected.ValueKind is JsonValueKind.Object && actual.ValueKind is JsonValueKind.Object)
        {
            foreach (var property in expected.EnumerateObject())
            {
                if (!actual.TryGetProperty(property.Name, out var value))
                    yield return $"{path}: the key \"{property.Name}\" is missing.";
                else
                {
                    foreach (var difference in GetDifferences(property.Value, value, keys, $"{path}.{property.Name}"))
                        yield return difference;
                }
            }

            foreach (var property in actual.EnumerateObject().Where(x => !expected.TryGetProperty(x.Name, out _)))
            {
                if (property.Value.ValueKind is not JsonValueKind.Null || !keys.Contains(property.Name))
                    yield return $"{path}: the key \"{property.Name}\" was added.";
            }
        }
        else if (expected.ValueKind is JsonValueKind.Array && actual.ValueKind is JsonValueKind.Array && expected.GetArrayLength() == actual.GetArrayLength())
        {
            foreach (var difference in expected.EnumerateArray().Zip(actual.EnumerateArray()).SelectMany((x, y) => GetDifferences(x.First, x.Second, keys, $"{path}[{y}]")))
                yield return difference;
        }
        else if (!IsSameValue(expected, actual))
            yield return $"{path}: expected {expected.GetRawText()}, but got {actual.GetRawText()}.";
    }

    /// <summary>
    /// Checks if two plain values are the same. Numbers are compared by value and dates by instant.
    /// </summary>
    private static bool IsSameValue(JsonElement expected, JsonElement actual)
    {
        if (expected.ValueKind != actual.ValueKind)
            return false;

        return expected.ValueKind switch
        {
            JsonValueKind.Number when TryGetInteger(expected, out var x) && TryGetInteger(actual, out var y) => x == y,
            JsonValueKind.Number when expected.TryGetDecimal(out var x) && actual.TryGetDecimal(out var y) => x == y,
            JsonValueKind.Number => expected.GetDouble().Equals(actual.GetDouble()),
            JsonValueKind.String when expected.TryGetDateTimeOffset(out var x) && actual.TryGetDateTimeOffset(out var y) => x == y,
            JsonValueKind.String => expected.GetString() == actual.GetString(),
            JsonValueKind.True or JsonValueKind.False or JsonValueKind.Null => true,
            _ => false
        };

        static bool TryGetInteger(JsonElement element, out BigInteger value)
            => BigInteger.TryParse(element.GetRawText(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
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
