using Json2SharpLib;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.JavaScriptTests;

/// <summary>
/// Tests the JSDoc type definitions.
/// </summary>
public sealed class JavaScriptJsDocTests
{
    private const string _nested = """[{"id":1,"thing":{"tags":["a"]}},{"thing":null}]""";

    private static readonly Json2SharpJavaScriptOptions _propertyOptions = new() { JsDocLayout = JsDocLayout.Property };

    [Fact]
    internal void InlineLayoutTest()
    {
        const string expectedOutput = """
            /**
             * @typedef {{
             *     id?: number;
             *     thing: Thing | null;
             * }} Root
             */

            /**
             * @typedef {{
             *     tags: string[];
             * }} Thing
             */

            export {};
            """;

        var output = JavaScriptTestUtils.Parse(_nested);

        OutputUtils.AssertOutput(expectedOutput, output);
        Assert.Equal(output, JavaScriptTestUtils.Parse(_nested, new() { TargetType = JavaScriptObjectType.JsDoc, JsDocLayout = JsDocLayout.Inline }));
    }

    [Fact]
    internal void PropertyLayoutTest()
    {
        const string expectedOutput = """
            /**
             * @typedef {Object} Root
             * @property {number} [id]
             * @property {Thing | null} thing
             */

            /**
             * @typedef {Object} Thing
             * @property {string[]} tags
             */

            export {};
            """;

        OutputUtils.AssertOutput(expectedOutput, JavaScriptTestUtils.Parse(_nested, _propertyOptions));
    }

    [Theory]
    [InlineData(JsDocLayout.Inline, false)]
    [InlineData(JsDocLayout.Inline, true)]
    [InlineData(JsDocLayout.Property, false)]
    internal void ExportTest(JsDocLayout layout, bool isReadOnly)
    {
        var options = new Json2SharpJavaScriptOptions() { JsDocLayout = layout, IsReadOnly = isReadOnly };
        var output = JavaScriptTestUtils.Parse(_nested, options with { IsExported = false });

        // The empty export is the only difference.
        Assert.EndsWith("\n */", output);
        Assert.Equal(output + "\n\nexport {};", JavaScriptTestUtils.Parse(_nested, options));
    }

    [Fact]
    internal void FallbackTest()
    {
        // Only the type with the key that is not supported has a different layout.
        const string expectedOutput = """
            /**
             * @typedef {Object} Root
             * @property {A} a
             * @property {C} c
             */

            /**
             * @typedef {{
             *     "x:y"?: number;
             *     z: Z;
             * }} A
             */

            /**
             * @typedef {Object} Z
             * @property {number} w
             */

            /**
             * @typedef {Object} C
             * @property {number} d-e
             */

            export {};
            """;

        const string input = """[{"a":{"x:y":1,"z":{"w":1}},"c":{"d-e":1}},{"a":{"z":{"w":1}},"c":{"d-e":1}}]""";

        OutputUtils.AssertOutput(expectedOutput, JavaScriptTestUtils.Parse(input, _propertyOptions));
    }

    [Theory]
    [MemberData(nameof(OutputUtils.Indentations), MemberType = typeof(OutputUtils))]
    internal void IndentationTest(IndentationCharacterType character, int amount, string expectedPadding)
    {
        var options = new Json2SharpJavaScriptOptions() { IndentationPaddingCharacter = character, IndentationCharacterAmount = amount };

        Assert.Contains($" * {expectedPadding}a: number;", JavaScriptTestUtils.Parse("""{"a":1}""", options).Split('\n'));

        // Tags are never indented.
        Assert.Contains(" * @property {number} a", JavaScriptTestUtils.Parse("""{"a":1}""", options with { JsDocLayout = JsDocLayout.Property }).Split('\n'));
    }

    [Theory]
    [InlineData("true", "boolean")]
    [InlineData("1", "number")]
    [InlineData("1.5", "number")]
    [InlineData("\"a\"", "string")]
    [InlineData("\"2024-05-19T01:23:10Z\"", "string")]
    [InlineData("\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"", "string")]
    // Unknown types never mention null
    [InlineData("null", "unknown")]
    [InlineData("{}", "unknown")]
    [InlineData("[]", "unknown[]")]
    [InlineData("[1,\"a\",null]", "unknown[]")]
    // Containers
    [InlineData("[1,null]", "(number | null)[]")]
    [InlineData("[[1,null],null]", "((number | null)[] | null)[]")]
    [InlineData("[{\"a\":1}]", "VItem[]")]
    [InlineData("{\"1\":1,\"2\":null}", "Record<string, number | null>")]
    [InlineData("[{\"1\":[1]},null]", "(Record<string, number[]> | null)[]")]
    internal void TypeMappingTest(string value, string expectedType)
    {
        var input = $$"""{"v":{{value}}}""";

        Assert.Equal([$"v: {expectedType};"], JavaScriptTestUtils.GetDocMembers(JavaScriptTestUtils.Parse(input)));
        Assert.Equal([$"@property {{{expectedType}}} v"], JavaScriptTestUtils.GetDocMembers(JavaScriptTestUtils.Parse(input, _propertyOptions)));
    }

    [Theory]
    [InlineData("v: number;", "{number} v", """{"v":1}""", """{"v":2}""")]
    [InlineData("v?: number;", "{number} [v]", """{"v":1}""", "{}")]
    [InlineData("v: number | null;", "{number | null} v", """{"v":1}""", """{"v":null}""")]
    [InlineData("v?: number | null;", "{number | null} [v]", """{"v":1}""", """{"v":null}""", "{}")]
    [InlineData("v: unknown;", "{unknown} v", """{"v":1}""", """{"v":"a"}""", """{"v":null}""")]
    [InlineData("v?: unknown;", "{unknown} [v]", """{"v":null}""", "{}")]
    [InlineData("v?: (string | null)[] | null;", "{(string | null)[] | null} [v]", """{"v":["a",null]}""", """{"v":null}""", "{}")]
    [InlineData("v?: Record<string, number | null>;", "{Record<string, number | null>} [v]", """{"v":{"1":1,"2":null}}""", "{}")]
    internal void MissingAndNullTest(string expectedMember, string expectedTag, params string[] samples)
    {
        var input = $"[{string.Join(',', samples)}]";

        Assert.Equal([expectedMember], JavaScriptTestUtils.GetDocMembers(JavaScriptTestUtils.Parse(input)));
        Assert.Equal([$"@property {expectedTag}"], JavaScriptTestUtils.GetDocMembers(JavaScriptTestUtils.Parse(input, _propertyOptions)));
    }

    [Fact]
    internal void ReadOnlyTest()
    {
        const string expectedOutput = """
            /**
             * @typedef {{
             *     readonly a: readonly (number | null)[];
             *     readonly b?: Readonly<Record<string, readonly number[]>> | null;
             *     readonly c: C;
             * }} Root
             */

            /**
             * @typedef {{
             *     readonly d: number;
             * }} C
             */

            export {};
            """;

        const string input = """[{"a":[1,null],"b":{"1":[1]},"c":{"d":1}},{"a":[],"b":null,"c":{"d":1}},{"a":[],"c":{"d":1}}]""";

        OutputUtils.AssertOutput(expectedOutput, JavaScriptTestUtils.Parse(input, new() { IsReadOnly = true, JsDocLayout = JsDocLayout.Inline }));
    }

    [Theory]
    [InlineData(JavaScriptObjectType.JsDoc, _nested, "Root")]
    [InlineData((JavaScriptObjectType)byte.MaxValue, _nested, "Root")]
    // The options are checked before the JSON and the type name.
    [InlineData(JavaScriptObjectType.JsDoc, """{"a":""", "Root")]
    [InlineData(JavaScriptObjectType.JsDoc, "[1]", "Root")]
    [InlineData(JavaScriptObjectType.JsDoc, _nested, "foo bar")]
    internal void ReadOnlyTagsTest(JavaScriptObjectType targetType, string input, string objectName)
    {
        // The order in which the options are set does not matter.
        Json2SharpJavaScriptOptions[] contradictoryOptions =
        [
            _propertyOptions with { TargetType = targetType, IsReadOnly = true },
            new Json2SharpJavaScriptOptions() { IsReadOnly = true } with { JsDocLayout = JsDocLayout.Property, TargetType = targetType }
        ];

        Assert.All(contradictoryOptions, x =>
        {
            var exception = Assert.Throws<ArgumentException>("options", () => JavaScriptTestUtils.Parse(input, x, objectName));

            Assert.StartsWith("JSDoc \"@property\" tags cannot be read-only. Use the inline layout or disable read-only members.", exception.Message);
        });
    }

    [Fact]
    internal void ReadOnlyTagsInOtherLanguagesTest()
    {
        var contradictoryOptions = _propertyOptions with { IsReadOnly = true };

        Assert.All(
            Enum.GetValues<Language>().Where(x => x is not Language.JavaScript),
            x => Assert.Equal(
                Json2Sharp.Parse(_nested, x),
                Json2Sharp.Parse(_nested, new Json2SharpOptions() { TargetLanguage = x, JavaScriptOptions = contradictoryOptions })
            )
        );
    }

    [Fact]
    internal void AnyTest()
    {
        const string input = """{"a":null,"b":[1,"a"],"c":{"1":[]}}""";

        Assert.Equal(["a: any;", "b: any[];", "c: Record<string, any[]>;"], JavaScriptTestUtils.GetDocMembers(JavaScriptTestUtils.Parse(input, new() { UseAny = true })));
        Assert.Equal(
            ["@property {any} a", "@property {any[]} b", "@property {Record<string, any[]>} c"],
            JavaScriptTestUtils.GetDocMembers(JavaScriptTestUtils.Parse(input, _propertyOptions with { UseAny = true }))
        );
    }

    [Fact]
    internal void DetectionTest()
    {
        const string input = """{"a":"2024-05-19","b":"6c33ac26-953b-46bf-8a5d-a34e1b99e5df"}""";

        Assert.Equal(JavaScriptTestUtils.Parse(input), JavaScriptTestUtils.Parse(input, new() { DetectDates = false, DetectGuids = false }));
    }

    [Fact]
    internal void UnknownEnumValueTest()
    {
        // Like in TypeScript, unknown values result in the default structure.
        var expectedOutput = JavaScriptTestUtils.Parse(_nested);

        Assert.Equal(expectedOutput, JavaScriptTestUtils.Parse(_nested, new() { TargetType = (JavaScriptObjectType)byte.MaxValue }));
        Assert.Equal(expectedOutput, JavaScriptTestUtils.Parse(_nested, new() { JsDocLayout = (JsDocLayout)byte.MaxValue }));
        Assert.Equal(
            JavaScriptTestUtils.Parse(_nested, new() { IsReadOnly = true }),
            JavaScriptTestUtils.Parse(_nested, new() { IsReadOnly = true, JsDocLayout = (JsDocLayout)byte.MaxValue })
        );
    }

    [Theory]
    [InlineData("1")]
    [InlineData("[]")]
    [InlineData("[1, 2]")]
    [InlineData("{}")]
    [InlineData("[{}, {}]")]
    internal void InvalidRootTest(string input)
    {
        var expectedException = Assert.Throws<InvalidOperationException>(() => Json2Sharp.Parse(input, Language.TypeScript));
        var actualException = Assert.Throws<InvalidOperationException>(() => Json2Sharp.Parse(input, Language.JavaScript));

        Assert.Equal(expectedException.Message, actualException.Message);
    }
}
