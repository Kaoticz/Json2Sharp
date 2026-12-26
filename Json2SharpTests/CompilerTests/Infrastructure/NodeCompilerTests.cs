using Json2SharpLib.Enums;
using System.Reflection;
using System.Text.Json;

namespace Json2SharpTests.CompilerTests.Infrastructure;

/// <summary>
/// Contains the logic shared by the tests that use Node.js, the TypeScript compiler and Zod.
/// </summary>
public abstract class NodeCompilerTests : ExternalCompilerTests
{
    /// <summary>
    /// The files that define the packages needed by the generated code and by the tests.
    /// </summary>
    private static readonly string[] _packageFiles = ["package.json", "package-lock.json"];

    /// <summary>
    /// The folder that contains the <see cref="_packageFiles"/>.
    /// </summary>
    private static readonly string _packageFolder = typeof(NodeCompilerTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .First(x => x.Key is "NodePackageFolder")
        .Value!;

    /// <summary>
    /// Loads all modules of a folder and parses the original JSON data with the schemas that are exported. <br />
    /// The result has to be equal to the JSON data, except for the dates that are converted. <br />
    /// CommonJS modules are in the folder "output". ES modules are in the folder "source" and each has another module that uses it.
    /// </summary>
    private protected const string CheckScript = """
        const assert = require("node:assert");
        const fs = require("node:fs");
        const path = require("node:path");
        const { pathToFileURL } = require("node:url");

        const [folder, format] = process.argv.slice(2);

        async function load(id) {
            if (format === "commonjs")
                return require(path.join(folder, "output", `${id}.js`));

            await import(pathToFileURL(path.join(folder, "checks", `${id}.js`)));
            return import(pathToFileURL(path.join(folder, "source", `${id}.js`)));
        }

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

        async function checkAll() {
            for (const fileName of fs.readdirSync(path.join(folder, "inputs"))) {
                const id = path.parse(fileName).name;

                try {
                    const { root, input, hasDates, isReadOnly } = JSON.parse(fs.readFileSync(path.join(folder, "inputs", fileName), "utf8"));
                    const schema = (await load(id))[root];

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
        }

        checkAll();
        """;

    /// <summary>
    /// The JSON data used by the tests that check which values are accepted.
    /// </summary>
    private protected const string BehaviorInput = """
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
    /// The properties of an item accepted by the schemas of <see cref="BehaviorInput"/>.
    /// </summary>
    private protected const string ValidItem = """
        id: 1, ratio: 1.5, name: "a", guid: "12345678-1234-1234-1234-123456789012", tags: ["a"], child: { x: 1 }, map: { "1": [1] },
        at: "2024-05-19T01:23:10+02:00", local: "2024-05-19T01:23:10", day: "2024-05-19", nullable: 1, missing: 1, both: 1
        """;

    /// <summary>
    /// Changes to <see cref="ValidItem"/> that the schemas accept. The keys whose value is "removed" are missing.
    /// </summary>
    private protected const string AcceptedChanges = """
        {}, { nullable: null }, { both: null }, { both: "removed" }, { missing: "removed" }, { ratio: 1 }, { tags: [] }, { map: {} },
        { at: "2024-05-19T01:23:10Z" }, { extra: 1 }
        """;

    /// <summary>
    /// Changes to <see cref="ValidItem"/> that the schemas reject. The keys whose value is "removed" are missing.
    /// </summary>
    private protected const string RejectedChanges = """
        // Wrong types
        { id: "1" }, { id: 1.5 }, { ratio: "1" }, { name: 1 }, { guid: "a" }, { tags: "a" }, { tags: [1] }, { child: { x: "a" } }, { map: { "1": 1 } },
        { at: "a" }, { at: "2024-05-19T01:23:10" }, { local: "2024-05-19" }, { day: "2023-02-29" },
        // Missing keys
        { id: "removed" }, { child: "removed" }, { child: {} }, { nullable: "removed" },
        // Unexpected null
        { id: null }, { tags: null }, { tags: [null] }, { child: null }, { map: { "1": null } }, { at: null }, { missing: null }
        """;

    /// <summary>
    /// Finds Node.js.
    /// </summary>
    /// <param name="cancellationToken">The token that stops the operation.</param>
    /// <returns>The tool.</returns>
    /// <exception cref="CompilerUnavailableException">Occurs when the tool is missing or too old.</exception>
    private protected static Task<Tool> FindNodeAsync(CancellationToken cancellationToken)
    {
        // The TypeScript compiler is started by a module without a file extension, which older versions cannot load.
        return Tool.FindAsync(["node"], "--version", @"v(\d+\.\d+)", new(20, 10), cancellationToken);
    }

    /// <summary>
    /// Runs the TypeScript compiler on the project of a folder.
    /// </summary>
    /// <param name="node">Node.js.</param>
    /// <param name="modulesFolder">The folder that contains the packages.</param>
    /// <param name="folder">The folder that contains the project.</param>
    /// <param name="cancellationToken">The token that stops the compiler.</param>
    /// <param name="arguments">The arguments that replace settings of the project.</param>
    /// <returns>The result of the compilation.</returns>
    private protected static Task<CompilerResult> RunCompilerAsync(
        Tool node,
        string modulesFolder,
        string folder,
        CancellationToken cancellationToken,
        params string[] arguments
    )
        => RunNodeAsync(node, folder, [Path.Combine(modulesFolder, "typescript", "bin", "tsc"), "--project", folder, "--pretty", "false", .. arguments], cancellationToken);

    /// <summary>
    /// Runs a script.
    /// </summary>
    /// <param name="node">Node.js.</param>
    /// <param name="folder">The folder to run the script in.</param>
    /// <param name="arguments">The path to the script and its arguments.</param>
    /// <param name="cancellationToken">The token that stops the script.</param>
    /// <param name="environment">The additional environment variables.</param>
    /// <returns>The result of the script.</returns>
    private protected static async Task<CompilerResult> RunNodeAsync(
        Tool node,
        string folder,
        string[] arguments,
        CancellationToken cancellationToken,
        Dictionary<string, string>? environment = null
    )
    {
        var (exitCode, log) = await ToolProcess.RunAsync(node.Path, arguments, folder, CompilerTimeout, cancellationToken, environment);

        return new(exitCode is 0, log);
    }

    /// <summary>
    /// Creates the file that describes how to check a schema.
    /// </summary>
    /// <param name="output">The code that has the schema.</param>
    /// <param name="dateHandling">How the schema handles dates.</param>
    /// <param name="isReadOnly">Whether the result of the schema is read-only.</param>
    /// <returns>The contents of the file.</returns>
    private protected static string CreateInput(GeneratedCode output, ZodDateHandling dateHandling, bool isReadOnly)
    {
        var rootName = JsonSerializer.Serialize(GeneratedCode.GetRootName(output.TestCase, output.Options));
        var hasDates = JsonSerializer.Serialize(dateHandling is ZodDateHandling.JsDate);
        var isFrozen = JsonSerializer.Serialize(isReadOnly);

        return $$"""{"root":{{rootName}},"hasDates":{{hasDates}},"isReadOnly":{{isFrozen}},"input":{{output.TestCase.Input}}}""";
    }

    /// <summary>
    /// Gets the folder that contains the packages needed by the generated code and by the tests. They are installed if they are not in the cache.
    /// </summary>
    /// <param name="cancellationToken">The token that stops the operation.</param>
    /// <returns>The path to the folder.</returns>
    /// <exception cref="CompilerUnavailableException">Occurs when the packages cannot be installed.</exception>
    /// <exception cref="InvalidDataException">Occurs when the checksum of a package is not the one in the lock file.</exception>
    private protected static async Task<string> GetModulesAsync(CancellationToken cancellationToken)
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
