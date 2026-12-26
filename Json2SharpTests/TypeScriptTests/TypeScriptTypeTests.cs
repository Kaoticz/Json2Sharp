using Json2SharpLib;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.TypeScriptTests;

/// <summary>
/// Tests the interfaces and type aliases.
/// </summary>
public sealed class TypeScriptTypeTests
{
    private const string _nested = """[{"id":1,"thing":{"tags":["a"]}},{"thing":null}]""";

    [Fact]
    internal void InterfaceTest()
    {
        const string expectedOutput = """
            export interface Root {
                id?: number;
                thing: Thing | null;
            }

            export interface Thing {
                tags: string[];
            }
            """;

        var output = TypeScriptTestUtils.Parse(_nested);

        OutputUtils.AssertOutput(expectedOutput, output);
        Assert.Equal(output, TypeScriptTestUtils.Parse(_nested, new() { TargetType = TypeScriptObjectType.Interface }));
    }

    [Fact]
    internal void TypeAliasTest()
    {
        const string expectedOutput = """
            export type Root = {
                id?: number;
                thing: Thing | null;
            };

            export type Thing = {
                tags: string[];
            };
            """;

        OutputUtils.AssertOutput(expectedOutput, TypeScriptTestUtils.Parse(_nested, new() { TargetType = TypeScriptObjectType.TypeAlias }));
    }

    [Theory]
    [InlineData(TypeScriptObjectType.Interface, "interface Root {", "interface Thing {")]
    [InlineData(TypeScriptObjectType.TypeAlias, "type Root = {", "type Thing = {")]
    internal void ExportTest(TypeScriptObjectType targetType, params string[] expectedDeclarations)
    {
        var lines = TypeScriptTestUtils.Parse(_nested, new() { TargetType = targetType, IsExported = false }).Split('\n');

        Assert.Equal(expectedDeclarations, lines.Where(x => x.EndsWith('{')));
    }

    [Theory]
    [MemberData(nameof(OutputUtils.Indentations), MemberType = typeof(OutputUtils))]
    internal void IndentationTest(IndentationCharacterType character, int amount, string expectedPadding)
    {
        var options = new Json2SharpTypeScriptOptions() { IndentationPaddingCharacter = character, IndentationCharacterAmount = amount };

        Assert.Contains($"{expectedPadding}a: number;", TypeScriptTestUtils.Parse("""{"a":1}""", options).Split('\n'));
    }

    [Theory]
    [InlineData("true", "boolean")]
    [InlineData("1", "number")]
    [InlineData("1.5", "number")]
    [InlineData("18446744073709551616", "number")]
    [InlineData("1e400", "number")]
    [InlineData("\"a\"", "string")]
    [InlineData("\"2024-05-19T01:23:10Z\"", "string")]
    [InlineData("\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"", "string")]
    [InlineData("\"01:23:10\"", "string")]
    // Different kinds of text and of numbers
    [InlineData("[\"2024-05-19\",\"a\"]", "string[]")]
    [InlineData("[1,2.5]", "number[]")]
    // Unknown types never mention null
    [InlineData("null", "unknown")]
    [InlineData("{}", "unknown")]
    [InlineData("[]", "unknown[]")]
    [InlineData("[null]", "unknown[]")]
    [InlineData("[1,\"a\",null]", "unknown[]")]
    // Containers
    [InlineData("[1,null]", "(number | null)[]")]
    [InlineData("[[1,null],null]", "((number | null)[] | null)[]")]
    [InlineData("[[[true]]]", "boolean[][][]")]
    [InlineData("[{\"a\":1}]", "VItem[]")]
    [InlineData("{\"1\":1,\"2\":null}", "Record<string, number | null>")]
    [InlineData("[{\"1\":[1]},null]", "(Record<string, number[]> | null)[]")]
    internal void TypeMappingTest(string value, string expectedType)
    {
        var input = $$"""{"v":{{value}}}""";

        Assert.Equal([$"v: {expectedType}"], TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.Parse(input)));
        Assert.Equal([$"v: {expectedType}"], TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.Parse(input, new() { TargetType = TypeScriptObjectType.TypeAlias })));
    }

    [Theory]
    [InlineData("v: number", """{"v":1}""", """{"v":2}""")]
    [InlineData("v?: number", """{"v":1}""", "{}")]
    [InlineData("v: number | null", """{"v":1}""", """{"v":null}""")]
    [InlineData("v?: number | null", """{"v":1}""", """{"v":null}""", "{}")]
    [InlineData("v: unknown", """{"v":1}""", """{"v":"a"}""", """{"v":null}""")]
    [InlineData("v?: unknown", """{"v":null}""", "{}")]
    [InlineData("v?: (string | null)[] | null", """{"v":["a",null]}""", """{"v":null}""", "{}")]
    [InlineData("v?: Record<string, number | null>", """{"v":{"1":1,"2":null}}""", "{}")]
    internal void MissingAndNullTest(string expectedMember, params string[] samples)
        => Assert.Equal([expectedMember], TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.Parse($"[{string.Join(',', samples)}]")));

    [Theory]
    [InlineData("1", "number")]
    [InlineData("[1]", "readonly number[]")]
    [InlineData("[1,null]", "readonly (number | null)[]")]
    [InlineData("[[1]]", "readonly (readonly number[])[]")]
    [InlineData("[[[1,null],null]]", "readonly (readonly (readonly (number | null)[] | null)[])[]")]
    [InlineData("{\"1\":1}", "Readonly<Record<string, number>>")]
    [InlineData("{\"1\":{\"2\":[1]},\"3\":null}", "Readonly<Record<string, Readonly<Record<string, readonly number[]>> | null>>")]
    [InlineData("[{\"1\":1}]", "readonly Readonly<Record<string, number>>[]")]
    [InlineData("[]", "readonly unknown[]")]
    internal void ReadOnlyTest(string value, string expectedType)
    {
        var options = new Json2SharpTypeScriptOptions() { IsReadOnly = true };

        Assert.Equal([$"readonly v: {expectedType}"], TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.Parse($$"""{"v":{{value}}}""", options)));
        Assert.Equal(
            [$"readonly v?: {expectedType} | null"],
            TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.Parse($$"""[{"v":{{value}}},{"v":null},{}]""", options)).Select(x => x.Replace("unknown | null", "unknown"))
        );
    }

    [Theory]
    [InlineData("null", "any")]
    [InlineData("[1,\"a\",null]", "any[]")]
    [InlineData("{\"1\":[]}", "Record<string, any[]>")]
    [InlineData("1", "number")]
    internal void AnyTest(string value, string expectedType)
    {
        Assert.Equal([$"v: {expectedType}"], TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.Parse($$"""{"v":{{value}}}""", new() { UseAny = true })));
    }

    [Fact]
    internal void DetectionTest()
    {
        const string input = """{"a":"2024-05-19","b":"6c33ac26-953b-46bf-8a5d-a34e1b99e5df"}""";

        Assert.Equal(TypeScriptTestUtils.Parse(input), TypeScriptTestUtils.Parse(input, new() { DetectDates = false, DetectGuids = false }));
    }

    [Theory]
    [InlineData("1")]
    [InlineData("[]")]
    [InlineData("[1, 2]")]
    [InlineData("{}")]
    [InlineData("[{}, {}]")]
    internal void InvalidRootTest(string input)
    {
        var expectedException = Assert.Throws<InvalidOperationException>(() => Json2Sharp.Parse(input, Language.Kotlin));
        var actualException = Assert.Throws<InvalidOperationException>(() => Json2Sharp.Parse(input, Language.TypeScript));

        Assert.Equal(expectedException.Message, actualException.Message);
    }
}
