using Json2SharpLib;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using System.Text.RegularExpressions;

namespace Json2SharpTests.PythonTests;

public sealed partial class PythonInferenceTests
{
    private const string _guid = "\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"";
    private const string _date = "\"2024-05-19T01:23:10Z\"";

    private static readonly PythonObjectType[] _objectTypes = Enum.GetValues<PythonObjectType>();

    [Theory]
    // Nested arrays
    [InlineData("list[list[int]]", "list[list[int]]", "[[1,2],[3,4]]")]
    [InlineData("list[list[V]]", "list[list[V]]", """[[{"a":1}],[]]""")]
    [InlineData("list[list[object]]", "list[list[object]]", "[[],[]]")]
    // Nullability at each level
    [InlineData("list[list[int | None]]", "list[list[Optional[int]]]", "[[1,null]]")]
    [InlineData("list[list[int] | None]", "list[Optional[list[int]]]", "[[1],null]")]
    [InlineData("list[list[V | None] | None]", "list[Optional[list[Optional[V]]]]", """[null,[{"a":1},null]]""")]
    // Numbers
    [InlineData("list[int]", "list[int]", "[1,3000000000]")]
    [InlineData("int", "int", "-18446744073709551616")]
    [InlineData("list[float]", "list[float]", "[1,2.5]")]
    [InlineData("list[float]", "list[float]", "[7.9228162514264337593543950335,1]")]
    // Strings
    [InlineData("list[UUID]", "list[UUID]", $"[{_guid},{_guid}]")]
    [InlineData("list[str]", "list[str]", $"[{_guid},\"text\"]")]
    [InlineData("list[str]", "list[str]", $"[\"text\",{_date}]")]
    // Different kinds
    [InlineData("list[object | None]", "list[Optional[object]]", """[1,"a",null]""")]
    // Empty objects
    [InlineData("list[object]", "list[object]", "[{},{}]")]
    [InlineData("list[V]", "list[V]", """[{},{"a":1}]""")]
    internal void TypeTest(string expectedPipeType, string expectedOptionalType, string value)
    {
        foreach (var type in _objectTypes)
        {
            Assert.EndsWith($"Root{{v:{expectedPipeType}}}", Summarize(Parse($$"""{"v":{{value}}}""", type)));
            Assert.EndsWith($"Root{{v:{expectedOptionalType}}}", Summarize(Parse($$"""{"v":{{value}}}""", type, new() { UseOptional = true })));
        }
    }

    [Theory]
    [InlineData(false, """{"xs":[{"id":1,"v":null},{"id":3000000000,"v":"x"}]}""")]
    [InlineData(true, """{"xs":[{"id":1},{"id":3000000000,"v":"x"}]}""")]
    [InlineData(true, """{"xs":[{"id":3000000000,"v":"x"},{"id":1}]}""")]
    internal void MergedObjectsTest(bool canBeMissing, string input)
    {
        Assert.All(_objectTypes, x => Assert.StartsWith("Xs{id:int,v:str | None}", Summarize(Parse(input, x))));

        var access = (canBeMissing) ? "json_dict.get('v')" : "json_dict['v']";
        var defaultValue = (canBeMissing) ? " = None" : string.Empty;

        Assert.Contains($"'id': json_dict['id'],\n            'v': {access},\n", Parse(input, PythonObjectType.Class));
        Assert.Contains($"'id': json_dict['id'],\n            'v': {access},\n", Parse(input, PythonObjectType.Class, new() { AddTypeHints = false }));
        Assert.Contains($"'id': json_dict['id'],\n            'v': {access},\n", Parse(input, PythonObjectType.DataClass));
        Assert.Contains($"id: Annotated[int, Field(alias='id')]\n    v: Annotated[str | None, Field(alias='v')]{defaultValue}\n", Parse(input, PythonObjectType.Pydantic));
    }

    [Theory]
    // Different types with the same name
    [InlineData("""{"a":{"item":{"x":1}},"b":{"item":{"y":2}}}""", "BItem{y:int} B{item:BItem} Item{x:int} A{item:Item} Root{a:A,b:B}")]
    // Identical types are shared and come before all of their parents
    [InlineData("""{"a":{"item":{"x":1,"y":2}},"b":{"item":[{"y":3,"x":4}]}}""", "Item{x:int,y:int} B{item:list[Item]} A{item:Item} Root{a:A,b:B}")]
    [InlineData(
        """{"a":{"c":{"d":{"x":1}}},"d":{"x":2},"b":{"a":{"c":{"d":{"x":1}}}}}""",
        "D{x:int} C{d:D} A{c:C} B{a:A} Root{a:A,d:D,b:B}"
    )]
    // Root and reserved names
    [InlineData("""{"none":{"x":1},"root":{"z":1}}""", "RootRoot{z:int} RootNone{x:int} Root{none:RootNone,root:RootRoot}")]
    [InlineData("""{"any":{"x":1},"field":[{"x":1}]}""", "RootField{x:int} RootAny{x:int} Root{any:RootAny,field:list[RootField]}")]
    // Similar keys
    [InlineData("""{"fooBar":1,"foo_bar":2,"foo_bar_2":3}""", "Root{foo_bar:int,foo_bar_3:int,foo_bar_2:int}")]
    [InlineData("""{"class":1,"Class":2}""", "Root{class_:int,class_2:int}")]
    // Python considers these keys the same identifier
    [InlineData("""{"\uFB01n":1,"fin":2}""", "Root{fin:int,fin_2:int}")]
    // Blank names
    [InlineData("""{"":3,"!!":{"x":1}}""", "Type{x:int} Root{field:int,field_2:Type}")]
    internal void NamingTest(string input, string expectedSummary)
        => Assert.All(_objectTypes, x => Assert.Equal(expectedSummary, Summarize(Parse(input, x))));

    [Fact]
    internal void NamingWithoutTypeHintsTest()
    {
        var output = Parse("""{"fooBar":1,"foo_bar":2,"":3}""", PythonObjectType.Class, new() { AddTypeHints = false });

        Assert.Contains("        foo_bar,\n        foo_bar_2,\n        field\n    ):", output);
        Assert.Contains("        self.foo_bar_2 = foo_bar_2\n", output);
        Assert.Contains("'foo_bar_2': json_dict['foo_bar'],\n            'field': json_dict[''],\n", output);
    }

    [Theory]
    // The default value hides the type of the same name
    [InlineData("""{"xs":[{"str":"a"},{}]}""", "Xs{str_2:str | None}")]
    [InlineData("""{"xs":[{"datetime":1,"at":"2024-05-19T01:23:10Z"},{"at":"2024-05-19T01:23:10Z"}]}""", "Xs{datetime_2:int | None,at:datetime}")]
    // No default value or no type with the same name
    [InlineData("""{"xs":[{"str":"a","int":1},{"str":"b","int":2}]}""", "Xs{str:str,int:int}")]
    [InlineData("""{"xs":[{"str":1},{}]}""", "Xs{str:int | None}")]
    internal void PydanticHiddenTypeTest(string input, string expectedType)
    {
        Assert.StartsWith(expectedType, Summarize(Parse(input, PythonObjectType.Pydantic)));
        Assert.DoesNotContain("_2", Parse(input, PythonObjectType.DataClass));
    }

    [Theory]
    [InlineData("self", PythonObjectType.Class)]
    [InlineData("from_json", PythonObjectType.DataClass)]
    [InlineData("model_config", PythonObjectType.Pydantic)]
    [InlineData("model_dump", PythonObjectType.Pydantic)]
    [InlineData("model_dump_json", PythonObjectType.Pydantic)]
    [InlineData("model_extra", PythonObjectType.Pydantic)]
    [InlineData("model_fields_set", PythonObjectType.Pydantic)]
    [InlineData("model_validate", PythonObjectType.Pydantic)]
    [InlineData("model_validate_json", PythonObjectType.Pydantic)]
    [InlineData("model_validate_strings", PythonObjectType.Pydantic)]
    // Pydantic only warns about these names
    [InlineData("copy", null)]
    [InlineData("json", null)]
    [InlineData("schema", null)]
    [InlineData("model_fields", null)]
    [InlineData("model_construct", null)]
    internal void ReservedMemberNameTest(string name, PythonObjectType? renamedType)
    {
        foreach (var type in _objectTypes)
        {
            var expectedName = (type == renamedType) ? name + '_' : name;
            var output = Parse($$"""{"{{name}}":1,"other":2}""", type);

            Assert.Equal($"Root{{{expectedName}:int,other:int}}", Summarize(output));
            Assert.Contains((type is PythonObjectType.Pydantic) ? $"Field(alias='{name}')" : $"'{expectedName}': json_dict['{name}'],", output);
        }
    }

    [Fact]
    internal void ReservedMemberNameWithoutTypeHintsTest()
    {
        var output = Parse("""{"self":1}""", PythonObjectType.Class, new() { AddTypeHints = false });

        Assert.Contains("        self,\n        self_\n    ):\n        self.self_ = self_\n", output);
        Assert.Contains("'self_': json_dict['self'],", output);
    }

    [Theory]
    // Different spellings of the same name
    [InlineData(PythonObjectType.Class, """{"self":1,"Self":2}""", "Root{self_:int,self_2:int}")]
    [InlineData(PythonObjectType.DataClass, """{"from_json":1,"fromJson":2,"from_json_2":3}""", "Root{from_json_:int,from_json_3:int,from_json_2:int}")]
    [InlineData(PythonObjectType.Pydantic, """{"model_config":1,"modelConfig":2}""", "Root{model_config_:int,model_config_2:int}")]
    // The new name is also produced by another key
    [InlineData(PythonObjectType.Pydantic, """{"1st":1,"field_1st":2}""", "Root{field_1st:int,field_1st_2:int}")]
    // Nested types and merged objects
    [InlineData(PythonObjectType.Class, """{"a":{"self":1}}""", "A{self_:int} Root{a:A}")]
    [InlineData(PythonObjectType.DataClass, """{"xs":[{"from_json":1},{"from_json":2}]}""", "Xs{from_json_:int} Root{xs:list[Xs]}")]
    [InlineData(PythonObjectType.Pydantic, """{"a":{"model_dump":1}}""", "A{model_dump_:int} Root{a:A}")]
    internal void RepeatedReservedMemberNameTest(PythonObjectType type, string input, string expectedSummary)
        => Assert.Equal(expectedSummary, Summarize(Parse(input, type)));

    [Theory]
    [InlineData("1st", "1st")]
    [InlineData("_1b", "1b")]
    [InlineData("$_9", "9")]
    internal void DigitMemberNameTest(string key, string expectedSuffix)
    {
        foreach (var type in _objectTypes)
        {
            var prefix = (type is PythonObjectType.Pydantic) ? "field_" : "_";
            Assert.Equal($"Root{{{prefix}{expectedSuffix}:int}}", Summarize(Parse($$"""{"{{key}}":1}""", type)));
        }
    }

    [Fact]
    internal void PydanticReservedMemberDefaultValueTest()
    {
        var output = Parse("""{"xs":[{"1st":1,"model_config":2,"str":"a"},{}]}""", PythonObjectType.Pydantic);

        Assert.Contains("    field_1st: Annotated[int | None, Field(alias='1st')] = None\n", output);
        Assert.Contains("    model_config_: Annotated[int | None, Field(alias='model_config')] = None\n", output);
        Assert.Contains("    str_2: Annotated[str | None, Field(alias='str')] = None\n", output);
    }

    [Theory]
    [InlineData("""{"a'b":1}""", """a\'b""")]
    [InlineData("""{"a\"b":1}""", "a\"b")]
    [InlineData("""{"a\\b":1}""", """a\\b""")]
    [InlineData("""{"a\nb\r\t":1}""", """a\nb\r\t""")]
    [InlineData("""{"a\u0001b\u2028":1}""", """a\u0001b\u2028""")]
    internal void EscapingTest(string input, string expectedKey)
    {
        Assert.Contains($": json_dict['{expectedKey}'],", Parse(input, PythonObjectType.Class));
        Assert.Contains($": json_dict['{expectedKey}'],", Parse(input, PythonObjectType.DataClass));
        Assert.Contains($"Field(alias='{expectedKey}')", Parse(input, PythonObjectType.Pydantic));
        Assert.Contains($": json_dict.get('{expectedKey}'),", Parse($$"""{"xs":[{{input}},{}]}""", PythonObjectType.DataClass));
    }

    /// <summary>
    /// Converts JSON data to Python, with normalized line endings.
    /// </summary>
    private static string Parse(string input, PythonObjectType type, Json2SharpPythonOptions? options = null)
    {
        options = (options ?? new()) with { TargetType = type };
        return Json2Sharp.Parse("Root", input, new Json2SharpOptions() { TargetLanguage = Language.Python, PythonOptions = options }).ReplaceLineEndings("\n");
    }

    /// <summary>
    /// Gets the names and members of the generated classes.
    /// </summary>
    private static string Summarize(string output)
    {
        return string.Join(
            ' ',
            ClassRegex().Matches(output).Select(x => $"{x.Groups[1].Value}{{{string.Join(',', MemberRegex().Matches(x.Groups[2].Value).Select(y => $"{y.Groups[1].Value}:{y.Groups[2].Value}"))}}}")
        );
    }

    [GeneratedRegex(@"^class (\w+)(?:\(BaseModel\))?:\n(.*?)(?=^\S|\z)", RegexOptions.Singleline | RegexOptions.Multiline)]
    private static partial Regex ClassRegex();

    [GeneratedRegex(@"^(?:    |        self\.)(\w+): (?:Annotated\[)?(.+?)(?:, Field\(.*| = \w+)?$", RegexOptions.Multiline)]
    private static partial Regex MemberRegex();
}
