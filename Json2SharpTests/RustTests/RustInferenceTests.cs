using Json2SharpLib;
using Json2SharpLib.Emitters.Abstractions;
using System.Buffers;
using System.Text;
using System.Text.Json;

namespace Json2SharpTests.RustTests;

public sealed class RustInferenceTests
{
    private const string _uuid = "\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"";

    [Theory]
    // Booleans
    [InlineData("true", "bool")]
    // Integers
    [InlineData("0", "i32")]
    [InlineData("-2147483648", "i32")]
    [InlineData("2147483647", "i32")]
    [InlineData("2147483648", "u32")]
    [InlineData("4294967295", "u32")]
    [InlineData("4294967296", "i64")]
    [InlineData("-2147483649", "i64")]
    [InlineData("-9223372036854775808", "i64")]
    [InlineData("9223372036854775808", "u64")]
    [InlineData("18446744073709551615", "u64")]
    [InlineData("18446744073709551616", "u128")]
    [InlineData("340282366920938463463374607431768211455", "u128")]
    [InlineData("-9223372036854775809", "i128")]
    [InlineData("-170141183460469231731687303715884105728", "i128")]
    [InlineData("340282366920938463463374607431768211456", "f64")]
    [InlineData("-170141183460469231731687303715884105729", "f64")]
    [InlineData("-0", "f64")] // serde_json refuses to read this as an integer
    // Fractions and exponents
    [InlineData("1.5", "f32")]
    [InlineData("1e2", "f32")]
    [InlineData("1E2", "f32")]
    [InlineData("-1.5", "f32")]
    [InlineData("1.7976931348623157E+308", "f64")]
    [InlineData("0.123456789", "f64")]
    [InlineData("7.9228162514264337593543950335", "f64")]
    // Date and time with offset
    [InlineData("\"2024-05-19T01:23:10Z\"", "DateTime<FixedOffset>")]
    [InlineData("\"2024-05-19T01:23:10+03:00\"", "DateTime<FixedOffset>")]
    [InlineData("\"2024-05-19T01:23:10.123456789-03:30\"", "DateTime<FixedOffset>")]
    [InlineData("\"2024-05-19T01:23Z\"", "String")]
    [InlineData("\"2024-05-19T01:23:10+24:00\"", "String")]
    [InlineData("\"2024-05-19T01:23:10.1234567891Z\"", "String")]
    [InlineData("\"2024-05-19 01:23:10Z\"", "String")]
    // Date and time without offset
    [InlineData("\"2024-05-19T01:23:10\"", "NaiveDateTime")]
    [InlineData("\"2024-05-19T01:23:10.5\"", "NaiveDateTime")]
    [InlineData("\"2024-05-19T01:23\"", "String")]
    [InlineData("\"2024-05-19 01:23:10\"", "String")]
    [InlineData("\"2024-05-19T24:00:00\"", "String")]
    // Date only
    [InlineData("\"2024-05-19\"", "NaiveDate")]
    [InlineData("\"2024-02-29\"", "NaiveDate")]
    [InlineData("\"2023-02-29\"", "String")]
    [InlineData("\"2024-05-19\\n\"", "String")]
    // Other strings
    [InlineData(_uuid, "Uuid")]
    [InlineData("\"6c33ac26953b46bf8a5da34e1b99e5df\"", "String")]
    [InlineData("\"00:00:01\"", "String")]
    [InlineData("\"\"", "String")]
    // Null and empty values
    [InlineData("null", "Option<serde_json::Value>")]
    [InlineData("{}", "serde_json::Value")]
    [InlineData("[]", "Vec<serde_json::Value>")]
    // Arrays
    [InlineData("[1]", "Vec<i32>")]
    [InlineData("[[1, 2], [3, 4]]", "Vec<Vec<i32>>")]
    [InlineData("[[[true]]]", "Vec<Vec<Vec<bool>>>")]
    [InlineData("[[{\"a\": 1}]]", "Vec<Vec<V>>")]
    internal void TypeMappingTest(string value, string expectedType)
        => Assert.Equal(expectedType, RustTestUtils.GetFieldType(RustTestUtils.Parse($$"""{"v":{{value}}}"""), "v"));

    // Each sample is tested as an element of an array and as a field of sibling objects.
    [Theory]
    // Null
    [InlineData("Option<i32>", "1", "null")]
    [InlineData("Option<i32>", "null", "1", "null")]
    [InlineData("Option<serde_json::Value>", "null", "null")]
    [InlineData("Option<Vec<i32>>", "[1]", "null")]
    [InlineData("Vec<Option<i32>>", "[1, null]", "[2]")]
    // Integers
    [InlineData("u32", "1", "3000000000")]
    [InlineData("i64", "-1", "3000000000")]
    [InlineData("i64", "-1", "9223372036854775807")]
    [InlineData("u64", "1", "18446744073709551615")]
    [InlineData("i128", "-1", "18446744073709551615")]
    [InlineData("f64", "-1", "340282366920938463463374607431768211455")]
    // Integers with fractions
    [InlineData("f32", "1", "2.5")]
    [InlineData("f32", "-16777216", "2.5", "16777216")]
    [InlineData("f64", "16777217", "2.5")]
    [InlineData("f64", "2.5", "-16777217")]
    [InlineData("f64", "1", "0.123456789")]
    [InlineData("f64", "1.5", "0.123456789")]
    // Strings
    [InlineData("Uuid", _uuid, _uuid)]
    [InlineData("String", _uuid, "\"text\"")]
    [InlineData("String", "\"text\"", _uuid)]
    [InlineData("NaiveDate", "\"2024-05-19\"", "\"2025-05-19\"")]
    [InlineData("String", "\"2024-05-19\"", "\"2024-05-19T01:23:10Z\"")]
    [InlineData("String", "\"2024-05-19T01:23:10\"", "\"2024-05-19T01:23:10Z\"")]
    [InlineData("String", "\"2024-05-19\"", "\"2024-05-19T01:23:10Z\"", "\"2024-05-19\"")]
    // Objects
    [InlineData("serde_json::Value", "{}", "{}")]
    [InlineData("Option<serde_json::Value>", "{}", "null")]
    [InlineData("Option<V>", "null", "{\"a\": 1}")]
    // Arrays
    [InlineData("Vec<i64>", "[1]", "[-1, 3000000000]")]
    [InlineData("Vec<i32>", "[]", "[1]")]
    [InlineData("Vec<serde_json::Value>", "[]", "[]")]
    [InlineData("Vec<serde_json::Value>", "[1]", "[\"a\"]")]
    // Different kinds
    [InlineData("serde_json::Value", "1", "\"a\"")]
    [InlineData("serde_json::Value", "{\"a\": 1}", "[1]")]
    [InlineData("serde_json::Value", "{}", "true")]
    [InlineData("Option<serde_json::Value>", "1", "\"a\"", "null")]
    internal void ReconciliationTest(string expectedType, params string[] samples)
    {
        var array = RustTestUtils.Parse($$"""{"v":[{{string.Join(',', samples)}}]}""");
        var siblings = RustTestUtils.Parse($"[{string.Join(',', samples.Select(x => $$"""{"v":{{x}}}"""))}]");
        var repeated = RustTestUtils.Parse($$"""{{{string.Join(',', samples.Select(x => $"\"v\":{x}"))}}}""");

        Assert.Equal($"Vec<{expectedType}>", RustTestUtils.GetFieldType(array, "v"));
        Assert.Equal(expectedType, RustTestUtils.GetFieldType(siblings, "v"));
        Assert.Equal(expectedType, RustTestUtils.GetFieldType(repeated, "v"));
    }

    [Fact]
    internal void UnevenObjectsTest()
    {
        const string input = """
            {
                "groups": [
                    [ { "id": 1, "ratio": 1 }, {} ],
                    [],
                    [ { "id": -3000000000, "tag": { "x": 1 } }, null ],
                    [ { "id": null, "ratio": 0.5, "tag": { "x": 2, "y": [ null ] } } ]
                ]
            }
            """;

        const string expectedOutput = """
            use serde::{Deserialize, Serialize};

            #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
            pub struct Root {
                pub groups: Vec<Vec<Option<Groups>>>,
            }

            #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
            pub struct Groups {
                pub id: Option<i64>,
                pub ratio: Option<f32>,
                pub tag: Option<Tag>,
            }

            #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
            pub struct Tag {
                pub x: i32,
                pub y: Option<Vec<Option<serde_json::Value>>>,
            }
            """;

        RustTestUtils.AssertOutput(expectedOutput, RustTestUtils.Parse(input));
    }

    [Fact]
    internal void RootArrayTest()
    {
        const string input = """[{"id":1,"name":"a","v":null},{"id":3000000000,"v":{"x":1}},{}]""";
        const string expectedOutput = """
            use serde::{Deserialize, Serialize};

            #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
            pub struct Root {
                pub id: Option<u32>,
                pub name: Option<String>,
                pub v: Option<V>,
            }

            #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
            pub struct V {
                pub x: i32,
            }
            """;

        var options = RustTestUtils.ToOptions();
        var bytes = Encoding.UTF8.GetBytes(input);
        using var stream = new MemoryStream(bytes);

        RustTestUtils.AssertOutput(expectedOutput, Json2Sharp.Parse(input, options));
        RustTestUtils.AssertOutput(expectedOutput, Json2Sharp.Parse(stream, options));
        RustTestUtils.AssertOutput(expectedOutput, Json2Sharp.Parse(input.AsMemory(), options));
        RustTestUtils.AssertOutput(expectedOutput, Json2Sharp.Parse(new ReadOnlyMemory<byte>(bytes), options));
        RustTestUtils.AssertOutput(expectedOutput, Json2Sharp.Parse(new ReadOnlySequence<byte>(bytes), options));
    }

    [Fact]
    internal void CustomEmitterReceivesFirstObjectTest()
        => Assert.Equal("""Root: {"id":1}""", Json2Sharp.Parse("""[{"id":1},{"id":2}]""", new RawTextEmitter()));

    private sealed class RawTextEmitter : ICodeEmitter
    {
        public string Parse(string objectName, JsonElement jsonElement)
            => $"{objectName}: {jsonElement.GetRawText()}";
    }
}
