using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Newtonsoft.Json;

namespace Json2SharpTests.CSharpTests;

/// <summary>
/// Compiles C# code in memory.
/// </summary>
internal static class CSharpCompiler
{
    private static readonly CSharpParseOptions _parseOptions = new(LanguageVersion.Latest);
    private static readonly CSharpCompilationOptions _compilationOptions = new(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable);

    /// <summary>
    /// The libraries of the runtime and the ones used by the tests.
    /// </summary>
    private static readonly MetadataReference[] _references =
    [
        .. ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Append(typeof(JsonConvert).Assembly.Location)
            .Distinct(StringComparer.Ordinal)
            .Select(x => MetadataReference.CreateFromFile(x))
    ];

    /// <summary>
    /// Creates a compilation with nullable reference types enabled. Projects have implicit usings by default, so they are included.
    /// </summary>
    /// <param name="files">The paths and contents of the files.</param>
    /// <returns>The compilation.</returns>
    public static CSharpCompilation Compile(IEnumerable<(string Path, string Code)> files)
    {
        return CSharpCompilation.Create(
            $"Generated-{Guid.NewGuid()}",
            files.Append(("GlobalUsings.cs", "global using System;"))
                .Select(x => CSharpSyntaxTree.ParseText(x.Item2, _parseOptions, x.Item1)),
            _references,
            _compilationOptions
        );
    }
}
