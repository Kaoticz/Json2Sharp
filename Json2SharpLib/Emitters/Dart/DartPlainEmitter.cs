using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpLib.Emitters.Dart;

/// <summary>
/// Parses JSON data into Dart classes that cannot be serialized.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class DartPlainEmitter(Json2SharpDartOptions options) : DartClassEmitter(options);
