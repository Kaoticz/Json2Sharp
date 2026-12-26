namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Represents a type: a scalar, a generated type, or an array. Only one of them is present.
/// </summary>
/// <param name="Scalar">The name of the type in the target language or <see langword="null"/> if it is not a scalar.</param>
/// <param name="Object">The generated type or <see langword="null"/> if it is not one.</param>
/// <param name="Element">The type of the array elements or <see langword="null"/> if it is not an array.</param>
/// <param name="IsNullable">Whether the value can be null or missing.</param>
internal sealed record InferredType(string? Scalar, InferredObject? Object, InferredType? Element, bool IsNullable)
{
    /// <summary>
    /// The type left after removing all arrays around it.
    /// </summary>
    public InferredType Innermost
        => Element?.Innermost ?? this;

    /// <summary>
    /// Text that is equal for identical types, regardless of the names of generated types.
    /// </summary>
    public string Structure
    {
        get
        {
            var structure = (Element is not null) ? $"[{Element.Structure}]" : Object?.Structure ?? Scalar;
            return (IsNullable) ? structure + '?' : structure!;
        }
    }
}
