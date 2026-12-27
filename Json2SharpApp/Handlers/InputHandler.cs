using Json2SharpApp.Models;
using Json2SharpLib;
using Json2SharpLib.Models;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Json2SharpApp.Handlers;

/// <summary>
/// Contains methods to handle conversion of JSON data into a language type declaration.
/// </summary>
internal static class InputHandler
{
    private const string _pathListHint = "Paths with spaces must be in their own \"--input\", such as: -i \"my file.json\" -i other.json";

    /// <summary>
    /// Converts JSON data into a language type definition specified by <paramref name="options"/>.
    /// </summary>
    /// <param name="inputPaths">The files that contain the JSON data, in order, or an empty collection if none was provided.</param>
    /// <param name="objectName">The name of the root object.</param>
    /// <param name="jsonString">The raw JSON data or <see langword="null"/> if it was not provided.</param>
    /// <param name="options">The parsing options.</param>
    /// <param name="result">
    /// The language type definition if <see langword="true"/>,
    /// one or more error messages if <see langword="false"/>,
    /// or an empty string if <see langword="null"/>.
    /// </param>
    /// <remarks>
    /// The raw JSON data and the files are not expected to be provided together. Piped data is only read if neither of them was provided.
    /// </remarks>
    /// <returns>
    /// <see langword="true"/> if the JSON data was converted successfully,
    /// <see langword="false"/> if a file could not be read or conversion failed and
    /// <see langword="null"/> if there was no JSON data to be converted.
    /// </returns>
    public static bool? Handle(IReadOnlyList<InputPath> inputPaths, string objectName, string? jsonString, Json2SharpOptions options, out string result)
    {
        if (inputPaths.Count > 1)
            return TryParseFiles(inputPaths, objectName, options, out result);

        var rawJson = jsonString;

        if (inputPaths.Count is 1)
        {
            if (!TryReadFile(inputPaths[0].File, out rawJson, out var errorMessage, out _))
            {
                result = errorMessage;
                return false;
            }
        }
        else if (rawJson is null)
        {
            // Reading piped data blocks until the pipe is closed, so it must only be done if there is no other source.
            TryGetPipedData(out rawJson);
        }

        // If no data was provided, abort.
        if (string.IsNullOrWhiteSpace(rawJson))
        {
            result = string.Empty;
            return null;
        }

        return TryParseJson(objectName, rawJson, options, out result);
    }

    /// <summary>
    /// Safely converts JSON data into a language type declaration.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJson">The JSON data.</param>
    /// <param name="options">The parsing options.</param>
    /// <param name="typeDeclarationOrExceptionMessage">The type declaration if <see langword="true"/> or an error message if <see langword="false"/>.</param>
    /// <returns><see langword="true"/> if the conversion was successful, <see langword="false"/> otherwise.</returns>
    private static bool TryParseJson(string objectName, string rawJson, Json2SharpOptions options, out string typeDeclarationOrExceptionMessage)
    {
        try
        {
            typeDeclarationOrExceptionMessage = Json2Sharp.Parse(objectName, rawJson, options);
            return true;
        }
        catch (Exception ex)
        {
            typeDeclarationOrExceptionMessage = GetErrorMessage(ex, options);
            return false;
        }
    }

    /// <summary>
    /// Safely converts the content of several files into a single language type declaration.
    /// </summary>
    /// <param name="inputPaths">The files, in order.</param>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="options">The parsing options.</param>
    /// <param name="result">The type declaration if <see langword="true"/> or the problems of all files, one per line, if <see langword="false"/>.</param>
    /// <returns><see langword="true"/> if the conversion was successful, <see langword="false"/> otherwise.</returns>
    private static bool TryParseFiles(IReadOnlyList<InputPath> inputPaths, string objectName, Json2SharpOptions options, out string result)
    {
        var errors = new SortedDictionary<int, string>();
        var documents = new List<(int Position, string RawJson)>();
        var isListIncomplete = false;

        foreach (var (position, inputPath) in inputPaths.Index())
        {
            if (!TryReadFile(inputPath.File, out var rawJson, out var errorMessage, out var isMissing))
            {
                errors.Add(position, errorMessage);
                isListIncomplete |= isMissing && inputPath.IsFromList;
            }
            else if (string.IsNullOrWhiteSpace(rawJson))
                errors.Add(position, GetInvalidFileMessage(inputPath, "It is blank."));
            else
                documents.Add((position, rawJson));
        }

        result = string.Empty;

        // The other files are converted even if there are errors, so that all problems are found.
        if (documents.Count is not 0)
        {
            try
            {
                result = Json2Sharp.Parse(objectName, documents.Select(x => x.RawJson), options);
            }
            catch (AggregateException ex)
            {
                foreach (var exception in ex.InnerExceptions)
                {
                    var position = documents[(int)exception.Data[Json2Sharp.DocumentIndexKey]!].Position;
                    errors.Add(position, GetInvalidFileMessage(inputPaths[position], GetErrorMessage(exception.InnerException!, options)));
                }
            }
            catch (Exception ex)
            {
                // This problem is not related to a specific file, so it is only relevant if all of them are valid.
                result = GetErrorMessage(ex, options);

                if (errors.Count is 0)
                    return false;
            }
        }

        if (errors.Count is 0)
            return true;

        result = string.Join(Environment.NewLine, (isListIncomplete) ? errors.Values.Append(_pathListHint) : errors.Values);
        return false;
    }

    /// <summary>
    /// Gets the message for a file whose content cannot be converted.
    /// </summary>
    /// <param name="inputPath">The path of the file.</param>
    /// <param name="reason">The reason.</param>
    /// <returns>The error message.</returns>
    private static string GetInvalidFileMessage(InputPath inputPath, string reason)
        => $"Error: the input file \"{inputPath.File}\" is not valid. {reason}";

    /// <summary>
    /// Gets the message of an exception thrown by the conversion.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>The message, with a suggestion if the maximum depth was exceeded and can be increased.</returns>
    private static string GetErrorMessage(Exception exception, Json2SharpOptions options)
    {
        // The exception has no other information about its cause.
        return (exception is JsonException
            && options.MaxDepth < Json2SharpOptions.HighestMaxDepth
            && exception.Message.Contains($"maximum configured depth of {options.MaxDepth} ", StringComparison.Ordinal))
                ? $"{exception.Message} Use \"--max-depth\" to change the limit, up to {Json2SharpOptions.HighestMaxDepth}."
                : exception.Message;
    }

    /// <summary>
    /// Safely reads a file.
    /// </summary>
    /// <param name="fileInfo">The file to be read.</param>
    /// <param name="content">The content of the file or <see langword="null"/> if it could not be read.</param>
    /// <param name="errorMessage">The error message or <see langword="null"/> if the file was read.</param>
    /// <param name="isMissing">Whether the file could not be read because it does not exist.</param>
    /// <returns><see langword="true"/> if the file was read, <see langword="false"/> otherwise.</returns>
    private static bool TryReadFile(FileInfo fileInfo, [NotNullWhen(true)] out string? content, [NotNullWhen(false)] out string? errorMessage, out bool isMissing)
    {
        try
        {
            content = File.ReadAllText(fileInfo.FullName);
            errorMessage = null;
            isMissing = false;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // "FileInfo.ToString()" returns the path as it was typed by the user.
            // Some systems report folders as permission errors, so they must be checked first.
            var isFolder = Directory.Exists(fileInfo.FullName);

            content = null;
            isMissing = !isFolder && ex is FileNotFoundException or DirectoryNotFoundException;
            errorMessage = (isFolder)
                ? $"Error: the input path \"{fileInfo}\" is a folder."
                : ex switch
                {
                    FileNotFoundException or DirectoryNotFoundException => $"Error: the input file \"{fileInfo}\" does not exist.",
                    UnauthorizedAccessException => $"Error: no permission to read the input file \"{fileInfo}\".",
                    _ => $"Error: could not read the input file \"{fileInfo}\"."
                };

            return false;
        }
    }

    /// <summary>
    /// Safely gets piped data, if available.
    /// </summary>
    /// <param name="pipedData">The piped data or <see langword="null"/> if not available.</param>
    /// <returns><see langword="true"/> if piped data was available, <see langword="false"/> otherwise.</returns>
    private static bool TryGetPipedData([MaybeNullWhen(false)] out string pipedData)
    {
        if (Console.IsInputRedirected)
        {
            pipedData = Console.In.ReadToEnd();
            return true;
        }

        pipedData = default;
        return false;
    }
}