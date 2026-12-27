using Json2SharpLib.Common;
using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Emitters.CSharp;
using Json2SharpLib.Emitters.Dart;
using Json2SharpLib.Emitters.Go;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Emitters.Python;
using Json2SharpLib.Emitters.Java;
using Json2SharpLib.Emitters.JavaScript;
using Json2SharpLib.Emitters.Kotlin;
using Json2SharpLib.Emitters.Rust;
using Json2SharpLib.Emitters.TypeScript;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions.Abstractions;
using System.Buffers;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Json2SharpLib;

/// <summary>
/// Contains methods to parse raw JSON data into a type declaration.
/// </summary>
/// <remarks>
/// The root of the JSON data can be an object, an array of objects, or several objects, such as in JSON Lines. In the last two cases,
/// the type declaration fits all of the objects. Use <see cref="Json2SharpOptions"/> to change which data is accepted. <br />
/// The methods that receive a collection convert several JSON documents to one type, as if their objects were the elements of one root array.
/// The order of the documents defines the order of the properties. Documents that only have empty objects are skipped, so they don't make the
/// properties of the others optional. The collection is only enumerated once, before any document is read. <br />
/// If any of those documents is not valid, an <see cref="AggregateException"/> with one exception for each invalid document is thrown, in
/// order. They have the same type as in the methods that receive a single document: <see cref="JsonException"/>,
/// <see cref="InvalidOperationException"/>, or <see cref="ArgumentException"/> if the text is not valid UTF-16. The original exception is
/// their <see cref="Exception.InnerException"/>. The zero-based index of the document is in their message and in their
/// <see cref="Exception.Data"/>, as an <see cref="int"/> with the key <c>"DocumentIndex"</c>.
/// </remarks>
public static class Json2Sharp
{
    /// <summary>
    /// The key of the zero-based index of an invalid document in <see cref="Exception.Data"/>.
    /// </summary>
    internal const string DocumentIndexKey = "DocumentIndex";

    private const string _parsingErrorMessage = "The root of the input must be a JSON object, an array of objects, or several objects. Otherwise, there is nothing to create a type from.";
    private const string _emptyErrorMessage = "Input has no properties, so there is nothing to infer a type from.";
    private const string _readOnlyTagsErrorMessage = "JSDoc \"@property\" tags cannot be read-only. Use the inline layout or disable read-only members.";
    private const string _noDocumentsErrorMessage = "At least one JSON document is required.";
    private const string _nullDocumentErrorMessage = "The JSON documents cannot be null.";
    private const string _invalidDocumentsErrorMessage = "At least one of the JSON documents is not valid.";
    private const string _unmergedDocumentsErrorMessage = "Several JSON documents cannot be converted to one type if merging root objects is disabled.";
    private static readonly Json2SharpOptions _defaultOptions = new();

    #region Parse - string

    /// <summary>
    /// Parses raw JSON data into a C# record.
    /// </summary>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="rawJson"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string rawJson)
        => Parse("Root", rawJson, new Json2SharpOptions());
    
    /// <summary>
    /// Parses raw JSON data into a type declaration for the specified <paramref name="language"/>.
    /// </summary>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="rawJson"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string rawJson, Language language)
        => Parse("Root", rawJson, new Json2SharpOptions() { TargetLanguage = language });
    
    /// <summary>
    /// Parses raw JSON data into a type declaration specified by <paramref name="options"/>.
    /// </summary>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">
    /// Occurs when <paramref name="rawJson"/> is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has several root values
    /// and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    public static string Parse(string rawJson, Json2SharpOptions options)
        => Parse("Root", rawJson, options);
    
    /// <summary>
    /// Parses raw JSON data into a type declaration emitted by <paramref name="emitter"/>.
    /// </summary>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="rawJson"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string rawJson, ICodeEmitter emitter)
        => Parse("Root", rawJson, emitter);

    /// <summary>
    /// Parses raw JSON data into a C# record.
    /// </summary>
    /// <param name="objectName">The name of the record.</param>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language, or when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="rawJson"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, string rawJson)
        => Parse(objectName, rawJson, new Json2SharpOptions());
    
    /// <summary>
    /// Parses raw JSON data into a type declaration for the specified <paramref name="language"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language, or when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="rawJson"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, string rawJson, Language language)
        => Parse(objectName, rawJson, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses raw JSON data into a type declaration specified by <paramref name="options"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="objectName"/> is not a valid type name in the target language, when
    /// <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when
    /// <paramref name="rawJson"/> is not valid UTF-16.
    /// </exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">
    /// Occurs when <paramref name="rawJson"/> is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has several root values
    /// and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    public static string Parse(string objectName, string rawJson, Json2SharpOptions options)
    {
        var emitter = GetEmitter(options);
        using var jsonDocument = JsonInput.Read(rawJson, options);

        return Emit(objectName, jsonDocument, emitter);
    }

    /// <summary>
    /// Parses raw JSON data into a type declaration emitted by <paramref name="emitter"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="rawJson"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, string rawJson, ICodeEmitter emitter)
    {
        using var jsonDocument = JsonInput.Read(rawJson, _defaultOptions);
        return Emit(objectName, jsonDocument, emitter);
    }

    #endregion

    #region Parse - Stream
    
    /// <summary>
    /// Parses raw JSON data into a C# record.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(Stream utf8Json)
        => Parse("Root", utf8Json, new Json2SharpOptions());
    
    /// <summary>
    /// Parses raw JSON data into a type declaration for the specified <paramref name="language"/>.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(Stream utf8Json, Language language)
        => Parse("Root", utf8Json, new Json2SharpOptions() { TargetLanguage = language });
    
    /// <summary>
    /// Parses raw JSON data into a type declaration specified by <paramref name="options"/>.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">
    /// Occurs when <paramref name="utf8Json"/> is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has several root values
    /// and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    public static string Parse(Stream utf8Json, Json2SharpOptions options)
        => Parse("Root", utf8Json, options);
    
    /// <summary>
    /// Parses raw JSON data into a type declaration emitted by <paramref name="emitter"/>.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(Stream utf8Json, ICodeEmitter emitter)
        => Parse("Root", utf8Json, emitter);

    /// <summary>
    /// Parses raw JSON data into a C# record.
    /// </summary>
    /// <param name="objectName">The name of the record.</param>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, Stream utf8Json)
        => Parse(objectName, utf8Json, new Json2SharpOptions());
    
    /// <summary>
    /// Parses raw JSON data into a type declaration for the specified <paramref name="language"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, Stream utf8Json, Language language)
        => Parse(objectName, utf8Json, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses raw JSON data into a type declaration specified by <paramref name="options"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="objectName"/> is not a valid type name in the target language, or when
    /// <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags.
    /// </exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">
    /// Occurs when <paramref name="utf8Json"/> is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has several root values
    /// and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    public static string Parse(string objectName, Stream utf8Json, Json2SharpOptions options)
    {
        var emitter = GetEmitter(options);
        using var jsonDocument = JsonInput.Read(utf8Json, options);

        return Emit(objectName, jsonDocument, emitter);
    }

    /// <summary>
    /// Parses raw JSON data into a type declaration emitted by <paramref name="emitter"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, Stream utf8Json, ICodeEmitter emitter)
    {
        using var jsonDocument = JsonInput.Read(utf8Json, _defaultOptions);
        return Emit(objectName, jsonDocument, emitter);
    }

    #endregion

    #region Parse - ReadOnlyMemory<char>
    
    /// <summary>
    /// Parses raw JSON data into a C# record.
    /// </summary>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="rawJson"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(ReadOnlyMemory<char> rawJson)
        => Parse("Root", rawJson, new Json2SharpOptions());
    
    /// <summary>
    /// Parses raw JSON data into a type declaration for the specified <paramref name="language"/>.
    /// </summary>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="rawJson"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(ReadOnlyMemory<char> rawJson, Language language)
        => Parse("Root", rawJson, new Json2SharpOptions() { TargetLanguage = language });
    
    /// <summary>
    /// Parses raw JSON data into a type declaration specified by <paramref name="options"/>.
    /// </summary>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">
    /// Occurs when <paramref name="rawJson"/> is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has several root values
    /// and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    public static string Parse(ReadOnlyMemory<char> rawJson, Json2SharpOptions options)
        => Parse("Root", rawJson, options);
    
    /// <summary>
    /// Parses raw JSON data into a type declaration emitted by <paramref name="emitter"/>.
    /// </summary>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="rawJson"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(ReadOnlyMemory<char> rawJson, ICodeEmitter emitter)
        => Parse("Root", rawJson, emitter);

    /// <summary>
    /// Parses raw JSON data into a C# record.
    /// </summary>
    /// <param name="objectName">The name of the record.</param>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language, or when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="rawJson"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, ReadOnlyMemory<char> rawJson)
        => Parse(objectName, rawJson, new Json2SharpOptions());
    
    /// <summary>
    /// Parses raw JSON data into a type declaration for the specified <paramref name="language"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language, or when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="rawJson"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, ReadOnlyMemory<char> rawJson, Language language)
        => Parse(objectName, rawJson, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses raw JSON data into a type declaration specified by <paramref name="options"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="objectName"/> is not a valid type name in the target language, when
    /// <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when
    /// <paramref name="rawJson"/> is not valid UTF-16.
    /// </exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">
    /// Occurs when <paramref name="rawJson"/> is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has several root values
    /// and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    public static string Parse(string objectName, ReadOnlyMemory<char> rawJson, Json2SharpOptions options)
    {
        var emitter = GetEmitter(options);
        using var jsonDocument = JsonInput.Read(rawJson, options);

        return Emit(objectName, jsonDocument, emitter);
    }

    /// <summary>
    /// Parses raw JSON data into a type declaration emitted by <paramref name="emitter"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJson"/> is not valid UTF-16.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="rawJson"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, ReadOnlyMemory<char> rawJson, ICodeEmitter emitter)
    {
        using var jsonDocument = JsonInput.Read(rawJson, _defaultOptions);
        return Emit(objectName, jsonDocument, emitter);
    }

    #endregion

    #region Parse - ReadOnlyMemory<byte>
    
    /// <summary>
    /// Parses raw JSON data into a C# record.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(ReadOnlyMemory<byte> utf8Json)
        => Parse("Root", utf8Json, new Json2SharpOptions());
    
    /// <summary>
    /// Parses raw JSON data into a type declaration for the specified <paramref name="language"/>.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(ReadOnlyMemory<byte> utf8Json, Language language)
        => Parse("Root", utf8Json, new Json2SharpOptions() { TargetLanguage = language });
    
    /// <summary>
    /// Parses raw JSON data into a type declaration specified by <paramref name="options"/>.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">
    /// Occurs when <paramref name="utf8Json"/> is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has several root values
    /// and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    public static string Parse(ReadOnlyMemory<byte> utf8Json, Json2SharpOptions options)
        => Parse("Root", utf8Json, options);
    
    /// <summary>
    /// Parses raw JSON data into a type declaration emitted by <paramref name="emitter"/>.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(ReadOnlyMemory<byte> utf8Json, ICodeEmitter emitter)
        => Parse("Root", utf8Json, emitter);

    /// <summary>
    /// Parses raw JSON data into a C# record.
    /// </summary>
    /// <param name="objectName">The name of the record.</param>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, ReadOnlyMemory<byte> utf8Json)
        => Parse(objectName, utf8Json, new Json2SharpOptions());
    
    /// <summary>
    /// Parses raw JSON data into a type declaration for the specified <paramref name="language"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, ReadOnlyMemory<byte> utf8Json, Language language)
        => Parse(objectName, utf8Json, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses raw JSON data into a type declaration specified by <paramref name="options"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="objectName"/> is not a valid type name in the target language, or when
    /// <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags.
    /// </exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">
    /// Occurs when <paramref name="utf8Json"/> is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has several root values
    /// and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    public static string Parse(string objectName, ReadOnlyMemory<byte> utf8Json, Json2SharpOptions options)
    {
        var emitter = GetEmitter(options);
        using var jsonDocument = JsonInput.Read(utf8Json, options);

        return Emit(objectName, jsonDocument, emitter);
    }

    /// <summary>
    /// Parses raw JSON data into a type declaration emitted by <paramref name="emitter"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, ReadOnlyMemory<byte> utf8Json, ICodeEmitter emitter)
    {
        using var jsonDocument = JsonInput.Read(utf8Json, _defaultOptions);
        return Emit(objectName, jsonDocument, emitter);
    }

    #endregion

    #region Parse - ReadOnlySequence<byte>
    
    /// <summary>
    /// Parses raw JSON data into a C# record.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(ReadOnlySequence<byte> utf8Json)
        => Parse("Root", utf8Json, new Json2SharpOptions());
    
    /// <summary>
    /// Parses raw JSON data into a type declaration for the specified <paramref name="language"/>.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(ReadOnlySequence<byte> utf8Json, Language language)
        => Parse("Root", utf8Json, new Json2SharpOptions() { TargetLanguage = language });
    
    /// <summary>
    /// Parses raw JSON data into a type declaration specified by <paramref name="options"/>.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">
    /// Occurs when <paramref name="utf8Json"/> is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has several root values
    /// and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    public static string Parse(ReadOnlySequence<byte> utf8Json, Json2SharpOptions options)
        => Parse("Root", utf8Json, options);
    
    /// <summary>
    /// Parses raw JSON data into a type declaration emitted by <paramref name="emitter"/>.
    /// </summary>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(ReadOnlySequence<byte> utf8Json, ICodeEmitter emitter)
        => Parse("Root", utf8Json, emitter);

    /// <summary>
    /// Parses raw JSON data into a C# record.
    /// </summary>
    /// <param name="objectName">The name of the record.</param>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, ReadOnlySequence<byte> utf8Json)
        => Parse(objectName, utf8Json, new Json2SharpOptions());
    
    /// <summary>
    /// Parses raw JSON data into a type declaration for the specified <paramref name="language"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language.</exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, ReadOnlySequence<byte> utf8Json, Language language)
        => Parse(objectName, utf8Json, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses raw JSON data into a type declaration specified by <paramref name="options"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="objectName"/> is not a valid type name in the target language, or when
    /// <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags.
    /// </exception>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">
    /// Occurs when <paramref name="utf8Json"/> is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has several root values
    /// and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    public static string Parse(string objectName, ReadOnlySequence<byte> utf8Json, Json2SharpOptions options)
    {
        var emitter = GetEmitter(options);
        using var jsonDocument = JsonInput.Read(utf8Json, options);

        return Emit(objectName, jsonDocument, emitter);
    }

    /// <summary>
    /// Parses raw JSON data into a type declaration emitted by <paramref name="emitter"/>.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8Json">The raw JSON data in UTF-8.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the root of the input is not an object, an array of objects or several objects, or when none of the objects has a property.</exception>
    /// <exception cref="JsonException">Occurs when <paramref name="utf8Json"/> is not valid JSON or has more than 64 levels.</exception>
    public static string Parse(string objectName, ReadOnlySequence<byte> utf8Json, ICodeEmitter emitter)
    {
        using var jsonDocument = JsonInput.Read(utf8Json, _defaultOptions);
        return Emit(objectName, jsonDocument, emitter);
    }

    #endregion

    #region Parse - IEnumerable<string>

    /// <summary>
    /// Parses several JSON documents into a C# record that fits all of them.
    /// </summary>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<string> rawJsonDocuments)
        => Parse("Root", rawJsonDocuments, new Json2SharpOptions());

    /// <summary>
    /// Parses several JSON documents into a type declaration for the specified <paramref name="language"/> that fits all of them.
    /// </summary>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<string> rawJsonDocuments, Language language)
        => Parse("Root", rawJsonDocuments, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses several JSON documents into a type declaration specified by <paramref name="options"/> that fits all of them.
    /// </summary>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element, when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when there is more than one document and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<string> rawJsonDocuments, Json2SharpOptions options)
        => Parse("Root", rawJsonDocuments, options);

    /// <summary>
    /// Parses several JSON documents into a type declaration emitted by <paramref name="emitter"/> that fits all of them.
    /// </summary>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<string> rawJsonDocuments, ICodeEmitter emitter)
        => Parse("Root", rawJsonDocuments, emitter);

    /// <summary>
    /// Parses several JSON documents into a C# record that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the record.</param>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element, or when <paramref name="objectName"/> is not a valid type name in the target language.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<string> rawJsonDocuments)
        => Parse(objectName, rawJsonDocuments, new Json2SharpOptions());

    /// <summary>
    /// Parses several JSON documents into a type declaration for the specified <paramref name="language"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element, or when <paramref name="objectName"/> is not a valid type name in the target language.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<string> rawJsonDocuments, Language language)
        => Parse(objectName, rawJsonDocuments, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses several JSON documents into a type declaration specified by <paramref name="options"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element, when <paramref name="objectName"/> is not a valid type name in the target language, when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when there is more than one document and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<string> rawJsonDocuments, Json2SharpOptions options)
        => ParseDocuments(objectName, GetDocuments(rawJsonDocuments, options), JsonInput.Read, options, GetEmitter(options));

    /// <summary>
    /// Parses several JSON documents into a type declaration emitted by <paramref name="emitter"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<string> rawJsonDocuments, ICodeEmitter emitter)
        => ParseDocuments(objectName, GetDocuments(rawJsonDocuments, _defaultOptions), JsonInput.Read, _defaultOptions, emitter);

    #endregion

    #region Parse - IEnumerable<Stream>

    /// <summary>
    /// Parses several JSON documents into a C# record that fits all of them.
    /// </summary>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8. They are read in order and are not disposed.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<Stream> utf8JsonDocuments)
        => Parse("Root", utf8JsonDocuments, new Json2SharpOptions());

    /// <summary>
    /// Parses several JSON documents into a type declaration for the specified <paramref name="language"/> that fits all of them.
    /// </summary>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8. They are read in order and are not disposed.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<Stream> utf8JsonDocuments, Language language)
        => Parse("Root", utf8JsonDocuments, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses several JSON documents into a type declaration specified by <paramref name="options"/> that fits all of them.
    /// </summary>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8. They are read in order and are not disposed.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element, when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when there is more than one document and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<Stream> utf8JsonDocuments, Json2SharpOptions options)
        => Parse("Root", utf8JsonDocuments, options);

    /// <summary>
    /// Parses several JSON documents into a type declaration emitted by <paramref name="emitter"/> that fits all of them.
    /// </summary>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8. They are read in order and are not disposed.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<Stream> utf8JsonDocuments, ICodeEmitter emitter)
        => Parse("Root", utf8JsonDocuments, emitter);

    /// <summary>
    /// Parses several JSON documents into a C# record that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the record.</param>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8. They are read in order and are not disposed.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element, or when <paramref name="objectName"/> is not a valid type name in the target language.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<Stream> utf8JsonDocuments)
        => Parse(objectName, utf8JsonDocuments, new Json2SharpOptions());

    /// <summary>
    /// Parses several JSON documents into a type declaration for the specified <paramref name="language"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8. They are read in order and are not disposed.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element, or when <paramref name="objectName"/> is not a valid type name in the target language.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<Stream> utf8JsonDocuments, Language language)
        => Parse(objectName, utf8JsonDocuments, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses several JSON documents into a type declaration specified by <paramref name="options"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8. They are read in order and are not disposed.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element, when <paramref name="objectName"/> is not a valid type name in the target language, when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when there is more than one document and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<Stream> utf8JsonDocuments, Json2SharpOptions options)
        => ParseDocuments(objectName, GetDocuments(utf8JsonDocuments, options).Select(JsonInput.ReadToEnd), JsonInput.Read, options, GetEmitter(options));

    /// <summary>
    /// Parses several JSON documents into a type declaration emitted by <paramref name="emitter"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8. They are read in order and are not disposed.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<Stream> utf8JsonDocuments, ICodeEmitter emitter)
        => ParseDocuments(objectName, GetDocuments(utf8JsonDocuments, _defaultOptions).Select(JsonInput.ReadToEnd), JsonInput.Read, _defaultOptions, emitter);

    #endregion

    #region Parse - IEnumerable<ReadOnlyMemory<char>>

    /// <summary>
    /// Parses several JSON documents into a C# record that fits all of them.
    /// </summary>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<ReadOnlyMemory<char>> rawJsonDocuments)
        => Parse("Root", rawJsonDocuments, new Json2SharpOptions());

    /// <summary>
    /// Parses several JSON documents into a type declaration for the specified <paramref name="language"/> that fits all of them.
    /// </summary>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<ReadOnlyMemory<char>> rawJsonDocuments, Language language)
        => Parse("Root", rawJsonDocuments, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses several JSON documents into a type declaration specified by <paramref name="options"/> that fits all of them.
    /// </summary>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element, when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when there is more than one document and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<ReadOnlyMemory<char>> rawJsonDocuments, Json2SharpOptions options)
        => Parse("Root", rawJsonDocuments, options);

    /// <summary>
    /// Parses several JSON documents into a type declaration emitted by <paramref name="emitter"/> that fits all of them.
    /// </summary>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<ReadOnlyMemory<char>> rawJsonDocuments, ICodeEmitter emitter)
        => Parse("Root", rawJsonDocuments, emitter);

    /// <summary>
    /// Parses several JSON documents into a C# record that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the record.</param>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element, or when <paramref name="objectName"/> is not a valid type name in the target language.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<ReadOnlyMemory<char>> rawJsonDocuments)
        => Parse(objectName, rawJsonDocuments, new Json2SharpOptions());

    /// <summary>
    /// Parses several JSON documents into a type declaration for the specified <paramref name="language"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element, or when <paramref name="objectName"/> is not a valid type name in the target language.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<ReadOnlyMemory<char>> rawJsonDocuments, Language language)
        => Parse(objectName, rawJsonDocuments, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses several JSON documents into a type declaration specified by <paramref name="options"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element, when <paramref name="objectName"/> is not a valid type name in the target language, when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when there is more than one document and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<ReadOnlyMemory<char>> rawJsonDocuments, Json2SharpOptions options)
        => ParseDocuments(objectName, GetDocuments(rawJsonDocuments, options), JsonInput.Read, options, GetEmitter(options));

    /// <summary>
    /// Parses several JSON documents into a type declaration emitted by <paramref name="emitter"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="rawJsonDocuments">The raw JSON data of each document.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="rawJsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="rawJsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<ReadOnlyMemory<char>> rawJsonDocuments, ICodeEmitter emitter)
        => ParseDocuments(objectName, GetDocuments(rawJsonDocuments, _defaultOptions), JsonInput.Read, _defaultOptions, emitter);

    #endregion

    #region Parse - IEnumerable<ReadOnlyMemory<byte>>

    /// <summary>
    /// Parses several JSON documents into a C# record that fits all of them.
    /// </summary>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<ReadOnlyMemory<byte>> utf8JsonDocuments)
        => Parse("Root", utf8JsonDocuments, new Json2SharpOptions());

    /// <summary>
    /// Parses several JSON documents into a type declaration for the specified <paramref name="language"/> that fits all of them.
    /// </summary>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<ReadOnlyMemory<byte>> utf8JsonDocuments, Language language)
        => Parse("Root", utf8JsonDocuments, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses several JSON documents into a type declaration specified by <paramref name="options"/> that fits all of them.
    /// </summary>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element, when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when there is more than one document and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<ReadOnlyMemory<byte>> utf8JsonDocuments, Json2SharpOptions options)
        => Parse("Root", utf8JsonDocuments, options);

    /// <summary>
    /// Parses several JSON documents into a type declaration emitted by <paramref name="emitter"/> that fits all of them.
    /// </summary>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<ReadOnlyMemory<byte>> utf8JsonDocuments, ICodeEmitter emitter)
        => Parse("Root", utf8JsonDocuments, emitter);

    /// <summary>
    /// Parses several JSON documents into a C# record that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the record.</param>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element, or when <paramref name="objectName"/> is not a valid type name in the target language.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<ReadOnlyMemory<byte>> utf8JsonDocuments)
        => Parse(objectName, utf8JsonDocuments, new Json2SharpOptions());

    /// <summary>
    /// Parses several JSON documents into a type declaration for the specified <paramref name="language"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element, or when <paramref name="objectName"/> is not a valid type name in the target language.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<ReadOnlyMemory<byte>> utf8JsonDocuments, Language language)
        => Parse(objectName, utf8JsonDocuments, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses several JSON documents into a type declaration specified by <paramref name="options"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element, when <paramref name="objectName"/> is not a valid type name in the target language, when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when there is more than one document and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<ReadOnlyMemory<byte>> utf8JsonDocuments, Json2SharpOptions options)
        => ParseDocuments(objectName, GetDocuments(utf8JsonDocuments, options), JsonInput.Read, options, GetEmitter(options));

    /// <summary>
    /// Parses several JSON documents into a type declaration emitted by <paramref name="emitter"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<ReadOnlyMemory<byte>> utf8JsonDocuments, ICodeEmitter emitter)
        => ParseDocuments(objectName, GetDocuments(utf8JsonDocuments, _defaultOptions), JsonInput.Read, _defaultOptions, emitter);

    #endregion

    #region Parse - IEnumerable<ReadOnlySequence<byte>>

    /// <summary>
    /// Parses several JSON documents into a C# record that fits all of them.
    /// </summary>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<ReadOnlySequence<byte>> utf8JsonDocuments)
        => Parse("Root", utf8JsonDocuments, new Json2SharpOptions());

    /// <summary>
    /// Parses several JSON documents into a type declaration for the specified <paramref name="language"/> that fits all of them.
    /// </summary>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<ReadOnlySequence<byte>> utf8JsonDocuments, Language language)
        => Parse("Root", utf8JsonDocuments, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses several JSON documents into a type declaration specified by <paramref name="options"/> that fits all of them.
    /// </summary>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element, when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when there is more than one document and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<ReadOnlySequence<byte>> utf8JsonDocuments, Json2SharpOptions options)
        => Parse("Root", utf8JsonDocuments, options);

    /// <summary>
    /// Parses several JSON documents into a type declaration emitted by <paramref name="emitter"/> that fits all of them.
    /// </summary>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(IEnumerable<ReadOnlySequence<byte>> utf8JsonDocuments, ICodeEmitter emitter)
        => Parse("Root", utf8JsonDocuments, emitter);

    /// <summary>
    /// Parses several JSON documents into a C# record that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the record.</param>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <returns>A C# record declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element, or when <paramref name="objectName"/> is not a valid type name in the target language.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<ReadOnlySequence<byte>> utf8JsonDocuments)
        => Parse(objectName, utf8JsonDocuments, new Json2SharpOptions());

    /// <summary>
    /// Parses several JSON documents into a type declaration for the specified <paramref name="language"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <param name="language">The target language.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element, or when <paramref name="objectName"/> is not a valid type name in the target language.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<ReadOnlySequence<byte>> utf8JsonDocuments, Language language)
        => Parse(objectName, utf8JsonDocuments, new Json2SharpOptions() { TargetLanguage = language });

    /// <summary>
    /// Parses several JSON documents into a type declaration specified by <paramref name="options"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, exceeds <see cref="Json2SharpOptions.MaxDepth"/>, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element, when <paramref name="objectName"/> is not a valid type name in the target language, when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags, or when there is more than one document and <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<ReadOnlySequence<byte>> utf8JsonDocuments, Json2SharpOptions options)
        => ParseDocuments(objectName, GetDocuments(utf8JsonDocuments, options), JsonInput.Read, options, GetEmitter(options));

    /// <summary>
    /// Parses several JSON documents into a type declaration emitted by <paramref name="emitter"/> that fits all of them.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="utf8JsonDocuments">The raw JSON data of each document in UTF-8.</param>
    /// <param name="emitter">
    /// An object that converts JSON data into a language type definition. To change how the data is read, use <see cref="BaseLanguageOptions.CustomEmitter"/> instead.
    /// </param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">
    /// Occurs when at least one of the documents is not valid JSON, has more than 64 levels, or has a root that is not an object, an array of objects or several objects.
    /// It has one exception for each invalid document.
    /// </exception>
    /// <exception cref="ArgumentException">Occurs when <paramref name="utf8JsonDocuments"/> is empty or has a null element.</exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="utf8JsonDocuments"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Occurs when all documents are valid, but none of their objects has a property.</exception>
    public static string Parse(string objectName, IEnumerable<ReadOnlySequence<byte>> utf8JsonDocuments, ICodeEmitter emitter)
        => ParseDocuments(objectName, GetDocuments(utf8JsonDocuments, _defaultOptions), JsonInput.Read, _defaultOptions, emitter);

    #endregion

    /// <summary>
    /// Parses a JSON object into their individual properties.
    /// </summary>
    /// <param name="jsonElement">The JSON object to be parsed.</param>
    /// <returns>The properties of the JSON object.</returns>
    public static IReadOnlyList<ParsedJsonProperty> ParseProperties(JsonElement jsonElement)
    {
        if (jsonElement.ValueKind is JsonValueKind.Object)
        {
            using var jsonEnumerator = jsonElement.EnumerateObject();

            return jsonEnumerator
                .Select(jsonProperty =>
                    new ParsedJsonProperty(
                        jsonProperty.Name,
                        jsonProperty.Value,
                        jsonProperty.Value.ToBclType(),
                        (jsonProperty.Value.ValueKind is JsonValueKind.Array or JsonValueKind.Object)
                            ? ParseProperties(jsonProperty.Value)
                            : Array.Empty<ParsedJsonProperty>()
                    )
                )
                .ToImmutableArray();
        }
        else if (jsonElement.ValueKind is JsonValueKind.Array)
        {
            using var jsonEnumerator = jsonElement.EnumerateArray();

            return jsonEnumerator
                .Select(jsonElem =>
                    new ParsedJsonProperty(
                        null,
                        jsonElem,
                        jsonElem.ToBclType(),
                        (jsonElem.ValueKind is JsonValueKind.Array or JsonValueKind.Object)
                            ? ParseProperties(jsonElem)
                            : Array.Empty<ParsedJsonProperty>()
                    )
                )
                .ToImmutableArray();
        }

        return Array.Empty<ParsedJsonProperty>();
    }

    /// <summary>
    /// Gets the JSON documents provided by the user.
    /// </summary>
    /// <typeparam name="T">The type of the raw JSON data.</typeparam>
    /// <param name="documents">The raw JSON data of each document. It is only enumerated once.</param>
    /// <param name="options">The parsing options.</param>
    /// <param name="parameterName">The name of the parameter that has the documents. It is set by the compiler.</param>
    /// <returns>The raw JSON data of each document.</returns>
    /// <exception cref="ArgumentException">
    /// Occurs when there are no documents, when one of them is <see langword="null"/>, or when there is more than one document and
    /// <see cref="Json2SharpOptions.MergeRootObjects"/> is disabled.
    /// </exception>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="documents"/> is <see langword="null"/>.</exception>
    private static T[] GetDocuments<T>(IEnumerable<T> documents, Json2SharpOptions options, [CallerArgumentExpression(nameof(documents))] string? parameterName = null)
    {
        ArgumentNullException.ThrowIfNull(documents, parameterName);

        var result = documents.ToArray();

        if (result.Length is 0)
            throw new ArgumentException(_noDocumentsErrorMessage, parameterName);

        if (result.Any(x => x is null))
            throw new ArgumentException(_nullDocumentErrorMessage, parameterName);

        return (result.Length is 1 || options.MergeRootObjects)
            ? result
            : throw new ArgumentException(_unmergedDocumentsErrorMessage, nameof(options));
    }

    /// <summary>
    /// Parses several JSON documents into a type declaration.
    /// </summary>
    /// <typeparam name="T">The type of the raw JSON data.</typeparam>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="documents">The raw JSON data of each document. Exceptions thrown by its enumeration are not handled.</param>
    /// <param name="reader">The method that reads one document.</param>
    /// <param name="options">The parsing options.</param>
    /// <param name="emitter">An object that converts JSON data into a language type definition.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="AggregateException">Occurs when at least one of the documents is not valid.</exception>
    /// <exception cref="InvalidOperationException">Occurs when none of the documents has a property.</exception>
    private static string ParseDocuments<T>(string objectName, IEnumerable<T> documents, Func<T, Json2SharpOptions, JsonDocument> reader, Json2SharpOptions options, ICodeEmitter emitter)
    {
        var jsonDocuments = new List<JsonDocument>();
        var exceptions = new List<Exception>();

        try
        {
            foreach (var (index, document) in documents.Index())
            {
                try
                {
                    var jsonDocument = reader(document, options);

                    jsonDocuments.Add(jsonDocument);
                    ThrowIfInvalid(jsonDocument.RootElement);
                }
                catch (Exception ex) when (ex is JsonException or InvalidOperationException or ArgumentException)
                {
                    // Text that is not valid UTF-16 results in an "ArgumentException".
                    exceptions.Add(CreateDocumentException(index, ex));
                }
            }

            return (exceptions.Count is 0)
                ? Emit(objectName, [.. jsonDocuments.Select(x => x.RootElement)], emitter)
                : throw new AggregateException(_invalidDocumentsErrorMessage, exceptions);
        }
        finally
        {
            // The emitters use the elements of all documents, so none of them can be disposed earlier.
            foreach (var jsonDocument in jsonDocuments)
                jsonDocument.Dispose();
        }
    }

    /// <summary>
    /// Creates an exception that identifies an invalid document.
    /// </summary>
    /// <param name="index">The zero-based index of the document.</param>
    /// <param name="exception">The reason why the document is not valid.</param>
    /// <returns>An exception of the same kind, with the index in its message and in its data.</returns>
    private static Exception CreateDocumentException(int index, Exception exception)
    {
        var message = $"The document at index {index} is not valid. {exception.Message}";
        Exception result = exception switch
        {
            JsonException ex => new JsonException(message, ex.Path, ex.LineNumber, ex.BytePositionInLine, ex),
            ArgumentException => new ArgumentException(message, exception),
            _ => new InvalidOperationException(message, exception)
        };

        result.Data[DocumentIndexKey] = index;

        return result;
    }

    /// <summary>
    /// Converts a JSON document into a type declaration.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="jsonDocument">The JSON document.</param>
    /// <param name="emitter">An object that converts JSON data into a language type definition.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the document has no objects to create a type from or when none of them has a property.</exception>
    private static string Emit(string objectName, JsonDocument jsonDocument, ICodeEmitter emitter)
    {
        ThrowIfInvalid(jsonDocument.RootElement);
        return Emit(objectName, [jsonDocument.RootElement], emitter);
    }

    /// <summary>
    /// Converts the roots of JSON documents into a type declaration. Roots without properties are skipped.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="roots">The root of each document. All of them must be valid.</param>
    /// <param name="emitter">An object that converts JSON data into a language type definition.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when none of the roots has a property.</exception>
    private static string Emit(string objectName, IReadOnlyList<JsonElement> roots, ICodeEmitter emitter)
    {
        var samples = roots
            .Where(x => !IsEmpty(x))
            .SelectMany(GetObjects)
            .ToArray();

        if (samples.Length is 0)
            throw new InvalidOperationException(_emptyErrorMessage);

        return (emitter is IMultiSampleCodeEmitter multiSampleEmitter && (roots.Count > 1 || roots[0].ValueKind is JsonValueKind.Array))
            ? multiSampleEmitter.Parse(objectName, samples)
            : emitter.Parse(objectName, samples[0]);
    }

    /// <summary>
    /// Checks if the root of a JSON document can be converted to a type.
    /// </summary>
    /// <param name="root">The root of the document.</param>
    /// <exception cref="InvalidOperationException">Occurs when the root is not an object or an array that only has objects.</exception>
    private static void ThrowIfInvalid(JsonElement root)
    {
        var isValid = root.ValueKind is JsonValueKind.Object
            || (root.ValueKind is JsonValueKind.Array && root.GetArrayLength() is not 0 && root.EnumerateArray().All(x => x.ValueKind is JsonValueKind.Object));

        if (!isValid)
            throw new InvalidOperationException(_parsingErrorMessage);
    }

    /// <summary>
    /// Gets the objects in a valid root.
    /// </summary>
    /// <param name="root">The JSON object or the array of JSON objects.</param>
    /// <returns>The objects, in order.</returns>
    private static IEnumerable<JsonElement> GetObjects(JsonElement root)
        => (root.ValueKind is JsonValueKind.Array) ? root.EnumerateArray() : [root];

    /// <summary>
    /// Checks if a valid root has no properties.
    /// </summary>
    /// <param name="root">The JSON object or the array of JSON objects.</param>
    /// <returns><see langword="true"/> if none of the objects has a property, <see langword="false"/> otherwise.</returns>
    private static bool IsEmpty(JsonElement root)
    {
        return (root.ValueKind is JsonValueKind.Array)
            ? root.EnumerateArray().All(x => x.GetPropertyCount() is 0)
            : root.GetPropertyCount() is 0;
    }

    /// <summary>
    /// Gets the rules used to generate code with the specified <paramref name="options"/>.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    /// <returns>The rules of the target language.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags.</exception>
    /// <exception cref="UnreachableException">Occurs when the target language is not implemented.</exception>
    /// <remarks>They are always the ones of the built-in emitter, even if it is replaced by a custom one.</remarks>
    internal static LanguageRules GetLanguageRules(Json2SharpOptions options)
        => GetBuiltInEmitter(options).Rules;

    /// <summary>
    /// Gets the emitter for the given parsing <paramref name="options"/>, which can be a custom one.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    /// <returns>The emitter specified by the <paramref name="options"/>.</returns>
    /// <exception cref="ArgumentException">
    /// Occurs when <paramref name="options"/> has no custom emitter and requests read-only JSDoc type definitions with <c>@property</c> tags.
    /// </exception>
    /// <exception cref="UnreachableException">Occurs when the target language is not implemented.</exception>
    private static ICodeEmitter GetEmitter(Json2SharpOptions options)
        => GetLanguageOptions(options).CustomEmitter ?? GetBuiltInEmitter(options);

    /// <summary>
    /// Gets the options of the target language.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    /// <returns>The options of the language.</returns>
    /// <exception cref="UnreachableException">Occurs when the target language is not implemented.</exception>
    private static BaseLanguageOptions GetLanguageOptions(Json2SharpOptions options)
    {
        return options.TargetLanguage switch
        {
            Language.CSharp => options.CSharpOptions,
            Language.Python => options.PythonOptions,
            Language.Java => options.JavaOptions,
            Language.Kotlin => options.KotlinOptions,
            Language.Rust => options.RustOptions,
            Language.TypeScript => options.TypeScriptOptions,
            Language.Go => options.GoOptions,
            Language.Dart => options.DartOptions,
            Language.JavaScript => options.JavaScriptOptions,
            _ => throw new UnreachableException($"Options for language {options.TargetLanguage} were not implemented.")
        };
    }

    /// <summary>
    /// Gets the appropriate built-in emitter for the given parsing <paramref name="options"/>.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    /// <returns>The emitter specified by the <paramref name="options"/>.</returns>
    /// <exception cref="ArgumentException">Occurs when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags.</exception>
    /// <exception cref="UnreachableException">Occurs when a language lacks an emitter implementation.</exception>
    private static MultiSampleCodeEmitter GetBuiltInEmitter(Json2SharpOptions options)
    {
        return options.TargetLanguage switch
        {
            Language.CSharp => options.CSharpOptions switch
            {
                { TargetType: CSharpObjectType.Record, SetterType: CSharpSetterType.Init } => new CSharpRecordEmitter(options.CSharpOptions),
                _ => new CSharpClassEmitter(options.CSharpOptions)
            },
            Language.Python => options.PythonOptions switch
            {
                { TargetType: PythonObjectType.Pydantic } => new PythonPydanticEmitter(options.PythonOptions),
                { TargetType: PythonObjectType.DataClass, AddTypeHints: true } => new PythonDataClassEmitter(options.PythonOptions),
                _ => new PythonClassEmitter(options.PythonOptions)
            },
            Language.Java => options.JavaOptions.UseRecord switch
            {
                true => new JavaRecordEmitter(options.JavaOptions),
                false => new JavaClassEmitter(options.JavaOptions)
            },
            Language.Kotlin => new KotlinDataClassEmitter(options.KotlinOptions),
            Language.Rust => new RustStructEmitter(options.RustOptions),
            Language.TypeScript => options.TypeScriptOptions.TargetType switch
            {
                TypeScriptObjectType.Zod => new TypeScriptZodEmitter(options.TypeScriptOptions),
                _ => new TypeScriptTypeEmitter(options.TypeScriptOptions)
            },
            Language.Go => new GoStructEmitter(options.GoOptions),
            Language.Dart => options.DartOptions.SerializationLibrary switch
            {
                DartSerializationLibrary.JsonSerializable => new DartJsonSerializableEmitter(options.DartOptions),
                DartSerializationLibrary.DartConvert => new DartConvertEmitter(options.DartOptions),
                DartSerializationLibrary.Freezed => new DartFreezedEmitter(options.DartOptions),
                DartSerializationLibrary.DartMappable => new DartMappableEmitter(options.DartOptions),
                DartSerializationLibrary.None => new DartPlainEmitter(options.DartOptions),
                _ => throw new UnreachableException($"Dart serialization library of type \"{options.DartOptions.SerializationLibrary}\" was not implemented.")
            },
            Language.JavaScript => options.JavaScriptOptions switch
            {
                { TargetType: JavaScriptObjectType.Zod } => new JavaScriptZodEmitter(options.JavaScriptOptions),
                // The "@readonly" tag has no effect on "@property".
                { JsDocLayout: JsDocLayout.Property, IsReadOnly: true } => throw new ArgumentException(_readOnlyTagsErrorMessage, nameof(options)),
                _ => new JavaScriptJsDocEmitter(options.JavaScriptOptions)
            },
            _ => throw new UnreachableException($"Emitter for language {options.TargetLanguage} was not implemented."),
        };
    }
}