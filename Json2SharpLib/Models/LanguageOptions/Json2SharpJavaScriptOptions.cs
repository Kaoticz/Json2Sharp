using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions.Abstractions;

namespace Json2SharpLib.Models.LanguageOptions;

/// <summary>
/// The parsing options for JavaScript types.
/// </summary>
/// <remarks>
/// <see cref="BaseLanguageOptions.DetectDates"/> and <see cref="BaseLanguageOptions.DetectGuids"/> have no effect on JSDoc type
/// definitions, because <c>JSON.parse</c> does not convert text.
/// </remarks>
public sealed record Json2SharpJavaScriptOptions : BaseLanguageOptions
{
    /// <summary>
    /// Defines the type of object that should be emitted. <br />
    /// Default is <see cref="JavaScriptObjectType.JsDoc"/>.
    /// </summary>
    public JavaScriptObjectType TargetType { get; init; } = JavaScriptObjectType.JsDoc;

    /// <summary>
    /// Defines how JSDoc type definitions declare their members. <br />
    /// Default is <see cref="Enums.JsDocLayout.Inline"/>.
    /// </summary>
    /// <remarks>
    /// This only has an effect if <see cref="TargetType"/> is <see cref="JavaScriptObjectType.JsDoc"/>. <br />
    /// <see cref="Enums.JsDocLayout.Property"/> cannot be combined with <see cref="IsReadOnly"/> in that case, because <c>@property</c>
    /// tags cannot be read-only. Parsing with both causes an <see cref="ArgumentException"/>.
    /// </remarks>
    public JsDocLayout JsDocLayout { get; init; } = JsDocLayout.Inline;

    /// <summary>
    /// Defines whether the Zod schemas should be exported, or whether JSDoc type definitions should end with <c>export {};</c>. <br />
    /// Default is <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// With <see cref="JavaScriptObjectType.JsDoc"/>, the empty export makes the file an ES module, so CommonJS modules and classic scripts
    /// cannot contain it. Without it, most configurations of the TypeScript compiler consider a file that only has type definitions a global
    /// script. Its types cannot be imported, and can clash with the ones of other files and with the built-in types that have the same name,
    /// such as <c>Node</c>, <c>Event</c> and <c>Map</c>. <br />
    /// With <see cref="JavaScriptObjectType.Zod"/>, the type definitions have no export keyword, and TypeScript tools always treat them as
    /// exported, even if this is disabled.
    /// </remarks>
    public bool IsExported { get; init; } = true;

    /// <summary>
    /// Defines whether members, arrays and dictionaries should be read-only, at every level. <br />
    /// Default is <see langword="false"/>.
    /// </summary>
    /// <remarks>
    /// With <see cref="JavaScriptObjectType.JsDoc"/>, this cannot be combined with <see cref="Enums.JsDocLayout.Property"/>, because
    /// <c>@property</c> tags cannot be read-only. Parsing with both causes an <see cref="ArgumentException"/>. <br />
    /// With <see cref="JavaScriptObjectType.Zod"/>, the parsed data is also frozen at run time.
    /// </remarks>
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
    /// This only has an effect if <see cref="TargetType"/> is <see cref="JavaScriptObjectType.Zod"/> and
    /// <see cref="BaseLanguageOptions.DetectDates"/> is enabled.
    /// </remarks>
    public ZodDateHandling ZodDateHandling { get; init; } = ZodDateHandling.IsoDate;
}
