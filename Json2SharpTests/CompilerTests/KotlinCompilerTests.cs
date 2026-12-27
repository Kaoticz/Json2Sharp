using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpTests.CompilerTests.Infrastructure;
using System.Text.RegularExpressions;

namespace Json2SharpTests.CompilerTests;

[Trait("Category", CompilerRequirement.Category)]
public sealed partial class KotlinCompilerTests : ExternalCompilerTests
{
    private static readonly MavenLibrary[] _libraries =
    [
        new("org.jetbrains.kotlinx", "kotlinx-serialization-core-jvm", "1.9.0", "1f0afa172110e45a7231ef1b44ae8fd84c1ebaff96f3fc3ad68ef8c48120b59c"),
        new("org.jetbrains.kotlinx", "kotlinx-serialization-json-jvm", "1.9.0", "d94cc34cae39246a1af74fda63f9c4812ce12216ef641d5fa3bbbb539a6922d8"),
        new("com.fasterxml.jackson.core", "jackson-annotations", "2.19.0", "ead60e9cac0e42b57092b9e2d087ff43536e9477d4486ba393037a8cc156cda7"),
        new("com.google.code.gson", "gson", "2.13.1", "94855942d4992f112946d3de1c334e709237b8126d8130bf07807c018a4a2120"),
        new("com.squareup.moshi", "moshi", "1.15.2", "767f7592c6c61eb693549a26d333c121f5383826bd287b899867aa326dae55e4")
    ];

    /// <summary>
    /// The names of packages to test. The second one has keywords that are only reserved in some places.
    /// </summary>
    private static readonly string[] _packageNames = ["models", "com.example.data.file.value.open.field.get.by._2.caf\u00e9"];

    [Fact]
    internal Task CompilationTest()
    {
        var variants = Enum.GetValues<KotlinSerializationAnnotation>()
            .Where(x => x is not KotlinSerializationAnnotation.Kotlinx)
            .Select(x => ($"serialization {x}", new Json2SharpKotlinOptions() { SerializationAnnotation = x }))
            .Concat(
                Enum.GetValues<KotlinxTypeHandling>()
                    .Select(x => ($"serialization Kotlinx, type handling {x}", new Json2SharpKotlinOptions() { KotlinxTypeHandling = x }))
            )
            .Concat(
                Enum.GetValues<KotlinSerializationAnnotation>()
                    .SelectMany(_ => _packageNames, (x, y) => ($"serialization {x}, package {y}", new Json2SharpKotlinOptions() { SerializationAnnotation = x, PackageName = y }))
            )
            .Append(("merge", new() { MergeIdenticalTypes = true }))
            .Append(("no dictionaries", new() { DetectDictionaries = false }))
            .Append(("named dictionaries", new() { DictionaryNames = ["named", "named_unknown", "named_empty"] }))
            .Append(("no dates", new() { DetectDates = false }))
            .Append(("no GUIDs", new() { DetectGuids = false }))
            .Append(("no durations", new() { DetectDurations = false }))
            .Append(("type handling BuiltIn, no special text", new() { KotlinxTypeHandling = KotlinxTypeHandling.BuiltIn, DetectDates = false, DetectGuids = false, DetectDurations = false }));

        return AssertCompilesAsync(
            GeneratedCode.Generate(variants, static (x, handler) => new() { TargetLanguage = Language.Kotlin, KotlinOptions = x with { TypeNameHandler = handler } })
        );
    }

    /// <inheritdoc />
    private protected override async Task<CompilerResult> CompileAsync(IReadOnlyList<GeneratedCode> outputs, string folder, CancellationToken cancellationToken)
    {
        // "kotlin.uuid.Uuid" needs an explicit opt-in before Kotlin 2.4.
        var compiler = await Tool.FindAsync(["kotlinc"], "-version", @"kotlinc-jvm (\d+\.\d+)", new(2, 4), cancellationToken);
        var plugin = await FindSerializationPluginAsync(compiler, folder, cancellationToken);
        var libraries = await LibraryCache.Shared.GetLibrariesAsync(_libraries, cancellationToken);
        var files = outputs.Select(x => WriteFile(Isolate(x), folder, "source", $"{x.Id}.kt"));

        // The amount of files can exceed the maximum length of a command, so they are listed in a file.
        var arguments = WriteFile(string.Join('\n', files.Select(x => $"\"{x.Replace('\\', '/')}\"")), folder, "files.txt");

        var (exitCode, log) = await ToolProcess.RunAsync(
            compiler.Path,
            [
                "-J-Xmx1g", // The default heap is not enough for this amount of files
                "-nowarn",
                $"-Xplugin={plugin}",
                "-d", Path.Combine(folder, "classes"),
                "-cp", string.Join(Path.PathSeparator, libraries),
                $"@{arguments}"
            ],
            folder,
            CompilerTimeout,
            cancellationToken
        );

        return new(exitCode is 0, log);
    }

    /// <summary>
    /// Puts the types in a package that no other code has. If they already are in a package, it becomes part of the new one.
    /// </summary>
    /// <param name="output">The code that contains the types.</param>
    /// <returns>The isolated code.</returns>
    private static string Isolate(GeneratedCode output)
    {
        return (output.Code.StartsWith("package ", StringComparison.Ordinal))
            ? $"package {output.Id}.{output.Code["package ".Length..]}"
            : $"package {output.Id}\n\n{output.Code}";
    }

    /// <summary>
    /// Finds the serialization plugin that comes with the compiler.
    /// </summary>
    /// <param name="compiler">The compiler.</param>
    /// <param name="folder">A folder for temporary files.</param>
    /// <param name="cancellationToken">The token that stops the compiler.</param>
    /// <returns>The path to the plugin.</returns>
    /// <exception cref="CompilerUnavailableException">Occurs when the plugin was not found.</exception>
    private static async Task<string> FindSerializationPluginAsync(Tool compiler, string folder, CancellationToken cancellationToken)
    {
        var realPath = File.ResolveLinkTarget(compiler.Path, true)?.FullName ?? compiler.Path;
        var plugin = GetPluginPath(Path.Combine(Path.GetDirectoryName(realPath)!, ".."));

        if (File.Exists(plugin))
            return plugin;

        // The compiler in PATH can also be a script that runs the real one, which knows where it is installed.
        var source = WriteFile("class Empty", folder, "Empty.kt");
        var (_, log) = await ToolProcess.RunAsync(
            compiler.Path,
            ["-verbose", source, "-d", Path.Combine(folder, "empty")],
            folder,
            CompilerTimeout,
            cancellationToken
        );

        if (HomeRegex().Match(log) is { Success: true } match && GetPluginPath(match.Groups[1].Value.Trim()) is var realPlugin && File.Exists(realPlugin))
            return realPlugin;

        throw new CompilerUnavailableException($"The serialization plugin of \"{compiler.Path}\", version {compiler.Version}, was not found.");

        static string GetPluginPath(string homeFolder)
            => Path.GetFullPath(Path.Combine(homeFolder, "lib", "kotlinx-serialization-compiler-plugin.jar"));
    }

    [GeneratedRegex("using Kotlin home directory (.+)", RegexOptions.IgnoreCase)]
    private static partial Regex HomeRegex();
}
