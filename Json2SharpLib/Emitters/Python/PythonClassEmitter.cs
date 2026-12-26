using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Text;

namespace Json2SharpLib.Emitters.Python;

/// <summary>
/// Parses JSON data into a Python class.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class PythonClassEmitter(Json2SharpPythonOptions options) : PythonEmitter(options, false, _reservedMemberNames)
{
    /// <summary>
    /// The names already used by the parameters of the constructor.
    /// </summary>
    private static readonly FrozenSet<string> _reservedMemberNames = new[] { "self" }.ToFrozenSet();

    private readonly bool _addTypeHints = options.AddTypeHints;

    /// <inheritdoc />
    protected override IEnumerable<string> GetTypingImports(bool hasOptional)
        => (_addTypeHints) ? base.GetTypingImports(hasOptional) : [];

    /// <inheritdoc />
    protected override void AppendClass(StringBuilder stringBuilder, InferredObject type)
    {
        var members = GetMembers(type).ToArray();

        stringBuilder.AppendLine($"class {type.Name}:");
        stringBuilder.AppendIndentedLine("def __init__(", IndentationPadding, 1);
        stringBuilder.AppendIndentedLine("self,", IndentationPadding, 2);

        for (var index = 0; index < members.Length; index++)
        {
            var separator = (index == members.Length - 1) ? string.Empty : ",";
            stringBuilder.AppendIndentedLine($"{members[index].Identifier}{GetTypeHint(members[index].Member)}{separator}", IndentationPadding, 2);
        }

        stringBuilder.AppendIndentedLine((_addTypeHints) ? ") -> None:" : "):", IndentationPadding, 1);

        foreach (var (member, identifier) in members)
            stringBuilder.AppendIndentedLine($"self.{identifier}{GetTypeHint(member)} = {identifier}", IndentationPadding, 2);

        AppendFromJsonMethod(stringBuilder, members, _addTypeHints);
    }

    /// <summary>
    /// Gets the type hint of a member, including the colon.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <returns>The type hint or an empty string if type hints are disabled.</returns>
    private string GetTypeHint(InferredMember member)
        => (_addTypeHints) ? $": {Rules.GetTypeCode(member.Type)}" : string.Empty;
}
