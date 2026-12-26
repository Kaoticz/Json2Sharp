namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Represents a type: a scalar, a generated type, an array, or a dictionary with text keys. Only one of them is present.
/// </summary>
/// <param name="Scalar">The name of the type in the target language or <see langword="null"/> if it is not a scalar.</param>
/// <param name="Object">The generated type or <see langword="null"/> if it is not one.</param>
/// <param name="Element">
/// The type of the array elements or of the dictionary values, or <see langword="null"/> if it is neither an array nor a dictionary.
/// </param>
/// <param name="IsNullable">Whether the value can be null. See <see cref="InferredMember"/> for values that can be missing.</param>
/// <param name="IsDictionary">Whether <paramref name="Element"/> is the type of the values of a dictionary.</param>
internal sealed record InferredType(string? Scalar, InferredObject? Object, InferredType? Element, bool IsNullable, bool IsDictionary = false)
{
    /// <summary>
    /// Whether this type is an array.
    /// </summary>
    public bool IsArray
        => Element is not null && !IsDictionary;

    /// <summary>
    /// The type left after removing all arrays and dictionaries around it.
    /// </summary>
    public InferredType Innermost
        => Element?.Innermost ?? this;

    /// <summary>
    /// This type and all types inside of it, from the outermost to the innermost. The members of generated types are not included.
    /// </summary>
    public IEnumerable<InferredType> Levels
        => (Element is null) ? [this] : Element.Levels.Prepend(this);

    /// <summary>
    /// Text that is equal for identical types, regardless of the names of generated types.
    /// </summary>
    public string Structure
    {
        get
        {
            var structure = (Element is null) ? Object?.Structure ?? Scalar!
                : (IsDictionary) ? $"<{Element.Structure}>"
                : $"[{Element.Structure}]";

            return (IsNullable) ? structure + '?' : structure;
        }
    }
}
