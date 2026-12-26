using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpTests.CompilerTests.Infrastructure;
using System.Text.RegularExpressions;

namespace Json2SharpTests.CompilerTests;

[Trait("Category", CompilerRequirement.Category)]
public sealed partial class JavaCompilerTests : ExternalCompilerTests
{
    private static readonly MavenLibrary[] _libraries =
    [
        new("jakarta.annotation", "jakarta.annotation-api", "3.0.0", "b01f55552284cfb149411e64eabca75e942d26d2e1786b32914250e4330afaa2"),
        new("com.fasterxml.jackson.core", "jackson-annotations", "2.19.0", "ead60e9cac0e42b57092b9e2d087ff43536e9477d4486ba393037a8cc156cda7"),
        new("com.google.code.gson", "gson", "2.13.1", "94855942d4992f112946d3de1c334e709237b8126d8130bf07807c018a4a2120"),
        new("com.squareup.moshi", "moshi", "1.15.2", "767f7592c6c61eb693549a26d333c121f5383826bd287b899867aa326dae55e4"),
        new("org.projectlombok", "lombok", "1.18.42", "3488a4e9994c26596baaceebee58cad36a50e3bdaec5be72b5834d3c3b560306"),
        new("com.google.code.findbugs", "jsr305", "3.0.2", "766ad2a0783f2687962c8ad74ceecc38a28b9f72a2d085ee438b7813e928d0c7"),
        new("org.jspecify", "jspecify", "1.0.0", "1fad6e6be7557781e4d33729d49ae1cdc8fdda6fe477bb0cc68ce351eafdfbab"),
        new("org.jetbrains", "annotations", "26.0.2", "2037be378980d3ba9333e97955f3b2cde392aa124d04ca73ce2eee6657199297")
    ];

    [Fact]
    internal Task CompilationTest()
    {
        var variants = new[] { true, false }
            .Select(x => new Json2SharpJavaOptions() { UseRecord = x })
            .SelectMany(_ => Enum.GetValues<JavaSerializationAnnotation>(), (x, y) => x with { SerializationAnnotation = y })
            .SelectMany(_ => Enum.GetValues<JavaNullabilityAnnotation>(), (x, y) => x with { NullabilityAnnotation = y })
            .Select(x => ($"{((x.UseRecord) ? "record" : "class")}, serialization {x.SerializationAnnotation}, nullability {x.NullabilityAnnotation}", x))
            .Append(("merge", new() { MergeIdenticalTypes = true }))
            .Append(("no dictionaries", new() { DetectDictionaries = false }))
            .Append(("named dictionaries", new() { DictionaryNames = ["named", "named_unknown", "named_empty"] }))
            .Append(("class, named dictionaries", new() { UseRecord = false, DictionaryNames = ["named", "named_unknown", "named_empty"] }))
            .Append(("no dates", new() { DetectDates = false }))
            .Append(("no GUIDs", new() { DetectGuids = false }))
            .Append(("no durations", new() { DetectDurations = false }))
            .Append(("class, no special text", new() { UseRecord = false, DetectDates = false, DetectGuids = false, DetectDurations = false }));

        return AssertCompilesAsync(
            GeneratedCode.Generate(variants, static (x, handler) => new() { TargetLanguage = Language.Java, JavaOptions = x with { TypeNameHandler = handler } })
        );
    }

    /// <inheritdoc />
    private protected override async Task<CompilerResult> CompileAsync(IReadOnlyList<GeneratedCode> outputs, string folder, CancellationToken cancellationToken)
    {
        // Records were added in Java 16.
        var compiler = await Tool.FindAsync(["javac"], "-version", @"javac (\d+(?:\.\d+)?)", new(16, 0), cancellationToken);
        var libraries = await LibraryCache.Shared.GetLibrariesAsync(_libraries, cancellationToken);
        var files = outputs.SelectMany(x => WriteTypes(x, folder));

        // The amount of files can exceed the maximum length of a command, so they are listed in a file.
        var arguments = WriteFile(string.Join('\n', files.Select(x => $"\"{x.Replace('\\', '/')}\"")), folder, "files.txt");

        var (exitCode, log) = await ToolProcess.RunAsync(
            compiler.Path,
            [
                "-proc:none", "-encoding", "UTF-8", "-Xmaxerrs", "1000",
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
    /// Writes each type to its own file, because Java only allows one public type per file.
    /// </summary>
    /// <param name="output">The code that contains the types.</param>
    /// <param name="folder">The folder of the source files.</param>
    /// <returns>The paths to the files.</returns>
    private static IEnumerable<string> WriteTypes(GeneratedCode output, string folder)
    {
        var types = TypeRegex().Matches(output.Code);
        var imports = output.Code[..types[0].Index];

        for (var index = 0; index < types.Count; index++)
        {
            var end = (index == types.Count - 1) ? output.Code.Length : types[index + 1].Index;

            yield return WriteFile(
                $"package {output.Id};\n\n{imports}{output.Code[types[index].Index..end]}",
                folder, output.Id, $"{types[index].Groups[1].Value}.java"
            );
        }
    }

    /// <summary>
    /// Matches the start of a type declaration, including its annotations.
    /// </summary>
    [GeneratedRegex(@"^(?:@\S+\n)?public (?:record|class) (\w+)", RegexOptions.Multiline)]
    private static partial Regex TypeRegex();
}
