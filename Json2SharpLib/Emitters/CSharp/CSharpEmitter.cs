using Json2SharpLib.Common;
using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Numerics;
using System.Text;

namespace Json2SharpLib.Emitters.CSharp;

/// <summary>
/// Contains the logic shared by all C# emitters.
/// </summary>
/// <param name="options">The parsing options.</param>
/// <param name="hasMissingKeySyntax">Whether members whose key can be missing are declared differently from nullable members.</param>
/// <param name="reservedMemberNames">The member names that are not keywords, but would break the generated code.</param>
internal abstract class CSharpEmitter(Json2SharpCSharpOptions options, bool hasMissingKeySyntax, FrozenSet<string> reservedMemberNames)
    : MultiSampleCodeEmitter(new CSharpRules(options, hasMissingKeySyntax, reservedMemberNames))
{
    private const string _stjUsing = "using System.Text.Json.Serialization;";
    private const string _newtonsoftUsing = "using Newtonsoft.Json;";
    private const string _systemUsing = "using System;";
    private const string _genericCollectionsUsing = "using System.Collections.Generic;";
    private const string _systemNumericsUsing = "using System.Numerics;";

    /// <summary>
    /// The names of the generated scalars that are in the "System" namespace. The others are keywords, except for big integers.
    /// </summary>
    private static readonly FrozenSet<string> _systemTypes = new[] { typeof(DateTime), typeof(DateTimeOffset), typeof(TimeSpan), typeof(Guid) }
        .Select(x => J2SUtils.GetAliasName(x, Language.CSharp))
        .ToFrozenSet(StringComparer.Ordinal);

    private readonly CSharpSerializationAttribute _serializationAttribute = options.SerializationAttribute;
    private readonly bool _addImplicitUsings = options.AddImplicitUsings;
    private readonly string? _namespace = options.Namespace;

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

        AppendUsings(stringBuilder, types);

        if (_namespace is not null)
            stringBuilder.AppendLine($"namespace {_namespace};").AppendLine();

        for (var index = 0; index < types.Count; index++)
        {
            if (index is not 0)
                stringBuilder.AppendLine(Environment.NewLine);

            AppendType(stringBuilder, types[index]);
        }

        return stringBuilder.ToStringAndClear();
    }

    /// <summary>
    /// Appends a type declaration, without a line break at the end.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the type to.</param>
    /// <param name="type">The type to be appended.</param>
    protected abstract void AppendType(StringBuilder stringBuilder, InferredObject type);

    /// <summary>
    /// Appends the usings needed by the specified types.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the usings to.</param>
    /// <param name="types">The types that will be emitted.</param>
    private void AppendUsings(StringBuilder stringBuilder, IReadOnlyList<InferredObject> types)
    {
        var memberTypes = types.SelectMany(x => x.Members).Select(x => x.Type).ToArray();

        if (_addImplicitUsings)
        {
            if (memberTypes.Any(x => x.Innermost.Scalar is { } scalar && _systemTypes.Contains(scalar)))
                stringBuilder.AppendLine(_systemUsing);

            if (memberTypes.SelectMany(x => x.Levels).Any(x => x.IsDictionary))
                stringBuilder.AppendLine(_genericCollectionsUsing);
        }

        if (_serializationAttribute is CSharpSerializationAttribute.SystemTextJson)
            stringBuilder.AppendLine(_stjUsing);
        else if (_serializationAttribute is CSharpSerializationAttribute.NewtonsoftJson)
            stringBuilder.AppendLine(_newtonsoftUsing);

        var bigIntegerName = J2SUtils.GetAliasName(typeof(BigInteger), Language.CSharp);

        if (memberTypes.Any(x => x.Innermost.Scalar == bigIntegerName))
            stringBuilder.AppendLine(_systemNumericsUsing);

        if (stringBuilder.Length is not 0)
            stringBuilder.AppendLine();
    }
}
