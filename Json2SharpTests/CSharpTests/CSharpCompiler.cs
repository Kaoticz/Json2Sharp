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
    /// The global usings of projects that use "Microsoft.NET.Sdk" and have implicit usings enabled.
    /// </summary>
    private const string _implicitUsings = """
        global using System;
        global using System.Collections.Generic;
        global using System.IO;
        global using System.Linq;
        global using System.Net.Http;
        global using System.Threading;
        global using System.Threading.Tasks;
        """;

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
    /// Creates a compilation with nullable reference types enabled.
    /// </summary>
    /// <param name="files">The paths and contents of the files.</param>
    /// <param name="hasImplicitUsings">Whether the global usings that the .NET SDK adds to new projects are included. Otherwise, there are none.</param>
    /// <returns>The compilation.</returns>
    public static CSharpCompilation Compile(IEnumerable<(string Path, string Code)> files, bool hasImplicitUsings = true)
    {
        return CSharpCompilation.Create(
            $"Generated-{Guid.NewGuid()}",
            files.Append(("GlobalUsings.cs", (hasImplicitUsings) ? _implicitUsings : string.Empty))
                .Select(x => CSharpSyntaxTree.ParseText(x.Item2, _parseOptions, x.Item1)),
            _references,
            _compilationOptions
        );
    }
}
