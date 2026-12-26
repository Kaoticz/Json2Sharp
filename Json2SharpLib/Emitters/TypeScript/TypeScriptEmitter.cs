using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.TypeScript;

/// <summary>
/// Contains the logic shared by all TypeScript emitters.
/// </summary>
/// <param name="options">The parsing options.</param>
/// <param name="rules">The rules of the target structure.</param>
internal abstract class TypeScriptEmitter(Json2SharpTypeScriptOptions options, TypeScriptRules rules) : MultiSampleCodeEmitter(rules)
{
    private readonly TypeScriptRules _rules = rules;

    /// <summary>
    /// The text that comes before all declarations.
    /// </summary>
    protected string ExportModifier { get; } = (options.IsExported) ? "export " : string.Empty;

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
    protected abstract void AppendType(StringBuilder stringBuilder, InferredObject type);

    /// <summary>
    /// Gets the code of the key of a member.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <returns>The key, within quotation marks if it needs them.</returns>
    protected string GetKeyCode(InferredMember member)
        => _rules.GetKeyCode(member.JsonName);
}
