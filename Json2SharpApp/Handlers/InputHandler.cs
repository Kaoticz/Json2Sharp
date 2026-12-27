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
    /// <summary>
    /// Converts JSON data into a language type definition specified by <paramref name="options"/>.
    /// </summary>
    /// <param name="fileInfo">The file that contains the JSON data or <see langword="null"/> if it was not provided.</param>
    /// <param name="objectName">The name of the root object.</param>
    /// <param name="jsonString">The raw JSON data or <see langword="null"/> if it was not provided.</param>
    /// <param name="options">The parsing options.</param>
    /// <param name="result">
    /// The language type definition if <see langword="true"/>,
    /// an error message if <see langword="false"/>,
    /// or an empty string if <see langword="null"/>.
    /// </param>
    /// <remarks>
    /// The raw JSON data and the file are not expected to be provided together. Piped data is only read if neither of them was provided.
    /// </remarks>
    /// <returns>
    /// <see langword="true"/> if the JSON data was converted successfully,
    /// <see langword="false"/> if the file could not be read or conversion failed and
    /// <see langword="null"/> if there was no JSON data to be converted.
    /// </returns>
    public static bool? Handle(FileInfo? fileInfo, string objectName, string? jsonString, Json2SharpOptions options, out string result)
    {
        var rawJson = jsonString;

        if (fileInfo is not null)
        {
            if (!TryReadFile(fileInfo, out rawJson, out var errorMessage))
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
        catch (JsonException ex) when (options.MaxDepth < Json2SharpOptions.HighestMaxDepth && ex.Message.Contains($"maximum configured depth of {options.MaxDepth} ", StringComparison.Ordinal))
        {
            // The exception has no other information about its cause.
            typeDeclarationOrExceptionMessage = $"{ex.Message} Use \"--max-depth\" to change the limit, up to {Json2SharpOptions.HighestMaxDepth}.";
            return false;
        }
        catch (Exception ex)
        {
            typeDeclarationOrExceptionMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Safely reads a file.
    /// </summary>
    /// <param name="fileInfo">The file to be read.</param>
    /// <param name="content">The content of the file or <see langword="null"/> if it could not be read.</param>
    /// <param name="errorMessage">The error message or <see langword="null"/> if the file was read.</param>
    /// <returns><see langword="true"/> if the file was read, <see langword="false"/> otherwise.</returns>
    private static bool TryReadFile(FileInfo fileInfo, [NotNullWhen(true)] out string? content, [NotNullWhen(false)] out string? errorMessage)
    {
        try
        {
            content = File.ReadAllText(fileInfo.FullName);
            errorMessage = null;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // "FileInfo.ToString()" returns the path as it was typed by the user.
            // Some systems report folders as permission errors, so they must be checked first.
            content = null;
            errorMessage = (Directory.Exists(fileInfo.FullName))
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