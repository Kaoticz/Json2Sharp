using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Text;

namespace Json2SharpLib.Emitters.Java;

/// <summary>
/// Contains the logic shared by all Java emitters.
/// </summary>
/// <param name="options">The parsing options.</param>
/// <param name="reservedMemberNames">The member names that are not keywords, but would break the generated code.</param>
internal abstract class JavaEmitter(Json2SharpJavaOptions options, FrozenSet<string> reservedMemberNames)
    : MultiSampleCodeEmitter(new JavaRules(options, options.NullabilityAnnotation is not JavaNullabilityAnnotation.NoAnnotation, reservedMemberNames))
{
    private readonly JavaSerializationAnnotation _serializationAnnotation = options.SerializationAnnotation;
    private readonly string? _packageName = options.PackageName;

    /// <summary>
    /// The nullability annotation to be used.
    /// </summary>
    protected JavaNullabilityAnnotation NullabilityAnnotation { get; } = options.NullabilityAnnotation;

    /// <summary>
    /// The text that comes before member declarations.
    /// </summary>
    protected string IndentationPadding { get; } = new(
        options.IndentationPaddingCharacter is IndentationCharacterType.Space ? ' ' : '\t',
        options.IndentationCharacterAmount
    );

    /// <inheritdoc />
    protected override string Emit(IReadOnlyList<InferredObject> types)
    {
        var stringBuilder = new StringBuilder();
        var imports = GetImports(types).ToHashSet();

        if (_packageName is not null)
            stringBuilder.AppendLine($"package {_packageName};").AppendLine();

        foreach (var import in imports.OrderBy(x => x))
            stringBuilder.AppendLine($"import {import};");

        if (imports.Count is not 0)
            stringBuilder.AppendLine();

        var hasDataType = types.Any(x => x.Name is "Data");

        for (var index = 0; index < types.Count; index++)
        {
            if (index is not 0)
                stringBuilder.AppendLine(Environment.NewLine);

            AppendType(stringBuilder, types[index], hasDataType);
        }

        return stringBuilder.ToStringAndClear();
    }

    /// <summary>
    /// Appends a type declaration, without a line break at the end.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the type to.</param>
    /// <param name="type">The type to be appended.</param>
    /// <param name="hasDataType">Whether any of the generated types is named "Data".</param>
    protected abstract void AppendType(StringBuilder stringBuilder, InferredObject type, bool hasDataType);

    /// <summary>
    /// Gets the imports needed by the specified types.
    /// </summary>
    /// <param name="types">The types that will be emitted.</param>
    /// <returns>The imports, which can be repeated.</returns>
    protected virtual IEnumerable<string> GetImports(IReadOnlyList<InferredObject> types)
    {
        if (_serializationAnnotation is JavaSerializationAnnotation.Jackson)
            yield return "com.fasterxml.jackson.annotation.JsonProperty";
        else if (_serializationAnnotation is JavaSerializationAnnotation.Gson)
            yield return "com.google.gson.annotations.SerializedName";
        else if (_serializationAnnotation is JavaSerializationAnnotation.Moshi)
            yield return "com.squareup.moshi.Json";

        foreach (var member in types.SelectMany(x => x.Members))
        {
            if (GetNullabilityAnnotation(member) is { } annotation)
                yield return $"{annotation.Package}.{annotation.Name}";

            if (member.Type.Levels.Any(x => x.IsArray))
                yield return "java.util.List";

            if (member.Type.Levels.Any(x => x.IsDictionary))
                yield return "java.util.Map";

            var typeImport = member.Type.Innermost.Scalar switch
            {
                "LocalDate" => "java.time.LocalDate",
                "LocalDateTime" => "java.time.LocalDateTime",
                "OffsetDateTime" => "java.time.OffsetDateTime",
                "Duration" => "java.time.Duration",
                "UUID" => "java.util.UUID",
                "BigInteger" => "java.math.BigInteger",
                _ => null
            };

            if (typeImport is not null)
                yield return typeImport;
        }
    }

    /// <summary>
    /// Gets the annotations of a member.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <returns>The annotations, in order.</returns>
    protected IEnumerable<string> GetAnnotations(InferredMember member)
    {
        var jsonName = Rules.EscapeString(member.JsonName);
        var serializationAnnotation = _serializationAnnotation switch
        {
            JavaSerializationAnnotation.Jackson => $"@JsonProperty(\"{jsonName}\")",
            JavaSerializationAnnotation.Gson => $"@SerializedName(\"{jsonName}\")",
            JavaSerializationAnnotation.Moshi => $"@Json(name = \"{jsonName}\")",
            _ => null
        };

        if (serializationAnnotation is not null)
            yield return serializationAnnotation;

        if (GetNullabilityAnnotation(member) is { } nullabilityAnnotation)
            yield return $"@{nullabilityAnnotation.Name}";
    }

    /// <summary>
    /// Gets the nullability annotation of a member.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <returns>The package and name of the annotation or <see langword="null"/> if none is applicable.</returns>
    private (string Package, string Name)? GetNullabilityAnnotation(InferredMember member)
    {
        var isNullable = JavaRules.IsNullable(member);

        return NullabilityAnnotation switch
        {
            JavaNullabilityAnnotation.Jakarta => ("jakarta.annotation", (isNullable) ? "Nullable" : "Nonnull"),
            JavaNullabilityAnnotation.JSpecify => ("org.jspecify.annotations", (isNullable) ? "Nullable" : "NonNull"),
            JavaNullabilityAnnotation.JetBrains => ("org.jetbrains.annotations", (isNullable) ? "Nullable" : "NotNull"),
            JavaNullabilityAnnotation.Lombok when !isNullable => ("lombok", "NonNull"),
            JavaNullabilityAnnotation.FindBugs => ("javax.annotation", (isNullable) ? "Nullable" : "Nonnull"),
            _ => null
        };
    }
}
