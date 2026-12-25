using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Text;

namespace Json2SharpLib.Emitters.Python;

/// <summary>
/// Parses JSON data into a Python data class.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class PythonDataClassEmitter(Json2SharpPythonOptions options) : PythonEmitter(options, false, _reservedMemberNames)
{
    /// <summary>
    /// The names already used by the methods of the class, which would become the default value of the field.
    /// </summary>
    private static readonly FrozenSet<string> _reservedMemberNames = new[] { "from_json" }.ToFrozenSet();

    /// <inheritdoc />
    protected override string LibraryImport
        => "from dataclasses import dataclass";

    /// <inheritdoc />
    protected override void AppendClass(StringBuilder stringBuilder, InferredObject type)
    {
        var members = GetMembers(type).ToArray();

        stringBuilder.AppendLine("@dataclass");
        stringBuilder.AppendLine($"class {type.Name}:");

        foreach (var (member, identifier) in members)
            stringBuilder.AppendIndentedLine($"{identifier}: {Rules.GetTypeCode(member.Type)}", IndentationPadding, 1);

        AppendFromJsonMethod(stringBuilder, members, true);
    }
}
