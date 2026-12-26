namespace Json2SharpTests.GoTests;

public sealed class GoInferenceTests
{
    private const string _uuid = "\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"";

    [Theory]
    // Booleans
    [InlineData("true", "bool")]
    // Integers
    [InlineData("0", "int")]
    [InlineData("-0", "int")]
    [InlineData("-9223372036854775808", "int")]
    [InlineData("9223372036854775807", "int")]
    [InlineData("9223372036854775808", "uint64")]
    [InlineData("18446744073709551615", "uint64")]
    [InlineData("18446744073709551616", "float64")]
    [InlineData("-9223372036854775809", "float64")]
    // Fractions and exponents
    [InlineData("1.5", "float64")]
    [InlineData("1.0", "float64")]
    [InlineData("1e2", "float64")]
    [InlineData("-1E2", "float64")]
    // Timestamps
    [InlineData("\"2024-05-19T01:23:10Z\"", "time.Time")]
    [InlineData("\"2024-02-29T23:59:59Z\"", "time.Time")]
    [InlineData("\"2024-05-19T01:23:10+03:00\"", "time.Time")]
    [InlineData("\"2024-05-19T01:23:10-00:00\"", "time.Time")]
    [InlineData("\"2024-05-19T01:23:10+23:59\"", "time.Time")]
    [InlineData("\"2024-05-19T01:23:10.1Z\"", "time.Time")]
    [InlineData("\"2024-05-19T01:23:10.123456789-03:30\"", "time.Time")]
    // Dates that Go cannot read as timestamps
    [InlineData("\"2024-05-19\"", "string")]
    [InlineData("\"2024-05-19T01:23:10\"", "string")]
    [InlineData("\"2024-05-19T01:23Z\"", "string")]
    [InlineData("\"2024-05-19 01:23:10Z\"", "string")]
    [InlineData("\"2024-05-19t01:23:10Z\"", "string")]
    [InlineData("\"2024-05-19T01:23:10z\"", "string")]
    [InlineData("\"2024-05-19T1:23:10Z\"", "string")]
    [InlineData("\"2024-05-19T24:00:00Z\"", "string")]
    [InlineData("\"2024-05-19T01:60:10Z\"", "string")]
    [InlineData("\"2024-05-19T01:23:60Z\"", "string")]
    [InlineData("\"2024-05-19T01:23:10,5Z\"", "string")]
    [InlineData("\"2024-05-19T01:23:10.Z\"", "string")]
    [InlineData("\"2024-05-19T01:23:10.1234567891Z\"", "string")]
    [InlineData("\"2024-05-19T01:23:10+24:00\"", "string")]
    [InlineData("\"2024-05-19T01:23:10+03:60\"", "string")]
    [InlineData("\"2024-05-19T01:23:10+0300\"", "string")]
    [InlineData("\"2023-02-29T01:23:10Z\"", "string")]
    [InlineData("\"2024-13-01T01:23:10Z\"", "string")]
    [InlineData("\"2024-05-19T01:23:10Z\\n\"", "string")]
    // Other strings
    [InlineData(_uuid, "uuid.UUID")]
    [InlineData("\"6C33AC26-953B-46BF-8A5D-A34E1B99E5DF\"", "uuid.UUID")]
    [InlineData("\"6c33ac26953b46bf8a5da34e1b99e5df\"", "string")]
    [InlineData("\"01:23:10\"", "string")]
    [InlineData("\"12345\"", "string")]
    [InlineData("\"\"", "string")]
    // Null and empty values
    [InlineData("null", "any")]
    [InlineData("{}", "any")]
    [InlineData("[]", "[]any")]
    // Containers
    [InlineData("[1]", "[]int")]
    [InlineData("[[1, 2], [3, 4]]", "[][]int")]
    [InlineData("[[{\"a\": 1}]]", "[][]VItem")]
    [InlineData("{\"1\": 1, \"2\": 2}", "map[string]int")]
    [InlineData("{\"1\": [{\"a\": 1}]}", "map[string][]VItem")]
    [InlineData("[1, \"a\"]", "[]any")]
    // Null inside of containers
    [InlineData("[1, null]", "[]*int")]
    [InlineData("[{\"a\": 1}, null]", "[]*VItem")]
    [InlineData("[[1, null], null]", "[][]*int")]
    [InlineData("{\"1\": 1, \"2\": null}", "map[string]*int")]
    [InlineData("{\"1\": [1], \"2\": null}", "map[string][]int")]
    [InlineData("[{\"1\": 1}, null]", "[]map[string]int")]
    [InlineData("[1, \"a\", null]", "[]any")]
    internal void TypeMappingTest(string value, string expectedType)
        => Assert.Equal(expectedType, GoTestUtils.GetFields(GoTestUtils.Parse($$"""{"v":{{value}}}"""))[0].Type);

    [Theory]
    [InlineData("uint64", "1", "18446744073709551615")]
    [InlineData("float64", "-1", "18446744073709551615")]
    [InlineData("float64", "-1", "9223372036854775808")]
    [InlineData("float64", "-0", "9223372036854775808")]
    [InlineData("int", "-1", "9223372036854775807")]
    [InlineData("float64", "1", "2.5")]
    [InlineData("time.Time", "\"2024-05-19T01:23:10Z\"", "\"2024-05-19T01:23:10.5+01:00\"")]
    [InlineData("string", "\"2024-05-19T01:23:10Z\"", "\"2024-05-19\"")]
    [InlineData("string", _uuid, "\"text\"")]
    [InlineData("any", "1", "\"a\"")]
    [InlineData("any", "{}", "{}")]
    internal void ReconciliationTest(string expectedType, params string[] samples)
    {
        Assert.Equal($"[]{expectedType}", GetType($$"""{"v":[{{string.Join(',', samples)}}]}"""));
        Assert.Equal(expectedType, GetType($"[{string.Join(',', samples.Select(x => $$"""{"v":{{x}}}"""))}]"));

        static string GetType(string input)
            => GoTestUtils.GetFields(GoTestUtils.Parse(input))[0].Type;
    }

    [Theory]
    [InlineData("1", "int", "*int")]
    [InlineData("\"a\"", "string", "*string")]
    [InlineData("\"2024-05-19T01:23:10Z\"", "time.Time", "*time.Time")]
    [InlineData(_uuid, "uuid.UUID", "*uuid.UUID")]
    [InlineData("""{"x":1}""", "V", "*V")]
    // These types can already be nil
    [InlineData("[1]", "[]int", "[]int")]
    [InlineData("""{"1":1}""", "map[string]int", "map[string]int")]
    [InlineData("{}", "any", "any")]
    internal void MissingAndNullTest(string value, string type, string nullableType)
    {
        var sample = $$"""{"v":{{value}}}""";

        AssertField(type, "json:\"v\"", sample, sample);
        AssertField(nullableType, "json:\"v\"", sample, """{"v":null}""");
        AssertField(nullableType, "json:\"v,omitzero\"", sample, "{}");
        AssertField(nullableType, "json:\"v,omitzero\"", sample, """{"v":null}""", "{}");

        static void AssertField(string expectedType, string expectedTag, params string[] samples)
            => Assert.Equal(("V", expectedType, expectedTag), GoTestUtils.GetFields(GoTestUtils.Parse($"[{string.Join(',', samples)}]"))[0]);
    }

    [Fact]
    internal void DifferentTagsAreNotSharedTest()
    {
        // The types only differ in their tags.
        const string input = """{"a":{"item":[{"x":[1]},{}]},"b":{"item":[{"x":[1]}]},"c":{"item":[{"x":[2]},{}]}}""";
        const string expected = "Root{A:A,B:B,C:C} A{Item:[]ItemItem} ItemItem{X:[]int} B{Item:[]BItemItem} BItemItem{X:[]int} C{Item:[]ItemItem}";

        Assert.Equal(expected, GoTestUtils.Summarize(GoTestUtils.Parse(input)));
        Assert.Contains("[]BItemItem", GoTestUtils.Parse(input, new() { MergeIdenticalTypes = true }));
    }
}
