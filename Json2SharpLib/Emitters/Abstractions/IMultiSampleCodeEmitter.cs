using System.Text.Json;

namespace Json2SharpLib.Emitters.Abstractions;

/// <summary>
/// Represents a code emitter that can infer a type definition from multiple samples of the same JSON object.
/// </summary>
internal interface IMultiSampleCodeEmitter : ICodeEmitter
{
    /// <summary>
    /// Parse JSON data into a type definition that fits all <paramref name="samples"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="samples">The JSON objects to be processed.</param>
    /// <returns>The type definition.</returns>
    string Parse(string objectName, IEnumerable<JsonElement> samples);
}
