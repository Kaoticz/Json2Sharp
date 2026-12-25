namespace Json2SharpLib.Emitters.Rust;

/// <summary>
/// Represents a Rust type: a scalar or a generated struct, wrapped in any number of generic types.
/// </summary>
/// <param name="Scalar">The name of the innermost type or <see langword="null"/> if it is a generated struct.</param>
/// <param name="Struct">The innermost generated struct or <see langword="null"/> if it is a scalar.</param>
internal sealed record RustType(string? Scalar, RustStruct? Struct)
{
    public const string Bool = "bool";
    public const string Float32 = "f32";
    public const string Float64 = "f64";
    public const string Text = "String";
    public const string Uuid = "Uuid";
    public const string DateTime = "DateTime<FixedOffset>";
    public const string NaiveDateTime = "NaiveDateTime";
    public const string NaiveDate = "NaiveDate";
    public const string Value = "serde_json::Value";

    /// <summary>
    /// The code that opens the generic types around the innermost type.
    /// </summary>
    private string Prefix { get; init; } = string.Empty;

    /// <summary>
    /// The code that closes the generic types around the innermost type.
    /// </summary>
    private string Suffix { get; init; } = string.Empty;

    /// <summary>
    /// Whether this type contains a floating point number at any depth.
    /// </summary>
    public bool HasFloat
        => Struct?.HasFloat ?? Scalar is Float32 or Float64;

    /// <summary>
    /// Text that is equal for types that are identical, regardless of the final name of the structs in it.
    /// </summary>
    public string Signature
        => Prefix + (Struct?.Signature ?? Scalar) + Suffix;

    /// <summary>
    /// Wraps this type in the specified generic type.
    /// </summary>
    /// <param name="genericType">The name of the generic type.</param>
    /// <returns>The wrapped type.</returns>
    public RustType WrapIn(string genericType)
        => this with { Prefix = $"{genericType}<{Prefix}", Suffix = $"{Suffix}>" };

    /// <summary>
    /// Gets this type as Rust code. Structs must have been named beforehand.
    /// </summary>
    /// <returns>The Rust code.</returns>
    public string ToCode()
        => Prefix + (Struct?.Name ?? Scalar) + Suffix;
}

/// <summary>
/// Represents a field of a generated Rust struct.
/// </summary>
/// <param name="JsonName">The original JSON key.</param>
/// <param name="Type">The type of the field.</param>
internal sealed record RustField(string JsonName, RustType Type);

/// <summary>
/// Represents a generated Rust struct.
/// </summary>
internal sealed class RustStruct
{
    /// <summary>
    /// The name this struct should have if there are no clashes.
    /// </summary>
    public string RequestedName { get; }

    /// <summary>
    /// The fields of this struct.
    /// </summary>
    public IReadOnlyList<RustField> Fields { get; }

    /// <summary>
    /// Whether this struct contains a floating point number at any depth.
    /// </summary>
    public bool HasFloat { get; }

    /// <summary>
    /// Text that is equal for structs with the same requested name and identical fields, in any order.
    /// </summary>
    public string Signature { get; }

    /// <summary>
    /// The final name of this struct.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Creates a Rust struct.
    /// </summary>
    /// <param name="requestedName">The name this struct should have if there are no clashes.</param>
    /// <param name="fields">The fields of this struct.</param>
    public RustStruct(string requestedName, IReadOnlyList<RustField> fields)
    {
        RequestedName = requestedName;
        Name = requestedName;
        Fields = fields;
        HasFloat = fields.Any(x => x.Type.HasFloat);

        // Keys can contain any character, so their length is included to keep signatures unambiguous.
        var fieldSignatures = fields
            .OrderBy(x => x.JsonName, StringComparer.Ordinal)
            .Select(x => $"{x.JsonName.Length}:{x.JsonName}:{x.Type.Signature};");

        Signature = $"{requestedName.Length}:{requestedName}{{{string.Concat(fieldSignatures)}}}";
    }
}
