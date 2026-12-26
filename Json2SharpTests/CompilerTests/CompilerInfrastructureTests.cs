using Json2SharpTests.CompilerTests.Infrastructure;
using System.Net;
using System.Security.Cryptography;
using Xunit.Sdk;

namespace Json2SharpTests.CompilerTests;

/// <summary>
/// Tests the logic behind the compiler tests, without using any compiler.
/// </summary>
public sealed class CompilerInfrastructureTests : IDisposable
{
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("json2sharp-");

    /// <inheritdoc />
    public void Dispose()
        => _folder.Delete(true);

    [Theory]
    [InlineData("1", true)]
    [InlineData("true", true)]
    [InlineData("TRUE", true)]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("0", false)]
    [InlineData("false", false)]
    internal void MissingCompilerTest(string? variableValue, bool isFailure)
    {
        Exception? result = null;

        // "Record.Exception()" does not catch the exception that skips tests.
        try
        {
            CompilerRequirement.SkipOrFail(new("\"kotlinc\" was not found in PATH."), variableValue);
        }
        catch (Exception exception)
        {
            result = exception;
        }

        Assert.NotNull(result);
        Assert.Contains("\"kotlinc\" was not found in PATH.", result.Message);
        Assert.Equal((isFailure) ? typeof(FailException) : typeof(SkipException), result.GetType());
    }

    [Fact]
    internal async Task MissingToolTestAsync()
    {
        var exception = await Assert.ThrowsAsync<CompilerUnavailableException>(() => FindToolAsync(new(1, 0)));
        Assert.Equal("\"first\" was not found in PATH. \"second\" was not found in PATH.", exception.Message);
    }

    [Theory]
    // Placeholders and tools that depend on something that is missing
    [InlineData("exit 1", "does not work: it exited with code 1")]
    [InlineData("echo unrelated", "printed \"unrelated\"")]
    // Old versions
    [InlineData("echo tool 1.9", "is version 1.9, but the generated code needs 2.0 or later")]
    [InlineData("echo tool 1", "is version 1.0, but the generated code needs 2.0 or later")]
    internal async Task UnusableToolTestAsync(string script, string expectedReason)
    {
        WriteTool("second", script);

        var exception = await Assert.ThrowsAsync<CompilerUnavailableException>(() => FindToolAsync(new(2, 0)));

        Assert.StartsWith("\"first\" was not found in PATH.", exception.Message);
        Assert.Contains(expectedReason, exception.Message);
    }

    [Fact]
    internal async Task FallbackToolTestAsync()
    {
        WriteTool("first", "exit 1");
        WriteTool("second", "echo tool 2.10.3");

        var tool = await FindToolAsync(new(2, 9));

        Assert.Equal("second", Path.GetFileNameWithoutExtension(tool.Path));
        Assert.Equal(new(2, 10), tool.Version);
    }

    [Fact]
    internal async Task TimeoutTestAsync()
    {
        WriteTool("first", (OperatingSystem.IsWindows()) ? "ping -n 60 127.0.0.1" : "sleep 60");

        await Assert.ThrowsAsync<TimeoutException>(() => ToolProcess.RunAsync(
            ToolProcess.Find("first", _folder.FullName)!, [], _folder.FullName, TimeSpan.FromMilliseconds(200), TestContext.Current.CancellationToken
        ));
    }

    [Fact]
    internal async Task LibraryIsDownloadedOnceTestAsync()
    {
        var handler = new FakeHandler(static () => new(HttpStatusCode.OK) { Content = new ByteArrayContent([1, 2, 3]) });
        var library = CreateLibrary([1, 2, 3]);
        var first = await GetLibraryAsync(handler, library);
        var second = await GetLibraryAsync(handler, library);

        Assert.Equal(first, second);
        Assert.Equal([1, 2, 3], await File.ReadAllBytesAsync(first, TestContext.Current.CancellationToken));
        Assert.Equal(["https://repo1.maven.org/maven2/com/example/library/1.0/library-1.0.jar"], handler.Addresses);
    }

    [Fact]
    internal async Task ConcurrentDownloadTestAsync()
    {
        var handler = new FakeHandler(static () => new(HttpStatusCode.OK) { Content = new ByteArrayContent([1, 2, 3]) });

        await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => GetLibraryAsync(handler, CreateLibrary([1, 2, 3]))));
        Assert.Single(handler.Addresses);
    }

    [Fact]
    internal async Task WrongChecksumTestAsync()
    {
        var handler = new FakeHandler(static () => new(HttpStatusCode.OK) { Content = new ByteArrayContent([1, 2]) });

        // This is not a reason to skip a test, and nothing can be left in the cache.
        await Assert.ThrowsAsync<InvalidDataException>(() => GetLibraryAsync(handler, CreateLibrary([1, 2, 3])));
        Assert.Empty(_folder.EnumerateFiles("*.jar*", SearchOption.AllDirectories));
    }

    [Fact]
    internal async Task CorruptedCacheTestAsync()
    {
        var handler = new FakeHandler(static () => new(HttpStatusCode.OK) { Content = new ByteArrayContent([1, 2, 3]) });
        var library = CreateLibrary([1, 2, 3]);

        await File.WriteAllBytesAsync(await GetLibraryAsync(handler, library), [1, 2], TestContext.Current.CancellationToken);
        await Assert.ThrowsAsync<InvalidDataException>(() => GetLibraryAsync(handler, library));
    }

    [Fact]
    internal async Task FailedDownloadTestAsync()
    {
        var handler = new FakeHandler(static () => throw new HttpRequestException("There is no connection."));
        var exception = await Assert.ThrowsAsync<CompilerUnavailableException>(() => GetLibraryAsync(handler, CreateLibrary([1])));

        Assert.Contains("library-1.0.jar\" could not be downloaded: There is no connection.", exception.Message);
        Assert.Equal(3, handler.Addresses.Count);
    }

    [Fact]
    internal void FailureDescriptionTest()
    {
        GeneratedCode[] outputs = [Create("generated0", "input: A; options: X"), Create("generated1", "input: B; options: Y"), Create("generated12", "input: C; options: Z")];
        var description = new CompilerResult(false, "Unrelated text\n/tmp/generated12/Root.java:1: error: first\n  details\n/tmp/generated1.kt: error: second").Describe(outputs);

        Assert.Equal(
            """
            The compiler rejected 2 of 3 outputs.

            [input: C; options: Z]
            /tmp/generated12/Root.java:1: error: first
              details

            [input: B; options: Y]
            /tmp/generated1.kt: error: second
            """.ReplaceLineEndings(),
            description
        );

        Assert.Contains("out of memory", new CompilerResult(false, "out of memory").Describe(outputs));
        Assert.Empty(new CompilerResult(true, "warning: generated1").Describe(outputs));
    }

    /// <summary>
    /// Finds a tool that can have two names, only in the folder of this test.
    /// </summary>
    private Task<Tool> FindToolAsync(Version minimumVersion)
        => Tool.FindAsync(["first", "second"], "--version", @"tool (\d+(?:\.\d+)?)", minimumVersion, TestContext.Current.CancellationToken, _folder.FullName);

    /// <summary>
    /// Creates a tool that runs the specified command.
    /// </summary>
    private void WriteTool(string name, string command)
    {
        if (OperatingSystem.IsWindows())
        {
            File.WriteAllText(Path.Combine(_folder.FullName, $"{name}.bat"), $"@{command}");
            return;
        }

        var path = Path.Combine(_folder.FullName, name);

        File.WriteAllText(path, $"#!/bin/sh\n{command}\n");
        File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }

    /// <summary>
    /// Gets the path of a library from a cache in the folder of this test.
    /// </summary>
    private async Task<string> GetLibraryAsync(HttpMessageHandler handler, MavenLibrary library)
    {
        using var client = new HttpClient(handler, false);
        return Assert.Single(await new LibraryCache(_folder.FullName, client).GetLibrariesAsync([library], TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Creates a library that should have the specified contents.
    /// </summary>
    private static MavenLibrary CreateLibrary(byte[] contents)
        => new("com.example", "library", "1.0", Convert.ToHexStringLower(SHA256.HashData(contents)));

    /// <summary>
    /// Creates responses without using the network.
    /// </summary>
    private sealed class FakeHandler(Func<HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        public List<string> Addresses { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Addresses.Add(request.RequestUri!.ToString());
            return Task.FromResult(responseFactory());
        }
    }

    /// <summary>
    /// Creates a description of generated code. The code itself is not needed.
    /// </summary>
    private static GeneratedCode Create(string id, string description)
        => new(id, description, string.Empty, TestCase.FromJson(id, "{}"), new());
}
