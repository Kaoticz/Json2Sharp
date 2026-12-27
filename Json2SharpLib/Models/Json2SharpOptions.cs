using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpLib.Models;

/// <summary>
/// Parsing options for Json2Sharp.
/// </summary>
public sealed record Json2SharpOptions
{
    /// <summary>
    /// The highest value accepted by <see cref="MaxDepth"/>. The conversion is recursive, so deeper data could exhaust the stack.
    /// </summary>
    internal const int HighestMaxDepth = 512;

    /// <summary>
    /// The value of <see cref="MaxDepth"/> when none is specified.
    /// </summary>
    internal const int DefaultMaxDepth = 64;

    private readonly int _maxDepth = DefaultMaxDepth;

    /// <summary>
    /// The language the type declaration should be output to. <br />
    /// Default is <see cref="Language.CSharp"/>.
    /// </summary>
    public Language TargetLanguage { get; set; } = Language.CSharp;

    /// <summary>
    /// The maximum depth of the JSON data. Each object and array adds one level, including the root. Data that exceeds it is not valid. <br />
    /// If there are several JSON documents, it applies to each of them individually. <br />
    /// Default is 64.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Occurs when the value is not between 1 and 512.</exception>
    public int MaxDepth
    {
        get => _maxDepth;
        init => _maxDepth = (value is >= 1 and <= HighestMaxDepth)
            ? value
            : throw new ArgumentOutOfRangeException(nameof(MaxDepth), value, $"The maximum depth must be from 1 to {HighestMaxDepth}.");
    }

    /// <summary>
    /// Defines whether JSON data with several root objects, such as JSON Lines, should be converted as if they were the elements of a root array.
    /// Otherwise, only one root value is valid. <br />
    /// Default is <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// The objects can be separated by line breaks, by any other whitespace, or by nothing. Root values that are not objects cannot be merged. <br />
    /// The maximum depth applies to each object individually. <br />
    /// Several JSON documents can only be converted to one type if this is enabled.
    /// </remarks>
    public bool MergeRootObjects { get; init; } = true;

    /// <summary>
    /// Parsing options for the C# language.
    /// </summary>
    public Json2SharpCSharpOptions CSharpOptions { get; init; } = new();

    /// <summary>
    /// Parsing options for the Python language.
    /// </summary>
    public Json2SharpPythonOptions PythonOptions { get; init; } = new();

    /// <summary>
    /// Parsing options for the Java language.
    /// </summary>
    public Json2SharpJavaOptions JavaOptions { get; init; } = new();

    /// <summary>
    /// Parsing options for the Kotlin language.
    /// </summary>
    public Json2SharpKotlinOptions KotlinOptions { get; init; } = new();

    /// <summary>
    /// Parsing options for the Rust language.
    /// </summary>
    public Json2SharpRustOptions RustOptions { get; init; } = new();

    /// <summary>
    /// Parsing options for the TypeScript language.
    /// </summary>
    public Json2SharpTypeScriptOptions TypeScriptOptions { get; init; } = new();

    /// <summary>
    /// Parsing options for the Go language.
    /// </summary>
    public Json2SharpGoOptions GoOptions { get; init; } = new();

    /// <summary>
    /// Parsing options for the Dart language.
    /// </summary>
    public Json2SharpDartOptions DartOptions { get; init; } = new();

    /// <summary>
    /// Parsing options for the JavaScript language.
    /// </summary>
    public Json2SharpJavaScriptOptions JavaScriptOptions { get; init; } = new();
}