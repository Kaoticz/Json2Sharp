using Json2SharpLib;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.RustTests;

/// <summary>
/// Tests the code that depends on the serialization framework.
/// </summary>
public sealed class RustFrameworkTests
{
    private const RustDerives _allDerives = RustDerives.Debug | RustDerives.Clone | RustDerives.PartialEq | RustDerives.Eq | RustDerives.Hash | RustDerives.Default;
    private const string _uuid = "\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"";
    private const string _miniserdeValue = "miniserde::json::Value";
    private const string _any = "Box<dyn std::any::Any>";

    [Theory]
    // Integers
    [InlineData("2147483647", "i32", "i32")]
    [InlineData("2147483648", "u32", "u32")]
    [InlineData("4294967296", "i64", "i64")]
    [InlineData("-9223372036854775808", "i64", "i64")]
    [InlineData("-9223372036854775809", "f64", "i128")]
    [InlineData("9223372036854775807", "i64", "i64")]
    [InlineData("9223372036854775808", "u64", "u64")]
    [InlineData("18446744073709551615", "u64", "u64")]
    [InlineData("18446744073709551616", "f64", "u128")]
    [InlineData("340282366920938463463374607431768211456", "f64", "f64")]
    [InlineData("-0", "f64", "f64")]
    [InlineData("1.5", "f64", "f64")]
    // Text
    [InlineData("\"2024-05-19\"", "String", "NaiveDate")]
    [InlineData("\"2024-05-19T01:23:10\"", "String", "NaiveDateTime")]
    [InlineData("\"2024-05-19T01:23:10Z\"", "String", "DateTime<FixedOffset>")]
    [InlineData(_uuid, "String", "Uuid")]
    [InlineData("\"text\"", "String", "String")]
    // Unknown types
    [InlineData("null", $"Option<{_miniserdeValue}>", $"Option<{_any}>")]
    [InlineData("{}", _miniserdeValue, _any)]
    [InlineData("[]", $"Vec<{_miniserdeValue}>", $"Vec<{_any}>")]
    [InlineData("""{"1":[]}""", $"HashMap<String, Vec<{_miniserdeValue}>>", $"HashMap<String, Vec<{_any}>>")]
    // Values that must be reconciled
    [InlineData($"[\"2024-05-19\",{_uuid}]", "Vec<String>", "Vec<String>")]
    [InlineData($"[{_uuid},null]", "Vec<Option<String>>", "Vec<Option<Uuid>>")]
    [InlineData("[-1,3000000000]", "Vec<i64>", "Vec<i64>")]
    [InlineData("[-1,18446744073709551615]", "Vec<f64>", "Vec<i128>")]
    [InlineData("[1,18446744073709551616]", "Vec<f64>", "Vec<u128>")]
    [InlineData("[1,\"a\"]", $"Vec<{_miniserdeValue}>", $"Vec<{_any}>")]
    internal void TypeMappingTest(string value, string expectedMiniserdeType, string expectedPlainType)
    {
        var input = $$"""{"v":{{value}}}""";

        Assert.Equal(expectedMiniserdeType, RustTestUtils.GetFieldType(Parse(input, RustSerializationFramework.Miniserde), "v"));
        Assert.Equal(expectedPlainType, RustTestUtils.GetFieldType(Parse(input, RustSerializationFramework.None), "v"));
    }

    [Theory]
    [InlineData("""{"v":{}}""")]
    [InlineData("""{"v":null}""")]
    [InlineData("""{"v":[[]]}""")]
    [InlineData("""{"v":{"1":{}}}""")]
    [InlineData("""{"v":{"a":{"b":[null]}}}""")]
    internal void UnknownTypeDerivesTest(string value)
    {
        var input = $$$"""{"parent":{{{value}}},"other":{"x":1}}""";
        var serde = Parse(input, RustSerializationFramework.Serde, _allDerives);
        var miniserde = Parse(input, RustSerializationFramework.Miniserde, _allDerives);
        var plain = Parse(input, RustSerializationFramework.None, _allDerives);

        // Hash is not supported by dictionaries either.
        var serdeHash = (serde.Contains("HashMap<", StringComparison.Ordinal)) ? string.Empty : "Hash, ";

        foreach (var name in new[] { "Root", "Parent" })
        {
            Assert.Equal($"#[derive(Debug, Clone, PartialEq, Eq, {serdeHash}Default, Serialize, Deserialize)]", GetDeriveLine(serde, name));
            Assert.Equal("#[derive(Debug, Clone, Default, Serialize, Deserialize)]", GetDeriveLine(miniserde, name));
            Assert.Equal("#[derive(Debug)]", GetDeriveLine(plain, name));
        }

        // Structs that don't contain the unknown type are not affected.
        Assert.Equal("#[derive(Debug, Clone, PartialEq, Eq, Hash, Default, Serialize, Deserialize)]", GetDeriveLine(serde, "Other"));
        Assert.Equal("#[derive(Debug, Clone, PartialEq, Eq, Hash, Default, Serialize, Deserialize)]", GetDeriveLine(miniserde, "Other"));
        Assert.Equal("#[derive(Debug, Clone, PartialEq, Eq, Hash, Default)]", GetDeriveLine(plain, "Other"));
    }

    [Theory]
    [InlineData(RustSerializationFramework.Serde, "#[derive(PartialEq, Eq, Serialize, Deserialize)]", "#[derive(PartialEq, Eq, Serialize, Deserialize)]")]
    [InlineData(RustSerializationFramework.Miniserde, "#[derive(Serialize, Deserialize)]", "#[derive(PartialEq, Eq, Serialize, Deserialize)]")]
    [InlineData(RustSerializationFramework.None, "", "#[derive(PartialEq, Eq)]")]
    internal void EqDoesNotRestorePartialEqTest(RustSerializationFramework framework, string expectedUnknown, string expectedOther)
    {
        var output = Parse("""{"unknown":{"v":null},"other":{"x":1}}""", framework, RustDerives.Eq);

        Assert.Equal(expectedUnknown, GetDeriveLine(output, "Unknown"));
        Assert.Equal(expectedOther, GetDeriveLine(output, "Other"));
    }

    [Theory]
    [InlineData(RustSerializationFramework.Miniserde, "Debug, Clone, PartialEq, Default, Serialize, Deserialize", "Debug, Clone, PartialEq, Eq, Default, Serialize, Deserialize")]
    [InlineData(RustSerializationFramework.None, "Debug, Clone, PartialEq, Default", "Debug, Clone, PartialEq, Eq, Default")]
    internal void SharedDeriveRulesTest(RustSerializationFramework framework, string expectedFloat, string expectedDictionary)
    {
        var output = Parse("""{"float":{"v":1.5},"dictionary":{"v":{"1":1}}}""", framework, _allDerives);

        Assert.Equal($"#[derive({expectedFloat})]", GetDeriveLine(output, "Float"));
        Assert.Equal($"#[derive({expectedDictionary})]", GetDeriveLine(output, "Dictionary"));
    }

    [Fact]
    internal void MiniserdeOutputTest()
    {
        const string input = """{"fooBar":1,"type":"2024-05-19","map":{"1":1},"any":{"v":null},"other":{"x":1}}""";
        const string expectedOutput = """
            use miniserde::{Deserialize, Serialize};
            use std::collections::HashMap;

            #[derive(Debug, Clone, Serialize, Deserialize)]
            pub struct Root {
                #[serde(rename = "fooBar")]
                pub foo_bar: i32,
                pub r#type: String,
                pub map: HashMap<String, i32>,
                pub any: Any,
                pub other: Other,
            }

            #[derive(Debug, Clone, Serialize, Deserialize)]
            pub struct Any {
                pub v: Option<miniserde::json::Value>,
            }

            #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
            pub struct Other {
                pub x: i32,
            }
            """;

        OutputUtils.AssertOutput(expectedOutput, Parse(input, RustSerializationFramework.Miniserde));
    }

    [Fact]
    internal void PlainOutputWithoutImportsTest()
    {
        const string input = """{"fooBar":1,"foo_bar":2,"any":{"v":null}}""";
        const string expectedOutput = """
            #[derive(Debug, Clone, PartialEq)]
            pub struct Root {
                pub foo_bar: i32,
                pub foo_bar_2: i32,
            }
            """;

        OutputUtils.AssertOutput(expectedOutput, Parse("""{"foo_bar":1,"fooBar":2}""", RustSerializationFramework.None));

        const string expectedUnknownOutput = """
            #[derive(Debug)]
            pub struct Root {
                pub foo_bar: i32,
                pub foo_bar_2: i32,
                pub any: Any,
            }

            #[derive(Debug)]
            pub struct Any {
                pub v: Option<Box<dyn std::any::Any>>,
            }
            """;

        OutputUtils.AssertOutput(expectedUnknownOutput, Parse(input, RustSerializationFramework.None));
    }

    [Fact]
    internal void PlainOutputWithoutDerivesTest()
    {
        const string expectedOutput = """
            pub struct Root {
                pub a: A,
            }

            pub struct A {
                pub x: i32,
            }
            """;

        OutputUtils.AssertOutput(expectedOutput, Parse("""{"a":{"x":1}}""", RustSerializationFramework.None, RustDerives.None));
    }

    [Fact]
    internal void PlainOutputWithImportsTest()
    {
        const string input = $$$"""{"at":"2024-05-19","id":{{{_uuid}}},"map":{"1":1}}""";
        const string expectedOutput = """
            use chrono::NaiveDate;
            use std::collections::HashMap;
            use uuid::Uuid;

            #[derive(Debug, Clone, PartialEq)]
            pub struct Root {
                pub at: NaiveDate,
                pub id: Uuid,
                pub map: HashMap<String, i32>,
            }
            """;

        OutputUtils.AssertOutput(expectedOutput, Parse(input, RustSerializationFramework.None));
    }

    [Theory]
    [InlineData(RustSerializationFramework.Serde, "Box")]
    [InlineData(RustSerializationFramework.Miniserde, "Box")]
    [InlineData(RustSerializationFramework.None, "RootBox")]
    internal void BoxKeyTest(RustSerializationFramework framework, string expectedName)
    {
        var output = Parse("""{"box":{"v":null}}""", framework);

        Assert.Contains($"    pub r#box: {expectedName},\n", output);
        Assert.Contains($"pub struct {expectedName} {{\n", output);
    }

    [Theory]
    [InlineData("Box", RustSerializationFramework.None)]
    [InlineData("miniserde", RustSerializationFramework.Miniserde)]
    internal void ReservedNameTest(string name, RustSerializationFramework reservedBy)
    {
        foreach (var framework in Enum.GetValues<RustSerializationFramework>())
        {
            var rules = Json2Sharp.GetLanguageRules(RustTestUtils.ToOptions(new() { SerializationFramework = framework }));
            Assert.Equal(framework != reservedBy, rules.IsValidTypeName(name));
        }
    }

    /// <summary>
    /// Converts JSON data to Rust structs that use the specified framework.
    /// </summary>
    private static string Parse(string input, RustSerializationFramework framework, RustDerives? derives = null)
    {
        var options = new Json2SharpRustOptions() { SerializationFramework = framework };
        return RustTestUtils.Parse(input, (derives is null) ? options : options with { Derives = derives.Value });
    }

    /// <summary>
    /// Gets the line that comes before the declaration of a struct.
    /// </summary>
    private static string GetDeriveLine(string output, string structName)
    {
        var lines = output.Split('\n');
        var index = Array.IndexOf(lines, $"pub struct {structName} {{");

        Assert.NotEqual(-1, index);

        return (index is 0) ? string.Empty : lines[index - 1];
    }
}
