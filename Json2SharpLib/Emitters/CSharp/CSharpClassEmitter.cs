using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Text;

namespace Json2SharpLib.Emitters.CSharp;

/// <summary>
/// Parses JSON data into a C# struct, class, or record with the base body of a class.
/// </summary>
internal sealed class CSharpClassEmitter : CSharpEmitter
{
    /// <summary>
    /// The members of records that cannot be declared as properties.
    /// </summary>
    private static readonly FrozenSet<string> _reservedRecordMemberNames = new[]
    {
        "Clone", "EqualityContract", "Equals", "GetHashCode", "PrintMembers", "ToString"
    }.ToFrozenSet();

    private readonly string _accessibility;
    private readonly string _serializationAttribute;
    private readonly string _objectType;
    private readonly string _setterType;
    private readonly bool _isPropertyRequired;

    /// <summary>
    /// Parses JSON data into a C# struct, class, or record with the base body of a class.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    internal CSharpClassEmitter(Json2SharpCSharpOptions options)
        : base(options, options.IsPropertyRequired, (options.TargetType is CSharpObjectType.Record) ? _reservedRecordMemberNames : FrozenSet<string>.Empty)
    {
        _accessibility = options.AccessibilityLevel.ToCode() + options.TargetType switch
        {
            CSharpObjectType.Struct when options.SetterType is CSharpSetterType.Init => " readonly",
            not CSharpObjectType.Struct when options.IsSealed => " sealed",
            _ => string.Empty
        };

        _serializationAttribute = options.SerializationAttribute.ToCode();
        _objectType = options.TargetType.ToString().ToLowerInvariant();
        _setterType = options.SetterType.ToCode();
        _isPropertyRequired = options.IsPropertyRequired;
    }

    /// <inheritdoc />
    protected override void AppendType(StringBuilder stringBuilder, InferredObject type)
    {
        stringBuilder.AppendLine($"{_accessibility} {_objectType} {type.Name}");
        stringBuilder.AppendLine("{");
        stringBuilder.AppendJoin(Environment.NewLine, GetMembers(type).Select(x => CreateProperty(x.Member, x.Identifier)));
        stringBuilder.Append('}');
    }

    /// <summary>
    /// Creates a property declaration, with a line break at the end.
    /// </summary>
    /// <param name="member">The member the property represents.</param>
    /// <param name="identifier">The C# name of the member.</param>
    /// <remarks>Example: public required int Number { get; init; }</remarks>
    /// <returns>The property declaration.</returns>
    private string CreateProperty(InferredMember member, string identifier)
    {
        var attribute = (string.IsNullOrWhiteSpace(_serializationAttribute))
            ? string.Empty
            : $"{IndentationPadding}[{_serializationAttribute}(\"{Rules.EscapeString(member.JsonName)}\")]{Environment.NewLine}";

        var modifiers = (_isPropertyRequired && !member.CanBeMissing)
            ? "public required"
            : "public";

        return $"{attribute}{IndentationPadding}{modifiers} {Rules.GetTypeCode(member.Type)} {identifier} {{ get; {_setterType}; }}{Environment.NewLine}";
    }
}
