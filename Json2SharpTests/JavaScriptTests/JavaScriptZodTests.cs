using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using System.Text.RegularExpressions;

namespace Json2SharpTests.JavaScriptTests;

/// <summary>
/// Tests the Zod schemas. Their contents are the same as in TypeScript, which has its own tests.
/// </summary>
public sealed partial class JavaScriptZodTests
{
    private const string _input = """
        [
            { "id": 1, "at": "2024-05-19T01:23:10Z", "day": "2024-05-19", "guid": "6c33ac26-953b-46bf-8a5d-a34e1b99e5df", "b": { "tag": { "x": 1 } }, "nothing": null },
            { "id": 2.5, "at": null, "map": { "1": [ 1, null ] }, "a": [ { "tag": { "x": 2 } } ], "nothing": null, "__proto__": 1, "a-b": 1, "*/": 1, "class": 1 }
        ]
        """;

    private static readonly Json2SharpJavaScriptOptions _options = new() { TargetType = JavaScriptObjectType.Zod };

    [Fact]
    internal void SchemaTest()
    {
        const string input = """{"author":{"tag":{"id":1}},"book":{"tag":{"id":2},"pages":[{"text":null}]}}""";
        const string expectedOutput = """
            import { z } from "zod";

            export const PagesItem = z.object({
                text: z.unknown(),
            });
            /** @typedef {z.infer<typeof PagesItem>} PagesItem */

            export const Tag = z.object({
                id: z.int(),
            });
            /** @typedef {z.infer<typeof Tag>} Tag */

            export const Book = z.object({
                tag: Tag,
                pages: z.array(PagesItem),
            });
            /** @typedef {z.infer<typeof Book>} Book */

            export const Author = z.object({
                tag: Tag,
            });
            /** @typedef {z.infer<typeof Author>} Author */

            export const Root = z.object({
                author: Author,
                book: Book,
            });
            /** @typedef {z.infer<typeof Root>} Root */
            """;

        OutputUtils.AssertOutput(expectedOutput, JavaScriptTestUtils.Parse(input, _options));
    }

    [Fact]
    internal void ExportAndReadOnlyTest()
    {
        const string expectedOutput = """
            import { z } from "zod";

            const A = z.object({
                b: z.array(z.int()).readonly(),
            }).readonly();
            /** @typedef {z.infer<typeof A>} A */

            const Root = z.object({
                a: A,
            }).readonly();
            /** @typedef {z.infer<typeof Root>} Root */
            """;

        OutputUtils.AssertOutput(expectedOutput, JavaScriptTestUtils.Parse("""{"a":{"b":[1]}}""", _options with { IsExported = false, IsReadOnly = true }));
    }

    [Theory]
    [InlineData("z.iso.datetime({ offset: true })", ZodDateHandling.IsoDate, false)]
    [InlineData("z.iso.datetime({ offset: true }).transform((value) => new Date(value))", ZodDateHandling.JsDate, false)]
    [InlineData("z.array(z.iso.datetime({ offset: true }).transform((value) => new Date(value))).readonly()", ZodDateHandling.JsDate, true)]
    internal void DateHandlingTest(string expectedSchema, ZodDateHandling dateHandling, bool isReadOnly)
    {
        var input = (isReadOnly) ? """{"a":["2024-05-19T01:23:10Z"]}""" : """{"a":"2024-05-19T01:23:10Z"}""";

        Assert.Contains($"    a: {expectedSchema},\n", JavaScriptTestUtils.Parse(input, _options with { ZodDateHandling = dateHandling, IsReadOnly = isReadOnly }));
    }

    [Fact]
    internal void KeyTest()
    {
        var output = JavaScriptTestUtils.ParseKeys(["", "class", "a-b", "__proto__", "*/"], _options);

        // Schemas are not in a comment, so there is nothing to escape in the last key.
        Assert.All(["\"\"", "class", "\"a-b\"", "[\"__proto__\"]", "\"*/\""], x => Assert.Contains($"    {x}: z.boolean(),\n", output));
    }

    [Fact]
    internal void TypeScriptSchemaTest()
    {
        bool[] switches = [true, false];
        var variants = Enum.GetValues<ZodDateHandling>()
            .Select(x => _options with { ZodDateHandling = x })
            .SelectMany(_ => switches, (x, y) => x with { IsExported = y })
            .SelectMany(_ => switches, (x, y) => x with { IsReadOnly = y })
            .SelectMany(_ => switches, (x, y) => x with { UseAny = y })
            .SelectMany(_ => switches, (x, y) => x with { DetectDates = y })
            .SelectMany(_ => switches, (x, y) => x with { DetectGuids = y })
            .SelectMany(_ => switches, (x, y) => x with { MergeIdenticalTypes = y });

        Assert.All(variants, x =>
        {
            var typeScriptOptions = new Json2SharpTypeScriptOptions()
            {
                TargetType = TypeScriptObjectType.Zod,
                ZodDateHandling = x.ZodDateHandling,
                IsExported = x.IsExported,
                IsReadOnly = x.IsReadOnly,
                UseAny = x.UseAny,
                DetectDates = x.DetectDates,
                DetectGuids = x.DetectGuids,
                MergeIdenticalTypes = x.MergeIdenticalTypes
            };

            var typeScript = OutputUtils.Parse(_input, new Json2SharpOptions() { TargetLanguage = Language.TypeScript, TypeScriptOptions = typeScriptOptions });

            Assert.Equal(InferredTypeRegex().Replace(typeScript, "/** @typedef {z.infer<typeof $1>} $1 */"), JavaScriptTestUtils.Parse(_input, x));
        });
    }

    [Fact]
    internal void OptionsWithoutEffectTest()
    {
        // The library accepts and ignores them.
        Assert.Equal(JavaScriptTestUtils.Parse(_input, _options), JavaScriptTestUtils.Parse(_input, _options with { JsDocLayout = JsDocLayout.Property }));
        Assert.Equal(
            JavaScriptTestUtils.Parse(_input, _options with { IsReadOnly = true }),
            JavaScriptTestUtils.Parse(_input, _options with { IsReadOnly = true, JsDocLayout = JsDocLayout.Property })
        );
        Assert.Equal(
            JavaScriptTestUtils.Parse(_input),
            JavaScriptTestUtils.Parse(_input, new() { ZodDateHandling = ZodDateHandling.JsDate })
        );
        Assert.Equal(
            JavaScriptTestUtils.Parse(_input, _options with { DetectDates = false }),
            JavaScriptTestUtils.Parse(_input, _options with { DetectDates = false, ZodDateHandling = ZodDateHandling.JsDate })
        );
    }

    [Fact]
    internal void LanguageNameTest()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => JavaScriptTestUtils.Parse("""{"a":{"x":1}}""", _options with { TypeNameHandler = static _ => "a b" }));

        Assert.EndsWith("is not a valid type name in JavaScript.", exception.Message);
    }

    [GeneratedRegex(@"^(?:export )?type (\S+) = z\.infer<typeof \1>;$", RegexOptions.Multiline)]
    private static partial Regex InferredTypeRegex();
}
