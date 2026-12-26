using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions.Abstractions;

namespace Json2SharpLib.Models.LanguageOptions;

/// <summary>
/// The parsing options for TypeScript types.
/// </summary>
/// <remarks>
/// <see cref="BaseLanguageOptions.DetectDates"/> and <see cref="BaseLanguageOptions.DetectGuids"/> have no effect on interfaces
/// and type aliases, because <c>JSON.parse</c> does not convert text.
/// </remarks>
public sealed record Json2SharpTypeScriptOptions : BaseLanguageOptions
{
    /// <summary>
    /// Defines the type of object that should be emitted. <br />
    /// Default is <see cref="TypeScriptObjectType.Interface"/>.
    /// </summary>
    public TypeScriptObjectType TargetType { get; init; } = TypeScriptObjectType.Interface;

    /// <summary>
    /// Defines whether all declarations should be exported. <br />
    /// Default is <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// A file that only has interfaces or type aliases and exports none of them is a global script. Its types can clash or be merged
    /// with the built-in types that have the same name, such as <c>Node</c>.
    /// </remarks>
    public bool IsExported { get; init; } = true;

    /// <summary>
    /// Defines whether members, arrays and dictionaries should be read-only, at every level. <br />
    /// Default is <see langword="false"/>.
    /// </summary>
    /// <remarks>With <see cref="TypeScriptObjectType.Zod"/>, the parsed data is also frozen at run time.</remarks>
    public bool IsReadOnly { get; init; }

    /// <summary>
    /// Defines whether values whose type cannot be inferred should be <c>any</c> instead of <c>unknown</c>. <br />
    /// Default is <see langword="false"/>.
    /// </summary>
    public bool UseAny { get; init; }

    /// <summary>
    /// Defines how Zod schemas handle text that represents a date. <br />
    /// Default is <see cref="Enums.ZodDateHandling.IsoDate"/>.
    /// </summary>
    /// <remarks>
    /// This only has an effect if <see cref="TargetType"/> is <see cref="TypeScriptObjectType.Zod"/> and
    /// <see cref="BaseLanguageOptions.DetectDates"/> is enabled.
    /// </remarks>
    public ZodDateHandling ZodDateHandling { get; init; } = ZodDateHandling.IsoDate;
}
