using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.CSharpTests;

public sealed class CSharpDataTests
{
    private const string _nestedInput = """{"thing":{"id":1}}""";

    [Theory]
    [InlineData(CSharpSerializationAttribute.SystemTextJson, "using System.Text.Json.Serialization;\n\n", "[property: JsonPropertyName(\"some_id\")] ", "    [JsonPropertyName(\"some_id\")]\n")]
    [InlineData(CSharpSerializationAttribute.NewtonsoftJson, "using Newtonsoft.Json;\n\n", "[property: JsonProperty(\"some_id\")] ", "    [JsonProperty(\"some_id\")]\n")]
    [InlineData(CSharpSerializationAttribute.NoAttribute, "", "", "")]
    internal void SerializationAttributeTest(CSharpSerializationAttribute attribute, string expectedUsing, string expectedParameterAttribute, string expectedPropertyAttribute)
    {
        Assert.Equal(
            $"{expectedUsing}public sealed record Root(\n    {expectedParameterAttribute}int SomeId\n);",
            Parse(CSharpObjectType.Record)
        );

        Assert.Equal(
            $$"""{{expectedUsing}}public sealed class Root{{'\n'}}{{{'\n'}}{{expectedPropertyAttribute}}    public required int SomeId { get; init; }{{'\n'}}}""",
            Parse(CSharpObjectType.Class)
        );

        Assert.Equal(
            $$"""{{expectedUsing}}public readonly struct Root{{'\n'}}{{{'\n'}}{{expectedPropertyAttribute}}    public required int SomeId { get; init; }{{'\n'}}}""",
            Parse(CSharpObjectType.Struct)
        );

        string Parse(CSharpObjectType type)
            => CSharpTestUtils.Parse("""{"some_id":1}""", new() { TargetType = type, SerializationAttribute = attribute });
    }

    [Theory]
    [InlineData(CSharpAccessibilityLevel.Public, "public")]
    [InlineData(CSharpAccessibilityLevel.Internal, "internal")]
    internal void AccessibilityTest(CSharpAccessibilityLevel accessibility, string expectedModifier)
    {
        foreach (var (type, declaration) in new[] { (CSharpObjectType.Record, "sealed record"), (CSharpObjectType.Class, "sealed class"), (CSharpObjectType.Struct, "readonly struct") })
        {
            var lines = CSharpTestUtils.Parse(_nestedInput, new() { TargetType = type, AccessibilityLevel = accessibility }).Split('\n');

            Assert.Contains(lines, x => x.TrimEnd('(') == $"{expectedModifier} {declaration} Root");
            Assert.Contains(lines, x => x.TrimEnd('(') == $"{expectedModifier} {declaration} Thing");

            // The members are always public.
            Assert.Equal(type is not CSharpObjectType.Record, lines.Contains("    public required int Id { get; init; }"));
        }
    }

    [Theory]
    [InlineData(CSharpObjectType.Record, CSharpSetterType.Init, true, "public sealed record Root(")]
    [InlineData(CSharpObjectType.Record, CSharpSetterType.Init, false, "public record Root(")]
    [InlineData(CSharpObjectType.Record, CSharpSetterType.Set, true, "public sealed record Root")]
    [InlineData(CSharpObjectType.Record, CSharpSetterType.Set, false, "public record Root")]
    [InlineData(CSharpObjectType.Class, CSharpSetterType.Init, true, "public sealed class Root")]
    [InlineData(CSharpObjectType.Class, CSharpSetterType.Set, false, "public class Root")]
    // Structs cannot be inherited and are only immutable without setters
    [InlineData(CSharpObjectType.Struct, CSharpSetterType.Init, true, "public readonly struct Root")]
    [InlineData(CSharpObjectType.Struct, CSharpSetterType.Init, false, "public readonly struct Root")]
    [InlineData(CSharpObjectType.Struct, CSharpSetterType.Set, true, "public struct Root")]
    [InlineData(CSharpObjectType.Struct, CSharpSetterType.Set, false, "public struct Root")]
    internal void DeclarationTest(CSharpObjectType type, CSharpSetterType setter, bool isSealed, string expectedDeclaration)
    {
        var output = CSharpTestUtils.Parse(_nestedInput, new() { TargetType = type, SetterType = setter, IsSealed = isSealed }).Split('\n');

        Assert.Contains(expectedDeclaration, output);
        Assert.Contains(expectedDeclaration.Replace("Root", "Thing"), output);
    }

    [Theory]
    [InlineData(CSharpObjectType.Class, CSharpSetterType.Init, true, "public required int A { get; init; }", "public int? B { get; init; }")]
    [InlineData(CSharpObjectType.Class, CSharpSetterType.Init, false, "public int A { get; init; }", "public int? B { get; init; }")]
    [InlineData(CSharpObjectType.Class, CSharpSetterType.Set, true, "public required int A { get; set; }", "public int? B { get; set; }")]
    [InlineData(CSharpObjectType.Class, CSharpSetterType.Set, false, "public int A { get; set; }", "public int? B { get; set; }")]
    [InlineData(CSharpObjectType.Struct, CSharpSetterType.Init, true, "public required int A { get; init; }", "public int? B { get; init; }")]
    [InlineData(CSharpObjectType.Struct, CSharpSetterType.Set, false, "public int A { get; set; }", "public int? B { get; set; }")]
    // Records only have a primary constructor if their properties cannot be changed
    [InlineData(CSharpObjectType.Record, CSharpSetterType.Set, true, "public required int A { get; set; }", "public int? B { get; set; }")]
    [InlineData(CSharpObjectType.Record, CSharpSetterType.Set, false, "public int A { get; set; }", "public int? B { get; set; }")]
    [InlineData(CSharpObjectType.Record, CSharpSetterType.Init, true, "int A,", "int? B")]
    [InlineData(CSharpObjectType.Record, CSharpSetterType.Init, false, "int A,", "int? B")]
    internal void PropertyTest(CSharpObjectType type, CSharpSetterType setter, bool isRequired, string expectedMember, string expectedOptionalMember)
    {
        var output = CSharpTestUtils.Parse(
            """[{"a":1,"b":2},{"a":3}]""",
            new() { TargetType = type, SetterType = setter, IsPropertyRequired = isRequired, SerializationAttribute = CSharpSerializationAttribute.NoAttribute }
        );

        Assert.Contains($"    {expectedMember}\n", output);
        Assert.Contains($"    {expectedOptionalMember}\n", output);
    }

    [Theory]
    [MemberData(nameof(OutputUtils.Indentations), MemberType = typeof(OutputUtils))]
    internal void IndentationTest(IndentationCharacterType character, int amount, string expectedPadding)
    {
        Assert.Contains($"{expectedPadding}[property: JsonPropertyName(\"id\")] int Id", Parse(CSharpObjectType.Record));

        foreach (var type in new[] { CSharpObjectType.Class, CSharpObjectType.Struct })
        {
            Assert.Contains($"{expectedPadding}[JsonPropertyName(\"id\")]", Parse(type));
            Assert.Contains($"{expectedPadding}public required int Id {{ get; init; }}", Parse(type));
        }

        string[] Parse(CSharpObjectType type)
            => CSharpTestUtils.Parse("""{"id":1}""", new() { TargetType = type, IndentationPaddingCharacter = character, IndentationCharacterAmount = amount }).Split('\n');
    }

    [Theory]
    [InlineData("\"2024-05-19T01:23:10Z\"", "DateTimeOffset")]
    [InlineData("\"00:00:01\"", "TimeSpan")]
    [InlineData("\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"", "Guid")]
    [InlineData("[1]", "int[]")]
    [InlineData("18446744073709551616", "BigInteger", "using System.Numerics;\n")]
    internal void ImportTest(string value, string expectedType, string expectedUsing = "")
    {
        // The other types are in the "System" namespace, which is imported by default.
        Assert.Equal(
            $"using System.Text.Json.Serialization;\n{expectedUsing}\npublic sealed record Root(\n    [property: JsonPropertyName(\"v\")] {expectedType} V\n);",
            CSharpTestUtils.Parse($$"""{"v":{{value}}}""")
        );
    }

    [Theory]
    // Types in "System"
    [InlineData("\"2024-05-19T01:23:10Z\"", "using System;\n")]
    [InlineData("\"01:30:00\"", "using System;\n")]
    [InlineData("\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"", "using System;\n")]
    [InlineData("[[{\"a\":[null,\"01:30:00\"]}]]", "using System;\n")]
    // Dictionaries
    [InlineData("{\"1\":2}", "using System.Collections.Generic;\n")]
    [InlineData("[{\"1\":[\"01:30:00\"]}]", "using System;\nusing System.Collections.Generic;\n")]
    // Usings that don't depend on the option
    [InlineData("18446744073709551616", "", "using System.Numerics;\n")]
    [InlineData("{\"1\":18446744073709551616}", "using System.Collections.Generic;\n", "using System.Numerics;\n")]
    // Nothing needed
    [InlineData("[1,\"a\"]", "")]
    [InlineData("{\"Guid\":1,\"TimeSpan\":{\"a\":1}}", "")]
    internal void ImplicitUsingsTest(string value, string expectedImplicitUsings, string expectedUsings = "")
    {
        var input = $$"""{"v":{{value}}}""";

        foreach (var type in Enum.GetValues<CSharpObjectType>())
        {
            foreach (var (attribute, attributeUsing) in new[]
            {
                (CSharpSerializationAttribute.SystemTextJson, "using System.Text.Json.Serialization;\n"),
                (CSharpSerializationAttribute.NewtonsoftJson, "using Newtonsoft.Json;\n"),
                (CSharpSerializationAttribute.NoAttribute, "")
            })
            {
                var options = new Json2SharpCSharpOptions() { TargetType = type, SerializationAttribute = attribute };

                Assert.Equal(attributeUsing + expectedUsings, GetUsings(options, string.Empty));
                Assert.Equal(attributeUsing + expectedUsings, GetUsings(options with { Namespace = "App.Models" }, "namespace App.Models;\n\n"));
                Assert.Equal(expectedImplicitUsings + attributeUsing + expectedUsings, GetUsings(options with { AddImplicitUsings = true }, string.Empty));
                Assert.Equal(expectedImplicitUsings + attributeUsing + expectedUsings, GetUsings(options with { AddImplicitUsings = true, Namespace = "Models" }, "namespace Models;\n\n"));
            }
        }

        string GetUsings(Json2SharpCSharpOptions options, string expectedNamespace)
        {
            var output = CSharpTestUtils.Parse(input, options);
            var usings = string.Concat(output.Split('\n').TakeWhile(x => x.StartsWith("using ", StringComparison.Ordinal)).Select(x => x + '\n'));

            // The parts are separated by a single blank line, and there are no blank lines at the start.
            Assert.StartsWith($"{usings}{((usings.Length is 0) ? string.Empty : "\n")}{expectedNamespace}public ", output);
            return usings;
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(".")]
    [InlineData(".App")]
    [InlineData("App.")]
    [InlineData("App..Models")]
    [InlineData("App Models")]
    [InlineData("App-Models")]
    [InlineData("App.1st")]
    [InlineData("@class")]
    [InlineData("App.class")]
    [InlineData("App;")]
    [InlineData("App\n")]
    [InlineData("App.\ud83d\ude80")]
    // Names used by the generated code
    [InlineData("Guid")]
    [InlineData("App.Guid")]
    [InlineData("DateTime.App")]
    [InlineData("App.DateTimeOffset.Models")]
    [InlineData("App.TimeSpan")]
    [InlineData("App.BigInteger")]
    [InlineData("App.Dictionary")]
    [InlineData("App.JsonPropertyAttribute")]
    [InlineData("App.JsonPropertyNameAttribute")]
    internal void InvalidNamespaceTest(string name)
    {
        var exception = Assert.Throws<ArgumentException>(() => new Json2SharpCSharpOptions() { Namespace = name });

        Assert.Equal(nameof(Json2SharpCSharpOptions.Namespace), exception.ParamName);
        Assert.StartsWith($"\"{name}\" is not a valid namespace in C#.", exception.Message);
    }

    [Theory]
    [InlineData(CSharpObjectType.Record, "public sealed record my_some_thing(")]
    [InlineData(CSharpObjectType.Class, "public sealed class my_some_thing")]
    [InlineData(CSharpObjectType.Struct, "public readonly struct my_some_thing")]
    internal void TypeNameHandlerTest(CSharpObjectType type, string expectedDeclaration)
    {
        var output = CSharpTestUtils.Parse("""{"some_thing":{"id":1}}""", new() { TargetType = type, TypeNameHandler = static x => $"my_{x.JsonName}" }, "root_name");

        // The handler does not change the name of the root or of the members.
        Assert.Contains(" root_name", output);
        Assert.Contains("my_some_thing SomeThing", output);
        Assert.Contains($"\n{expectedDeclaration}\n", output);
    }
}
