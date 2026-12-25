using Json2SharpLib.Enums;
using System.Diagnostics;

namespace Json2SharpLib.Extensions;

/// <summary>
/// Defines extension methods for <see cref="RustVisibility"/>.
/// </summary>
internal static class RustVisibilityExt
{
    /// <summary>
    /// Gets the code that should precede the <c>struct</c> keyword for this visibility.
    /// </summary>
    /// <param name="visibility">This visibility.</param>
    /// <returns>The visibility as valid Rust code, including the trailing space if it is not empty.</returns>
    /// <exception cref="UnreachableException">Occurs when a visibility is not implemented.</exception>
    public static string ToCodePrefix(this RustVisibility visibility)
    {
        return visibility switch
        {
            RustVisibility.Public => "pub ",
            RustVisibility.Crate => "pub(crate) ",
            RustVisibility.Private => string.Empty,
            _ => throw new UnreachableException($"Visibility {visibility} is not implemented."),
        };
    }
}
