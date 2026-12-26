namespace Json2SharpTests.CompilerTests.Infrastructure;

/// <summary>
/// Contains the logic shared by the tests that compile generated code with an external compiler.
/// </summary>
public abstract class ExternalCompilerTests
{
    /// <summary>
    /// The maximum time a compiler can take.
    /// </summary>
    private protected static TimeSpan CompilerTimeout { get; } = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Compiles the specified code and asserts that all of it is valid. <br />
    /// The test is skipped if the compiler is not available, unless compilers are required.
    /// </summary>
    /// <param name="outputs">The code.</param>
    /// <returns>A task that finishes when the code is compiled.</returns>
    private protected async Task AssertCompilesAsync(IReadOnlyList<GeneratedCode> outputs)
    {
        var folder = Directory.CreateTempSubdirectory("json2sharp-");

        try
        {
            var result = await CompileAsync(outputs, folder.FullName, TestContext.Current.CancellationToken);
            Assert.True(result.IsSuccess, result.Describe(outputs));
        }
        catch (CompilerUnavailableException exception)
        {
            CompilerRequirement.SkipOrFail(exception, Environment.GetEnvironmentVariable(CompilerRequirement.VariableName));
        }
        finally
        {
            folder.Delete(true);
        }
    }

    /// <summary>
    /// Compiles code.
    /// </summary>
    /// <param name="outputs">The code.</param>
    /// <param name="folder">An empty folder, which is deleted afterwards.</param>
    /// <param name="cancellationToken">The token that stops the compiler.</param>
    /// <returns>The result of the compilation.</returns>
    /// <exception cref="CompilerUnavailableException">Occurs when the compiler or a library is not available.</exception>
    private protected abstract Task<CompilerResult> CompileAsync(IReadOnlyList<GeneratedCode> outputs, string folder, CancellationToken cancellationToken);

    /// <summary>
    /// Writes a text file in UTF-8. Its folder is created if needed.
    /// </summary>
    /// <param name="contents">The contents of the file.</param>
    /// <param name="pathSegments">The segments of the path.</param>
    /// <returns>The path to the file.</returns>
    private protected static string WriteFile(string contents, params string[] pathSegments)
    {
        var path = Path.Combine(pathSegments);

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, contents);

        return path;
    }
}
