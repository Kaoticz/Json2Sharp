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
using System.Text.Json;

namespace Json2SharpLib;

/// <summary>
/// Contains methods to parse raw JSON data into a type declaration.
/// </summary>
/// <remarks>
/// The root of the JSON data can be an object, an array of objects, or several objects, such as in JSON Lines. In the last two cases,
/// the type declaration fits all of the objects. Use <see cref="Json2SharpOptions"/> to change which data is accepted.
/// </remarks>
public static class Json2Sharp
{
    private const string _parsingErrorMessage = "The root of the input must be a JSON object, an array of objects, or several objects. Otherwise, there is nothing to create a type from.";
    private const string _emptyErrorMessage = "Input has no properties, so there is nothing to infer a type from.";
    private const string _readOnlyTagsErrorMessage = "JSDoc \"@property\" tags cannot be read-only. Use the inline layout or disable read-only members.";
    private static readonly Json2SharpOptions _defaultOptions = new();

    #region Parse - string

    /// <summary>
    /// Parses raw JSON data into a C# record.
    /// </summary>
    /// <param name="rawJson">The raw JSON data.</param>
    /// <returns>A C# record declaration.</returns>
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
    /// <exception cref="ArgumentException">Occurs when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags.</exception>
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
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language.</exception>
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
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language.</exception>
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
    /// Occurs when <paramref name="objectName"/> is not a valid type name in the target language, or when
    /// <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags.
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
    /// <exception cref="ArgumentException">Occurs when <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags.</exception>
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
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language.</exception>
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
    /// <exception cref="ArgumentException">Occurs when <paramref name="objectName"/> is not a valid type name in the target language.</exception>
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
    /// Occurs when <paramref name="objectName"/> is not a valid type name in the target language, or when
    /// <paramref name="options"/> requests read-only JSDoc type definitions with <c>@property</c> tags.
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
    /// Converts a JSON document into a type declaration.
    /// </summary>
    /// <param name="objectName">The name of the type.</param>
    /// <param name="jsonDocument">The JSON document.</param>
    /// <param name="emitter">An object that converts JSON data into a language type definition.</param>
    /// <returns>A type declaration.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the document doesn't contain a valid Json type.</exception>
    private static string Emit(string objectName, JsonDocument jsonDocument, ICodeEmitter emitter)
    {
        if (!IsJsonValid(jsonDocument, out var jsonElement))
            throw new InvalidOperationException(_parsingErrorMessage);

        if (IsEmpty(jsonDocument.RootElement))
            throw new InvalidOperationException(_emptyErrorMessage);

        return (emitter is IMultiSampleCodeEmitter multiSampleEmitter && jsonDocument.RootElement.ValueKind is JsonValueKind.Array)
            ? multiSampleEmitter.Parse(objectName, jsonDocument.RootElement.EnumerateArray())
            : emitter.Parse(objectName, jsonElement);
    }

    /// <summary>
    /// Checks if a given Json object is valid for parsing.
    /// </summary>
    /// <param name="jsonDocument">The Json document that contains the Json object to be parsed.</param>
    /// <param name="toParse">The Json element to be parsed.</param>
    /// <returns><see langword="true"/> if the Json object can be parsed, <see langword="false"/> otherwise.</returns>
    private static bool IsJsonValid(JsonDocument jsonDocument, out JsonElement toParse)
    {
        if (jsonDocument.RootElement.ValueKind is JsonValueKind.Object)
        {
            toParse = jsonDocument.RootElement;
            return true;
        }

        if (jsonDocument.RootElement.ValueKind is not JsonValueKind.Array)
        {
            toParse = default;  // This will be an "Undefined" Json object.
            return false;
        }

        using var arrayElements = jsonDocument.RootElement.EnumerateArray();
        toParse = arrayElements.FirstOrDefault();

        // An empty array results in an "Undefined" Json object.
        return toParse.ValueKind is JsonValueKind.Object && arrayElements.All(x => x.ValueKind is JsonValueKind.Object);
    }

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
            Language.CSharp when options.CSharpOptions is { TargetType: CSharpObjectType.Record, SetterType: CSharpSetterType.Init }
                => new CSharpRecordEmitter(options.CSharpOptions),
            Language.CSharp => new CSharpClassEmitter(options.CSharpOptions),
            Language.Python when options.PythonOptions is { TargetType: PythonObjectType.Pydantic }
                => new PythonPydanticEmitter(options.PythonOptions),
            Language.Python when options.PythonOptions is { TargetType: PythonObjectType.DataClass, AddTypeHints: true }
                => new PythonDataClassEmitter(options.PythonOptions),
            Language.Python => new PythonClassEmitter(options.PythonOptions),
            Language.Java when options.JavaOptions is { UseRecord: true }
                => new JavaRecordEmitter(options.JavaOptions),
            Language.Java => new JavaClassEmitter(options.JavaOptions),
            Language.Kotlin => new KotlinDataClassEmitter(options.KotlinOptions),
            Language.Rust => new RustStructEmitter(options.RustOptions),
            Language.TypeScript when options.TypeScriptOptions is { TargetType: TypeScriptObjectType.Zod }
                => new TypeScriptZodEmitter(options.TypeScriptOptions),
            Language.TypeScript => new TypeScriptTypeEmitter(options.TypeScriptOptions),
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
            Language.JavaScript when options.JavaScriptOptions is { TargetType: JavaScriptObjectType.Zod }
                => new JavaScriptZodEmitter(options.JavaScriptOptions),
            // The "@readonly" tag has no effect on "@property".
            Language.JavaScript when options.JavaScriptOptions is { JsDocLayout: JsDocLayout.Property, IsReadOnly: true }
                => throw new ArgumentException(_readOnlyTagsErrorMessage, nameof(options)),
            Language.JavaScript => new JavaScriptJsDocEmitter(options.JavaScriptOptions),
            _ => throw new UnreachableException($"Emitter for language {options.TargetLanguage} was not implemented."),
        };
    }
}