using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Enums;

namespace Json2SharpLib.Models.LanguageOptions.Abstractions;

/// <summary>
/// Defines the settings all language options should have.
/// </summary>
public abstract record BaseLanguageOptions
{
    private readonly int _indentationCharacterAmount = 4;

    /// <summary>
    /// Defines the character that should prepend member declarations. <br />
    /// Default is <see cref="IndentationCharacterType.Space"/>.
    /// </summary>
    public IndentationCharacterType IndentationPaddingCharacter { get; init; } = IndentationCharacterType.Space;

    /// <summary>
    /// Defines a handler that names the types generated for nested objects. <br />
    /// Default is a function that returns <see cref="TypeNameContext.DefaultName"/>: the name of the property in the
    /// language's default naming convention, followed by "Item" if the type is used by an array or a dictionary.
    /// </summary>
    /// <remarks>
    /// The result is used without any changes, except when it is blank, starts with a digit, is reserved by the language, or
    /// is already used by a different type. Any other result that is not an identifier causes an <see cref="InvalidOperationException"/>. <br />
    /// The handler is never called for the root type, whose name is used exactly as it was provided.
    /// </remarks>
    public Func<TypeNameContext, string> TypeNameHandler { get; init; } = static context => context.DefaultName;

    /// <summary>
    /// Defines an emitter that replaces the built-in one when this is the target language or <see langword="null"/> to use the built-in emitter. <br />
    /// Default is <see langword="null"/>.
    /// </summary>
    /// <remarks>
    /// The emitter receives the JSON data read with the settings of <see cref="Json2SharpOptions"/>. The other language options have no effect,
    /// unless the emitter was created with them. <br />
    /// Implement <see cref="IMultiSampleCodeEmitter"/> to receive all objects when the JSON data has more than one.
    /// </remarks>
    public ICodeEmitter? CustomEmitter { get; init; }

    /// <summary>
    /// Defines whether text that represents a date, with or without time and offset, should have a date type. Otherwise, it is plain text. <br />
    /// Default is <see langword="true"/>.
    /// </summary>
    public bool DetectDates { get; init; } = true;

    /// <summary>
    /// Defines whether text that represents a GUID should have a GUID type. Otherwise, it is plain text. <br />
    /// Default is <see langword="true"/>.
    /// </summary>
    public bool DetectGuids { get; init; } = true;

    /// <summary>
    /// Defines whether nested types with identical members should be generated only once, even if their names are different. <br />
    /// Default is <see langword="false"/>.
    /// </summary>
    /// <remarks>
    /// The name of the first type is used, so unrelated types can end up sharing a name. The root type is never merged. <br />
    /// Identical types that also have the same name are always generated only once.
    /// </remarks>
    public bool MergeIdenticalTypes { get; init; }

    /// <summary>
    /// Defines whether objects whose keys look like data should be dictionaries instead of types with one member per key. <br />
    /// Default is <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// Keys look like data if they are whole numbers, GUIDs, or ISO 8601 dates with or without time. This must be true for all keys in all
    /// samples of the object, and their values must be of a single kind. The root is never a dictionary.
    /// </remarks>
    public bool DetectDictionaries { get; init; } = true;

    /// <summary>
    /// Defines the JSON keys whose objects are always dictionaries, at any depth, even if <see cref="DetectDictionaries"/> is disabled. <br />
    /// Default is an empty collection.
    /// </summary>
    /// <remarks>Keys are case-sensitive. Keys that are not found or whose value is not an object are ignored.</remarks>
    public IReadOnlyCollection<string> DictionaryNames { get; init; } = [];

    /// <summary>
    /// Defines the amount of <see cref="IndentationPaddingCharacter"/> that should be prepended to member declarations.
    /// <br />
    /// Default is 4.
    /// </summary>
    public int IndentationCharacterAmount
    {
        get => _indentationCharacterAmount;
        init => _indentationCharacterAmount = (value >= 0)
            ? value
            : throw new ArgumentOutOfRangeException(nameof(IndentationCharacterAmount), value, "Character amount cannot be less than zero.");
    }
}