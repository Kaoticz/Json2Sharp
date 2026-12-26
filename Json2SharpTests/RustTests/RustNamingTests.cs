using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpTests.RustTests;

public sealed partial class RustNamingTests
{
    [Theory]
    [InlineData("name", "name")]
    [InlineData("type", "r#type")]
    [InlineData("gen", "r#gen")]
    [InlineData("try", "r#try")]
    internal void MatchingNameTest(string key, string expectedIdentifier)
    {
        var output = ParseKeys(key);

        Assert.Contains($"    pub {expectedIdentifier}: i32,\n", output);
        Assert.DoesNotContain("#[serde", output);
    }

    [Theory]
    [InlineData("fooBar", "foo_bar", "fooBar")]
    [InlineData("Type", "r#type", "Type")]
    [InlineData("self", "self_", "self")]
    [InlineData("super", "super_", "super")]
    [InlineData("crate", "crate_", "crate")]
    [InlineData("1st", "_1st", "1st")]
    [InlineData("", "field", "")]
    [InlineData(" ", "field", " ")]
    [InlineData("_", "field", "_")]
    [InlineData("!!", "field", "!!")]
    [InlineData("a\"b", "a_b", "a\\\"b")]
    [InlineData("a\\b", "a_b", "a\\\\b")]
    [InlineData("a\nb\tc\rd", "a_b_c_d", "a\\nb\\tc\\rd")]
    [InlineData("a\u0001b\u202Ec", "a_b_c", "a\\u{1}b\\u{202e}c")]
    internal void RenamedFieldTest(string key, string expectedIdentifier, string expectedRename)
        => Assert.Contains($"    #[serde(rename = \"{expectedRename}\")]\n    pub {expectedIdentifier}: i32,\n", ParseKeys(key));

    [Theory]
    [InlineData("foo_bar,foo_bar_2", "foo_bar", "fooBar")]
    [InlineData("foo_bar,foo_bar_3,foo_bar_2", "fooBar", "foo_bar", "foo_bar_2")]
    [InlineData("foo_bar,foo_bar_2,foo_bar_3", "fooBar", "foo_bar", "foo-bar")]
    [InlineData("r#type,type_2", "type", "Type")]
    [InlineData("self_,self_2", "self", "Self")]
    [InlineData("field,field_2,field_3", "", "field", "!!")]
    internal void FieldClashTest(string expectedIdentifiers, params string[] keys)
    {
        var output = ParseKeys(keys);
        var identifiers = expectedIdentifiers.Split(',');

        Assert.Equal(identifiers, FieldRegex().Matches(output).Select(x => x.Groups[1].Value));

        foreach (var (identifier, key) in identifiers.Zip(keys))
        {
            var rename = $"#[serde(rename = \"{key}\")]\n    pub {identifier}:";

            if (identifier == key || identifier == "r#" + key)
                Assert.DoesNotContain(rename, output);
            else
                Assert.Contains(rename, output);
        }
    }

    [Theory]
    // Different structs get the name of their parent
    [InlineData("""{"a":{"item":{"x":1}},"b":{"item":{"y":2}}}""", "Root{a:A,b:B} A{item:Item} Item{x:i32} B{item:BItem} BItem{y:i32}")]
    // Structs are compared after reconciliation, regardless of key order
    [InlineData("""{"a":{"item":{"x":1,"y":2}},"b":{"item":{"y":3,"x":4}}}""", "Root{a:A,b:B} A{item:Item} Item{x:i32,y:i32} B{item:Item}")]
    [InlineData("""{"a":{"item":[{"x":1},{"x":null}]},"b":{"item":[{"x":4}]}}""", "Root{a:A,b:B} A{item:Vec<ItemItem>} ItemItem{x:Option<i32>} B{item:Vec<BItemItem>} BItemItem{x:i32}")]
    // The contents of nested structs are compared too
    [InlineData(
        """{"a":{"item":{"v":{"x":1}}},"b":{"item":{"v":{"x":true}}},"c":{"item":{"v":{"x":2}}}}""",
        "Root{a:A,b:B,c:C} A{item:Item} Item{v:V} V{x:i32} B{item:BItem} BItem{v:BItemV} BItemV{x:bool} C{item:Item}"
    )]
    // Clash with the root
    [InlineData("""{"root":{"z":1}}""", "Root{root:RootRoot} RootRoot{z:i32}")]
    // Reserved names
    [InlineData("""{"string":{"x":"a"},"self":{"x":1}}""", "Root{string:RootString,self_:RootSelf} RootString{x:String} RootSelf{x:i32}")]
    [InlineData(
        """{"a":{"vec":{"x":1}},"b":{"vec":{"x":1}}}""",
        "Root{a:A,b:B} A{vec:AVec} AVec{x:i32} B{vec:AVec}"
    )]
    // The name with the parent prefix is also taken
    [InlineData(
        """{"b_item":{"p":1},"b_item2":{"q":1},"item":{"x":1},"b":{"item":{"y":2}}}""",
        "Root{b_item:BItem,b_item2:BItem2,item:Item,b:B} BItem{p:i32} BItem2{q:i32} Item{x:i32} B{item:BItem3} BItem3{y:i32}"
    )]
    // Names that are not valid on their own
    [InlineData("""{"!!":{"x":1},"1st":{"y":1}}""", "Root{field:Type,_1st:_1st} Type{x:i32} _1st{y:i32}")]
    internal void StructClashTest(string input, string expectedStructs)
        => Assert.Equal(expectedStructs, Summarize(RustTestUtils.Parse(input)));

    [Theory]
    [InlineData("reserved", "String", "Root{a:RootString,b:RootString2} RootString{x:i32} RootString2{y:i32}")]
    [InlineData("keyword", "type", "Root{a:Roottype,b:Roottype2} Roottype{x:i32} Roottype2{y:i32}")]
    [InlineData("primitive", "i32", "Root{a:Rooti32,b:Rooti322} Rooti32{x:i32} Rooti322{y:i32}")]
    [InlineData("regular", "Same", "Root{a:Same,b:RootSame} Same{x:i32} RootSame{y:i32}")]
    [InlineData("empty", "", "Root{a:Type,b:RootType} Type{x:i32} RootType{y:i32}")]
    internal void CustomHandlerClashTest(string _, string handlerResult, string expectedStructs)
    {
        var output = RustTestUtils.Parse("""{"a":{"x":1},"b":{"y":1}}""", new() { TypeNameHandler = _ => handlerResult });
        Assert.Equal(expectedStructs, Summarize(output));
    }

    /// <summary>
    /// Converts an object that has the specified keys.
    /// </summary>
    private static string ParseKeys(params string[] keys)
        => RustTestUtils.Parse($"{{{string.Join(',', keys.Select(x => $"{JsonSerializer.Serialize(x)}:1"))}}}");

    /// <summary>
    /// Gets the names and fields of the generated structs, and asserts that there are no duplicates.
    /// </summary>
    private static string Summarize(string output)
    {
        var structs = StructRegex().Matches(output)
            .Select(x => (
                Name: x.Groups[1].Value,
                Fields: FieldRegex().Matches(x.Groups[2].Value).Select(y => (Name: y.Groups[1].Value, Type: y.Groups[2].Value)).ToArray()
            ))
            .ToArray();

        Assert.Distinct(structs.Select(x => x.Name));
        Assert.All(structs, x => Assert.Distinct(x.Fields.Select(y => y.Name)));

        return string.Join(' ', structs.Select(x => $"{x.Name}{{{string.Join(',', x.Fields.Select(y => $"{y.Name}:{y.Type}"))}}}"));
    }

    [GeneratedRegex(@"struct (\S+) \{\n(.*?)^\}", RegexOptions.Singleline | RegexOptions.Multiline)]
    private static partial Regex StructRegex();

    [GeneratedRegex("^    pub (\\S+): (.+),$", RegexOptions.Multiline)]
    private static partial Regex FieldRegex();
}
