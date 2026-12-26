using Json2SharpLib.Enums;

namespace Json2SharpTests.PythonTests;

public sealed class PythonDataTests
{
    private const string _date = "\"2024-05-19T01:23:10Z\"";
    private const string _duration = "\"00:00:01\"";
    private const string _guid = "\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"";

    private static readonly PythonObjectType[] _objectTypes = Enum.GetValues<PythonObjectType>();

    [Theory]
    // Data classes need type hints, so a regular class is generated without them
    [InlineData(PythonObjectType.Class, false)]
    [InlineData(PythonObjectType.Class, true)]
    [InlineData(PythonObjectType.DataClass, false)]
    [InlineData(PythonObjectType.DataClass, true)]
    internal void NoTypeHintsTest(PythonObjectType type, bool useOptional)
    {
        const string expectedOutput = """
            from datetime import datetime


            class Thing:
                def __init__(
                    self,
                    at
                ):
                    self.at = at

                @classmethod
                def from_json(cls, json_dict):
                    data = {
                        'at': datetime.fromisoformat(json_dict['at']),
                    }

                    return cls(**data)


            class Root:
                def __init__(
                    self,
                    some_id,
                    thing
                ):
                    self.some_id = some_id
                    self.thing = thing

                @classmethod
                def from_json(cls, json_dict):
                    data = {
                        'some_id': json_dict['some-id'],
                        'thing': Thing.from_json(json_dict['thing']),
                    }

                    return cls(**data)
            """;

        OutputUtils.AssertOutput(
            expectedOutput,
            PythonTestUtils.Parse($$"""{"some-id":null,"thing":{"at":{{_date}} } }""", new() { TargetType = type, AddTypeHints = false, UseOptional = useOptional })
        );
    }

    [Theory]
    [InlineData(PythonObjectType.Class, "from typing import Any, Self\n", "from typing import Optional, Any, Self\n")]
    [InlineData(PythonObjectType.DataClass, "from dataclasses import dataclass\nfrom typing import Any, Self\n", "from dataclasses import dataclass\nfrom typing import Optional, Any, Self\n")]
    [InlineData(PythonObjectType.Pydantic, "from pydantic import BaseModel, Field\nfrom typing import Annotated\n", "from pydantic import BaseModel, Field\nfrom typing import Annotated, Optional\n")]
    internal void OptionalTest(PythonObjectType type, string expectedPipeImports, string expectedOptionalImports)
    {
        var pipeOutput = PythonTestUtils.Parse("""{"a":[1,null]}""", new() { TargetType = type });
        var optionalOutput = PythonTestUtils.Parse("""{"a":[1,null]}""", new() { TargetType = type, UseOptional = true });

        Assert.StartsWith(expectedPipeImports + "\n\n", pipeOutput);
        Assert.Contains("list[int | None]", pipeOutput);
        Assert.DoesNotContain("Optional", pipeOutput);

        Assert.StartsWith(expectedOptionalImports + "\n\n", optionalOutput);
        Assert.Contains("list[Optional[int]]", optionalOutput);
        Assert.DoesNotContain("| None", optionalOutput);

        // It is not imported if nothing is nullable.
        Assert.StartsWith(expectedPipeImports + "\n\n", PythonTestUtils.Parse("""{"a":1}""", new() { TargetType = type, UseOptional = true }));
    }

    [Theory]
    [InlineData(_date, "datetime", "from datetime import datetime\n")]
    [InlineData(_duration, "str", "")]
    [InlineData(_guid, "UUID", "from uuid import UUID\n")]
    [InlineData($"[{_date}]", "list[datetime]", "from datetime import datetime\n")]
    [InlineData("18446744073709551616", "int", "")]
    [InlineData("[1]", "list[int]", "")]
    internal void ImportTest(string value, string expectedType, string expectedImport)
    {
        foreach (var type in _objectTypes)
        {
            var output = PythonTestUtils.Parse($$"""{"v":{{value}}}""", new() { TargetType = type });
            var imports = output[..output.IndexOf("\n\n\n", StringComparison.Ordinal)] + '\n';

            Assert.Contains((type is PythonObjectType.Pydantic) ? $"v: Annotated[{expectedType}, " : $"v: {expectedType}", output);
            Assert.EndsWith(((type is PythonObjectType.Pydantic) ? "import Annotated\n" : "import Any, Self\n") + expectedImport, imports);
        }
    }

    [Fact]
    internal void AllImportsTest()
        => Assert.Contains("Self\nfrom datetime import datetime\nfrom uuid import UUID\n\n\n", PythonTestUtils.Parse($$"""{"a":{{_duration}},"b":[{{_guid}}],"c":{{_date}}}"""));

    [Theory]
    [InlineData("class", "class_")]
    [InlineData("for", "for_")]
    [InlineData("some-name:colon", "some_name_colon")]
    [InlineData("SCREAMING_SNAKE", "screaming_snake")]
    internal void MemberNameTest(string key, string expectedName)
    {
        var input = $$"""{"{{key}}":1}""";

        Assert.Contains($"self.{expectedName}: int = {expectedName}\n", PythonTestUtils.Parse(input, new() { TargetType = PythonObjectType.Class }));
        Assert.Contains($"    {expectedName}: int\n", PythonTestUtils.Parse(input, new() { TargetType = PythonObjectType.DataClass }));
        Assert.Contains($"'{expectedName}': json_dict['{key}'],\n", PythonTestUtils.Parse(input, new() { TargetType = PythonObjectType.DataClass }));
        Assert.Contains($"    {expectedName}: Annotated[int, Field(alias='{key}')]", PythonTestUtils.Parse(input, new() { TargetType = PythonObjectType.Pydantic }));
    }

    [Theory]
    [MemberData(nameof(OutputUtils.Indentations), MemberType = typeof(OutputUtils))]
    internal void IndentationTest(IndentationCharacterType character, int amount, string expectedPadding)
    {
        Assert.Contains($"{expectedPadding}{expectedPadding}self.id: int = id", Parse(PythonObjectType.Class));
        Assert.Contains($"{expectedPadding}id: int", Parse(PythonObjectType.DataClass));
        Assert.Contains($"{expectedPadding}{expectedPadding}{expectedPadding}'id': json_dict['id'],", Parse(PythonObjectType.DataClass));
        Assert.Contains($"{expectedPadding}id: Annotated[int, Field(alias='id')]", Parse(PythonObjectType.Pydantic));

        string[] Parse(PythonObjectType type)
            => PythonTestUtils.Parse("""{"id":1}""", new() { TargetType = type, IndentationPaddingCharacter = character, IndentationCharacterAmount = amount }).Split('\n');
    }

    [Theory]
    [InlineData(PythonObjectType.Class, "class my__some_thing:", "some_thing: my__some_thing")]
    [InlineData(PythonObjectType.DataClass, "class my__some_thing:", "some_thing: my__some_thing")]
    [InlineData(PythonObjectType.Pydantic, "class my__some_thing(BaseModel):", "some_thing: Annotated[my__some_thing, ")]
    internal void TypeNameHandlerTest(PythonObjectType type, string expectedDeclaration, string expectedMember)
    {
        var output = PythonTestUtils.Parse("""{"some_thing":{"id":1}}""", new() { TargetType = type, TypeNameHandler = static x => $"my__{x.JsonName}" }, "root__name");

        // The handler does not change the name of the root or of the members.
        Assert.Contains("\nclass root__name", output);
        Assert.Contains($"\n{expectedDeclaration}\n", output);
        Assert.Contains(expectedMember, output);
    }
}
