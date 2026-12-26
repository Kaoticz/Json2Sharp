using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions.Abstractions;

namespace Json2SharpLib.Models.LanguageOptions;

/// <summary>
/// The parsing options for Go types.
/// </summary>
/// <remarks>
/// Unlike the other languages, the default indentation is one <see cref="IndentationCharacterType.Tab"/>, as in the code formatted by gofmt.
/// The amount and the character are independent, so both should be set to use spaces.
/// </remarks>
public sealed record Json2SharpGoOptions : BaseLanguageOptions
{
    /// <summary>
    /// Initializes the parsing options for Go types.
    /// </summary>
    public Json2SharpGoOptions()
    {
        IndentationPaddingCharacter = IndentationCharacterType.Tab;
        IndentationCharacterAmount = 1;
    }
}
