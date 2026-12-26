using System.Text.Json;

namespace Json2SharpLib.Emitters.Abstractions;

/// <summary>
/// Represents a code emitter that can infer a type definition from multiple samples of the same JSON object.
/// </summary>
/// <remarks>
/// If the root of the JSON data is an array, <see cref="Parse(string, IEnumerable{JsonElement})"/> is called with all of its elements. <br />
/// If the root is an object, <see cref="ICodeEmitter.Parse(string, JsonElement)"/> is called with it. <br />
/// Emitters that only implement <see cref="ICodeEmitter"/> receive the first element of a root array.
/// </remarks>
public interface IMultiSampleCodeEmitter : ICodeEmitter
{
    /// <summary>
    /// Parse JSON data into a type definition that fits all <paramref name="samples"/>. <br />
    /// It is called when the root of the JSON data is an array, even if it only has one element.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="samples">The elements of the root array, in order. All of them are JSON objects and at least one has a property. They must not be used after this method returns.</param>
    /// <returns>The type definition.</returns>
    string Parse(string objectName, IEnumerable<JsonElement> samples);
}
