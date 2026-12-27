using System.Text.Json;

namespace Json2SharpLib.Emitters.Abstractions;

/// <summary>
/// Represents a code emitter that can infer a type definition from multiple samples of the same JSON object.
/// </summary>
/// <remarks>
/// If the root of the JSON data is an array or if there are several root objects, <see cref="Parse(string, IEnumerable{JsonElement})"/> is
/// called with all of the objects. <br />
/// If there are several JSON documents, it is called with the objects of all of them, in order. Documents that only have empty objects are
/// skipped, and it is called even if only one object is left. <br />
/// If there is a single document with a single root object, <see cref="ICodeEmitter.Parse(string, JsonElement)"/> is called with it. <br />
/// Emitters that only implement <see cref="ICodeEmitter"/> receive the first of those objects.
/// </remarks>
public interface IMultiSampleCodeEmitter : ICodeEmitter
{
    /// <summary>
    /// Parse JSON data into a type definition that fits all <paramref name="samples"/>. <br />
    /// It is called when the root of the JSON data is an array, even if it only has one element, when there are several root objects, or
    /// when there are several JSON documents.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="samples">The elements of the root arrays and the root objects, in order. All of them are JSON objects and at least one has a property. They must not be used after this method returns.</param>
    /// <returns>The type definition.</returns>
    string Parse(string objectName, IEnumerable<JsonElement> samples);
}
