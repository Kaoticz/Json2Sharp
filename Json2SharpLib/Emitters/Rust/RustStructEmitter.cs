using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;
using System.Text.Json;

namespace Json2SharpLib.Emitters.Rust;

/// <summary>
/// Parses JSON data into Rust structs.
/// </summary>
internal sealed class RustStructEmitter : IMultiSampleCodeEmitter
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

    private readonly Func<string, string> _typeNameHandler;
    private readonly RustDerives _derives;
    private readonly string _visibility;
    private readonly string _indentationPadding;

    /// <summary>
    /// Parses JSON data into Rust structs.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    internal RustStructEmitter(Json2SharpRustOptions options)
    {
        _typeNameHandler = options.TypeNameHandler;
        _derives = options.Derives;
        _visibility = options.Visibility.ToCodePrefix();
        _indentationPadding = new string(
            options.IndentationPaddingCharacter is IndentationCharacterType.Space ? ' ' : '\t',
            options.IndentationCharacterAmount
        );
    }

    /// <inheritdoc />
    public string Parse(string objectName, JsonElement jsonElement)
        => Parse(objectName, [jsonElement]);

    /// <inheritdoc />
    public string Parse(string objectName, IEnumerable<JsonElement> samples)
    {
        var shape = new RustShape();

        foreach (var sample in samples)
            shape.Add(sample);

        var root = shape.ToStruct(objectName, _typeNameHandler);

        if (root is null)
            return string.Empty;

        var structs = RustNaming.AssignStructNames(root);
        var stringBuilder = new StringBuilder();

        AppendImports(stringBuilder, structs);

        foreach (var rustStruct in structs)
        {
            stringBuilder.AppendLine();
            AppendStruct(stringBuilder, rustStruct);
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
    private static void AppendImports(StringBuilder stringBuilder, IReadOnlyList<RustStruct> structs)
    {
        var scalars = structs
            .SelectMany(x => x.Fields)
            .Select(x => x.Type.Scalar)
            .ToHashSet();

        var chronoTypes = new List<string>();

        if (scalars.Contains(RustType.DateTime))
            chronoTypes.AddRange(["DateTime", "FixedOffset"]);

        if (scalars.Contains(RustType.NaiveDate))
            chronoTypes.Add("NaiveDate");

        if (scalars.Contains(RustType.NaiveDateTime))
            chronoTypes.Add("NaiveDateTime");

        if (chronoTypes.Count is 1)
            stringBuilder.AppendLine($"use chrono::{chronoTypes[0]};");
        else if (chronoTypes.Count > 1)
            stringBuilder.AppendLine($"use chrono::{{{string.Join(", ", chronoTypes)}}};");

        stringBuilder.AppendLine("use serde::{Deserialize, Serialize};");

        if (scalars.Contains(RustType.Uuid))
            stringBuilder.AppendLine("use uuid::Uuid;");
    }

    /// <summary>
    /// Appends a struct declaration.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the struct to.</param>
    /// <param name="rustStruct">The struct to be appended.</param>
    private void AppendStruct(StringBuilder stringBuilder, RustStruct rustStruct)
    {
        var fieldNames = RustNaming.GetFieldNames(rustStruct.Fields);

        stringBuilder.AppendLine($"#[derive({string.Join(", ", GetDerives(rustStruct))})]");
        stringBuilder.AppendLine($"{_visibility}struct {rustStruct.Name} {{");

        for (var index = 0; index < fieldNames.Count; index++)
        {
            var field = rustStruct.Fields[index];
            var fieldName = fieldNames[index];

            if (!fieldName.Equals(field.JsonName, StringComparison.Ordinal))
                stringBuilder.AppendIndentedLine($"#[serde(rename = \"{RustNaming.EscapeString(field.JsonName)}\")]", _indentationPadding, 1);

            stringBuilder.AppendIndentedLine($"pub {RustNaming.ToIdentifier(fieldName)}: {field.Type.ToCode()},", _indentationPadding, 1);
        }

        stringBuilder.AppendLine("}");
    }

    /// <summary>
    /// Gets the traits the specified struct should derive.
    /// </summary>
    /// <param name="rustStruct">The struct.</param>
    /// <returns>The names of the traits, in order.</returns>
    private IEnumerable<string> GetDerives(RustStruct rustStruct)
    {
        // Floating point numbers don't implement Eq and Hash.
        var derives = (rustStruct.HasFloat)
            ? _derives & ~(RustDerives.Eq | RustDerives.Hash)
            : _derives;

        // Eq requires PartialEq.
        if (derives.HasFlag(RustDerives.Eq))
            derives |= RustDerives.PartialEq;

        return _orderedDerives
            .Where(x => derives.HasFlag(x))
            .Select(x => x.ToString())
            .Append("Serialize")
            .Append("Deserialize");
    }
}
