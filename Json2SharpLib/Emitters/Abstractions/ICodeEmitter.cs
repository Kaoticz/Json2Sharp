using System.Text.Json;

namespace Json2SharpLib.Emitters.Abstractions;

/// <summary>
/// Represents an object that converts JSON data into a language type definition.
/// </summary>
/// <remarks>Implement <see cref="IMultiSampleCodeEmitter"/> to receive all elements of a root array.</remarks>
public interface ICodeEmitter
{
    /// <summary>
    /// Parse JSON data into a type definition. <br />
    /// It is called when the root of the JSON data is an object. If the root is an array, it is only called for emitters
    /// that don't implement <see cref="IMultiSampleCodeEmitter"/>, with the first element.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="jsonElement">The JSON element to be processed.</param>
    /// <returns>The type definition.</returns>
    string Parse(string objectName, JsonElement jsonElement);
}