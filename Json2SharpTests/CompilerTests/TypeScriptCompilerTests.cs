using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpTests.CompilerTests.Infrastructure;
using System.Reflection;
using System.Text.Json;

namespace Json2SharpTests.CompilerTests;

[Trait("Category", CompilerRequirement.Category)]
public sealed class TypeScriptCompilerTests : ExternalCompilerTests
{
    /// <summary>
    /// The files that define the packages needed by the generated code and by the tests.
    /// </summary>
    private static readonly string[] _packageFiles = ["package.json", "package-lock.json"];

    /// <summary>
    /// The folder that contains the <see cref="_packageFiles"/>.
    /// </summary>
    private static readonly string _packageFolder = typeof(TypeScriptCompilerTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .First(x => x.Key is "NodePackageFolder")
        .Value!;

    /// <summary>
    /// Loads all modules of a folder and parses the original JSON data with the schemas that are exported. <br />
    /// The result has to be equal to the JSON data, except for the dates that are converted.
    /// </summary>
    private const string _checkScript = """
        const assert = require("node:assert");
        const fs = require("node:fs");
        const path = require("node:path");

        const [folder] = process.argv.slice(2);

        function check(value, original, hasDates, valuePath) {
            if (value instanceof Date) {
                assert(hasDates, `${valuePath} was converted to a date`);
                assert.strictEqual(typeof original, "string", valuePath);
                assert.strictEqual(value.getTime(), Date.parse(original), valuePath);
            } else if (typeof original === "object" && original !== null) {
                assert.strictEqual(Array.isArray(value), Array.isArray(original), valuePath);
                assert.deepStrictEqual(Object.keys(value).sort(), Object.keys(original).sort(), valuePath);

                for (const key of Object.keys(original))
                    check(value[key], original[key], hasDates, `${valuePath}[${JSON.stringify(key)}]`);
            } else {
                assert.strictEqual(value, original, valuePath);
            }
        }

        for (const fileName of fs.readdirSync(path.join(folder, "inputs"))) {
            const id = path.parse(fileName).name;

            try {
                const { root, input, hasDates, isReadOnly } = JSON.parse(fs.readFileSync(path.join(folder, "inputs", fileName), "utf8"));
                const schema = require(path.join(folder, "output", `${id}.js`))[root];

                for (const sample of Array.isArray(input) ? input : [input]) {
                    const result = schema.parse(sample);

                    assert.strictEqual(Object.isFrozen(result), isReadOnly, "The result has the wrong mutability");
                    check(result, sample, hasDates, root);
                }
            } catch (error) {
                process.exitCode = 1;
                console.log(`${id}\n${error.stack}`);
            }
        }
        """;

    /// <summary>
    /// The JSON data used by the tests that add code to the end of a module.
    /// </summary>
    private const string _behaviorInput = """
        {
            "xs": [
                {
                    "id": 1, "ratio": 1.5, "name": "a", "guid": "6c33ac26-953b-46bf-8a5d-a34e1b99e5df", "tags": [ "a" ], "child": { "x": 1 }, "map": { "1": [ 1 ] },
                    "at": "2024-05-19T01:23:10+02:00", "local": "2024-05-19T01:23:10", "day": "2024-05-19", "nullable": 1, "missing": 1, "both": 1, "__proto__": 1
                },
                {
                    "id": 1, "ratio": 1.5, "name": "a", "guid": "6c33ac26-953b-46bf-8a5d-a34e1b99e5df", "tags": [ "a" ], "child": { "x": 1 }, "map": { "1": [ 1 ] },
                    "at": "2024-05-19T01:23:10+02:00", "local": "2024-05-19T01:23:10", "day": "2024-05-19", "nullable": null, "both": null
                },
                {
                    "id": 1, "ratio": 1.5, "name": "a", "guid": "6c33ac26-953b-46bf-8a5d-a34e1b99e5df", "tags": [ "a" ], "child": { "x": 1 }, "map": { "1": [ 1 ] },
                    "at": "2024-05-19T01:23:10+02:00", "local": "2024-05-19T01:23:10", "day": "2024-05-19", "nullable": 1
                }
            ]
        }
        """;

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
    private const string _schemaChecks = """


        const validItem: Record<string, unknown> = {
            id: 1, ratio: 1.5, name: "a", guid: "12345678-1234-1234-1234-123456789012", tags: ["a"], child: { x: 1 }, map: { "1": [1] },
            at: "2024-05-19T01:23:10+02:00", local: "2024-05-19T01:23:10", day: "2024-05-19", nullable: 1, missing: 1, both: 1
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
            {}, { nullable: null }, { both: null }, { both: "removed" }, { missing: "removed" }, { ratio: 1 }, { tags: [] }, { map: {} },
            { at: "2024-05-19T01:23:10Z" }, { extra: 1 }
        ];

        const rejected: Record<string, unknown>[] = [
            // Wrong types
            { id: "1" }, { id: 1.5 }, { ratio: "1" }, { name: 1 }, { guid: "a" }, { tags: "a" }, { tags: [1] }, { child: { x: "a" } }, { map: { "1": 1 } },
            { at: "a" }, { at: "2024-05-19T01:23:10" }, { local: "2024-05-19" }, { day: "2023-02-29" },
            // Missing keys
            { id: "removed" }, { child: "removed" }, { child: {} }, { nullable: "removed" },
            // Unexpected null
            { id: null }, { tags: null }, { tags: [null] }, { child: null }, { map: { "1": null } }, { at: null }, { missing: null }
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
        var testCase = TestCase.FromJson("Accepted and rejected values", _behaviorInput);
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
        // The TypeScript compiler is started by a module without a file extension, which older versions cannot load.
        var node = await Tool.FindAsync(["node"], "--version", @"v(\d+\.\d+)", new(20, 10), cancellationToken);
        var modulesFolder = await GetModulesAsync(cancellationToken);

        WriteFile(CreateProject(modulesFolder), folder, "tsconfig.json");
        Directory.CreateDirectory(Path.Combine(folder, "inputs"));

        foreach (var output in outputs)
        {
            WriteFile(output.Code, folder, "source", $"{output.Id}.ts");

            // Interfaces and type aliases don't exist at run time, and what is not exported cannot be used.
            if (output.Options.TypeScriptOptions is { TargetType: TypeScriptObjectType.Zod, IsExported: true } options)
                WriteFile(CreateInput(output, options), folder, "inputs", $"{output.Id}.json");
        }

        var compilation = await RunAsync(Path.Combine(modulesFolder, "typescript", "bin", "tsc"), "--project", folder, "--pretty", "false");

        return (compilation.IsSuccess)
            ? await RunAsync(WriteFile(_checkScript, folder, "check_all.cjs"), folder)
            : compilation;

        async Task<CompilerResult> RunAsync(params string[] arguments)
        {
            // The generated code is not inside of the folder that contains the packages.
            var environment = new Dictionary<string, string>() { ["NODE_PATH"] = modulesFolder };
            var (exitCode, log) = await ToolProcess.RunAsync(node.Path, arguments, folder, CompilerTimeout, cancellationToken, environment);

            return new(exitCode is 0, log);
        }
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

    /// <summary>
    /// Creates the file that describes how to check a schema.
    /// </summary>
    /// <param name="output">The code that has the schema.</param>
    /// <param name="options">The options used to generate the code.</param>
    /// <returns>The contents of the file.</returns>
    private static string CreateInput(GeneratedCode output, Json2SharpTypeScriptOptions options)
    {
        var rootName = JsonSerializer.Serialize(GeneratedCode.GetRootName(output.TestCase, output.Options));
        var hasDates = JsonSerializer.Serialize(options.ZodDateHandling is ZodDateHandling.JsDate);
        var isReadOnly = JsonSerializer.Serialize(options.IsReadOnly);

        return $$"""{"root":{{rootName}},"hasDates":{{hasDates}},"isReadOnly":{{isReadOnly}},"input":{{output.TestCase.Input}}}""";
    }

    /// <summary>
    /// Gets the folder that contains the packages needed by the generated code and by the tests. They are installed if they are not in the cache.
    /// </summary>
    /// <param name="cancellationToken">The token that stops the operation.</param>
    /// <returns>The path to the folder.</returns>
    /// <exception cref="CompilerUnavailableException">Occurs when the packages cannot be installed.</exception>
    /// <exception cref="InvalidDataException">Occurs when the checksum of a package is not the one in the lock file.</exception>
    private static async Task<string> GetModulesAsync(CancellationToken cancellationToken)
    {
        using var _ = await LibraryCache.Shared.LockAsync("node", cancellationToken);

        var folder = Path.Combine(LibraryCache.Shared.Folder, "node");
        var modulesFolder = Path.Combine(folder, "node_modules");

        // This file is only written when the installation is complete. It also identifies what was installed.
        var markerPath = Path.Combine(folder, "json2sharp.txt");
        var marker = await File.ReadAllTextAsync(Path.Combine(_packageFolder, "package-lock.json"), cancellationToken);

        if (File.Exists(markerPath) && await File.ReadAllTextAsync(markerPath, cancellationToken) == marker)
            return modulesFolder;

        // The format of the lock file was introduced in npm 7.
        var npm = await Tool.FindAsync(["npm"], "--version", @"^(\d+\.\d+)", new(7, 0), cancellationToken);

        if (Directory.Exists(folder))
            Directory.Delete(folder, true);

        Directory.CreateDirectory(folder);

        foreach (var fileName in _packageFiles)
            File.Copy(Path.Combine(_packageFolder, fileName), Path.Combine(folder, fileName));

        var (exitCode, log) = await ToolProcess.RunAsync(
            npm.Path,
            ["ci", "--ignore-scripts", "--no-audit", "--no-fund"],
            folder,
            CompilerTimeout,
            cancellationToken,
            new Dictionary<string, string>() { ["npm_config_cache"] = Path.Combine(LibraryCache.Shared.Folder, "npm") }
        );

        if (log.Contains("EINTEGRITY", StringComparison.Ordinal))
            throw new InvalidDataException($"The checksum of a package is not the one in the lock file: {log.Trim()}");

        if (exitCode is not 0)
            throw new CompilerUnavailableException($"The packages for \"{npm.Path}\", version {npm.Version}, could not be installed: {log.Trim()}");

        await File.WriteAllTextAsync(markerPath, marker, cancellationToken);

        return modulesFolder;
    }
}
