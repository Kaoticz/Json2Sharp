using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.Go;

/// <summary>
/// Parses JSON data into Go structs.
/// </summary>
internal sealed class GoStructEmitter : MultiSampleCodeEmitter
{
    private readonly string _packageName;
    private readonly bool _hasTags;
    private readonly string _indentationPadding;

    /// <summary>
    /// Parses JSON data into Go structs.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    internal GoStructEmitter(Json2SharpGoOptions options) : base(new GoRules(options))
    {
        _packageName = options.PackageName;
        _hasTags = options.StructTag is GoStructTag.Json;
        _indentationPadding = new string(
            options.IndentationPaddingCharacter is IndentationCharacterType.Space ? ' ' : '\t',
            options.IndentationCharacterAmount
        );
    }

    /// <inheritdoc />
    protected override string Emit(IReadOnlyList<InferredObject> types)
    {
        var stringBuilder = new StringBuilder();

        stringBuilder.AppendLine($"package {_packageName}");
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
    /// Appends the imports needed by the specified structs. Go rejects the ones that are not used.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the imports to.</param>
    /// <param name="structs">The structs that will be emitted.</param>
    private void AppendImports(StringBuilder stringBuilder, IReadOnlyList<InferredObject> structs)
    {
        var scalars = structs
            .SelectMany(x => x.Members)
            .Select(x => x.Type.Innermost.Scalar)
            .ToHashSet();

        var packages = new[] { (Type: GoRules.Time, Package: "time"), (Type: GoRules.Uuid, Package: "uuid") }
            .Where(x => scalars.Contains(x.Type))
            .Select(x => $"\"{x.Package}\"")
            .ToArray();

        if (packages.Length is 0)
            return;

        stringBuilder.AppendLine();

        if (packages.Length is 1)
        {
            stringBuilder.AppendLine($"import {packages[0]}");
            return;
        }

        stringBuilder.AppendLine("import (");

        foreach (var package in packages)
            stringBuilder.AppendIndentedLine(package, _indentationPadding, 1);

        stringBuilder.AppendLine(")");
    }

    /// <summary>
    /// Appends a struct declaration.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the struct to.</param>
    /// <param name="goStruct">The struct to be appended.</param>
    private void AppendStruct(StringBuilder stringBuilder, InferredObject goStruct)
    {
        var section = new List<(string Name, string Type, string Tag)>();

        stringBuilder.AppendLine($"type {goStruct.Name} struct {{");

        foreach (var (field, identifier) in GetMembers(goStruct))
        {
            // The columns are not aligned across comments.
            if (_hasTags && !GoRules.IsTagName(field.JsonName))
            {
                AppendSection(stringBuilder, section);
                section.Clear();
                stringBuilder.AppendIndentedLine($"// The key \"{Rules.EscapeString(field.JsonName)}\" cannot be mapped by a struct tag.", _indentationPadding, 1);
            }

            section.Add((identifier, Rules.GetTypeCode(field.Type), (_hasTags) ? GetTag(field) : string.Empty));
        }

        AppendSection(stringBuilder, section);
        stringBuilder.AppendLine("}");
    }

    /// <summary>
    /// Appends consecutive fields, aligned in columns like gofmt does.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the fields to.</param>
    /// <param name="fields">The names, types and tags of the fields.</param>
    private void AppendSection(StringBuilder stringBuilder, IReadOnlyList<(string Name, string Type, string Tag)> fields)
    {
        var nameWidth = fields.Select(x => GetWidth(x.Name)).DefaultIfEmpty().Max();
        var typeWidth = fields.Select(x => GetWidth(x.Type)).DefaultIfEmpty().Max();

        foreach (var (name, type, tag) in fields)
            stringBuilder.AppendIndentedLine((_hasTags) ? $"{Pad(name, nameWidth)} {Pad(type, typeWidth)} {tag}" : $"{Pad(name, nameWidth)} {type}", _indentationPadding, 1);

        static string Pad(string text, int width)
            => text + new string(' ', width - GetWidth(text));

        // The width is the amount of characters, regardless of how they are encoded or displayed.
        static int GetWidth(string text)
            => text.EnumerateRunes().Count();
    }

    /// <summary>
    /// Gets the tag that maps a field to its JSON key.
    /// </summary>
    /// <param name="field">The field.</param>
    /// <returns>The tag.</returns>
    private string GetTag(InferredMember field)
    {
        if (!GoRules.IsTagName(field.JsonName))
            return "`json:\"-\"`";

        // Without an option, this name would exclude the field.
        var option = (field.CanBeMissing || field.JsonName is "-")
            ? ",omitzero"
            : string.Empty;

        return $"`json:\"{Rules.EscapeString(field.JsonName)}{option}\"`";
    }
}
