using Json2SharpLib.Emitters.CSharp;
using Json2SharpLib.Emitters.Dart;
using Json2SharpLib.Emitters.Go;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Emitters.Java;
using Json2SharpLib.Emitters.JavaScript;
using Json2SharpLib.Emitters.Kotlin;
using Json2SharpLib.Emitters.Python;
using Json2SharpLib.Emitters.Rust;
using Json2SharpLib.Emitters.TypeScript;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Text.Json;

namespace Json2SharpTests.InferenceTests;

public sealed class TypeMergingTests
{
    [Theory]
    [InlineData("""{"author":{"id":1,"name":"a"},"category":{"id":2,"name":"b"}}""", "Root{author:Author,category:Category} Author Category", "Root{author:Author,category:Author} Author")]
    // The order of the keys does not matter
    [InlineData("""{"a":{"x":1,"y":"a"},"b":{"y":"b","x":2}}""", "Root{a:A,b:B} A B", "Root{a:A,b:A} A")]
    // Array elements
    [InlineData("""{"as":[{"x":1}],"bs":[[{"x":2}]],"c":{"x":3}}""", "Root{as:AsItem,bs:BsItem,c:C} AsItem BsItem C", "Root{as:AsItem,bs:AsItem,c:AsItem} AsItem")]
    // Different types, keys, nullability or possibility of being missing
    [InlineData("""{"a":{"x":1},"b":{"x":"a"}}""", "Root{a:A,b:B} A B", "Root{a:A,b:B} A B")]
    [InlineData("""{"a":{"x":1},"b":{"y":1}}""", "Root{a:A,b:B} A B", "Root{a:A,b:B} A B")]
    [InlineData("""{"a":{"x":1},"b":{"x":1,"y":1}}""", "Root{a:A,b:B} A B", "Root{a:A,b:B} A B")]
    [InlineData("""{"a":{"x":[1]},"b":{"x":[1,null]}}""", "Root{a:A,b:B} A B", "Root{a:A,b:B} A B")]
    [InlineData("""{"a":{"x":[1]},"b":{"x":[[1]]}}""", "Root{a:A,b:B} A B", "Root{a:A,b:B} A B")]
    [InlineData("""{"a":[{"x":1},{"x":2}],"b":[{"x":1},{"x":null}]}""", "Root{a:AItem,b:BItem} AItem BItem", "Root{a:AItem,b:BItem} AItem BItem")]
    [InlineData("""{"a":[{"x":1},{"x":null}],"b":[{"x":1,"y":1},{"y":1}]}""", "Root{a:AItem,b:BItem} AItem BItem", "Root{a:AItem,b:BItem} AItem BItem")]
    [InlineData("""{"a":[{"y":1,"x":1},{"y":1}],"b":[{"x":1,"y":1},{"x":null,"y":1}]}""", "Root{a:AItem,b:BItem} AItem BItem", "Root{a:AItem,b:BItem} AItem BItem")]
    // Several levels of nesting
    [InlineData(
        """{"a":{"b":{"x":1},"c":[{"d":{"y":1}}]},"e":{"c":[{"d":{"y":2}}],"b":{"x":3}},"f":{"y":3}}""",
        "Root{a:A,e:E,f:F} A{b:B,c:CItem} B CItem{d:D} D E{c:CItem,b:B} F",
        "Root{a:A,e:A,f:D} A{b:B,c:CItem} B CItem{d:D} D"
    )]
    [InlineData(
        """{"a":{"p":{"x":1}},"b":{"p":{"x":"a"}}}""",
        "Root{a:A,b:B} A{p:P} P B{p:BP} BP",
        "Root{a:A,b:B} A{p:P} P B{p:BP} BP"
    )]
    // Nested types are compared by their members, even if they had to be renamed
    [InlineData(
        """{"p":{"z":1},"a":{"p":{"x":1}},"b":{"p":{"x":2}}}""",
        "Root{p:P,a:A,b:B} P A{p:AP} AP B{p:AP}",
        "Root{p:P,a:A,b:A} P A{p:AP} AP"
    )]
    // The root is never merged
    [InlineData("""{"a":{"b":{"x":1}},"b":{"x":1}}""", "Root{a:A,b:B} A{b:B} B", "Root{a:A,b:B} A{b:B} B")]
    [InlineData("""[{"x":1,"a":{"x":1}},{"x":1}]""", "Root{a:A} A", "Root{a:A} A")]
    internal void MergeTest(string input, string expectedTypes, string expectedMergedTypes)
    {
        foreach (var createRules in GetRules())
        {
            Assert.Equal(expectedTypes, GetTypes(input, createRules(false, static x => x.DefaultName)));
            Assert.Equal(expectedMergedTypes, GetTypes(input, createRules(true, static x => x.DefaultName)));
        }
    }

    [Fact]
    internal void CustomHandlerTest()
    {
        const string input = """{"a":{"x":1},"b":{"x":1},"c":{"y":1}}""";
        Assert.All(GetRules(), x => Assert.Equal("Root{a:my_a,b:my_a,c:my_c} my_a my_c", GetTypes(input, x(true, static y => "my_" + y.JsonName))));
    }

    [Fact]
    internal void SameNameTest()
    {
        // These types only differ in something records don't show, so they are always shared.
        const string input = """{"a":{"item":[{"x":1},{}]},"b":{"item":[{"x":1},{"x":null}]},"c":[{"x":1},{"x":null}]}""";
        var rules = new CSharpRules(new() { MergeIdenticalTypes = true }, false, FrozenSet<string>.Empty);

        Assert.Equal("Root{a:A,b:B,c:ItemItem} A{item:ItemItem} ItemItem B{item:ItemItem}", GetTypes(input, rules));
    }

    /// <summary>
    /// Gets functions that create the rules of all languages.
    /// </summary>
    private static IEnumerable<Func<bool, Func<TypeNameContext, string>, LanguageRules>> GetRules()
    {
        yield return static (x, y) => new CSharpRules(new() { MergeIdenticalTypes = x, TypeNameHandler = y }, true, FrozenSet<string>.Empty);
        yield return static (x, y) => new JavaRules(new() { MergeIdenticalTypes = x, TypeNameHandler = y }, false, FrozenSet<string>.Empty);
        yield return static (x, y) => new KotlinRules(new() { MergeIdenticalTypes = x, TypeNameHandler = y }, KotlinxTypeHandling.Contextual);
        yield return static (x, y) => new PythonRules(new Json2SharpPythonOptions() { MergeIdenticalTypes = x, TypeNameHandler = y }, false, false, FrozenSet<string>.Empty);
        yield return static (x, y) => new RustRules(new Json2SharpRustOptions() { MergeIdenticalTypes = x, TypeNameHandler = y });
        yield return static (x, y) => new TypeScriptRules(new() { MergeIdenticalTypes = x, TypeNameHandler = y });
        yield return static (x, y) => new TypeScriptZodRules(new() { MergeIdenticalTypes = x, TypeNameHandler = y });
        yield return static (x, y) => new GoRules(new() { MergeIdenticalTypes = x, TypeNameHandler = y });
        yield return static (x, y) => new DartRules(new() { MergeIdenticalTypes = x, TypeNameHandler = y });
        yield return static (x, y) => new JavaScriptRules(new() { MergeIdenticalTypes = x, TypeNameHandler = y });
        yield return static (x, y) => new JavaScriptZodRules(new() { MergeIdenticalTypes = x, TypeNameHandler = y });
    }

    /// <summary>
    /// Gets the names of the generated types and the generated types used by their members.
    /// </summary>
    private static string GetTypes(string input, LanguageRules rules)
    {
        var shape = new JsonShape(rules);
        var root = JsonElement.Parse(input);

        foreach (var sample in (root.ValueKind is JsonValueKind.Array) ? root.EnumerateArray().ToArray() : [root])
            shape.Add(sample);

        return string.Join(' ', TypeNaming.AssignTypeNames(shape.ToObject("Root")!, rules).Select(Describe));

        static string Describe(InferredObject type)
        {
            var members = type.Members
                .Where(x => x.Type.Innermost.Object is not null)
                .Select(x => $"{x.JsonName}:{x.Type.Innermost.Object!.Name}")
                .ToArray();

            return (members.Length is 0) ? type.Name : $"{type.Name}{{{string.Join(',', members)}}}";
        }
    }
}
