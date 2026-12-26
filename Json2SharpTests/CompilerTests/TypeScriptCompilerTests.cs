using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpTests.CompilerTests.Infrastructure;
using System.Text.Json;

namespace Json2SharpTests.CompilerTests;

[Trait("Category", CompilerRequirement.Category)]
public sealed class TypeScriptCompilerTests : NodeCompilerTests
{
    /// <summary>
    /// Code that checks which values are accepted by the types. The compiler fails if a line that should be an error is not one.
    /// </summary>
    private const string _typeChecks = """


        declare const valid: XsItem;

        export const accepted: XsItem[] = [
            { ...valid, nullable: null, both: null },
            { ...valid, missing: undefined, both: undefined }
        ];

        // @ts-expect-error
        export const wrongType: XsItem = { ...valid, id: "1" };
        // @ts-expect-error
        export const unexpectedNull: XsItem = { ...valid, id: null };
        // @ts-expect-error
        export const nullInsteadOfMissing: XsItem = { ...valid, missing: null };
        // @ts-expect-error
        export const missingInsteadOfNull: XsItem = { ...valid, nullable: undefined };
        // @ts-expect-error
        export const missingKey: XsItem["child"] = {};
        // @ts-expect-error
        export const wrongElement: XsItem["map"] = { "1": ["a"] };

        """;

    /// <summary>
    /// Code that checks which values are accepted by the schemas at run time.
    /// </summary>
    private const string _schemaChecks = $$"""


        const validItem: Record<string, unknown> = {
            {{ValidItem}}
        };

        function assert(condition: boolean, message: string): void {
            if (!condition)
                throw new Error(message);
        }

        function load(changes: Record<string, unknown>) {
            const entries = Object.entries({ ...validItem, ...changes }).filter(([, value]) => value !== "removed");
            return Root.safeParse({ xs: [Object.fromEntries(entries)] });
        }

        const accepted: Record<string, unknown>[] = [
            {{AcceptedChanges}}
        ];

        const rejected: Record<string, unknown>[] = [
            {{RejectedChanges}}
        ];

        for (const changes of accepted)
            assert(load(changes).success, `${JSON.stringify(changes)} was rejected`);

        for (const changes of rejected)
            assert(!load(changes).success, `${JSON.stringify(changes)} was accepted`);

        const data = Root.parse({ xs: [validItem] });
        const item = data.xs[0]!;
        const texts: string[] = [item.local, item.day, item.guid];
        assert(texts.every(x => typeof x === "string"), "Some of the text was converted");

        """;

    /// <summary>
    /// Code that checks the values of schemas that keep the text of dates and are not read-only.
    /// </summary>
    private const string _mutableTextChecks = """
        const at: string = item.at;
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
        const at: Date = item.at;
        assert(at instanceof Date && at.toISOString() === "2024-05-18T23:23:10.000Z", "The date was not converted");

        for (const value of [data, data.xs, item, item.tags, item.child, item.map, item.map["1"]])
            assert(Object.isFrozen(value), `${JSON.stringify(value)} is not frozen`);

        export function change(): void {
            // @ts-expect-error
            item.id = 2;
            // @ts-expect-error
            item.tags.push("b");
            // @ts-expect-error
            item.map["2"] = [];
        }

        """;

    [Fact]
    internal Task CompilationTest()
    {
        bool[] switches = [true, false];
        var variants = Enum.GetValues<TypeScriptObjectType>()
            .Select(x => new Json2SharpTypeScriptOptions() { TargetType = x })
            .SelectMany(_ => switches, (x, y) => x with { IsExported = y })
            .SelectMany(_ => switches, (x, y) => x with { IsReadOnly = y })
            .SelectMany(_ => switches, (x, y) => x with { UseAny = y })
            .SelectMany(_ => Enum.GetValues<ZodDateHandling>(), (x, y) => x with { ZodDateHandling = y })
            // The command-line interface rejects the other combinations.
            .Where(x => x is { TargetType: TypeScriptObjectType.Zod } or { ZodDateHandling: ZodDateHandling.IsoDate })
            .Select(x => ($"{x.TargetType}, exported {x.IsExported}, read-only {x.IsReadOnly}, any {x.UseAny}, dates {x.ZodDateHandling}", x))
            .Concat(
                Enum.GetValues<TypeScriptObjectType>()
                    .Select(x => new Json2SharpTypeScriptOptions() { TargetType = x })
                    .SelectMany(x => new (string, Json2SharpTypeScriptOptions)[]
                    {
                        ($"{x.TargetType}, merge", x with { MergeIdenticalTypes = true }),
                        ($"{x.TargetType}, no dictionaries", x with { DetectDictionaries = false }),
                        ($"{x.TargetType}, named dictionaries", x with { DictionaryNames = ["named", "named_unknown", "named_empty"] }),
                        ($"{x.TargetType}, read-only named dictionaries", x with { IsReadOnly = true, DictionaryNames = ["named", "named_unknown", "named_empty"] })
                    })
            )
            .Append(("Zod, no dates", new() { TargetType = TypeScriptObjectType.Zod, DetectDates = false }))
            .Append(("Zod, no GUIDs", new() { TargetType = TypeScriptObjectType.Zod, DetectGuids = false }))
            .Append(("Zod, no special text", new() { TargetType = TypeScriptObjectType.Zod, DetectDates = false, DetectGuids = false }));

        return AssertCompilesAsync(
            GeneratedCode.Generate(variants, static (x, handler) => new() { TargetLanguage = Language.TypeScript, TypeScriptOptions = x with { TypeNameHandler = handler } })
        );
    }

    [Fact]
    internal Task BehaviorTest()
    {
        var testCase = TestCase.FromJson("Accepted and rejected values", BehaviorInput);
        var outputs = new (Json2SharpTypeScriptOptions Options, string Checks)[]
            {
                (new() { TargetType = TypeScriptObjectType.Interface }, _typeChecks),
                (new() { TargetType = TypeScriptObjectType.TypeAlias, IsReadOnly = true }, _typeChecks),
                (new() { TargetType = TypeScriptObjectType.Zod }, _schemaChecks + _mutableTextChecks),
                (new() { TargetType = TypeScriptObjectType.Zod, IsReadOnly = true, ZodDateHandling = ZodDateHandling.JsDate }, _schemaChecks + _readOnlyDateChecks)
            }
            .Select(x => (Options: new Json2SharpOptions() { TargetLanguage = Language.TypeScript, TypeScriptOptions = x.Options }, x.Checks))
            .Select((x, index) => new GeneratedCode(
                $"{GeneratedCode.IdPrefix}{index}",
                $"{x.Options.TypeScriptOptions.TargetType}, read-only {x.Options.TypeScriptOptions.IsReadOnly}",
                GeneratedCode.GenerateCode(testCase, x.Options) + x.Checks.ReplaceLineEndings("\n"),
                // Zod ignores this key, so it would be missing from the result.
                testCase with { Input = testCase.Input.Replace(", \"__proto__\": 1", string.Empty) },
                x.Options
            ))
            .ToArray();

        return AssertCompilesAsync(outputs);
    }

    /// <inheritdoc />
    private protected override async Task<CompilerResult> CompileAsync(IReadOnlyList<GeneratedCode> outputs, string folder, CancellationToken cancellationToken)
    {
        var node = await FindNodeAsync(cancellationToken);
        var modulesFolder = await GetModulesAsync(cancellationToken);

        WriteFile(CreateProject(modulesFolder), folder, "tsconfig.json");
        Directory.CreateDirectory(Path.Combine(folder, "inputs"));

        foreach (var output in outputs)
        {
            WriteFile(output.Code, folder, "source", $"{output.Id}.ts");

            // Interfaces and type aliases don't exist at run time, and what is not exported cannot be used.
            if (output.Options.TypeScriptOptions is { TargetType: TypeScriptObjectType.Zod, IsExported: true } options)
                WriteFile(CreateInput(output, options.ZodDateHandling, options.IsReadOnly), folder, "inputs", $"{output.Id}.json");
        }

        var compilation = await RunCompilerAsync(node, modulesFolder, folder, cancellationToken);

        // The generated code is not inside of the folder that contains the packages.
        return (compilation.IsSuccess)
            ? await RunNodeAsync(node, folder, [WriteFile(CheckScript, folder, "check_all.cjs"), folder, "commonjs"], cancellationToken, new() { ["NODE_PATH"] = modulesFolder })
            : compilation;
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
            compilerOptions = new
            {
                strict = true,
                target = "es2022",
                // CommonJS modules reserve more names than the others.
                module = "commonjs",
                moduleResolution = "bundler",
                // Otherwise, files without exports would share their types.
                moduleDetection = "force",
                types = Array.Empty<string>(),
                skipLibCheck = true,
                rootDir = "source",
                outDir = "output",
                paths = new Dictionary<string, string[]>() { ["zod"] = [Path.Combine(modulesFolder, "zod").Replace('\\', '/')] }
            },
            include = new[] { "source" }
        });
    }
}
