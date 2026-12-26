using Json2SharpLib;
using Json2SharpLib.Emitters.Abstractions;
using Json2SharpTests.CSharpTests;
using System.Reflection;

namespace Json2SharpTests.ApiTests;

/// <summary>
/// Tests emitters defined outside of the library.
/// </summary>
public sealed class CustomEmitterTests
{
    /// <summary>
    /// The code of the emitters. The test project can see the internal members of the library, so they are compiled to another assembly.
    /// </summary>
    private const string _emitters = """
        using Json2SharpLib.Emitters.Abstractions;
        using System.Collections.Generic;
        using System.Linq;
        using System.Text.Json;

        public class SingleEmitter : ICodeEmitter
        {
            public string Parse(string objectName, JsonElement jsonElement)
                => $"{objectName} single {jsonElement.GetRawText()}";
        }

        public sealed class MultiEmitter : SingleEmitter, IMultiSampleCodeEmitter
        {
            public string Parse(string objectName, IEnumerable<JsonElement> samples)
                => $"{objectName} {samples.Count()} samples {string.Join(' ', samples.Select(x => x.GetRawText()))}";
        }
        """;

    private static readonly Assembly _assembly = LoadEmitters();

    [Theory]
    [InlineData("""{"a":1}""", """Thing single {"a":1}""", """Thing single {"a":1}""")]
    [InlineData("""[{"a":1}]""", """Thing single {"a":1}""", """Thing 1 samples {"a":1}""")]
    [InlineData("""[{},{"a":1},{"b":2}]""", "Thing single {}", """Thing 3 samples {} {"a":1} {"b":2}""")]
    internal void ReceivedElementsTest(string input, string expectedSingleOutput, string expectedMultiOutput)
    {
        Assert.Equal(expectedSingleOutput, Json2Sharp.Parse("Thing", input, CreateEmitter("SingleEmitter")));
        Assert.Equal(expectedMultiOutput, Json2Sharp.Parse("Thing", input, CreateEmitter("MultiEmitter")));
    }

    [Fact]
    internal void BuiltInEmittersAreInternalTest()
    {
        Assert.Equal(
            [typeof(ICodeEmitter), typeof(IMultiSampleCodeEmitter)],
            typeof(ICodeEmitter).Assembly.GetExportedTypes().Where(x => x.IsAssignableTo(typeof(ICodeEmitter))).OrderBy(x => x.Name, StringComparer.Ordinal)
        );
    }

    private static ICodeEmitter CreateEmitter(string typeName)
        => (ICodeEmitter)Activator.CreateInstance(_assembly.GetType(typeName, true)!)!;

    private static Assembly LoadEmitters()
    {
        using var stream = new MemoryStream();
        var result = CSharpCompiler.Compile([("Emitters.cs", _emitters)]).Emit(stream);

        Assert.True(result.Success, string.Join('\n', result.Diagnostics));
        return Assembly.Load(stream.ToArray());
    }
}
