namespace Json2SharpTests.CompilerTests.Infrastructure;

/// <summary>
/// Represents a library hosted on Maven Central.
/// </summary>
/// <param name="Group">The group of the library.</param>
/// <param name="Name">The name of the library.</param>
/// <param name="Version">The version of the library.</param>
/// <param name="Checksum">The SHA-256 checksum of the file, in lowercase hexadecimal.</param>
internal sealed record MavenLibrary(string Group, string Name, string Version, string Checksum)
{
    /// <summary>
    /// The name of the file.
    /// </summary>
    public string FileName
        => $"{Name}-{Version}.jar";

    /// <summary>
    /// The address of the file.
    /// </summary>
    public Uri Address
        => new($"https://repo1.maven.org/maven2/{Group.Replace('.', '/')}/{Name}/{Version}/{FileName}");
}
