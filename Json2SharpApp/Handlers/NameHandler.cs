using Json2SharpApp.Extensions;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;

namespace Json2SharpApp.Handlers;

/// <summary>
/// Contains methods that define the name of the root type.
/// </summary>
internal static class NameHandler
{
    /// <summary>
    /// Gets the name of the root type. File names are converted to a valid name.
    /// </summary>
    /// <param name="name">The value of the name flag or <see langword="null"/> if it was not provided. It must be valid.</param>
    /// <param name="outputPath">The value of the output flag or <see langword="null"/> if it was not provided.</param>
    /// <param name="inputFiles">The values of the input flag or an empty collection if it was not provided. Only the name of a single file is used.</param>
    /// <param name="language">The target language.</param>
    /// <param name="rules">The rules of the target language.</param>
    /// <returns>The name of the root type.</returns>
    public static string GetRootName(string? name, string? outputPath, IReadOnlyList<FileInfo> inputFiles, Language language, LanguageRules rules)
    {
        if (name is not null)
            return name;

        var fileName = (outputPath is null)
            ? Path.GetFileNameWithoutExtension((inputFiles.Count is 1) ? inputFiles[0].Name : null)
            : RemoveLanguageExtension(Path.GetFileName(outputPath), language);

        return (fileName is null)
            ? TypeNaming.DefaultRootName
            : TypeNaming.ToRootName(fileName, rules);
    }

    /// <summary>
    /// Removes the file extension of a language. Other extensions are kept, because they are part of the name of the created file.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="language">The language.</param>
    /// <returns>The file name without the extension of the language.</returns>
    private static string RemoveLanguageExtension(string fileName, Language language)
    {
        var extension = language.GetLanguageFileExtension();

        return (fileName.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            ? fileName[..^extension.Length]
            : fileName;
    }
}
