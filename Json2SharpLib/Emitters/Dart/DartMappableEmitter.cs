using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Models.LanguageOptions;
using System.Buffers;

namespace Json2SharpLib.Emitters.Dart;

/// <summary>
/// Parses JSON data into Dart classes that use the <c>dart_mappable</c> package.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class DartMappableEmitter(Json2SharpDartOptions options) : DartClassEmitter(options)
{
    /// <summary>
    /// The characters that keys cannot have. The library writes them to a raw string, where nothing can be escaped.
    /// </summary>
    private static readonly SearchValues<char> _invalidKeyCharacters = SearchValues.Create("'\r\n");

    /// <inheritdoc />
    protected override string LibraryImport
        => "package:dart_mappable/dart_mappable.dart";

    /// <inheritdoc />
    protected override IReadOnlyList<string> PartExtensions { get; } = [".mapper.dart"];

    /// <summary>
    /// Checks if the library can map the specified JSON key.
    /// </summary>
    /// <param name="jsonName">The JSON key.</param>
    /// <returns><see langword="true"/> if a field can have the key, <see langword="false"/> if the generated code would not be valid.</returns>
    public static bool IsMappableKey(string jsonName)
        => !jsonName.AsSpan().ContainsAny(_invalidKeyCharacters);

    /// <inheritdoc />
    protected override string GetClassAnnotation(InferredObject type)
        => "@MappableClass()";

    /// <inheritdoc />
    protected override string GetClassMixin(InferredObject type)
        => $" with {type.Name}Mappable";

    /// <inheritdoc />
    protected override string GetFieldAnnotation(InferredMember member)
        => $"@MappableField(key: '{Rules.EscapeString(member.JsonName)}')";

    /// <inheritdoc />
    protected override string? GetOmissionReason(InferredMember member)
        => (IsMappableKey(member.JsonName)) ? null : $"The key \"{Rules.EscapeString(member.JsonName)}\" cannot be mapped by dart_mappable.";
}
