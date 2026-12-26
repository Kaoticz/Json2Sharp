using Json2SharpLib.Extensions;
using Kotz.Extensions;
using System.Reflection;

namespace Json2SharpTests;

/// <summary>
/// Represents a JSON input that is shared by the tests of all languages.
/// </summary>
/// <param name="Name">The name of the test case.</param>
/// <param name="Input">The JSON data.</param>
/// <param name="ObjectName">The name of the root object.</param>
/// <param name="TypeNameHandler">Converts a JSON key into the name of a generated type.</param>
/// <param name="IsFileName">Whether <paramref name="ObjectName"/> is the name of a file, which has to be converted to the name of a type.</param>
internal sealed record TestCase(string Name, string Input, string ObjectName, Func<string, string> TypeNameHandler, bool IsFileName = false)
{
    /// <summary>
    /// The name of the file that contains the JSON data of a test case.
    /// </summary>
    public const string InputFileName = "Input.json";

    /// <summary>
    /// The name of the test case that uses a custom type name handler.
    /// </summary>
    private const string _customHandlerCase = "CustomHandleTypes";

    /// <summary>
    /// The folder that contains the test cases. It is the one in the source code, not a copy in the build output.
    /// </summary>
    public static string RootFolder { get; } = typeof(TestCase).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .First(x => x.Key is "TestDataFolder")
        .Value!;

    /// <summary>
    /// The folder that contains the files of this test case.
    /// </summary>
    public string Folder
        => Path.Combine(RootFolder, Name);

    /// <summary>
    /// Reads all test cases.
    /// </summary>
    /// <returns>The test cases, sorted by name.</returns>
    public static IReadOnlyList<TestCase> ReadAll()
        => [.. Directory.EnumerateDirectories(RootFolder).Order(StringComparer.Ordinal).Select(x => Read(Path.GetFileName(x)))];

    /// <summary>
    /// Reads a test case.
    /// </summary>
    /// <param name="name">The name of the test case.</param>
    /// <returns>The test case.</returns>
    public static TestCase Read(string name)
    {
        var input = File.ReadAllText(Path.Combine(RootFolder, name, InputFileName));

        return (name is _customHandlerCase)
            ? new(name, input, name.ToSnakeCase(), static x => x.ToSnakeCase())
            : FromJson(name, input);
    }

    /// <summary>
    /// Creates a test case that is not stored in a file.
    /// </summary>
    /// <param name="name">The name of the test case.</param>
    /// <param name="input">The JSON data.</param>
    /// <returns>The test case.</returns>
    public static TestCase FromJson(string name, string input)
        => new(name, input, "Root", static x => x.ToPascalCase());
}
