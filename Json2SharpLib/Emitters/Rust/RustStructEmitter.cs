using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.Rust;

/// <summary>
/// Parses JSON data into Rust structs.
/// </summary>
internal sealed class RustStructEmitter : MultiSampleCodeEmitter
{
    /// <summary>
    /// The optional traits, in the order they should be emitted.
    /// </summary>
    private static readonly RustDerives[] _orderedDerives =
    [
        RustDerives.Debug,
        RustDerives.Clone,
        RustDerives.PartialEq,
        RustDerives.Eq,
        RustDerives.Hash,
        RustDerives.Default
    ];

    private readonly RustDerives _derives;
    private readonly string _visibility;
    private readonly string _indentationPadding;

    /// <summary>
    /// Parses JSON data into Rust structs.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    internal RustStructEmitter(Json2SharpRustOptions options) : base(new RustRules(options))
    {
        _derives = options.Derives;
        _visibility = options.Visibility.ToCodePrefix();
        _indentationPadding = new string(
            options.IndentationPaddingCharacter is IndentationCharacterType.Space ? ' ' : '\t',
            options.IndentationCharacterAmount
        );
    }

    /// <inheritdoc />
    protected override string Emit(IReadOnlyList<InferredObject> types)
    {
        var stringBuilder = new StringBuilder();

        AppendImports(stringBuilder, types);

        foreach (var type in types)
        {
            stringBuilder.AppendLine();
            AppendStruct(stringBuilder, type);
        }

        // Remove the last line break
        stringBuilder.Length -= Environment.NewLine.Length;

        return stringBuilder.ToStringAndClear();
    }

    /// <summary>
    /// Appends the imports needed by the specified structs.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the imports to.</param>
    /// <param name="structs">The structs that will be emitted.</param>
    private static void AppendImports(StringBuilder stringBuilder, IReadOnlyList<InferredObject> structs)
    {
        var scalars = structs
            .SelectMany(x => x.Members)
            .Select(x => x.Type.Innermost.Scalar)
            .ToHashSet();

        var chronoTypes = new List<string>();

        if (scalars.Contains(RustRules.DateTime))
            chronoTypes.AddRange(["DateTime", "FixedOffset"]);

        if (scalars.Contains(RustRules.NaiveDate))
            chronoTypes.Add("NaiveDate");

        if (scalars.Contains(RustRules.NaiveDateTime))
            chronoTypes.Add("NaiveDateTime");

        if (chronoTypes.Count is 1)
            stringBuilder.AppendLine($"use chrono::{chronoTypes[0]};");
        else if (chronoTypes.Count > 1)
            stringBuilder.AppendLine($"use chrono::{{{string.Join(", ", chronoTypes)}}};");

        stringBuilder.AppendLine("use serde::{Deserialize, Serialize};");

        if (structs.SelectMany(x => x.Members).Any(x => x.Type.Levels.Any(y => y.IsDictionary)))
            stringBuilder.AppendLine("use std::collections::HashMap;");

        if (scalars.Contains(RustRules.Uuid))
            stringBuilder.AppendLine("use uuid::Uuid;");
    }

    /// <summary>
    /// Appends a struct declaration.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the struct to.</param>
    /// <param name="rustStruct">The struct to be appended.</param>
    private void AppendStruct(StringBuilder stringBuilder, InferredObject rustStruct)
    {
        stringBuilder.AppendLine($"#[derive({string.Join(", ", GetDerives(rustStruct))})]");
        stringBuilder.AppendLine($"{_visibility}struct {rustStruct.Name} {{");

        foreach (var (field, identifier) in GetMembers(rustStruct))
        {
            if (!RustRules.GetSerializedName(identifier).Equals(field.JsonName, StringComparison.Ordinal))
                stringBuilder.AppendIndentedLine($"#[serde(rename = \"{Rules.EscapeString(field.JsonName)}\")]", _indentationPadding, 1);

            stringBuilder.AppendIndentedLine($"pub {identifier}: {Rules.GetTypeCode(field.Type)},", _indentationPadding, 1);
        }

        stringBuilder.AppendLine("}");
    }

    /// <summary>
    /// Gets the traits the specified struct should derive.
    /// </summary>
    /// <param name="rustStruct">The struct.</param>
    /// <returns>The names of the traits, in order.</returns>
    private IEnumerable<string> GetDerives(InferredObject rustStruct)
    {
        // Floating point numbers don't implement Eq and Hash.
        var derives = (Contains(rustStruct, static x => x.Scalar is RustRules.Float64))
            ? _derives & ~(RustDerives.Eq | RustDerives.Hash)
            : _derives;

        // Dictionaries don't implement Hash.
        if (Contains(rustStruct, static x => x.IsDictionary))
            derives &= ~RustDerives.Hash;

        // Eq requires PartialEq.
        if (derives.HasFlag(RustDerives.Eq))
            derives |= RustDerives.PartialEq;

        return _orderedDerives
            .Where(x => derives.HasFlag(x))
            .Select(x => x.ToString())
            .Append("Serialize")
            .Append("Deserialize");
    }

    /// <summary>
    /// Checks if the specified struct contains a certain type at any depth.
    /// </summary>
    /// <param name="rustStruct">The struct.</param>
    /// <param name="predicate">Checks if a type is the one to search for.</param>
    /// <returns><see langword="true"/> if the type was found, <see langword="false"/> otherwise.</returns>
    private static bool Contains(InferredObject rustStruct, Func<InferredType, bool> predicate)
    {
        return rustStruct.Members.Any(x => x.Type.Levels.Any(predicate))
            || rustStruct.Dependencies.Any(x => Contains(x, predicate));
    }
}
