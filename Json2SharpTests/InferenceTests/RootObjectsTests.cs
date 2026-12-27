using Json2SharpLib;
using Json2SharpLib.Models;
using Json2SharpTests.ExpectedOutputTests;
using System.Text;
using System.Text.Json;

namespace Json2SharpTests.InferenceTests;

/// <summary>
/// Tests JSON data with several root objects, such as JSON Lines.
/// </summary>
public sealed class RootObjectsTests
{
    /// <summary>
    /// Objects with missing keys, null values, nested types and different numbers.
    /// </summary>
    private static readonly string[] _objects =
    [
        """{"id":1,"tag":{"x":1},"at":"2024-05-19T01:23:10Z"}""",
        "{}",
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

        foreach (var separator in new[] { "\n", "\r\n", "\n\n \t\n", " ", string.Empty, " // comment\n", "/* comment */" })
        {
            var input = string.Join(separator, _objects);

            Assert.Equal(expectedOutput, Json2Sharp.Parse(input, options));
            Assert.Equal(expectedOutput, Json2Sharp.Parse($"\r\n{input}\n", options));
            Assert.ThrowsAny<JsonException>(() => { _ = Json2Sharp.Parse(input, options with { MergeRootObjects = false }); });
        }
    }

    [Theory]
    // Comments, trailing commas and line breaks are still accepted if the data is not merged
    [InlineData("""{"a":1}""")]
    [InlineData("{\"a\":1}\n")]
    [InlineData("\r\n{\"a\":1}\r\n\r\n")]
    [InlineData("/* a */ {\"a\":1,} // b")]
    [InlineData("""[{"a":1},]""")]
    internal void SingleRootTest(string input)
    {
        var expectedOutput = Json2Sharp.Parse("""{"a":1}""");

        Assert.Equal(expectedOutput, Json2Sharp.Parse(input, new Json2SharpOptions()));
        Assert.Equal(expectedOutput, Json2Sharp.Parse(input, new Json2SharpOptions() { MergeRootObjects = false }));
    }

    [Theory]
    [InlineData("{\"a\":1,}\n{ /* } */ \"a\":null, }\n")]
    [InlineData("// {\n{\"a\":1}\n// {\n{\"a\":null}\n// {")]
    [InlineData("{}\n{\"a\":1}\n{\"a\":null}{}")]
    internal void SpecialSyntaxTest(string input)
        => Assert.Contains("int? A", Json2Sharp.Parse(input));

    [Theory]
    [InlineData("""{"a":1} 2""")]
    [InlineData("""{"a":1} [{"a":1}]""")]
    [InlineData("""[{"a":1}] {"a":1}""")]
    [InlineData("""[{"a":1}] [{"a":1}]""")]
    [InlineData("""{"a":1} null""")]
    [InlineData("""{"a":1} "b" {"a":1}""")]
    [InlineData("1 2")]
    [InlineData("[][]")]
    internal void OtherRootsTest(string input)
    {
        const string expectedMessage = "Input has several root values, but not all of them are JSON objects. Only objects can be combined into one type.";

        Assert.Equal(expectedMessage, Assert.Throws<InvalidOperationException>(() => { _ = Json2Sharp.Parse(input); }).Message);
        Assert.ThrowsAny<JsonException>(() => { _ = Json2Sharp.Parse(input, new Json2SharpOptions() { MergeRootObjects = false }); });
    }

    [Theory]
    [InlineData("{}{}")]
    [InlineData("{}\n{}\n{}")]
    internal void EmptyObjectsTest(string input)
        => Assert.Equal("Input has no properties, so there is nothing to infer a type from.", Assert.Throws<InvalidOperationException>(() => { _ = Json2Sharp.Parse(input); }).Message);

    [Theory]
    [InlineData("")]
    [InlineData(" \r\n")]
    [InlineData("// comment")]
    internal void BlankInputTest(string input)
    {
        foreach (var mergeRootObjects in new[] { true, false })
            Assert.Contains("does not contain any JSON tokens", Assert.ThrowsAny<JsonException>(() => { _ = Json2Sharp.Parse(input, new Json2SharpOptions() { MergeRootObjects = mergeRootObjects }); }).Message);
    }

    [Theory]
    // The first root is not valid
    [InlineData("{\"a\":1,\n\"b\":x}\n{\"a\":1}", 1, 4)]
    // Another root is not valid
    [InlineData("{\"a\":1}\n{\"a\":1}\n{\"a\":x}", 2, 5)]
    [InlineData("{\"a\":1}\r\n{\"a\":1}\r\n{\"é\":x}\r\n{}", 2, 6)]
    [InlineData("{\"a\":1}{\"a\":[}]}", 0, 13)]
    // There is something else between or after the roots
    [InlineData("{\"a\":1},\n{\"a\":1}", 0, 7)]
    [InlineData("{\"a\":1}\n{\"a\":1}}", 1, 7)]
    [InlineData("{\"a\":1}\ntext", 1, 1)]
    // Incomplete
    [InlineData("{\"a\":1}\n{\"a\":1", 1, 6)]
    internal void ErrorPositionTest(string input, int expectedLine, int expectedPosition)
    {
        foreach (var exception in new[]
        {
            Assert.ThrowsAny<JsonException>(() => { _ = Json2Sharp.Parse(input); }),
            Assert.ThrowsAny<JsonException>(() => { _ = Json2Sharp.Parse(new MemoryStream(Encoding.UTF8.GetBytes(input))); })
        })
        {
            Assert.Equal((expectedLine, expectedPosition), (exception.LineNumber, exception.BytePositionInLine));
            Assert.Contains($"LineNumber: {expectedLine} | BytePositionInLine: {expectedPosition}.", exception.Message);
        }
    }

    [Theory]
    [InlineData("""{"a":1}""", "int A")]
    [InlineData("{\"a\":1}\n{\"a\":null}\n", "int? A")]
    internal void StreamTest(string input, string expectedMember)
    {
        byte[] data = [.. Encoding.UTF8.GetBytes(input)];
        byte[] dataWithMark = [.. Encoding.UTF8.Preamble, .. data];

        Assert.Contains(expectedMember, Json2Sharp.Parse(new MemoryStream(data)));
        Assert.Contains(expectedMember, Json2Sharp.Parse(new MemoryStream(dataWithMark)));
        Assert.Contains(expectedMember, Json2Sharp.Parse(new ForwardOnlyStream(data)));
        Assert.Contains(expectedMember, Json2Sharp.Parse(new ForwardOnlyStream(dataWithMark)));

        // Only what comes after the current position is read.
        Assert.Contains(expectedMember, Json2Sharp.Parse(new MemoryStream([.. "text"u8, .. dataWithMark]) { Position = 4 }));

        // The mark is only valid in streams.
        Assert.ThrowsAny<JsonException>(() => { _ = Json2Sharp.Parse(new ReadOnlyMemory<byte>(dataWithMark)); });
    }

    [Fact]
    internal void NullInputTest()
    {
        Assert.Throws<ArgumentNullException>(static () => { _ = Json2Sharp.Parse((string)null!); });
        Assert.Throws<ArgumentNullException>(static () => { _ = Json2Sharp.Parse((Stream)null!); });
    }

    /// <summary>
    /// A stream that can only be read once and returns one byte at a time, like some network streams.
    /// </summary>
    private sealed class ForwardOnlyStream(byte[] data) : MemoryStream(data)
    {
        public override bool CanSeek
            => false;

        public override long Length
            => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void CopyTo(Stream destination, int bufferSize)
        {
            for (var value = ReadByte(); value is not -1; value = ReadByte())
                destination.WriteByte((byte)value);
        }
    }
}
