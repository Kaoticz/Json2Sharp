using Json2SharpLib.Enums;
using System.Text.RegularExpressions;

namespace Json2SharpTests.TypeScriptTests;

public sealed partial class TypeScriptNamingTests
{
    [Theory]
    // Simple identifiers, whatever their casing
    [InlineData("name", "name")]
    [InlineData("fooBar", "fooBar")]
    [InlineData("foo_bar", "foo_bar")]
    [InlineData("$ref", "$ref")]
    [InlineData("_id", "_id")]
    [InlineData("a1", "a1")]
    // Reserved words
    [InlineData("class", "class")]
    [InlineData("readonly", "readonly")]
    [InlineData("constructor", "constructor")]
    [InlineData("__proto__", "__proto__")]
    // Everything else
    [InlineData("", "\"\"")]
    [InlineData(" ", "\" \"")]
    [InlineData("_", "_")]
    [InlineData("__", "__")]
    [InlineData("1st", "\"1st\"")]
    [InlineData("1", "\"1\"")]
    [InlineData("kebab-case", "\"kebab-case\"")]
    [InlineData("a\n", "\"a\\n\"")]
    [InlineData("a\"b", "\"a\\\"b\"")]
    [InlineData("a'b", "\"a'b\"")]
    [InlineData("a\\b", "\"a\\\\b\"")]
    [InlineData("a\r\tb", "\"a\\r\\tb\"")]
    [InlineData("a\u0001b\u2028c", "\"a\\u0001b\\u2028c\"")]
    [InlineData("caf\u00e9", "\"caf\u00e9\"")]
    [InlineData("\ud83d\ude80", "\"\ud83d\ude80\"")]
    internal void KeyTest(string key, string expectedKey)
        => Assert.Equal([$"{expectedKey}: boolean"], TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.ParseKeys([key, "z"])).SkipLast(1));

    [Fact]
    internal void ZodKeyTest()
    {
        // The only key that is different from the ones of interfaces is the one that would set the prototype.
        Assert.Equal(
            ["\"\"", "class", "\"a-b\"", "[\"__proto__\"]", "constructor"],
            TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.ParseKeys(["", "class", "a-b", "__proto__", "constructor"], new() { TargetType = TypeScriptObjectType.Zod }))
                .Select(x => x.Replace(": z.boolean()", string.Empty))
        );
    }

    [Fact]
    internal void SimilarKeysTest()
    {
        string[] keys = ["fooBar", "FooBar", "foo_bar", "foobar", "", "_", "__", "___"];

        Assert.Equal(
            keys.Select(x => (x.Length is 0) ? "\"\": boolean" : $"{x}: boolean"),
            TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.ParseKeys(keys))
        );
    }

    [Theory]
    // Different types get the name of their parent
    [InlineData("""{"a":{"item":{"x":1}},"b":{"item":{"y":2}}}""", "Root{a:A,b:B} A{item:Item} Item{x:number} B{item:BItem} BItem{y:number}")]
    // Types that only differ in how a value can be absent are not the same
    [InlineData(
        """{"a":{"item":[{"x":1},{}]},"b":{"item":[{"x":1},{"x":null}]},"c":{"item":[{"x":1},{}]}}""",
        "Root{a:A,b:B,c:C} A{item:ItemItem[]} ItemItem{x?:number} B{item:BItemItem[]} BItemItem{x:number | null} C{item:ItemItem[]}"
    )]
    // Types whose code is the same are shared
    [InlineData("""{"a":{"item":{"x":1}},"b":{"item":{"x":2.5}}}""", "Root{a:A,b:B} A{item:Item} Item{x:number} B{item:Item}")]
    // Reserved names
    [InlineData(
        """{"record":{"a":1},"date":{"b":1},"object":{"c":1},"readonly":{"d":1},"z":{"e":1}}""",
        "Root{record:RootRecord,date:RootDate,object:RootObject,readonly:RootReadonly,z:Z} RootRecord{a:number} RootDate{b:number} RootObject{c:number} RootReadonly{d:number} Z{e:number}"
    )]
    // Names that are not valid on their own
    [InlineData("""{"!!":{"x":1},"1st":{"y":1},"root":{"z":1}}""", "Root{\"!!\":Type,\"1st\":_1st,root:RootRoot} Type{x:number} _1st{y:number} RootRoot{z:number}")]
    internal void TypeNameTest(string input, string expectedTypes)
        => Assert.Equal(expectedTypes, OutputUtils.Summarize(TypeScriptTestUtils.Parse(input), InterfaceRegex(), MemberRegex(), ":"));

    [Theory]
    [InlineData("z")]
    [InlineData("string")]
    [InlineData("typeof")]
    [InlineData("undefined")]
    [InlineData("infer")]
    [InlineData("exports")]
    internal void ReservedHandlerResultTest(string name)
    {
        // The names do not depend on the structure.
        Assert.Contains($"interface Root{name} {{", TypeScriptTestUtils.Parse("""{"a":{"x":1}}""", new() { TypeNameHandler = _ => name }));
        Assert.Contains($"type Root{name} = {{", TypeScriptTestUtils.Parse("""{"a":{"x":1}}""", new() { TypeNameHandler = _ => name, TargetType = TypeScriptObjectType.TypeAlias }));
        Assert.Contains($"const Root{name} = ", TypeScriptTestUtils.Parse("""{"a":{"x":1}}""", new() { TypeNameHandler = _ => name, TargetType = TypeScriptObjectType.Zod }));
    }

    [GeneratedRegex(@"interface (\S+) \{\n(.*?)^\}", RegexOptions.Singleline | RegexOptions.Multiline)]
    private static partial Regex InterfaceRegex();

    [GeneratedRegex("^    (\\S+): (.+);$", RegexOptions.Multiline)]
    private static partial Regex MemberRegex();
}
