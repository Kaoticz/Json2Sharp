using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.PythonTests;

/// <summary>
/// Tests the code that converts JSON values in the "from_json" method. Its results are checked by the compiler tests.
/// </summary>
public sealed class PythonConversionTests
{
    private const string _date = "\"2024-05-19\"";
    private const string _guid = "\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"";

    /// <summary>
    /// The options of all structures that have the "from_json" method.
    /// </summary>
    private static readonly Json2SharpPythonOptions[] _options =
    [
        new() { TargetType = PythonObjectType.DataClass },
        new() { TargetType = PythonObjectType.Class },
        new() { TargetType = PythonObjectType.Class, AddTypeHints = false }
    ];

    [Theory]
    [InlineData(_date, "datetime.fromisoformat(json_dict['v'])")]
    [InlineData(_guid, "UUID(json_dict['v'])")]
    [InlineData("""{"x":1}""", "V.from_json(json_dict['v'])")]
    [InlineData($"[{_date}]", "[datetime.fromisoformat(item) for item in json_dict['v']]")]
    [InlineData($"[{_date},null]", "[datetime.fromisoformat(item) if item is not None else None for item in json_dict['v']]")]
    [InlineData("""[[{"x":1}],null]""", "[[VItem.from_json(item2) for item2 in item] if item is not None else None for item in json_dict['v']]")]
    [InlineData($$"""{"1":{{_guid}}}""", "{key: UUID(value) for key, value in json_dict['v'].items()}")]
    [InlineData($$"""{"1":[{{_guid}},null]}""", "{key: [UUID(item2) if item2 is not None else None for item2 in value] for key, value in json_dict['v'].items()}")]
    [InlineData($$"""[{"1":{"2":{{_date}} } }]""", "[{key2: {key3: datetime.fromisoformat(value3) for key3, value3 in value2.items()} for key2, value2 in item.items()} for item in json_dict['v']]")]
    // Nothing to convert
    [InlineData("1", "json_dict['v']")]
    [InlineData("null", "json_dict['v']")]
    [InlineData("\"01:23:10\"", "json_dict['v']")]
    [InlineData("""[[1,null],null]""", "json_dict['v']")]
    [InlineData("""{"1":["a"]}""", "json_dict['v']")]
    [InlineData($$"""[{{_date}},{"x":1}]""", "json_dict['v']")]
    internal void ConversionTest(string value, string expectedCode)
        => Assert.All(_options, x => Assert.Contains($" 'v': {expectedCode},\n", PythonTestUtils.Parse($$"""{"v":{{value}}}""", x)));

    [Theory]
    [InlineData($$"""[{"v":{{_date}}},{"v":null}]""", "datetime.fromisoformat(json_dict['v']) if json_dict['v'] is not None else None")]
    [InlineData($$"""[{"v":{{_date}}},{"x":1}]""", "datetime.fromisoformat(json_dict['v']) if json_dict.get('v') is not None else None")]
    [InlineData($$"""[{"v":[{{_guid}}]},{"x":1}]""", "[UUID(item) for item in json_dict['v']] if json_dict.get('v') is not None else None")]
    [InlineData("""[{"v":1},{"x":1}]""", "json_dict.get('v')")]
    internal void NullableConversionTest(string input, string expectedCode)
        => Assert.All(_options, x => Assert.Contains($" 'v': {expectedCode},\n", PythonTestUtils.Parse(input, x)));

    [Fact]
    internal void SwitchesTest()
    {
        const string input = $$"""{"at":{{_date}},"id":{{_guid}}}""";

        foreach (var options in _options)
        {
            var output = PythonTestUtils.Parse(input, options with { DetectDates = false, DetectGuids = false });

            Assert.Contains("'at': json_dict['at'],\n", output);
            Assert.Contains("'id': json_dict['id'],\n", output);
            Assert.DoesNotContain("datetime", output);
            Assert.DoesNotContain("UUID", output);
        }
    }

    [Fact]
    internal void SharedTypeTest()
    {
        const string input = """{"a":{"x":1},"b":{"x":2}}""";
        Assert.All(_options, x => Assert.Contains("'b': A.from_json(json_dict['b']),\n", PythonTestUtils.Parse(input, x with { MergeIdenticalTypes = true })));
    }

    [Fact]
    internal void ImportTest()
    {
        // Keys are not types.
        const string input = """{"datetime":1,"UUID":2,"Optional[":3,"Any":4,"Self":5}""";

        foreach (var options in _options)
        {
            var output = PythonTestUtils.Parse(input, options);

            Assert.DoesNotContain("import datetime", output);
            Assert.DoesNotContain("import UUID", output);
            Assert.DoesNotContain("import Optional", output);
        }

        var outputWithoutHints = PythonTestUtils.Parse(input, _options[^1]);
        Assert.DoesNotContain("import", outputWithoutHints);

        Assert.StartsWith(
            "from datetime import datetime\nfrom uuid import UUID\n\n\nclass Root:",
            PythonTestUtils.Parse($$"""{"at":[{{_date}}],"id":{"1":{{_guid}} } }""", _options[^1])
        );
    }

    [Theory]
    [InlineData("cls")]
    [InlineData("data")]
    [InlineData("json_dict")]
    [InlineData("item")]
    [InlineData("key2")]
    [InlineData("value10")]
    internal void VariableNameTest(string name)
    {
        const string input = """{"v":[{"x":1}]}""";

        Assert.All(_options, x => Assert.Contains($"[Root{name}.from_json(item) for item in", PythonTestUtils.Parse(input, x with { TypeNameHandler = _ => name })));
        Assert.Contains($"class {name}(BaseModel):", PythonTestUtils.Parse(input, new() { TargetType = PythonObjectType.Pydantic, TypeNameHandler = _ => name }));

        // The root is not used by other types.
        Assert.All(_options, x => Assert.Contains($"class {name}:", PythonTestUtils.Parse(input, x, name)));
    }
}
