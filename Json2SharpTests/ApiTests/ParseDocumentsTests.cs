using Json2SharpLib;
using Json2SharpLib.Models;
using Json2SharpTests.ExpectedOutputTests;
using System.Buffers;
using System.Text;
using System.Text.Json;

namespace Json2SharpTests.ApiTests;

/// <summary>
/// Tests the conversion of several JSON documents to one type.
/// </summary>
public sealed class ParseDocumentsTests
{
    private const string _emptyMessage = "Input has no properties, so there is nothing to infer a type from.";

    /// <summary>
    /// Objects with missing keys, null values, nested types and different numbers.
    /// </summary>
    private static readonly string[] _objects =
    [
        """{"id":1,"tag":{"x":1},"at":"2024-05-19T01:23:10Z"}""",
        """{"id":3000000000,"tag":{"x":null,"y":"é } { \" ,"},"list":[1,[]]}""",
        """{"id":2.5,"list":null,"1":{}}"""
    ];

    public static TheoryData<string> Targets
        => new(OutputFileTests.TargetOptions.Keys);

    [Theory]
    [MemberData(nameof(Targets))]
    internal void SameAsArrayTest(string target)
    {
        var options = OutputFileTests.TargetOptions[target](static x => x.DefaultName);
        var expectedOutput = Json2Sharp.Parse($"[{string.Join(',', _objects)}]", options);

        Assert.Equal(expectedOutput, Json2Sharp.Parse(_objects, options));
        Assert.Equal(expectedOutput, Json2Sharp.Parse([$"[{_objects[0]}]", $"{_objects[1]}\n{_objects[2]}"], options));
        Assert.Equal(expectedOutput, Json2Sharp.Parse(["{}", .. _objects, "[{}]"], options));

        // A single document has the same output as the other overloads.
        Assert.Equal(Json2Sharp.Parse(_objects[0], options), Json2Sharp.Parse([_objects[0]], options));
        Assert.Equal(expectedOutput, Json2Sharp.Parse([$"[{string.Join(',', _objects)}]"], options));
        Assert.Equal(expectedOutput, Json2Sharp.Parse([string.Join('\n', _objects)], options));
    }

    [Theory]
    [InlineData("int? A", """{"a":1,"b":1}""", """{"b":1}""")]
    [InlineData("int? A", """{"a":1}""", """{"a":null}""")]
    [InlineData("double A", """{"a":1}""", """{"a":1.5}""")]
    [InlineData("uint A", """{"a":1}""", """{"a":3000000000}""")]
    [InlineData("int? B", """{"a":{"b":1}}""", """{"a":{"c":1}}""")]
    [InlineData("int? C", """{"a":[{"b":1}]}""", """{"a":[{"b":1,"c":1}]}""")]
    [InlineData("double[] A", """{"a":[1]}""", """{"a":[1.5]}""")]
    internal void WidenedTypeTest(string expectedMember, params string[] inputs)
    {
        Assert.Contains(expectedMember, Json2Sharp.Parse(inputs));
        Assert.Contains(expectedMember, Json2Sharp.Parse(inputs.Reverse()));
    }

    [Fact]
    internal void PropertyOrderTest()
    {
        string[] inputs = ["""{"a":1,"b":1}""", """{"c":1,"b":1}"""];

        Assert.Equal(Json2Sharp.Parse($"[{inputs[0]},{inputs[1]}]"), Json2Sharp.Parse(inputs));
        Assert.Equal(Json2Sharp.Parse($"[{inputs[1]},{inputs[0]}]"), Json2Sharp.Parse(inputs.Reverse()));
        Assert.NotEqual(Json2Sharp.Parse(inputs), Json2Sharp.Parse(inputs.Reverse()));
    }

    [Theory]
    [InlineData("{}", false)]
    [InlineData("[{}]", false)]
    [InlineData("[{},{}]", false)]
    [InlineData("{}\n{}", false)]
    [InlineData("""{"a":2}""", false)]
    [InlineData("""[{"a":2}]""", false)]
    [InlineData("""{"b":2}""", true)]
    [InlineData("""[{},{"a":1}]""", true)]
    [InlineData("""[{"a":1},{}]""", true)]
    [InlineData("""{"a":1}{}""", true)]
    internal void ValidDocumentTest(string input, bool isOptional)
    {
        var expectedMember = (isOptional) ? "int? A" : "int A";

        Assert.Contains(expectedMember, Json2Sharp.Parse([input, """{"a":1}"""]));
        Assert.Contains(expectedMember, Json2Sharp.Parse(["""{"a":1}""", input]));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("")]
    [InlineData(" \n")]
    [InlineData("{bad")]
    [InlineData("1")]
    [InlineData("null")]
    [InlineData("[1]")]
    [InlineData("""[{"a":1},1]""")]
    [InlineData("""{"a":1} 1""")]
    internal void InvalidDocumentTest(string input)
    {
        var expectedException = Assert.ThrowsAny<Exception>(() => { _ = Json2Sharp.Parse(input); });

        AssertInvalid(0, [input]);
        AssertInvalid(0, [input, """{"a":1}"""]);
        AssertInvalid(1, ["""{"a":1}""", input]);
        AssertInvalid(1, ["{}", input]);

        void AssertInvalid(int expectedIndex, string[] inputs)
        {
            var aggregate = Assert.Throws<AggregateException>(() => { _ = Json2Sharp.Parse(inputs); });
            var exception = Assert.Single(aggregate.InnerExceptions);

            Assert.Equal(expectedIndex, exception.Data["DocumentIndex"]);
            Assert.Equal($"The document at index {expectedIndex} is not valid. {expectedException.Message}", exception.Message);
            Assert.Equal(expectedException.GetType(), exception.InnerException!.GetType());
            Assert.IsAssignableFrom(exception.GetType(), expectedException);
        }
    }

    [Fact]
    internal void InvalidTextTest()
    {
        // Attributes cannot have text that is not valid UTF-16.
        var input = $"{{\"a\":\"{'\ud800'}\"}}";
        var expectedException = Assert.Throws<ArgumentException>(() => { _ = Json2Sharp.Parse(input); });
        var aggregate = Assert.Throws<AggregateException>(() => { _ = Json2Sharp.Parse(["{}", input, "{bad"]); });

        Assert.Equal(2, aggregate.InnerExceptions.Count);
        Assert.IsType<ArgumentException>(aggregate.InnerExceptions[0]);
        Assert.Equal($"The document at index 1 is not valid. {expectedException.Message}", aggregate.InnerExceptions[0].Message);
        Assert.Equal(1, aggregate.InnerExceptions[0].Data["DocumentIndex"]);
    }

    [Fact]
    internal void ErrorPositionTest()
    {
        var expected = Assert.ThrowsAny<JsonException>(() => { _ = Json2Sharp.Parse("{\n  bad"); });
        var aggregate = Assert.Throws<AggregateException>(() => { _ = Json2Sharp.Parse(["{}", "{\n  bad"]); });
        var actual = Assert.IsType<JsonException>(Assert.Single(aggregate.InnerExceptions));

        Assert.Equal(1, actual.LineNumber);
        Assert.Equal((expected.Path, expected.LineNumber, expected.BytePositionInLine), (actual.Path, actual.LineNumber, actual.BytePositionInLine));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{}", "{}")]
    [InlineData("[{}]", "{}{}", "[{},{}]")]
    internal void OnlySkippedDocumentsTest(params string[] inputs)
        => Assert.Equal(_emptyMessage, Assert.Throws<InvalidOperationException>(() => { _ = Json2Sharp.Parse(inputs); }).Message);

    [Theory]
    [InlineData(1)]
    [InlineData(64)]
    [InlineData(512)]
    internal void MaxDepthTest(int maxDepth)
    {
        var options = new Json2SharpOptions() { MaxDepth = maxDepth };
        var deepest = CreateInput(maxDepth);

        Assert.NotEmpty(Json2Sharp.Parse(["""{"a":1}""", deepest, deepest + deepest], options));

        var exception = Assert.Throws<AggregateException>(() => { _ = Json2Sharp.Parse([deepest, CreateInput(maxDepth + 1), deepest], options); });
        Assert.Equal(1, Assert.Single(exception.InnerExceptions).Data["DocumentIndex"]);
        Assert.Contains($"maximum configured depth of {maxDepth} ", exception.InnerExceptions[0].Message);

        static string CreateInput(int depth)
            => string.Concat(Enumerable.Repeat("{\"a\":", depth)) + "1" + new string('}', depth);
    }

    [Fact]
    internal void UnmergedDocumentsTest()
    {
        var options = new Json2SharpOptions() { MergeRootObjects = false };

        Assert.Equal(Json2Sharp.Parse("""{"a":1}"""), Json2Sharp.Parse(["""{"a":1}"""], options));
        Assert.IsType<JsonException>(Assert.Single(Assert.Throws<AggregateException>(() => { _ = Json2Sharp.Parse(["""{"a":1}{"a":1}"""], options); }).InnerExceptions));

        // The options are checked before any document is read.
        using var stream = CreateStream("{bad");

        Assert.Equal("options", Assert.Throws<ArgumentException>(() => { _ = Json2Sharp.Parse([stream, stream], options); }).ParamName);
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    internal void InvalidArgumentsTest()
    {
        Assert.Throws<ArgumentException>(() => { _ = Json2Sharp.Parse(["""{"a":1}""", null!]); });
        Assert.Throws<ArgumentException>(() => { _ = Json2Sharp.Parse("foo bar", ["""{"a":1}""", """{"a":1}"""]); });
    }

    [Fact]
    internal void LazyCollectionTest()
    {
        var enumerations = 0;

        Assert.Contains("int? A", Json2Sharp.Parse(GetInputs()));
        Assert.Equal(1, enumerations);

        IEnumerable<string> GetInputs()
        {
            enumerations++;
            yield return """{"a":1}""";
            yield return """{"a":null}""";
        }
    }

    [Fact]
    internal void StreamTest()
    {
        using var first = CreateStream("\ufeff{\"a\":1}");
        using var second = CreateStream("""{"b":1}""");

        Assert.Equal(Json2Sharp.Parse("""[{"a":1},{"b":1}]"""), Json2Sharp.Parse([first, second]));
        Assert.True(first.CanRead);
        Assert.True(second.CanRead);

        first.Position = second.Position = 0;
        second.SetLength(3);

        Assert.Throws<AggregateException>(() => { _ = Json2Sharp.Parse([first, second]); });
        Assert.True(first.CanRead);
        Assert.True(second.CanRead);
    }

    [Fact]
    internal void FailedStreamTest()
    {
        using var invalid = CreateStream("{bad");
        var disposed = CreateStream("""{"a":1}""");
        disposed.Dispose();

        // This exception inherits from the one used for invalid documents.
        Assert.Throws<ObjectDisposedException>(() => { _ = Json2Sharp.Parse([invalid, disposed]); });
        Assert.Throws<IOException>(() => { _ = Json2Sharp.Parse([invalid, new FailedStream()]); });
    }

    [Fact]
    internal void CallSyntaxTest()
    {
        // These calls must not be ambiguous.
        const string input = """{"a":1}""";
        var bytes = Encoding.UTF8.GetBytes(input);
        var expectedOutput = Json2Sharp.Parse(input);

        Assert.Equal(expectedOutput, Json2Sharp.Parse(bytes));
        Assert.Equal(expectedOutput, Json2Sharp.Parse(input.ToCharArray()));
        Assert.Equal(expectedOutput, Json2Sharp.Parse([input, input]));
        Assert.Equal(expectedOutput, Json2Sharp.Parse(new List<string>() { input, input }));
        Assert.Equal(expectedOutput, Json2Sharp.Parse(new[] { input, input }));
        Assert.Equal(expectedOutput, Json2Sharp.Parse("Root", [input, input]));
        Assert.Equal(expectedOutput, Json2Sharp.Parse(new ReadOnlyMemory<byte>[] { bytes, bytes }));
        Assert.Equal(expectedOutput, Json2Sharp.Parse(new[] { input.AsMemory(), input.AsMemory() }));
        Assert.Equal(expectedOutput, Json2Sharp.Parse(new[] { new ReadOnlySequence<byte>(bytes), new ReadOnlySequence<byte>(bytes) }));
        Assert.Equal(expectedOutput, Json2Sharp.Parse(new List<MemoryStream>() { CreateStream(input), CreateStream(input) }));
    }

    private static MemoryStream CreateStream(string input)
    {
        var stream = new MemoryStream();
        stream.Write(Encoding.UTF8.GetBytes(input));
        stream.Position = 0;

        return stream;
    }

    /// <summary>
    /// Represents a stream that cannot be read.
    /// </summary>
    private sealed class FailedStream : MemoryStream
    {
        public override void CopyTo(Stream destination, int bufferSize)
            => throw new IOException();
    }
}
