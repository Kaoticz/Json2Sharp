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
    /// Text that is equal for types with identical members, in any order, regardless of the names of generated types. <br />
    /// Unlike <see cref="Signature"/>, it has the nullability of the members even if the generated code does not show it.
    /// </summary>
    public string Structure
        => $"{{{CreateSignature(Members, static x => (x.CanBeMissing) ? x.Type.Structure + " missing" : x.Type.Structure)}}}";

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

        Signature = $"{requestedName.Length}:{requestedName}{{{CreateSignature(members, rules.GetMemberSignature)}}}";
    }

    /// <summary>
    /// Creates text that is equal for identical members, in any order.
    /// </summary>
    /// <param name="members">The members.</param>
    /// <param name="signatureSelector">Gets the signature of a member, without its key.</param>
    /// <returns>The signature of the members.</returns>
    private static string CreateSignature(IEnumerable<InferredMember> members, Func<InferredMember, string> signatureSelector)
    {
        // Keys can contain any character, so their length is included to keep signatures unambiguous.
        return string.Concat(
            members.OrderBy(x => x.JsonName, StringComparer.Ordinal)
                .Select(x => $"{x.JsonName.Length}:{x.JsonName}:{signatureSelector(x)};")
        );
    }
}
