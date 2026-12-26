using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.TypeScriptTests;

/// <summary>
/// Tests the Zod schemas.
/// </summary>
public sealed class TypeScriptZodTests
{
    private const string _guid = "\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"";
    private const string _offsetSchema = "z.iso.datetime({ offset: true })";
    private const string _localSchema = "z.iso.datetime({ local: true })";
    private const string _dateSchema = "z.iso.date()";

    private static readonly Json2SharpTypeScriptOptions _options = new() { TargetType = TypeScriptObjectType.Zod };

    [Fact]
    internal void SchemaTest()
    {
        // The shared type comes before all others.
        const string input = """{"author":{"tag":{"id":1}},"book":{"tag":{"id":2},"pages":[{"text":null}]}}""";
        const string expectedOutput = """
            import { z } from "zod";

            export const PagesItem = z.object({
                text: z.unknown(),
            });
            export type PagesItem = z.infer<typeof PagesItem>;

            export const Tag = z.object({
                id: z.int(),
            });
            export type Tag = z.infer<typeof Tag>;

            export const Book = z.object({
                tag: Tag,
                pages: z.array(PagesItem),
            });
            export type Book = z.infer<typeof Book>;

            export const Author = z.object({
                tag: Tag,
            });
            export type Author = z.infer<typeof Author>;

            export const Root = z.object({
                author: Author,
                book: Book,
            });
            export type Root = z.infer<typeof Root>;
            """;

        OutputUtils.AssertOutput(expectedOutput, TypeScriptTestUtils.Parse(input, _options));
    }

    [Fact]
    internal void ExportAndReadOnlyTest()
    {
        const string expectedOutput = """
            import { z } from "zod";

            const A = z.object({
                b: z.array(z.int()).readonly(),
            }).readonly();
            type A = z.infer<typeof A>;

            const Root = z.object({
                a: A,
            }).readonly();
            type Root = z.infer<typeof Root>;
            """;

        OutputUtils.AssertOutput(expectedOutput, TypeScriptTestUtils.Parse("""{"a":{"b":[1]}}""", _options with { IsExported = false, IsReadOnly = true }));
    }

    [Theory]
    [MemberData(nameof(OutputUtils.Indentations), MemberType = typeof(OutputUtils))]
    internal void IndentationTest(IndentationCharacterType character, int amount, string expectedPadding)
    {
        var options = _options with { IndentationPaddingCharacter = character, IndentationCharacterAmount = amount };

        Assert.Contains($"{expectedPadding}a: z.int(),", TypeScriptTestUtils.Parse("""{"a":1}""", options).Split('\n'));
    }

    [Theory]
    [InlineData("true", "z.boolean()")]
    // Numbers
    [InlineData("0", "z.int()")]
    [InlineData("-0", "z.int()")]
    [InlineData("9007199254740991", "z.int()")]
    [InlineData("-9007199254740991", "z.int()")]
    [InlineData("9007199254740992", "z.number()")]
    [InlineData("-9007199254740992", "z.number()")]
    [InlineData("1.5", "z.number()")]
    [InlineData("1.0", "z.number()")]
    [InlineData("1e2", "z.number()")]
    // Date and time with offset
    [InlineData("\"2024-05-19T01:23:10Z\"", _offsetSchema)]
    [InlineData("\"2024-05-19T01:23:10+02:00\"", _offsetSchema)]
    [InlineData("\"2024-05-19T01:23:10.1234567891234-03:30\"", _offsetSchema)]
    [InlineData("\"2024-05-19T01:23Z\"", "z.string()")]
    [InlineData("\"2024-05-19T01:23:10+24:00\"", "z.string()")]
    [InlineData("\"2024-05-19T01:23:10z\"", "z.string()")]
    [InlineData("\"2023-02-29T01:23:10Z\"", "z.string()")]
    // Date and time without offset
    [InlineData("\"2024-05-19T01:23:10\"", _localSchema)]
    [InlineData("\"2024-05-19T01:23:10.5\"", _localSchema)]
    [InlineData("\"2024-05-19T01:23\"", "z.string()")]
    [InlineData("\"2024-05-19 01:23:10\"", "z.string()")]
    [InlineData("\"2024-05-19T24:00:00\"", "z.string()")]
    // Date only
    [InlineData("\"2024-02-29\"", _dateSchema)]
    [InlineData("\"2023-02-29\"", "z.string()")]
    [InlineData("\"2024-05-19\\n\"", "z.string()")]
    // Other text
    [InlineData(_guid, "z.guid()")]
    [InlineData("\"12345678-1234-1234-1234-123456789012\"", "z.guid()")]
    [InlineData("\"6c33ac26953b46bf8a5da34e1b99e5df\"", "z.string()")]
    [InlineData("\"01:23:10\"", "z.string()")]
    [InlineData("\"\"", "z.string()")]
    // Unknown types never mention null
    [InlineData("null", "z.unknown()")]
    [InlineData("{}", "z.unknown()")]
    [InlineData("[1,\"a\",null]", "z.array(z.unknown())")]
    // Containers
    [InlineData("[1,null]", "z.array(z.int().nullable())")]
    [InlineData("[[1],null]", "z.array(z.array(z.int()).nullable())")]
    [InlineData("[{\"a\":1}]", "z.array(VItem)")]
    [InlineData("[{\"a\":1},null]", "z.array(VItem.nullable())")]
    [InlineData("{\"1\":1,\"2\":null}", "z.record(z.string(), z.int().nullable())")]
    // Different kinds of numbers and text
    [InlineData("[1,2.5]", "z.array(z.number())")]
    [InlineData("[1,9007199254740992]", "z.array(z.number())")]
    [InlineData("[\"2024-05-19\",\"2024-05-19T01:23:10Z\"]", "z.array(z.string())")]
    [InlineData("[\"2024-05-19T01:23:10\",\"2024-05-19T01:23:10Z\"]", "z.array(z.string())")]
    [InlineData("[\"2024-05-19\"," + _guid + "]", "z.array(z.string())")]
    internal void SchemaMappingTest(string value, string expectedSchema)
        => Assert.Equal([$"v: {expectedSchema}"], TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.Parse($$"""{"v":{{value}}}""", _options)));

    [Theory]
    [InlineData("z.int()", """{"v":1}""", """{"v":2}""")]
    [InlineData("z.int().optional()", """{"v":1}""", "{}")]
    [InlineData("z.int().nullable()", """{"v":1}""", """{"v":null}""")]
    [InlineData("z.int().nullable().optional()", """{"v":1}""", """{"v":null}""", "{}")]
    [InlineData("z.unknown().optional()", """{"v":null}""", "{}")]
    [InlineData("V.nullable().optional()", """{"v":{"x":1}}""", """{"v":null}""", "{}")]
    internal void MissingAndNullTest(string expectedSchema, params string[] samples)
        => Assert.Equal([$"v: {expectedSchema}"], TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.Parse($"[{string.Join(',', samples)}]", _options)));

    [Theory]
    [InlineData("\"2024-05-19T01:23:10Z\"", _offsetSchema + ".transform((value) => new Date(value))")]
    [InlineData("\"2024-05-19T01:23:10\"", _localSchema)]
    [InlineData("\"2024-05-19\"", _dateSchema)]
    [InlineData("[\"2024-05-19T01:23:10Z\",\"2024-05-19\"]", "z.array(z.string()).readonly()")]
    [InlineData("[\"2024-05-19T01:23:10Z\",null]", "z.array(" + _offsetSchema + ".transform((value) => new Date(value)).nullable()).readonly()")]
    [InlineData("{\"1\":[1]}", "z.record(z.string(), z.array(z.int()).readonly()).readonly()")]
    internal void ModifierOrderTest(string value, string expectedSchema)
    {
        var options = _options with { ZodDateHandling = ZodDateHandling.JsDate, IsReadOnly = true };

        Assert.Equal([$"v: {expectedSchema}"], TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.Parse($$"""{"v":{{value}}}""", options)));
        Assert.Equal([$"v: {expectedSchema}.nullable().optional()"], TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.Parse($$"""[{"v":{{value}}},{"v":null},{}]""", options)));
    }

    [Fact]
    internal void AnyTest()
        => Assert.Equal(["a: z.any()", "b: z.array(z.any())"], TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.Parse("""{"a":null,"b":[null]}""", _options with { UseAny = true })));

    [Fact]
    internal void DateHandlingWithoutDetectionTest()
    {
        const string input = """{"a":"2024-05-19T01:23:10Z"}""";
        var options = _options with { DetectDates = false };

        Assert.Equal(["a: z.string()"], TypeScriptTestUtils.GetRootMembers(TypeScriptTestUtils.Parse(input, options with { ZodDateHandling = ZodDateHandling.JsDate })));

        // Interfaces ignore the option.
        Assert.Equal(TypeScriptTestUtils.Parse(input), TypeScriptTestUtils.Parse(input, new() { ZodDateHandling = ZodDateHandling.JsDate }));
    }
}
