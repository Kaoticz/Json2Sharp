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
    /// <see cref="Enums.JsDocLayout.Property"/> has no effect if <see cref="IsReadOnly"/> is enabled, because <c>@property</c> tags
    /// cannot be read-only. All types use <see cref="Enums.JsDocLayout.Inline"/> in that case.
    /// </remarks>
    public JsDocLayout JsDocLayout { get; init; } = JsDocLayout.Inline;

    /// <summary>
    /// Defines whether members, arrays and dictionaries should be read-only, at every level. <br />
    /// Default is <see langword="false"/>.
    /// </summary>
    /// <remarks>JSDoc type definitions always use <see cref="Enums.JsDocLayout.Inline"/> if this is enabled, regardless of <see cref="JsDocLayout"/>.</remarks>
    public bool IsReadOnly { get; init; }

    /// <summary>
    /// Defines whether values whose type cannot be inferred should be <c>any</c> instead of <c>unknown</c>. <br />
    /// Default is <see langword="false"/>.
    /// </summary>
    public bool UseAny { get; init; }
}
