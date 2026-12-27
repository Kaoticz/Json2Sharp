using Json2SharpLib.Models;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;

namespace Json2SharpLib.Common;

/// <summary>
/// Contains methods that read the JSON data provided by the user.
/// </summary>
/// <remarks>
/// If there are several root objects, the resulting document is an array with all of them. <br />
/// All documents reference the data they were created from or pooled memory, so they must be disposed only after they are no longer in use.
/// </remarks>
internal static class JsonInput
{
    private const string _severalRootsErrorMessage = "Input has several root values, but not all of them are JSON objects. Only objects can be combined into one type.";

    /// <summary>
    /// Reads JSON data.
    /// </summary>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>The JSON document.</returns>
    /// <exception cref="ArgumentException">Occurs when the data is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when there are several root values and at least one of them is not an object.</exception>
    /// <exception cref="JsonException">Occurs when the data is not valid JSON or has several root values that should not be merged.</exception>
    public static JsonDocument Read(string rawJson, Json2SharpOptions options)
    {
        ArgumentNullException.ThrowIfNull(rawJson);
        return Read(rawJson.AsMemory(), options);
    }

    /// <summary>
    /// Reads JSON data.
    /// </summary>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>The JSON document.</returns>
    /// <exception cref="ArgumentException">Occurs when the data is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when there are several root values and at least one of them is not an object.</exception>
    /// <exception cref="JsonException">Occurs when the data is not valid JSON or has several root values that should not be merged.</exception>
    public static JsonDocument Read(ReadOnlyMemory<char> rawJson, Json2SharpOptions options)
    {
        try
        {
            return JsonDocument.Parse(rawJson, CreateDocumentOptions(options.MaxDepth));
        }
        catch (JsonException) when (options.MergeRootObjects)
        {
            var utf8Json = new byte[Encoding.UTF8.GetByteCount(rawJson.Span)];
            Encoding.UTF8.GetBytes(rawJson.Span, utf8Json);

            if (TryMergeRoots(utf8Json, options.MaxDepth, out var jsonDocument))
                return jsonDocument;

            throw;
        }
    }

    /// <summary>
    /// Reads JSON data.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>The JSON document.</returns>
    /// <exception cref="InvalidOperationException">Occurs when there are several root values and at least one of them is not an object.</exception>
    /// <exception cref="JsonException">Occurs when the data is not valid JSON or has several root values that should not be merged.</exception>
    public static JsonDocument Read(ReadOnlyMemory<byte> utf8Json, Json2SharpOptions options)
    {
        try
        {
            return JsonDocument.Parse(utf8Json, CreateDocumentOptions(options.MaxDepth));
        }
        catch (JsonException) when (options.MergeRootObjects)
        {
            if (TryMergeRoots(utf8Json.Span, options.MaxDepth, out var jsonDocument))
                return jsonDocument;

            throw;
        }
    }

    /// <summary>
    /// Reads JSON data.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>The JSON document.</returns>
    /// <exception cref="InvalidOperationException">Occurs when there are several root values and at least one of them is not an object.</exception>
    /// <exception cref="JsonException">Occurs when the data is not valid JSON or has several root values that should not be merged.</exception>
    public static JsonDocument Read(ReadOnlySequence<byte> utf8Json, Json2SharpOptions options)
        => Read((utf8Json.IsSingleSegment) ? utf8Json.First : utf8Json.ToArray(), options);

    /// <summary>
    /// Reads JSON data until the end of the stream. A byte order mark at the start is ignored.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>The JSON document.</returns>
    /// <exception cref="InvalidOperationException">Occurs when there are several root values and at least one of them is not an object.</exception>
    /// <exception cref="JsonException">Occurs when the data is not valid JSON or has several root values that should not be merged.</exception>
    public static JsonDocument Read(Stream utf8Json, Json2SharpOptions options)
        => Read(ReadToEnd(utf8Json), options);

    /// <summary>
    /// Reads all data until the end of the stream, without parsing it. A byte order mark at the start is removed.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <returns>The raw JSON data in UTF-8.</returns>
    public static ReadOnlyMemory<byte> ReadToEnd(Stream utf8Json)
    {
        ArgumentNullException.ThrowIfNull(utf8Json);

        // Many streams can only be read once, but the data may have to be read again to find all roots.
        var buffer = new MemoryStream((utf8Json.CanSeek) ? (int)Math.Clamp(utf8Json.Length - utf8Json.Position, 0, Array.MaxLength) : 0);
        utf8Json.CopyTo(buffer);

        var data = buffer.GetBuffer().AsMemory(0, (int)buffer.Length);

        return (data.Span.StartsWith(Encoding.UTF8.Preamble)) ? data[Encoding.UTF8.Preamble.Length..] : data;
    }

    /// <summary>
    /// Creates a document with an array that contains all root objects.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="maxDepth">The maximum depth of each root.</param>
    /// <param name="jsonDocument">The document or <see langword="null"/> if there is less than two roots.</param>
    /// <returns><see langword="true"/> if there are several roots, <see langword="false"/> otherwise.</returns>
    /// <exception cref="InvalidOperationException">Occurs when at least one of the roots is not an object.</exception>
    /// <exception cref="JsonException">Occurs when the data is not valid JSON. The position in the message refers to the whole data.</exception>
    private static bool TryMergeRoots(ReadOnlySpan<byte> utf8Json, int maxDepth, [NotNullWhen(true)] out JsonDocument? jsonDocument)
    {
        var amount = 0;
        var areObjects = true;
        var merged = new ArrayBufferWriter<byte>(utf8Json.Length + 2);
        var reader = new Utf8JsonReader(
            utf8Json,
            new JsonReaderOptions() { AllowMultipleValues = true, AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip, MaxDepth = maxDepth }
        );

        while (reader.Read())
        {
            var start = (int)reader.TokenStartIndex;
            areObjects &= reader.TokenType is JsonTokenType.StartObject;

            reader.Skip();

            merged.Write((amount++ is 0) ? "["u8 : ","u8);
            merged.Write(utf8Json[start..(int)reader.BytesConsumed]);
        }

        if (amount < 2)
        {
            jsonDocument = null;
            return false;
        }

        if (!areObjects)
            throw new InvalidOperationException(_severalRootsErrorMessage);

        merged.Write("]"u8);
        jsonDocument = JsonDocument.Parse(merged.WrittenMemory, CreateDocumentOptions(maxDepth + 1));   // The array is one more level

        return true;
    }

    /// <summary>
    /// Creates the options used to read all JSON documents.
    /// </summary>
    /// <param name="maxDepth">The maximum depth of the document.</param>
    /// <returns>The options.</returns>
    private static JsonDocumentOptions CreateDocumentOptions(int maxDepth)
        => new() { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip, MaxDepth = maxDepth };
}
