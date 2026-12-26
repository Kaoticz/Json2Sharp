using System.Diagnostics;
using System.Text;

namespace Json2SharpTests.CompilerTests.Infrastructure;

/// <summary>
/// Contains methods that find and run command-line tools.
/// </summary>
internal static class ToolProcess
{
    /// <summary>
    /// Finds a tool in the folders of the PATH environment variable.
    /// </summary>
    /// <param name="name">The name of the tool, without its extension.</param>
    /// <param name="searchPath">The folders to search or <see langword="null"/> to use the environment variable.</param>
    /// <returns>The path to the tool or <see langword="null"/> if it was not found.</returns>
    public static string? Find(string name, string? searchPath = null)
    {
        string[] extensions = (OperatingSystem.IsWindows())
            ? [".exe", ".bat", ".cmd"]
            : [string.Empty];

        return (searchPath ?? Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .SelectMany(_ => extensions, (folder, extension) => Path.Combine(folder, name + extension))
            .FirstOrDefault(IsExecutable);
    }

    /// <summary>
    /// Runs a tool and waits for it to exit.
    /// </summary>
    /// <param name="path">The path to the tool.</param>
    /// <param name="arguments">The command-line arguments.</param>
    /// <param name="workingFolder">The folder to run the tool in.</param>
    /// <param name="timeout">The maximum time the tool can take. It is stopped after that.</param>
    /// <param name="cancellationToken">The token that stops the tool.</param>
    /// <param name="environment">The environment variables to add.</param>
    /// <returns>The exit code and everything the tool printed.</returns>
    /// <exception cref="TimeoutException">Occurs when the tool takes too long.</exception>
    public static async Task<(int ExitCode, string Output)> RunAsync(
        string path,
        IEnumerable<string> arguments,
        string workingFolder,
        TimeSpan timeout,
        CancellationToken cancellationToken,
        IReadOnlyDictionary<string, string>? environment = null
    )
    {
        var startInfo = new ProcessStartInfo(path, arguments)
        {
            WorkingDirectory = workingFolder,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        foreach (var (key, value) in environment ?? new Dictionary<string, string>())
            startInfo.Environment[key] = value;

        using var process = new Process() { StartInfo = startInfo };
        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var output = new StringBuilder();

        process.OutputDataReceived += AppendLine;
        process.ErrorDataReceived += AppendLine;
        process.Start();
        process.StandardInput.Close();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        timeoutSource.CancelAfter(timeout);

        try
        {
            await process.WaitForExitAsync(timeoutSource.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(true);
            await process.WaitForExitAsync(CancellationToken.None);
            cancellationToken.ThrowIfCancellationRequested();

            throw new TimeoutException($"\"{path}\" was stopped because it took longer than {timeout.TotalSeconds} seconds.{Environment.NewLine}{output}");
        }

        return (process.ExitCode, output.ToString());

        void AppendLine(object sender, DataReceivedEventArgs eventArgs)
        {
            if (eventArgs.Data is null)
                return;

            // Both streams can be read at the same time.
            lock (output)
                output.AppendLine(eventArgs.Data);
        }
    }

    /// <summary>
    /// Checks if a file exists and can be executed.
    /// </summary>
    /// <param name="path">The path to the file.</param>
    /// <returns><see langword="true"/> if the file can be executed, <see langword="false"/> otherwise.</returns>
    private static bool IsExecutable(string path)
    {
        const UnixFileMode executable = UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute;
        return File.Exists(path) && (OperatingSystem.IsWindows() || (File.GetUnixFileMode(path) & executable) is not 0);
    }
}
