namespace Json2SharpTests.DartTests;

public sealed class DartInferenceTests
{
    [Theory]
    [InlineData("true", "bool")]
    // Integers
    [InlineData("0", "int")]
    [InlineData("-0", "int")]
    [InlineData("3000000000", "int")]
    [InlineData("-9223372036854775808", "int")]
    [InlineData("9223372036854775807", "int")]
    [InlineData("9223372036854775808", "double")]
    [InlineData("18446744073709551615", "double")]
    [InlineData("18446744073709551616", "double")]
    [InlineData("-9223372036854775809", "double")]
    // Fractions and exponents
    [InlineData("1.5", "double")]
    [InlineData("1.0", "double")]
    [InlineData("1e2", "double")]
    [InlineData("0.1234567890123456789", "double")]
    // Text
    [InlineData("\"a\"", "String")]
    [InlineData("\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"", "String")]
    [InlineData("\"01:23:10\"", "String")]
    // Dates
    [InlineData("\"2024-05-19\"", "DateTime")]
    [InlineData("\"2024-05-19T01:23:10\"", "DateTime")]
    [InlineData("\"2024-05-19T01:23:10Z\"", "DateTime")]
    [InlineData("\"2024-05-19T01:23:10.1234567+03:00\"", "DateTime")]
    // Unknown values
    [InlineData("null", "Object?")]
    [InlineData("{}", "Object?")]
    [InlineData("[]", "List<Object?>")]
    [InlineData("""[1,"a"]""", "List<Object?>")]
    [InlineData("""[1,null,"a"]""", "List<Object?>")]
    // Containers
    [InlineData("[1,2.5]", "List<double>")]
    [InlineData("[1,9223372036854775808]", "List<double>")]
    [InlineData("[1,null]", "List<int?>")]
    [InlineData("[[1],null,[null]]", "List<List<int?>?>")]
    [InlineData("""{"1":[1.5,null],"2":null}""", "Map<String, List<double?>?>")]
    [InlineData("""["2024-05-19",null]""", "List<DateTime?>")]
    [InlineData("""["2024-05-19","a"]""", "List<String>")]
    [InlineData("""[{"1":{"x":1}}]""", "List<Map<String, VItem>>")]
    [InlineData("""{"x":1}""", "V")]
    internal void TypeTest(string value, string expectedType)
    {
        var output = DartTestUtils.Parse($$"""{"v":{{value}}}""");

        Assert.Equal((expectedType, "v"), DartTestUtils.GetFields(output)[0]);
        Assert.DoesNotContain("??", output);
    }

    [Theory]
    [InlineData("""[{"v":1},{"v":2}]""", "int", "required this.v,")]
    [InlineData("""[{"v":1},{"v":null}]""", "int?", "required this.v,")]
    [InlineData("""[{"v":1},{"w":1}]""", "int?", "this.v,")]
    [InlineData("""[{"v":1},{"v":null},{"w":1}]""", "int?", "this.v,")]
    [InlineData("""[{"v":null},{"v":null}]""", "Object?", "required this.v,")]
    [InlineData("""[{"v":null},{"w":1}]""", "Object?", "this.v,")]
    [InlineData("""[{"v":[1]},{"w":1}]""", "List<int>?", "this.v,")]
    internal void MissingAndNullTest(string input, string expectedType, string expectedParameter)
    {
        var output = DartTestUtils.Parse(input);

        Assert.Equal((expectedType, "v"), DartTestUtils.GetFields(output)[0]);
        Assert.Contains($"\n    {expectedParameter}\n", output);
    }

    [Fact]
    internal void DisabledDatesTest()
        => Assert.Equal(("List<String>", "v"), Assert.Single(DartTestUtils.GetFields(DartTestUtils.Parse("""{"v":["2024-05-19"]}""", new() { DetectDates = false }))));

    [Fact]
    internal void SharedTypesTest()
    {
        // The parameter of a key that can be missing is different from the one of a key that can be null.
        const string input = """{"a":{"p":[{"x":1},{"x":null}]},"b":{"p":[{"x":1},{}]},"c":{"p":[{"x":1},{"x":null},{}]}}""";
        const string expectedTypes = "Root{A a,B b,C c} A{List<PItem> p} PItem{int? x} B{List<BPItem> p} BPItem{int? x} C{List<BPItem> p}";

        Assert.Equal(expectedTypes, DartTestUtils.Summarize(DartTestUtils.Parse(input)));
    }
}
