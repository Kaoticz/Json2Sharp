using Json2SharpLib.Models.LanguageOptions.Abstractions;
using System.Text.Json;

namespace Json2SharpLib.Emitters.Abstractions;

/// <summary>
/// Represents an object that converts JSON data into a language type definition.
/// </summary>
/// <remarks>
/// Implement <see cref="IMultiSampleCodeEmitter"/> to receive all objects when the JSON data has more than one or when there are several JSON documents. <br />
/// To replace the emitter of a supported language, use <see cref="BaseLanguageOptions.CustomEmitter"/>.
/// </remarks>
public interface ICodeEmitter
{
    /// <summary>
    /// Parse JSON data into a type definition. <br />
    /// It is called when the root of the JSON data is a single object. If there is a root array, several root objects or several JSON documents,
    /// it is only called for emitters that don't implement <see cref="IMultiSampleCodeEmitter"/>, with the first object. Documents that only
    /// have empty objects are skipped if there are others.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="jsonElement">The JSON element to be processed.</param>
    /// <returns>The type definition.</returns>
    string Parse(string objectName, JsonElement jsonElement);
}