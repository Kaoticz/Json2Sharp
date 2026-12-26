using Json2SharpLib.Emitters.Go;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions.Abstractions;

namespace Json2SharpLib.Models.LanguageOptions;

/// <summary>
/// The parsing options for Go types.
/// </summary>
/// <remarks>
/// Unlike the other languages, the default indentation is one <see cref="IndentationCharacterType.Tab"/>, as in the code formatted by gofmt.
/// The amount and the character are independent, so both should be set to use spaces. <br />
/// Detected GUIDs use the <c>uuid</c> package of the standard library, which needs Go 1.27 or later. Disable
/// <see cref="BaseLanguageOptions.DetectGuids"/> to support older versions.
/// </remarks>
public sealed record Json2SharpGoOptions : BaseLanguageOptions
{
    /// <summary>
    /// The package name to use when none is specified.
    /// </summary>
    internal const string DefaultPackageName = "main";

    private readonly string _packageName = DefaultPackageName;

    /// <summary>
    /// The tags of the fields. <br />
    /// Default is <see cref="GoStructTag.Json"/>, which works with both <c>encoding/json</c> and <c>encoding/json/v2</c>.
    /// </summary>
    public GoStructTag StructTag { get; init; } = GoStructTag.Json;

    /// <summary>
    /// The visibility of the generated structs. Fields are always exported. <br />
    /// Default is <see cref="GoVisibility.Exported"/>.
    /// </summary>
    /// <remarks>
    /// With <see cref="GoVisibility.Unexported"/>, the name of the root and the default names of nested types start in lowercase. <br />
    /// Names returned by a custom <see cref="BaseLanguageOptions.TypeNameHandler"/> define their own visibility, so they are not changed.
    /// </remarks>
    public GoVisibility Visibility { get; init; } = GoVisibility.Exported;

    /// <summary>
    /// The name of the package the generated structs belong to. <br />
    /// Default is "main".
    /// </summary>
    /// <exception cref="ArgumentException">Occurs when the name is not an identifier, is a keyword or is the blank identifier.</exception>
    public string PackageName
    {
        get => _packageName;
        init => _packageName = (GoNaming.IsPackageName(value))
            ? value
            : throw new ArgumentException(GoNaming.GetInvalidPackageNameMessage(value), nameof(PackageName));
    }

    /// <summary>
    /// Initializes the parsing options for Go types.
    /// </summary>
    public Json2SharpGoOptions()
    {
        IndentationPaddingCharacter = IndentationCharacterType.Tab;
        IndentationCharacterAmount = 1;
    }
}
