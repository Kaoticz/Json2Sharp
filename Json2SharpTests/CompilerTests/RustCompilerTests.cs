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
    private const int _targetAmount = 8;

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
        var derives = Enum.GetValues<RustDerives>();
        var variants = Enum.GetValues<RustVisibility>()
            .Select(x => new Json2SharpRustOptions() { Visibility = x })
            .SelectMany(_ => derives.Append(derives.Aggregate((x, y) => x | y)), (x, y) => x with { Derives = y })
            .Select(x => ($"visibility {x.Visibility}, derives {x.Derives}", x))
            .Append(("merge", new() { MergeIdenticalTypes = true }))
            .Append(("no dictionaries", new() { DetectDictionaries = false }))
            .Append(("named dictionaries", new() { DictionaryNames = ["named", "named_unknown", "named_empty"] }))
            .Append(("named dictionaries, all derives", new() { Derives = derives.Aggregate((x, y) => x | y), DictionaryNames = ["named", "named_unknown", "named_empty"] }))
            .Append(("no dates", new() { DetectDates = false }))
            .Append(("no GUIDs", new() { DetectGuids = false }))
            .Append(("no special text", new() { DetectDates = false, DetectGuids = false }));

        return AssertCompilesAsync(
            GeneratedCode.Generate(variants, static (x, handler) => new() { TargetLanguage = Language.Rust, RustOptions = x with { TypeNameHandler = handler } })
        );
    }

    /// <inheritdoc />
    private protected override async Task<CompilerResult> CompileAsync(IReadOnlyList<GeneratedCode> outputs, string folder, CancellationToken cancellationToken)
    {
        // The crate uses the 2024 edition, which has the most keywords.
        var compiler = await Tool.FindAsync(["cargo"], "--version", @"cargo (\d+\.\d+)", new(1, 85), cancellationToken);
        var environment = new Dictionary<string, string>()
        {
            ["CARGO_HOME"] = Path.Combine(LibraryCache.Shared.Folder, "cargo"),
            ["CARGO_TARGET_DIR"] = Path.Combine(folder, "target"),
            ["CARGO_TERM_COLOR"] = "never",
            ["RUSTFLAGS"] = "--cap-lints=allow"
        };

        foreach (var fileName in new[] { "Cargo.toml", "Cargo.lock" })
            File.Copy(Path.Combine(_crateFolder, fileName), Path.Combine(folder, fileName));

        // Each target is checked by a single thread, so the code is split into several targets of the same crate.
        foreach (var (index, chunk) in outputs.Chunk((outputs.Count + _targetAmount - 1) / _targetAmount).Index())
        {
            foreach (var output in chunk)
                WriteFile(output.Code, folder, "src", "bin", $"target{index}", $"{output.Id}.rs");

            WriteFile(string.Join('\n', chunk.Select(x => $"mod {x.Id};").Append("fn main() {}")), folder, "src", "bin", $"target{index}", "main.rs");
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
