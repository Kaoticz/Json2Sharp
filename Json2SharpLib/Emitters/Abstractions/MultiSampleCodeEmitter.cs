using Json2SharpLib.Emitters.Inference;
using System.Text.Json;

namespace Json2SharpLib.Emitters.Abstractions;

/// <summary>
/// Represents a language code emitter that infers types from all values in the JSON data.
/// </summary>
/// <param name="rules">The rules of the target language.</param>
internal abstract class MultiSampleCodeEmitter(LanguageRules rules) : IMultiSampleCodeEmitter
{
    /// <summary>
    /// The rules of the target language.
    /// </summary>
    protected LanguageRules Rules { get; } = rules;

    /// <inheritdoc />
    public string Parse(string objectName, JsonElement jsonElement)
        => Parse(objectName, [jsonElement]);

    /// <inheritdoc />
    public string Parse(string objectName, IEnumerable<JsonElement> samples)
    {
        var shape = new JsonShape(Rules);

        foreach (var sample in samples)
            shape.Add(sample);

        var root = shape.ToObject(objectName);

        return (root is null)
            ? string.Empty
            : Emit(TypeNaming.AssignTypeNames(root, Rules));
    }

    /// <summary>
    /// Creates the code of the specified types.
    /// </summary>
    /// <param name="types">The types, starting with the root. Each type comes before the ones first used by it.</param>
    /// <returns>The type definitions.</returns>
    protected abstract string Emit(IReadOnlyList<InferredObject> types);

    /// <summary>
    /// Gets the members of a type alongside their identifiers.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The members and their identifiers, in order.</returns>
    protected IEnumerable<(InferredMember Member, string Identifier)> GetMembers(InferredObject type)
        => type.Members.Zip(TypeNaming.GetMemberNames(type, Rules).Select(Rules.ToIdentifier));
}
