using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.Kotlin;

/// <summary>
/// Parses JSON data into a Kotlin data class.
/// </summary>
internal sealed class KotlinDataClassEmitter : MultiSampleCodeEmitter
{
    private readonly KotlinRules _rules;
    private readonly KotlinSerializationAnnotation _serializationAnnotation;
    private readonly string? _packageName;
    private readonly string _indentationPadding;

    /// <summary>
    /// Parses JSON data into a Kotlin data class.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    internal KotlinDataClassEmitter(Json2SharpKotlinOptions options)
        : this(options, new(options, (options.SerializationAnnotation is KotlinSerializationAnnotation.Kotlinx) ? options.KotlinxTypeHandling : null))
    {
    }

    /// <summary>
    /// Parses JSON data into a Kotlin data class.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    /// <param name="rules">The rules of the language.</param>
    private KotlinDataClassEmitter(Json2SharpKotlinOptions options, KotlinRules rules) : base(rules)
    {
        _rules = rules;
        _serializationAnnotation = options.SerializationAnnotation;
        _packageName = options.PackageName;
        _indentationPadding = new string(
            options.IndentationPaddingCharacter is IndentationCharacterType.Space ? ' ' : '\t',
            options.IndentationCharacterAmount
        );
    }

    /// <inheritdoc />
    protected override string Emit(IReadOnlyList<InferredObject> types)
    {
        var stringBuilder = new StringBuilder();
        var imports = GetImports(types).ToHashSet();

        if (_packageName is not null)
            stringBuilder.AppendLine($"package {_packageName}").AppendLine();

        foreach (var import in imports.OrderBy(x => x))
            stringBuilder.AppendLine($"import {import}");

        if (imports.Count is not 0)
            stringBuilder.AppendLine();

        for (var index = 0; index < types.Count; index++)
        {
            if (index is not 0)
                stringBuilder.AppendLine(Environment.NewLine);

            AppendDataClass(stringBuilder, types[index]);
        }

        return stringBuilder.ToStringAndClear();
    }

    /// <summary>
    /// Appends a data class declaration, without a line break at the end.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the data class to.</param>
    /// <param name="type">The type to be appended.</param>
    private void AppendDataClass(StringBuilder stringBuilder, InferredObject type)
    {
        if (_serializationAnnotation is KotlinSerializationAnnotation.Kotlinx)
            stringBuilder.AppendLine("@Serializable");
        else if (_serializationAnnotation is KotlinSerializationAnnotation.Moshi)
            stringBuilder.AppendLine("@JsonClass(generateAdapter = true)");

        stringBuilder.AppendLine($"data class {type.Name}(");
        stringBuilder.AppendJoin(',' + Environment.NewLine, GetMembers(type).Select(x => _indentationPadding + CreateProperty(x.Member, x.Identifier)));
        stringBuilder.AppendLine();
        stringBuilder.Append(')');
    }

    /// <summary>
    /// Creates a property declaration.
    /// </summary>
    /// <param name="member">The member the property represents.</param>
    /// <param name="identifier">The Kotlin name of the member.</param>
    /// <remarks>Example: @SerialName("prop_name") val propName: Int</remarks>
    /// <returns>The property declaration.</returns>
    private string CreateProperty(InferredMember member, string identifier)
    {
        var jsonName = Rules.EscapeString(member.JsonName);
        var annotation = _serializationAnnotation switch
        {
            KotlinSerializationAnnotation.Kotlinx => $"@SerialName(\"{jsonName}\") ",
            KotlinSerializationAnnotation.Jackson => $"@JsonProperty(\"{jsonName}\") ",
            KotlinSerializationAnnotation.Gson => $"@SerializedName(\"{jsonName}\") ",
            KotlinSerializationAnnotation.Moshi => $"@Json(name = \"{jsonName}\") ",
            _ => string.Empty
        };

        var defaultValue = (member.CanBeMissing)
            ? " = null"
            : string.Empty;

        return $"{annotation}val {identifier}: {Rules.GetTypeCode(member.Type)}{defaultValue}";
    }

    /// <summary>
    /// Gets the imports needed by the specified types.
    /// </summary>
    /// <param name="types">The types that will be emitted.</param>
    /// <returns>The imports, which can be repeated.</returns>
    private IEnumerable<string> GetImports(IReadOnlyList<InferredObject> types)
    {
        string[] annotationImports = _serializationAnnotation switch
        {
            KotlinSerializationAnnotation.Kotlinx => ["kotlinx.serialization.SerialName", "kotlinx.serialization.Serializable"],
            KotlinSerializationAnnotation.Jackson => ["com.fasterxml.jackson.annotation.JsonProperty"],
            KotlinSerializationAnnotation.Gson => ["com.google.gson.annotations.SerializedName"],
            KotlinSerializationAnnotation.Moshi => ["com.squareup.moshi.Json", "com.squareup.moshi.JsonClass"],
            _ => []
        };

        var innermostTypes = types
            .SelectMany(x => x.Members)
            .Select(x => x.Type.Innermost)
            .ToArray();

        if (innermostTypes.Any(_rules.IsContextual))
            annotationImports = [.. annotationImports, "kotlinx.serialization.Contextual"];

        var typeImports = innermostTypes
            .Select(x => x.Scalar switch
            {
                "LocalDate" => "java.time.LocalDate",
                "LocalDateTime" => "java.time.LocalDateTime",
                "OffsetDateTime" => "java.time.OffsetDateTime",
                "Duration" => "java.time.Duration",
                "UUID" => "java.util.UUID",
                "BigInteger" => "java.math.BigInteger",
                "Uuid" => "kotlin.uuid.Uuid",
                "JsonPrimitive" => "kotlinx.serialization.json.JsonPrimitive",
                "JsonElement" => "kotlinx.serialization.json.JsonElement",
                _ => null
            })
            .OfType<string>();

        return annotationImports.Concat(typeImports);
    }
}
