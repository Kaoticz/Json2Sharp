using System.Security.Cryptography;

namespace Json2SharpTests.CompilerTests.Infrastructure;

/// <summary>
/// Downloads the libraries needed by the generated code and keeps them in a folder outside of the repository. <br />
/// The folder can be used by several processes at once.
/// </summary>
/// <param name="folder">The folder to store the libraries in.</param>
/// <param name="httpClient">The client used to download the libraries.</param>
internal sealed class LibraryCache(string folder, HttpClient httpClient)
{
    private const string _folderVariable = "JSON2SHARP_TEST_CACHE";
    private const int _downloadAttempts = 3;

    private readonly HttpClient _httpClient = httpClient;

    /// <summary>
    /// The cache shared by all tests.
    /// </summary>
    public static LibraryCache Shared { get; } = new(GetDefaultFolder(), new() { Timeout = TimeSpan.FromMinutes(2) });

    /// <summary>
    /// The folder the libraries are stored in.
    /// </summary>
    public string Folder { get; } = folder;

    /// <summary>
    /// Gets the paths of the specified libraries. The ones that are not in the cache are downloaded.
    /// </summary>
    /// <param name="libraries">The libraries.</param>
    /// <param name="cancellationToken">The token that stops the operation.</param>
    /// <returns>The paths of the libraries, in the same order.</returns>
    /// <exception cref="CompilerUnavailableException">Occurs when a library cannot be downloaded.</exception>
    /// <exception cref="InvalidDataException">Occurs when the checksum of a library is not the expected one.</exception>
    public async Task<IReadOnlyList<string>> GetLibrariesAsync(IEnumerable<MavenLibrary> libraries, CancellationToken cancellationToken)
    {
        using var _ = await LockAsync("maven", cancellationToken);
        return await Task.WhenAll(libraries.Select(x => GetLibraryAsync(x, cancellationToken)));
    }

    /// <summary>
    /// Prevents other tests and processes from using a part of the cache.
    /// </summary>
    /// <param name="name">The name of the part of the cache.</param>
    /// <param name="cancellationToken">The token that stops the wait.</param>
    /// <returns>The object that releases the lock when disposed.</returns>
    public async Task<IDisposable> LockAsync(string name, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(Folder);

        while (true)
        {
            try
            {
                // The system releases the file if the process is terminated.
                return new FileStream(Path.Combine(Folder, $"{name}.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                await Task.Delay(100, cancellationToken);
            }
        }
    }

    /// <summary>
    /// Gets the path of a library. It is downloaded if it is not in the cache.
    /// </summary>
    /// <param name="library">The library.</param>
    /// <param name="cancellationToken">The token that stops the operation.</param>
    /// <returns>The path of the library.</returns>
    private async Task<string> GetLibraryAsync(MavenLibrary library, CancellationToken cancellationToken)
    {
        var path = Path.Combine(Folder, "maven", library.FileName);

        if (File.Exists(path))
        {
            VerifyChecksum(library, await File.ReadAllBytesAsync(path, cancellationToken), path);
            return path;
        }

        var contents = await DownloadAsync(library.Address, cancellationToken);
        VerifyChecksum(library, contents, library.Address.ToString());

        // The file only gets its final name when it is complete.
        var temporaryPath = path + ".tmp";

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllBytesAsync(temporaryPath, contents, cancellationToken);
        File.Move(temporaryPath, path, true);

        return path;
    }

    /// <summary>
    /// Downloads a file.
    /// </summary>
    /// <param name="address">The address of the file.</param>
    /// <param name="cancellationToken">The token that stops the download.</param>
    /// <returns>The contents of the file.</returns>
    private async Task<byte[]> DownloadAsync(Uri address, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await _httpClient.GetByteArrayAsync(address, cancellationToken);
            }
            catch (Exception exception) when (exception is HttpRequestException or IOException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
            {
                if (attempt is _downloadAttempts)
                    throw new CompilerUnavailableException($"\"{address}\" could not be downloaded: {exception.Message}");
            }
        }
    }

    /// <summary>
    /// Checks if a library has the expected contents.
    /// </summary>
    /// <param name="library">The library.</param>
    /// <param name="contents">The contents of the library.</param>
    /// <param name="source">Where the contents came from.</param>
    /// <exception cref="InvalidDataException">Occurs when the checksum is not the expected one.</exception>
    private static void VerifyChecksum(MavenLibrary library, byte[] contents, string source)
    {
        var checksum = Convert.ToHexStringLower(SHA256.HashData(contents));

        if (checksum != library.Checksum)
            throw new InvalidDataException($"The checksum of \"{source}\" is {checksum}, but {library.Checksum} was expected.");
    }

    /// <summary>
    /// Gets the folder used when the tests are not testing the cache itself.
    /// </summary>
    /// <returns>The path to the folder.</returns>
    private static string GetDefaultFolder()
    {
        return (Environment.GetEnvironmentVariable(_folderVariable) is { Length: > 0 } folder)
            ? Path.GetFullPath(folder)
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create), "Json2SharpTests");
    }
}
