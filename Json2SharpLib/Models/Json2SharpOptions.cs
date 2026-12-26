using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpLib.Models;

/// <summary>
/// Parsing options for Json2Sharp.
/// </summary>
public sealed record Json2SharpOptions
{
    /// <summary>
    /// The language the type declaration should be output to. <br />
    /// Default is <see cref="Language.CSharp"/>.
    /// </summary>
    public Language TargetLanguage { get; set; } = Language.CSharp;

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