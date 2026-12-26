using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpTests.CompilerTests.Infrastructure;
using System.Reflection;

namespace Json2SharpTests.CompilerTests;

[Trait("Category", CompilerRequirement.Category)]
public sealed class RustCompilerTests : ExternalCompilerTests
{
    /// <summary>
    /// The maximum amount of targets the generated code is split into.
    /// </summary>
    private const int _targetAmount = 32;

    /// <summary>
    /// The folder that contains the manifest and the lock file of the crate the generated code is compiled in.
    /// </summary>
    private static readonly string _crateFolder = typeof(RustCompilerTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .First(x => x.Key is "RustCrateFolder")
        .Value!;

    [Fact]
    internal Task CompilationTest()
    {
        var variants = Enum.GetValues<RustSerializationFramework>().SelectMany(GetVariants);

        return AssertCompilesAsync(
            GeneratedCode.Generate(variants, static (x, handler) => new() { TargetLanguage = Language.Rust, RustOptions = x with { TypeNameHandler = handler } })
        );
    }

    /// <summary>
    /// Gets the options to test with the specified framework.
    /// </summary>
    /// <param name="framework">The serialization framework.</param>
    /// <returns>The options and the text that describes them.</returns>
    private static IEnumerable<(string Description, Json2SharpRustOptions Options)> GetVariants(RustSerializationFramework framework)
    {
        var options = new Json2SharpRustOptions() { SerializationFramework = framework };
        var derives = Enum.GetValues<RustDerives>();
        var allDerives = derives.Aggregate(static (x, y) => x | y);
        var visibilities = Enum.GetValues<RustVisibility>();

        // The visibility does not interact with the framework, so it is only combined with every trait for one of them.
        var derivesVisibilities = (framework is RustSerializationFramework.Serde) ? visibilities : [options.Visibility];

        IEnumerable<(string Description, Json2SharpRustOptions Options)> variants =
        [
            .. derives
                .Append(allDerives)
                .SelectMany(_ => derivesVisibilities, (x, y) => options with { Derives = x, Visibility = y })
                .Concat(visibilities.Select(x => options with { Visibility = x }))
                .Select(x => ($"visibility {x.Visibility}, derives {x.Derives}", x)),
            ("merge", options with { MergeIdenticalTypes = true }),
            ("no dictionaries", options with { DetectDictionaries = false }),
            ("named dictionaries", options with { DictionaryNames = ["named", "named_unknown", "named_empty"] }),
            ("named dictionaries, all derives", options with { Derives = allDerives, DictionaryNames = ["named", "named_unknown", "named_empty"] }),
            ("no dates", options with { DetectDates = false }),
            ("no GUIDs", options with { DetectGuids = false }),
            ("no special text", options with { DetectDates = false, DetectGuids = false })
        ];

        return variants.Select(x => ($"framework {framework}, {x.Description}", x.Options));
    }

    /// <inheritdoc />
    private protected override async Task<CompilerResult> CompileAsync(IReadOnlyList<GeneratedCode> outputs, string folder, CancellationToken cancellationToken)
    {
        // The crate uses the 2024 edition, which has the most keywords.
        var compiler = await Tool.FindAsync(["cargo"], "--version", @"cargo (\d+\.\d+)", new(1, 85), cancellationToken);
        var environment = new Dictionary<string, string>()
        {
            // The folder is deleted afterwards, so the data that speeds up the next compilation is never used.
            ["CARGO_INCREMENTAL"] = "0",
            ["CARGO_HOME"] = Path.Combine(LibraryCache.Shared.Folder, "cargo"),
            ["CARGO_TARGET_DIR"] = Path.Combine(folder, "target"),
            ["CARGO_TERM_COLOR"] = "never",
            ["RUSTFLAGS"] = "--cap-lints=allow"
        };

        foreach (var fileName in new[] { "Cargo.toml", "Cargo.lock" })
            File.Copy(Path.Combine(_crateFolder, fileName), Path.Combine(folder, fileName));

        // Each target is checked mostly by a single thread, so the code is split into several targets of the same crate. Similar code is
        // consecutive and some of it takes much longer to check, so it is distributed among all targets.
        foreach (var (index, group) in outputs.Index().GroupBy(x => x.Index % _targetAmount, x => x.Item).Index())
        {
            foreach (var output in group)
                WriteFile(output.Code, folder, "src", "bin", $"target{index}", $"{output.Id}.rs");

            WriteFile(string.Join('\n', group.Select(x => $"mod {x.Id};").Append("fn main() {}")), folder, "src", "bin", $"target{index}", "main.rs");
        }

        // Cargo already verifies the checksums in the lock file and supports being run by several processes.
        if (await RunAsync("fetch", "--locked", "--offline") is { IsSuccess: false }
            && await RunAsync("fetch", "--locked") is { IsSuccess: false } fetchResult)
        {
            return (fetchResult.Log.Contains("checksum", StringComparison.OrdinalIgnoreCase))
                ? fetchResult
                : throw new CompilerUnavailableException($"The crates for \"{compiler.Path}\", version {compiler.Version}, could not be downloaded: {fetchResult.Log.Trim()}");
        }

        return await RunAsync("check", "--locked", "--offline", "--message-format", "short");

        async Task<CompilerResult> RunAsync(params string[] arguments)
        {
            var (exitCode, log) = await ToolProcess.RunAsync(compiler.Path, arguments, folder, CompilerTimeout, cancellationToken, environment);
            return new(exitCode is 0, log);
        }
    }
}
