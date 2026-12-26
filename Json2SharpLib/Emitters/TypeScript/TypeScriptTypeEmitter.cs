using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.TypeScript;

/// <summary>
/// Parses JSON data into TypeScript interfaces or type aliases.
/// </summary>
internal sealed class TypeScriptTypeEmitter : MultiSampleCodeEmitter
{
    private readonly TypeScriptRules _rules;
    private readonly bool _isInterface;
    private readonly string _exportModifier;
    private readonly string _memberModifier;
    private readonly string _indentationPadding;

    /// <summary>
    /// Parses JSON data into TypeScript interfaces or type aliases.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    internal TypeScriptTypeEmitter(Json2SharpTypeScriptOptions options) : this(options, new(options))
    {
    }

    /// <summary>
    /// Parses JSON data into TypeScript interfaces or type aliases.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    /// <param name="rules">The rules created from the <paramref name="options"/>.</param>
    private TypeScriptTypeEmitter(Json2SharpTypeScriptOptions options, TypeScriptRules rules) : base(rules)
    {
        _rules = rules;
        _isInterface = options.TargetType is TypeScriptObjectType.Interface;
        _exportModifier = (options.IsExported) ? "export " : string.Empty;
        _memberModifier = (options.IsReadOnly) ? "readonly " : string.Empty;
        _indentationPadding = new string(
            options.IndentationPaddingCharacter is IndentationCharacterType.Space ? ' ' : '\t',
            options.IndentationCharacterAmount
        );
    }

    /// <inheritdoc />
    protected override string Emit(IReadOnlyList<InferredObject> types)
    {
        var stringBuilder = new StringBuilder();

        foreach (var type in types)
        {
            if (stringBuilder.Length is not 0)
                stringBuilder.AppendLine();

            AppendType(stringBuilder, type);
        }

        // Remove the last line break
        stringBuilder.Length -= Environment.NewLine.Length;

        return stringBuilder.ToStringAndClear();
    }

    /// <summary>
    /// Appends a type declaration.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the type to.</param>
    /// <param name="type">The type to be appended.</param>
    private void AppendType(StringBuilder stringBuilder, InferredObject type)
    {
        stringBuilder.AppendLine((_isInterface) ? $"{_exportModifier}interface {type.Name} {{" : $"{_exportModifier}type {type.Name} = {{");

        foreach (var member in type.Members)
        {
            var optionalMark = (member.CanBeMissing) ? "?" : string.Empty;

            stringBuilder.AppendIndentedLine(
                $"{_memberModifier}{_rules.GetKeyCode(member.JsonName)}{optionalMark}: {_rules.GetTypeCode(member.Type)};",
                _indentationPadding,
                1
            );
        }

        stringBuilder.AppendLine((_isInterface) ? "}" : "};");
    }
}
