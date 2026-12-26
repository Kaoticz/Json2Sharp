using Json2SharpApp.Extensions;
using Json2SharpLib.Enums;

namespace Json2SharpApp.Handlers;

/// <summary>
/// Contains methods to handle output of data.
/// </summary>
internal sealed class OutputHandler
{
    /// <summary>
    /// Prints <paramref name="output"/> to <see cref="Console.Out"/> or a file if <paramref name="destinationPath"/> is specified.
    /// </summary>
    /// <param name="destinationPath">
    /// The path where the file should be created or <see langword="null"/>
    /// if the output should be printed to stdout.
    /// </param>
    /// <param name="output">The text to be output.</param>
    /// <param name="language">The language the <paramref name="output"/> is in.</param>
    /// <returns>An error message or <see langword="null"/> if data was successfully output.</returns>
    public static async Task<string?> HandleAsync(string? destinationPath, string output, Language language)
    {
        if (string.IsNullOrWhiteSpace(destinationPath))
        {
            await Console.Out.WriteLineAsync(output);
            return null;
        }

        var fileExtension = language.GetLanguageFileExtension();

        var filePath = (destinationPath.EndsWith(fileExtension, StringComparison.Ordinal))
            ? destinationPath
            : destinationPath + fileExtension;

        try
        {
            return (await CreateFileAsync(filePath, output))
                ? null
                : "No permission to write to output directory.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Some systems report folders as permission errors, so they must be checked first.
            return (Directory.Exists(filePath)) ? $"Error: the output path \"{destinationPath}\" is a folder."
                : (ex is UnauthorizedAccessException) ? $"Error: no permission to write to the output path \"{destinationPath}\"."
                : $"Error: could not write to the output path \"{destinationPath}\".";
        }
    }

    /// <summary>
    /// Gets the name of the file that <see cref="HandleAsync(string?, string, Language)"/> creates.
    /// </summary>
    /// <param name="destinationPath">The path where the file should be created or <see langword="null"/> if there is no file.</param>
    /// <param name="language">The language of the output.</param>
    /// <returns>The name without the extension of the language or <see langword="null"/> if there is no file.</returns>
    public static string? GetFileName(string? destinationPath, Language language)
    {
        if (string.IsNullOrWhiteSpace(destinationPath))
            return null;

        // The file only keeps the extension that was typed if its casing is the right one.
        var fileName = Path.GetFileName(destinationPath);
        var fileExtension = language.GetLanguageFileExtension();

        return (fileName.EndsWith(fileExtension, StringComparison.Ordinal))
            ? fileName[..^fileExtension.Length]
            : fileName;
    }

    /// <summary>
    /// Prints a message to stderr with the specified color.
    /// </summary>
    /// <param name="errorMessage">The message to be printed.</param>
    /// <param name="foregroundColor">The color to print the message with.</param>
    public static async Task StderrWriteAsync(string errorMessage, ConsoleColor foregroundColor)
    {
        var originalColor = Console.ForegroundColor;

        Console.ForegroundColor = foregroundColor;
        await Console.Error.WriteLineAsync(errorMessage);
        Console.ForegroundColor = originalColor;
    }

    /// <summary>
    /// Creates a file in the <paramref name="destinationPath"/> with the specified <paramref name="content"/>.
    /// </summary>
    /// <param name="destinationPath">The path where the file should be created.</param>
    /// <param name="content">The content of the file.</param>
    /// <returns><see langword="true"/> if the file was successfully created, <see langword="false"/> if the folder is not writable.</returns>
    /// <exception cref="IOException" />
    /// <exception cref="UnauthorizedAccessException" />
    private static async Task<bool> CreateFileAsync(string destinationPath, string content)
    {
        var absolutePath = Path.GetFullPath(destinationPath);
        var parentFolder = Path.GetDirectoryName(absolutePath)
            ?? Directory.GetDirectoryRoot(Path.DirectorySeparatorChar.ToString());

        Directory.CreateDirectory(parentFolder);

        if (!CanWriteTo(parentFolder))
            return false;

        await File.WriteAllTextAsync(absolutePath, content);

        return true;
    }

    /// <summary>
    /// Safely deletes a file.
    /// </summary>
    /// <param name="fileUri">The absolute path to the file.</param>
    /// <returns><see langword="true"/> if the file was deleted, <see langword="false"/> otherwise.</returns>
    /// <exception cref="ArgumentException" />
    /// <exception cref="ArgumentNullException" />
    /// <exception cref="IOException" />
    /// <exception cref="NotSupportedException" />
    /// <exception cref="PathTooLongException" />
    /// <exception cref="UnauthorizedAccessException" />
    private static bool TryDeleteFile(string fileUri)
    {
        ArgumentException.ThrowIfNullOrEmpty(fileUri, nameof(fileUri));

        if (!File.Exists(fileUri))
            return false;

        File.Delete(fileUri);
        return true;
    }

    /// <summary>
    /// Checks if this application can write to <paramref name="directoryUri"/>.
    /// </summary>
    /// <param name="directoryUri">The absolute path to a directory.</param>
    /// <returns><see langword="true"/> if writing is allowed, <see langword="false"/> otherwise.</returns>
    /// <exception cref="PathTooLongException" />
    /// <exception cref="DirectoryNotFoundException" />
    private static bool CanWriteTo(string directoryUri)
    {
        var tempFileUri = Path.Combine(directoryUri, $"{Guid.NewGuid()}.tmp");

        try
        {
            using var fileStream = File.Create(tempFileUri);
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
        finally
        {
            TryDeleteFile(tempFileUri);
        }
    }
}