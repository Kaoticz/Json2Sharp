namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Represents a generated type.
/// </summary>
internal sealed class InferredObject
{
    /// <summary>
    /// The name this type should have if there are no clashes.
    /// </summary>
    public string RequestedName { get; }

    /// <summary>
    /// The members of this type.
    /// </summary>
    public IReadOnlyList<InferredMember> Members { get; }

    /// <summary>
    /// Text that is equal for types with the same requested name and identical members, in any order.
    /// </summary>
    public string Signature { get; }

    /// <summary>
    /// The final name of this type.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The generated types directly used by the members of this type.
    /// </summary>
    public IEnumerable<InferredObject> Dependencies
        => Members.Select(x => x.Type.Innermost.Object).OfType<InferredObject>();

    /// <summary>
    /// Creates a generated type.
    /// </summary>
    /// <param name="requestedName">The name this type should have if there are no clashes.</param>
    /// <param name="members">The members of this type.</param>
    /// <param name="rules">The rules of the target language.</param>
    public InferredObject(string requestedName, IReadOnlyList<InferredMember> members, LanguageRules rules)
    {
        RequestedName = requestedName;
        Name = requestedName;
        Members = members;

        // Keys can contain any character, so their length is included to keep signatures unambiguous.
        var memberSignatures = members
            .OrderBy(x => x.JsonName, StringComparer.Ordinal)
            .Select(x => $"{x.JsonName.Length}:{x.JsonName}:{rules.GetMemberSignature(x)};");

        Signature = $"{requestedName.Length}:{requestedName}{{{string.Concat(memberSignatures)}}}";
    }
}
