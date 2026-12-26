using System.Text.RegularExpressions;

namespace Json2SharpTests.CompilerTests.Infrastructure;

/// <summary>
/// Represents a command-line tool that was found and is recent enough.
/// </summary>
/// <param name="Path">The path to the tool.</param>
/// <param name="Version">The version of the tool.</param>
internal sealed record Tool(string Path, Version Version)
{
    /// <summary>
    /// The maximum time a tool can take to print its version.
    /// </summary>
    private static readonly TimeSpan _timeout = TimeSpan.FromMinutes(1);

    /// <summary>
    /// Finds a tool and checks its version.
    /// </summary>
    /// <param name="names">The names the tool can have, in order of preference.</param>
    /// <param name="versionArgument">The argument that prints the version.</param>
    /// <param name="versionPattern">The pattern that has the version in its first group.</param>
    /// <param name="minimumVersion">The oldest version that supports the generated code.</param>
    /// <param name="cancellationToken">The token that stops the tool.</param>
    /// <param name="searchPath">The folders to search or <see langword="null"/> to use the environment variable.</param>
    /// <returns>The tool.</returns>
    /// <exception cref="CompilerUnavailableException">Occurs when the tool is missing, does not work or is too old.</exception>
    public static async Task<Tool> FindAsync(
        IReadOnlyList<string> names,
        string versionArgument,
        string versionPattern,
        Version minimumVersion,
        CancellationToken cancellationToken,
        string? searchPath = null
    )
    {
        var problems = new List<string>();

        foreach (var name in names)
        {
            if (ToolProcess.Find(name, searchPath) is not { } path)
            {
                problems.Add($"\"{name}\" was not found in PATH.");
                continue;
            }

            // Some systems have placeholders that only tell how to install the tool. They fail to print a version.
            var (exitCode, output) = await ToolProcess.RunAsync(path, [versionArgument], Environment.CurrentDirectory, _timeout, cancellationToken);

            if (exitCode is not 0 || Regex.Match(output, versionPattern) is not { Success: true } match)
                problems.Add($"\"{path}\" does not work: it exited with code {exitCode} and printed \"{output.Trim()}\".");
            else if (ParseVersion(match.Groups[1].Value) is var version && version < minimumVersion)
                problems.Add($"\"{path}\" is version {version}, but the generated code needs {minimumVersion} or later.");
            else
                return new(path, version);
        }

        throw new CompilerUnavailableException(string.Join(' ', problems));
    }

    /// <summary>
    /// Parses a version that may only have its major number.
    /// </summary>
    /// <param name="version">The version.</param>
    /// <returns>The major and minor numbers of the version.</returns>
    private static Version ParseVersion(string version)
    {
        var numbers = version.Split('.');
        return new(int.Parse(numbers[0]), (numbers.Length > 1) ? int.Parse(numbers[1]) : 0);
    }
}
