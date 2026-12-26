using Json2SharpLib.Common;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Globalization;
using System.Text;

namespace Json2SharpLib.Emitters.Dart;

/// <summary>
/// Defines how Dart represents inferred types and names.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class DartRules(Json2SharpDartOptions options) : AliasedLanguageRules(Language.Dart, options, false)
{
    /// <summary>
    /// The text that comes before the names of members that start with a digit. Names that start with an underscore are private.
    /// </summary>
    private const string _memberDigitPrefix = "field";

    /// <summary>
    /// The public types and functions of "dart:core", which is imported by all files.
    /// </summary>
    private static readonly FrozenSet<string> _coreNames = new[]
    {
        "ArgumentError", "AssertionError", "BigInt", "Comparable", "Comparator", "ConcurrentModificationError", "DateTime", "Deprecated",
        "Duration", "Enum", "Error", "Exception", "Expando", "Finalizer", "FormatException", "Function", "Future", "IndexError",
        "IntegerDivisionByZeroException", "Invocation", "Iterable", "Iterator", "List", "Map", "MapEntry", "Match", "Never",
        "NoSuchMethodError", "Null", "Object", "OutOfMemoryError", "Pattern", "RangeError", "Record", "RegExp", "RegExpMatch",
        "RuneIterator", "Runes", "Set", "Sink", "StackOverflowError", "StackTrace", "StateError", "Stopwatch", "Stream", "String",
        "StringBuffer", "StringSink", "Symbol", "Type", "TypeError", "UnimplementedError", "UnsupportedError", "Uri", "UriData",
        "WeakReference",
        "bool", "double", "int", "num", "deprecated", "identical", "identityHashCode", "override", "pragma", "print"
    }.ToFrozenSet();

    /// <summary>
    /// The member names that are never available: the ones that hide the types that start in lowercase, and the members of "Object".
    /// </summary>
    private static readonly FrozenSet<string> _reservedMemberNames = new[]
    {
        "bool", "double", "dynamic", "int", "num",
        "hashCode", "noSuchMethod", "runtimeType", "toString"
    }.ToFrozenSet();

    /// <summary>
    /// The names of the variables used by the code that converts classes without packages. Nested variables have a number at the end.
    /// </summary>
    private static readonly FrozenSet<string> _conversionVariables = new[] { "item", "json", "key", "value" }.ToFrozenSet();

    private readonly DartSerializationLibrary _library = options.SerializationLibrary;

    /// <summary>
    /// The names of types that would hide something used by the code of the selected library, including its variables.
    /// </summary>
    private readonly FrozenSet<string> _libraryTypeNames = GetLibraryTypeNames(options.SerializationLibrary).ToFrozenSet();

    /// <summary>
    /// The names of the members added to all classes by the selected library.
    /// </summary>
    private readonly FrozenSet<string> _libraryMemberNames = GetLibraryMemberNames(options.SerializationLibrary).ToFrozenSet();

    /// <inheritdoc />
    protected override bool HasMissingKeySyntax
        => true;

    /// <inheritdoc />
    public override bool IsReservedTypeName(string typeName)
    {
        return typeName.StartsWith('_')    // Private
            || _coreNames.Contains(typeName)
            || _libraryTypeNames.Contains(typeName)
            || (_library is DartSerializationLibrary.DartConvert && _conversionVariables.Contains(typeName.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9')))
            || GetDerivedTypeNames(typeName).Any(_libraryTypeNames.Contains)
            || Keywords.Dart.Contains(typeName)
            || Keywords.DartBuiltIn.Contains(typeName);
    }

    /// <inheritdoc />
    public override IEnumerable<string> GetDerivedTypeNames(string typeName)
    {
        return _library switch
        {
            // The last two are functions, not types.
            DartSerializationLibrary.Freezed =>
            [
                $"{typeName}Patterns", $"${typeName}CopyWith",
                $"_{typeName}", $"_${typeName}", $"_${typeName}CopyWith", $"_${typeName}CopyWithImpl", $"__${typeName}CopyWithImpl",
                $"_${typeName}FromJson", $"_${typeName}ToJson"
            ],
            DartSerializationLibrary.DartMappable =>
                [$"{typeName}Mapper", $"{typeName}Mappable", $"{typeName}CopyWith", $"{typeName}ValueCopy", $"_{typeName}CopyWithImpl"],
            _ => []
        };
    }

    /// <inheritdoc />
    public override Func<InferredMember, string, bool> GetMemberNameValidator(InferredObject parent)
    {
        // Members cannot have the name of their class and hide the types with the same name.
        var typeNames = parent.Dependencies
            .Select(x => x.Name)
            .Append(parent.Name)
            .ToHashSet(StringComparer.Ordinal);

        return (_, name) => !typeNames.Contains(name);
    }

    /// <inheritdoc />
    public override string GetDefaultTypeName(string text, string suffix = "")
    {
        var name = ToAscii(text).ToPascalCase() + suffix;
        return (name.Length is not 0 && char.IsDigit(name[0])) ? TypeNaming.BlankTypeName + name : name;
    }

    /// <inheritdoc />
    public override string EscapeString(string text)
        => EscapeString(text, "'$", static x => $@"\u{(int)x:x4}");

    /// <inheritdoc />
    protected override bool IsIdentifierStart(Rune character)
        => character.Value is '_' or '$' || (character.IsAscii && Rune.IsLetter(character));

    /// <inheritdoc />
    protected override bool IsIdentifierPart(Rune character)
        => IsIdentifierStart(character) || (character.IsAscii && Rune.IsDigit(character));

    /// <inheritdoc />
    protected override string ConvertMemberName(string jsonName)
    {
        var name = ToAscii(jsonName).ToCamelCase();

        return (Keywords.Dart.Contains(name) || _reservedMemberNames.Contains(name) || _libraryMemberNames.Contains(name)) ? name + "Value"
            : (name.Length is not 0 && char.IsDigit(name[0])) ? _memberDigitPrefix + name
            : name;
    }

    /// <inheritdoc />
    protected override string GetTypeCode(InferredType type, string innermostName)
    {
        var typeCode = (type.Element is null) ? innermostName
            : (type.IsDictionary) ? $"Map<String, {GetTypeCode(type.Element, innermostName)}>"
            : $"List<{GetTypeCode(type.Element, innermostName)}>";

        // The unknown type is already nullable.
        return (type.IsNullable && type.Scalar != UnknownType)
            ? typeCode + '?'
            : typeCode;
    }

    /// <summary>
    /// Removes accents and replaces the other characters that identifiers cannot have with spaces.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The text, which only has ASCII characters.</returns>
    private static string ToAscii(string text)
    {
        // Surrogates that are not in pairs cannot be normalized.
        var normalizedText = string.Concat(text.Select(x => (char.IsSurrogate(x)) ? ' ' : x))
            .Normalize(NormalizationForm.FormD)
            .Where(x => char.GetUnicodeCategory(x) is not UnicodeCategory.NonSpacingMark)
            .Select(x => (char.IsAscii(x)) ? x : ' ');

        return string.Concat(normalizedText).Trim();
    }

    /// <summary>
    /// Gets the type names that would break the code of a library.
    /// </summary>
    /// <param name="library">The library.</param>
    /// <returns>The names.</returns>
    private static IEnumerable<string> GetLibraryTypeNames(DartSerializationLibrary library)
    {
        return library switch
        {
            DartSerializationLibrary.JsonSerializable => ["JsonKey", "JsonSerializable", "e", "fromJson", "instance", "json", "k", "toJson"],
            DartSerializationLibrary.DartConvert => ["fromJson", "toJson"],
            DartSerializationLibrary.Freezed =>
            [
                "DeepCollectionEquality", "EqualUnmodifiableListView", "EqualUnmodifiableMapView", "JsonKey", "JsonSerializable", "TResult",
                "call", "copyWith", "e", "freezed", "fromJson", "hashCode", "instance", "json", "k", "map", "mapOrNull", "maybeMap", "maybeWhen",
                "optionalTypeArgs", "other", "self", "that", "then", "toJson", "toString", "unfreezed", "useResult", "when", "whenOrNull"
            ],
            DartSerializationLibrary.DartMappable =>
            [
                "ClassCopyWith", "ClassCopyWithBase", "ClassMapperBase", "CopyWithData", "DecodingData", "Field", "FieldCopyWithData", "ListCopyWith",
                "MapCopyWith", "MappableClass", "MappableField", "MappableFields", "MapperContainer", "ObjectCopyWith", "Then",
                "$In", "$Out", "$Out2", "$R", "$R2", "$base", "$chain", "$identity", "$mapper", "$then", "$value",
                "call", "copyWith", "data", "ensureInitialized", "fields", "fromJson", "fromMap", "hashCode", "id", "instantiate", "json", "map", "other",
                "toJson", "toMap", "toString"
            ],
            _ => []
        };
    }

    /// <summary>
    /// Gets the member names that would break the code of a library.
    /// </summary>
    /// <param name="library">The library.</param>
    /// <returns>The names.</returns>
    private static IEnumerable<string> GetLibraryMemberNames(DartSerializationLibrary library)
    {
        return library switch
        {
            DartSerializationLibrary.JsonSerializable or DartSerializationLibrary.DartConvert => ["fromJson", "toJson"],
            DartSerializationLibrary.Freezed => ["await", "call", "copyWith", "freezed", "fromJson", "identical", "override", "pragma", "toJson", "useResult"],
            DartSerializationLibrary.DartMappable => ["as", "call", "copyWith", "or", "override", "toJson", "toMap"],
            _ => []
        };
    }
}
