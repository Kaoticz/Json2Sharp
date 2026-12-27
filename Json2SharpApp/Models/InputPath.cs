namespace Json2SharpApp.Models;

/// <summary>
/// Represents a path provided through the input flag.
/// </summary>
/// <param name="File">The file. Its string representation is the path as it was typed by the user.</param>
/// <param name="IsFromList">Whether the value of the flag was split into several paths.</param>
internal sealed record InputPath(FileInfo File, bool IsFromList);
