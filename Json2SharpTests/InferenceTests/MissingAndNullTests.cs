using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Emitters.Rust;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpLib.Models.LanguageOptions.Abstractions;
using System.Text.Json;

namespace Json2SharpTests.InferenceTests;

/// <summary>
/// Tests the difference between keys that can be missing and values that can be null.
/// </summary>
public sealed class MissingAndNullTests
{
    [Theory]
    [InlineData(false, false, """{"v":1}""", """{"v":2}""")]
    [InlineData(false, true, """{"v":1}""", """{"v":null}""")]
    [InlineData(true, false, """{"v":1}""", "{}")]
    [InlineData(true, true, """{"v":1}""", """{"v":null}""", "{}")]
    // Only null
    [InlineData(false, true, """{"v":null}""")]
    [InlineData(true, true, """{"v":null}""", "{}")]
    // Repeated keys
    [InlineData(false, true, """{"v":1,"v":null}""")]
    [InlineData(true, false, """{"v":1,"v":2}""", "{}")]
    // Null inside of containers
    [InlineData(false, false, """{"v":[null]}""")]
    [InlineData(true, false, """{"v":[1,null]}""", "{}")]
    [InlineData(false, false, """{"v":{"1":1,"2":null}}""")]
    // Containers that are null
    [InlineData(false, true, """{"v":[1]}""", """{"v":null}""")]
    [InlineData(false, true, """{"v":{"1":1}}""", """{"v":null}""")]
    internal void MemberTest(bool canBeMissing, bool canBeNull, params string[] samples)
    {
        var separated = Assert.Single(Infer(new SeparatingRules(false), samples).Members);
        var combined = Assert.Single(Infer(new RustRules(new Json2SharpRustOptions()), samples).Members);

        Assert.Equal((canBeMissing, canBeNull, canBeNull), (separated.CanBeMissing, separated.CanBeNull, separated.Type.IsNullable));
        Assert.Equal((canBeMissing, canBeNull, canBeMissing || canBeNull), (combined.CanBeMissing, combined.CanBeNull, combined.Type.IsNullable));
    }

    [Fact]
    internal void ElementTest()
    {
        var type = Assert.Single(Infer(new SeparatingRules(false), """{"v":[{"1":1,"2":null}]}""", "{}").Members).Type;

        Assert.Equal([false, false, true], type.Levels.Select(x => x.IsNullable));
    }

    [Fact]
    internal void MergeTest()
    {
        // Each type is different in a language that separates missing keys and null.
        const string input = """
            {
                "always": [ { "x": 1 }, { "x": 2 } ],
                "missing": [ { "x": 1 }, {} ],
                "nullable": [ { "x": 1 }, { "x": null } ],
                "both": [ { "x": 1 }, { "x": null }, {} ],
                "both_again": [ {}, { "x": null }, { "x": 1 } ]
            }
            """;

        Assert.Equal(["Root", "AlwaysItem", "MissingItem", "NullableItem", "BothItem", "BothAgainItem"], GetNames(new SeparatingRules(false), input));
        Assert.Equal(["Root", "AlwaysItem", "MissingItem", "NullableItem", "BothItem"], GetNames(new SeparatingRules(true), input));

        // Other languages do not know the difference between "missing" and "both".
        Assert.Equal(["Root", "AlwaysItem", "MissingItem", "NullableItem"], GetNames(new RustRules(new Json2SharpRustOptions() { MergeIdenticalTypes = true }), input));
    }

    [Fact]
    internal void SameNameTest()
    {
        // Types with the same name are shared without merging, but only if their code is the same.
        const string input = """
            {
                "a": { "item": [ { "x": 1 }, {} ] },
                "b": { "item": [ { "x": 1 }, { "x": null }, {} ] },
                "c": { "item": [ { "x": 1 }, { "x": null } ] },
                "d": { "item": [ {}, { "x": null }, { "x": 1 } ] }
            }
            """;

        Assert.Equal(["Root", "A", "ItemItem", "B", "BItemItem", "C", "CItemItem", "D"], GetNames(new SeparatingRules(false), input));
        Assert.Equal(["Root", "A", "ItemItem", "B", "C", "D"], GetNames(new RustRules(new Json2SharpRustOptions()), input));
    }

    /// <summary>
    /// Gets the names of the types that would be emitted.
    /// </summary>
    private static IEnumerable<string> GetNames(LanguageRules rules, string input)
        => TypeNaming.AssignTypeNames(Infer(rules, input), rules).Select(x => x.Name);

    /// <summary>
    /// Infers a type that fits all samples.
    /// </summary>
    private static InferredObject Infer(LanguageRules rules, params string[] samples)
    {
        var shape = new JsonShape(rules);

        foreach (var sample in samples)
            shape.Add(JsonElement.Parse(sample));

        return shape.ToObject("Root")!;
    }

    private sealed record Options : BaseLanguageOptions;

    /// <summary>
    /// The rules of a language that separates missing keys and null.
    /// </summary>
    private sealed class SeparatingRules(bool mergeIdenticalTypes) : LanguageRules(new Options() { MergeIdenticalTypes = mergeIdenticalTypes })
    {
        public override string LanguageName => "Test";
        public override string BoolType => "bool";
        public override string TextType => "text";
        public override string UnknownType => "unknown";
        public override bool SeparatesMissingAndNull => true;

        public override string GetTextType(JsonElement jsonElement)
            => TextType;

        public override string GetNumberType(NumberSamples numbers)
            => "number";

        public override bool IsReservedTypeName(string typeName)
            => false;

        public override string EscapeString(string text)
            => text;

        protected override string ConvertMemberName(string jsonName)
            => jsonName;

        protected override string GetTypeCode(InferredType type, string innermostName)
            => ((type.Element is null) ? innermostName : $"[{GetTypeCode(type.Element, innermostName)}]") + ((type.IsNullable) ? "?" : string.Empty);
    }
}
