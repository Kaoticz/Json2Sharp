using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpTests.CompilerTests.Infrastructure;
using System.Text.Json;

namespace Json2SharpTests.CompilerTests;

/// <summary>
/// Compiles the generated code with the TypeScript compiler, which also checks JavaScript, and runs the Zod schemas as ES modules. <br />
/// The generated code is never changed. What uses it is in other files, which have a type named "Data" for the root type.
/// </summary>
[Trait("Category", CompilerRequirement.Category)]
public sealed class JavaScriptCompilerTests : NodeCompilerTests
{
    /// <summary>
    /// Inputs that only matter to JSDoc comments.
    /// </summary>
    private static readonly TestCase[] _commentCases =
    [
        TestCase.FromJson(
            "Keys that would end a comment",
            """
            {
                "*/": 1, "a*/b**/": { "*/": "a", "/**": [ 1 ] }, "/*": null, "*\\/": 1, "*\u002f\n*/": true, "@typedef": 1, "@property {string} x": 1, "}} Other": 1,
                "{": 1, "`*/`": 1, "{@link x}": 1, "xs": [ { "*/": 1, "plain": { "a": 1 } }, { "plain": { "a": 2 } } ], "*/ import \"missing\"; /*": 1
            }
            """
        ),
        TestCase.FromJson(
            "Keys accepted by tags",
            """
            {
                "kebab-case": 1, "a-": "a", "a--b": { "x-y": 1, "x-": null, "X--1-": [ 1, null ] }, "$": 1, "_": 1, "$-a": 1, "_-": 1, "constructor": 1, "toString": 1,
                "class": 1, "default": 1, "function": 1, "typedef": 1, "null": 1, "this": 1, "undefined": 1, "readonly": 1, "module": 1, "xs": [ { "a-b": 1 }, { "a-": null }, { "a-": 1 } ]
            }
            """
        )
    ];

    /// <summary>
    /// An input whose types would have the names that JSDoc comments interpret as built-in types.
    /// </summary>
    private static readonly TestCase _builtInNameCase = TestCase.FromJson(
        "Names of built-in types in comments",
        """
        {
            "String": { "a": 1 }, "Number": { "b": 1 }, "BigInt": { "c": 1 }, "Boolean": { "d": 1 }, "Void": { "e": 1 }, "Undefined": { "f": 1 }, "Null": { "g": 1 },
            "Function": { "h": 1 }, "array": { "i": 1 }, "promise": { "j": 1 }, "Array": { "k": 1 }, "Promise": { "l": 1 }, "Symbol": { "m": 1 }
        }
        """
    ) with { TypeNameHandler = static x => x.JsonName };

    /// <summary>
    /// Code that checks which values are accepted by the types. The compiler fails if a line that should be an error is not one.
    /// </summary>
    private const string _typeChecks = """

        /** @typedef {Data["xs"][number]} XsItem */

        const valid = /** @type {XsItem} */ (/** @type {unknown} */ ({}));

        /** @type {XsItem[]} */
        export const accepted = [
            { ...valid, nullable: null, both: null },
            { ...valid, missing: undefined, both: undefined }
        ];

        // @ts-expect-error
        /** @type {XsItem} */ export const wrongType = { ...valid, id: "1" };
        // @ts-expect-error
        /** @type {XsItem} */ export const unexpectedNull = { ...valid, id: null };
        // @ts-expect-error
        /** @type {XsItem} */ export const nullInsteadOfMissing = { ...valid, missing: null };
        // @ts-expect-error
        /** @type {XsItem} */ export const missingInsteadOfNull = { ...valid, nullable: undefined };
        // @ts-expect-error
        /** @type {XsItem["child"]} */ export const missingKey = {};
        // @ts-expect-error
        /** @type {XsItem["map"]} */ export const wrongElement = { "1": ["a"] };

        """;

    /// <summary>
    /// Code that checks a key that object literals handle in a special way.
    /// </summary>
    private const string _prototypeChecks = """

        /** @type {XsItem["__proto__"]} */ export const prototypeKey = 1;
        // @ts-expect-error
        /** @type {XsItem["__proto__"]} */ export const wrongPrototypeKey = "a";

        """;

    /// <summary>
    /// Code that checks if everything can be changed.
    /// </summary>
    private const string _mutableChecks = """

        /** @param {Data} data */
        export function change(data) {
            data.xs = [];
            data.xs.push(valid);
            valid.id = 2;
            valid.child.x = 2;
            valid.tags.push("b");
            valid.map["2"] = [];
            valid.map["1"].push(1);
        }

        """;

    /// <summary>
    /// Code that checks if nothing can be changed.
    /// </summary>
    private const string _readOnlyChecks = """

        /** @param {Data} data */
        export function change(data) {
            // @ts-expect-error
            data.xs = [];
            // @ts-expect-error
            data.xs.push(valid);
            // @ts-expect-error
            valid.id = 2;
            // @ts-expect-error
            valid.child.x = 2;
            // @ts-expect-error
            valid.tags.push("b");
            // @ts-expect-error
            valid.map["2"] = [];
            // @ts-expect-error
            valid.map["1"].push(1);
        }

        """;

    /// <summary>
    /// Code that checks which values are accepted by the schemas at run time.
    /// </summary>
    private const string _schemaChecks = $$"""

        /** @type {Record<string, unknown>} */
        const validItem = {
            {{ValidItem}}
        };

        /**
         * @param {boolean} condition
         * @param {string} message
         */
        function assert(condition, message) {
            if (!condition)
                throw new Error(message);
        }

        /** @param {Record<string, unknown>} changes */
        function load(changes) {
            const entries = Object.entries({ ...validItem, ...changes }).filter(([, value]) => value !== "removed");
            return generated.Root.safeParse({ xs: [Object.fromEntries(entries)] });
        }

        /** @type {Record<string, unknown>[]} */
        const acceptedChanges = [
            {{AcceptedChanges}}
        ];

        /** @type {Record<string, unknown>[]} */
        const rejectedChanges = [
            {{RejectedChanges}}
        ];

        for (const changes of acceptedChanges)
            assert(load(changes).success, `${JSON.stringify(changes)} was rejected`);

        for (const changes of rejectedChanges)
            assert(!load(changes).success, `${JSON.stringify(changes)} was accepted`);

        const parsed = generated.Root.parse({ xs: [validItem] });
        const item = parsed.xs[0];

        """;

    /// <summary>
    /// Code that checks the values of schemas that keep the text of dates and are not read-only.
    /// </summary>
    private const string _mutableTextChecks = """

        /** @type {string} */
        const at = item.at;
        assert(at === validItem["at"], "The date is not the original text");

        item.id = 2;
        item.tags.push("b");
        item.map["2"] = [];
        assert(item.id === 2, "The data is read-only");

        """;

    /// <summary>
    /// Code that checks the values of schemas that convert dates and are read-only.
    /// </summary>
    private const string _readOnlyDateChecks = """

        /** @type {Date} */
        const at = item.at;
        assert(at instanceof Date && at.toISOString() === "2024-05-18T23:23:10.000Z", "The date was not converted");

        for (const value of [parsed, parsed.xs, item, item.tags, item.child, item.map, item.map["1"]])
            assert(Object.isFrozen(value), `${JSON.stringify(value)} is not frozen`);

        """;

    [Fact]
    internal Task CompilationTest()
    {
        bool[] switches = [true, false];

        Json2SharpJavaScriptOptions[] structures =
        [
            new() { JsDocLayout = JsDocLayout.Inline },
            new() { JsDocLayout = JsDocLayout.Property },
            new() { TargetType = JavaScriptObjectType.Zod }
        ];

        // The command-line interface rejects the other combinations, except for JSDoc without exports, which has its own test.
        var variants = structures
            .SelectMany(_ => switches, (x, y) => x with { IsReadOnly = y })
            .Where(x => x is not { JsDocLayout: JsDocLayout.Property, IsReadOnly: true })
            .SelectMany(_ => switches, (x, y) => x with { UseAny = y })
            .SelectMany(_ => switches, (x, y) => x with { IsExported = y })
            .SelectMany(_ => Enum.GetValues<ZodDateHandling>(), (x, y) => x with { ZodDateHandling = y })
            .Where(x => x is { TargetType: JavaScriptObjectType.Zod } or { IsExported: true, ZodDateHandling: ZodDateHandling.IsoDate })
            .Select(x => ($"{Describe(x)}, exported {x.IsExported}, any {x.UseAny}, dates {x.ZodDateHandling}", x))
            .Concat(
                structures.SelectMany(x => new (string, Json2SharpJavaScriptOptions)[]
                {
                    ($"{Describe(x)}, merge", x with { MergeIdenticalTypes = true }),
                    ($"{Describe(x)}, no dictionaries", x with { DetectDictionaries = false }),
                    ($"{Describe(x)}, named dictionaries", x with { DictionaryNames = ["named", "named_unknown", "named_empty"] }),
                    // The library accepts this combination for all structures.
                    ($"{Describe(x)}, read-only named dictionaries", x with { IsReadOnly = true, DictionaryNames = ["named", "named_unknown", "named_empty"] })
                })
            )
            .Append(("Zod, no dates", new() { TargetType = JavaScriptObjectType.Zod, DetectDates = false }))
            .Append(("Zod, no GUIDs", new() { TargetType = JavaScriptObjectType.Zod, DetectGuids = false }))
            .Append(("Zod, no special text", new() { TargetType = JavaScriptObjectType.Zod, DetectDates = false, DetectGuids = false }));

        return AssertCompilesAsync(
            GeneratedCode.Generate(
                variants,
                static (x, handler) => new() { TargetLanguage = Language.JavaScript, JavaScriptOptions = x with { TypeNameHandler = handler } },
                [.. _commentCases, _builtInNameCase]
            )
        );
    }

    [Fact]
    internal Task BehaviorTest()
    {
        var testCase = TestCase.FromJson("Accepted and rejected values", BehaviorInput);
        var outputs = new (Json2SharpJavaScriptOptions Options, string Checks)[]
            {
                (new() { JsDocLayout = JsDocLayout.Inline }, _typeChecks + _prototypeChecks + _mutableChecks),
                (new() { JsDocLayout = JsDocLayout.Property }, _typeChecks + _prototypeChecks + _mutableChecks),
                (new() { JsDocLayout = JsDocLayout.Inline, IsReadOnly = true }, _typeChecks + _prototypeChecks + _readOnlyChecks),
                // The command-line interface rejects this combination, but the library doesn't.
                (new() { JsDocLayout = JsDocLayout.Property, IsReadOnly = true }, _typeChecks + _prototypeChecks + _readOnlyChecks),
                (new() { TargetType = JavaScriptObjectType.Zod }, _typeChecks + _mutableChecks + _schemaChecks + _mutableTextChecks),
                (
                    new() { TargetType = JavaScriptObjectType.Zod, IsReadOnly = true, ZodDateHandling = ZodDateHandling.JsDate },
                    _typeChecks + _readOnlyChecks + _schemaChecks + _readOnlyDateChecks
                ),
                // The types can be imported even if the schemas are not exported.
                (new() { TargetType = JavaScriptObjectType.Zod, IsExported = false }, _typeChecks + _mutableChecks)
            }
            .Select(x => (Options: new Json2SharpOptions() { TargetLanguage = Language.JavaScript, JavaScriptOptions = x.Options }, x.Checks))
            .Select((x, index) => new GeneratedCode(
                $"{GeneratedCode.IdPrefix}{index}",
                $"{Describe(x.Options.JavaScriptOptions)}, exported {x.Options.JavaScriptOptions.IsExported}",
                GeneratedCode.GenerateCode(testCase, x.Options),
                // Zod ignores this key, so it would be missing from the result.
                testCase with { Input = testCase.Input.Replace(", \"__proto__\": 1", string.Empty) },
                x.Options,
                x.Checks.ReplaceLineEndings("\n")
            ))
            .ToArray();

        return AssertCompilesAsync(outputs);
    }

    [Fact]
    internal Task GlobalScriptTest()
    {
        var behaviorCase = TestCase.FromJson("Accepted and rejected values", BehaviorInput);

        // Without exports, the types of all files are global, so their names have to be different.
        var outputs = TestCase.ReadAll()
            .Concat(_commentCases)
            .Append(behaviorCase)
            .SelectMany(_ => Enum.GetValues<JsDocLayout>(), (testCase, layout) => (TestCase: testCase, Layout: layout))
            .SelectMany(_ => new[] { true, false }, (x, isReadOnly) => (x.TestCase, x.Layout, IsReadOnly: isReadOnly))
            .Select((x, index) =>
            {
                var testCase = x.TestCase with { ObjectName = $"Script{index}" };
                var options = new Json2SharpOptions()
                {
                    TargetLanguage = Language.JavaScript,
                    JavaScriptOptions = new()
                    {
                        JsDocLayout = x.Layout,
                        IsReadOnly = x.IsReadOnly,
                        IsExported = false,
                        TypeNameHandler = y => $"Script{index}_{y.DefaultName}"
                    }
                };

                var checks = (x.TestCase == behaviorCase)
                    ? _typeChecks + _prototypeChecks + ((x.IsReadOnly) ? _readOnlyChecks : _mutableChecks)
                    : string.Empty;

                return new GeneratedCode(
                    $"{GeneratedCode.IdPrefix}{index}",
                    $"input: {testCase.Name}; options: {Describe(options.JavaScriptOptions)}, not exported",
                    GeneratedCode.GenerateCode(testCase, options),
                    testCase,
                    options,
                    checks.ReplaceLineEndings("\n")
                );
            })
            .ToArray();

        return AssertCompilesAsync(outputs);
    }

    /// <inheritdoc />
    private protected override async Task<CompilerResult> CompileAsync(IReadOnlyList<GeneratedCode> outputs, string folder, CancellationToken cancellationToken)
    {
        var node = await FindNodeAsync(cancellationToken);
        var modulesFolder = await GetModulesAsync(cancellationToken);

        WriteFile(CreateProject(modulesFolder), folder, "tsconfig.json");
        WriteFile("""{"type":"module"}""", folder, "package.json");
        WriteZodPackage(modulesFolder, folder);
        Directory.CreateDirectory(Path.Combine(folder, "inputs"));

        foreach (var output in outputs)
        {
            var options = output.Options.JavaScriptOptions;

            WriteFile(output.Code, folder, "source", $"{output.Id}.js");
            WriteFile(CreateChecks(output), folder, "checks", $"{output.Id}.js");

            // Type definitions don't exist at run time, and what is not exported cannot be used.
            if (IsSchemaExported(options))
                WriteFile(CreateInput(output, options.ZodDateHandling, options.IsReadOnly), folder, "inputs", $"{output.Id}.json");
        }

        var compilation = await RunCompilerAsync(node, modulesFolder, folder, cancellationToken);

        // Comments interpret more names as built-in types if "any" can be implicit.
        if (compilation.IsSuccess)
            compilation = await RunCompilerAsync(node, modulesFolder, folder, cancellationToken, "--noImplicitAny", "false");

        return (compilation.IsSuccess)
            ? await RunNodeAsync(node, folder, [WriteFile(CheckScript, folder, "check_all.cjs"), folder, "module"], cancellationToken)
            : compilation;
    }

    /// <summary>
    /// Describes the structure of the generated code.
    /// </summary>
    /// <param name="options">The options used to generate the code.</param>
    /// <returns>The description.</returns>
    private static string Describe(Json2SharpJavaScriptOptions options)
        => $"{((options.TargetType is JavaScriptObjectType.Zod) ? "Zod" : $"JSDoc, layout {options.JsDocLayout}")}, read-only {options.IsReadOnly}";

    /// <summary>
    /// Checks if the generated code has schemas that other modules can use.
    /// </summary>
    /// <param name="options">The options used to generate the code.</param>
    /// <returns><see langword="true"/> if there are exported schemas, <see langword="false"/> otherwise.</returns>
    private static bool IsSchemaExported(Json2SharpJavaScriptOptions options)
        => options is { TargetType: JavaScriptObjectType.Zod, IsExported: true };

    /// <summary>
    /// Creates a module that uses the generated code.
    /// </summary>
    /// <param name="output">The generated code.</param>
    /// <returns>The contents of the file.</returns>
    private static string CreateChecks(GeneratedCode output)
    {
        var options = output.Options.JavaScriptOptions;
        var path = $"../source/{output.Id}.js";
        var import = (IsSchemaExported(options)) ? $"import * as generated from \"{path}\";\n" : string.Empty;

        // Without exports, files that only have type definitions are global scripts, whose types are not imported.
        var typeSource = (options is { TargetType: JavaScriptObjectType.JsDoc, IsExported: false }) ? string.Empty : $"import(\"{path}\").";

        // The compiler rejects keys that are missing or that the type does not have, so this detects keys that were not understood.
        var original = (options is { TargetType: JavaScriptObjectType.Zod, ZodDateHandling: ZodDateHandling.JsDate })
            ? string.Empty
            : $"/** @type {{{((output.TestCase.Input.TrimStart().StartsWith('[')) ? "Data[]" : "Data")}}} */\nexport const original = {output.TestCase.Input.Trim()};\n";

        // Types that cannot be resolved are "any", which accepts everything.
        return $$"""
            {{import}}/** @typedef {{{typeSource}}{{GeneratedCode.GetRootName(output.TestCase, output.Options)}}} Data */

            // @ts-expect-error
            /** @type {Data} */ export const notAnObject = 1;
            {{original}}{{output.Checks}}
            """;
    }

    /// <summary>
    /// Creates the configuration of the compiler.
    /// </summary>
    /// <param name="modulesFolder">The folder that contains the packages.</param>
    /// <returns>The contents of the file.</returns>
    private static string CreateProject(string modulesFolder)
    {
        return JsonSerializer.Serialize(new
        {
            // The detection of modules has to be the default one. Otherwise, files without imports and exports would also be modules.
            compilerOptions = new
            {
                strict = true,
                allowJs = true,
                checkJs = true,
                noEmit = true,
                target = "es2022",
                module = "es2022",
                moduleResolution = "bundler",
                types = Array.Empty<string>(),
                skipLibCheck = true,
                paths = new Dictionary<string, string[]>() { ["zod"] = [Path.Combine(modulesFolder, "zod").Replace('\\', '/')] }
            },
            include = new[] { "source", "checks" }
        });
    }

    /// <summary>
    /// Creates a package that exports the contents of Zod. <br />
    /// ES modules only search for packages in the folders that contain them, and symbolic links need special permissions on Windows.
    /// </summary>
    /// <param name="modulesFolder">The folder that contains the packages.</param>
    /// <param name="folder">The folder that contains the generated code.</param>
    private static void WriteZodPackage(string modulesFolder, string folder)
    {
        var url = JsonSerializer.Serialize(new Uri(Path.Combine(modulesFolder, "zod", "index.js")).AbsoluteUri);

        WriteFile("""{"name":"zod","type":"module","exports":"./index.js"}""", folder, "node_modules", "zod", "package.json");
        WriteFile($"export * from {url};\n", folder, "node_modules", "zod", "index.js");
    }
}
