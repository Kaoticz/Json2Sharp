using Json2SharpLib;
using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using System.Buffers;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace Json2SharpTests.ApiTests;

public sealed class ParseOverloadTests
{
    // All overloads accept comments and trailing commas. The key has a character with more than one byte.
    private const string _input = """{ "\u00e9_id": 1, "é": 2, /* comment */ }""";

    private static readonly Dictionary<string, MethodInfo> _overloads = typeof(Json2Sharp)
        .GetMethods(BindingFlags.Public | BindingFlags.Static)
        .Where(x => x.Name is nameof(Json2Sharp.Parse))
        .ToDictionary(x => string.Join(", ", x.GetParameters().Select(y => $"{GetTypeName(y.ParameterType)} {y.Name}")));

    public static TheoryData<string> Overloads
        => new(_overloads.Keys);

    public static TheoryData<string> DocumentOverloads
        => new(_overloads.Where(x => HasDocuments(x.Value)).Select(x => x.Key));

    [Fact]
    internal void OverloadAmountTest()
        => Assert.Equal(80, _overloads.Count);

    [Fact]
    internal void DocumentOverloadsMatchTest()
    {
        // There is one overload with several documents for each one with a single document.
        var single = _overloads.Values.Where(x => !HasDocuments(x)).Select(x => string.Join(", ", x.GetParameters().Select(y => GetTypeName(y.ParameterType))));
        var several = _overloads.Values.Where(HasDocuments).Select(x => string.Join(", ", x.GetParameters().Select(y => GetTypeName((IsCollection(y)) ? y.ParameterType.GenericTypeArguments[0] : y.ParameterType))));

        Assert.Equal(single.Order(StringComparer.Ordinal), several.Order(StringComparer.Ordinal));
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    internal void OverloadTest(string signature)
    {
        var overload = _overloads[signature];
        var expectedOutput = GetExpectedOutput(overload);

        Assert.Equal(expectedOutput, Invoke(overload, static x => new(x)));

        if (signature.Contains("ReadOnlySequence", StringComparison.Ordinal))
            Assert.Equal(expectedOutput, Invoke(overload, CreateSegments));
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    internal void SeveralRootsTest(string signature)
    {
        const string first = """{ "a": 1, "é": null }""";
        const string second = """{ "a": 3000000000 }""";

        var overload = _overloads[signature];
        var expectedOutput = Invoke(overload, static x => new(x), $"[{first},{second}]");

        foreach (var input in new[] { $"{first}\n{second}", $"{first}\r\n{second}\r\n", $"{first} {second}", first + second })
        {
            Assert.Equal(expectedOutput, Invoke(overload, static x => new(x), input));
            Assert.Equal(expectedOutput, Invoke(overload, CreateSegments, input));
        }
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    internal void InputSettingsTest(string signature)
    {
        var overload = _overloads[signature];
        var hasOptions = signature.Contains(nameof(Json2SharpOptions), StringComparison.Ordinal);
        var options = new Json2SharpOptions() { MaxDepth = 65, MergeRootObjects = false };
        var deepInput = $"{{\"a\":{new string('[', 64)}{new string(']', 64)}}}";

        AssertAccepted(hasOptions, deepInput);
        AssertAccepted(!hasOptions, """{"a":1}{"a":1}""");
        AssertAccepted(false, $"{{\"a\":{new string('[', 65)}{new string(']', 65)}}}");

        // The other overloads use the default settings.
        void AssertAccepted(bool isAccepted, string input)
        {
            if (isAccepted)
                Assert.NotEmpty(Invoke(overload, static x => new(x), input, options: options));
            else
                Assert.IsType<JsonException>(GetReason(Assert.Throws<TargetInvocationException>(() => Invoke(overload, static x => new(x), input, options: options))), false);
        }
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    internal void InvalidInputTest(string signature)
    {
        var overload = _overloads[signature];

        Assert.IsType<JsonException>(GetException("""{"a":"""), false);
        Assert.IsType<InvalidOperationException>(GetException("[1]"));

        foreach (var input in new[] { "{}", "[{}]", "[{},{}]", "{}{}" })
            Assert.Contains("nothing to infer", Assert.IsType<InvalidOperationException>(GetException(input)).Message);

        Exception? GetException(string input)
            => GetReason(Assert.Throws<TargetInvocationException>(() => Invoke(overload, static x => new(x), input)));
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    internal void InvalidNameTest(string signature)
    {
        var overload = _overloads[signature];

        if (overload.GetParameters().Any(x => x.Name is "objectName") && !signature.Contains(nameof(ICodeEmitter), StringComparison.Ordinal))
        {
            var exception = Assert.Throws<TargetInvocationException>(() => Invoke(overload, static x => new(x), objectName: "foo bar")).InnerException;
            Assert.StartsWith("\"foo bar\" is not a valid type name in ", Assert.IsType<ArgumentException>(exception).Message);
        }
        else
            Assert.NotEmpty(Invoke(overload, static x => new(x), objectName: "foo bar"));
    }

    [Theory]
    [MemberData(nameof(DocumentOverloads))]
    internal void SeveralDocumentsTest(string signature)
    {
        string[] inputs = ["""{ "a": 1, "é": null }""", "{}", """[{ "a": 3000000000 }]""", """{ "b": 1 }{ "b": 2 }"""];

        var overload = _overloads[signature];
        var expectedOutput = Invoke(overload, static x => new(x), """[{ "a": 1, "é": null },{ "a": 3000000000 },{ "b": 1 },{ "b": 2 }]""");

        Assert.Equal(expectedOutput, Invoke(overload, static x => new(x), inputs));
        Assert.Equal(expectedOutput, Invoke(overload, CreateSegments, inputs));
    }

    [Theory]
    [MemberData(nameof(DocumentOverloads))]
    internal void InvalidDocumentsTest(string signature)
    {
        string[] inputs = ["""{"a":""", """{"a":1}""", "[1]", "{}", " "];

        var exception = Assert.Throws<TargetInvocationException>(() => Invoke(_overloads[signature], static x => new(x), inputs)).InnerException;

        Assert.Collection(
            Assert.IsType<AggregateException>(exception).InnerExceptions,
            static x => AssertException<JsonException>(0, x),
            static x => AssertException<InvalidOperationException>(2, x),
            static x => AssertException<JsonException>(4, x)
        );

        static void AssertException<T>(int expectedIndex, Exception exception) where T : Exception
        {
            Assert.IsType<T>(exception);
            Assert.IsType<T>(exception.InnerException, false);
            Assert.Equal(expectedIndex, exception.Data["DocumentIndex"]);
            Assert.Equal($"The document at index {expectedIndex} is not valid. {exception.InnerException.Message}", exception.Message);
        }
    }

    [Theory]
    [MemberData(nameof(DocumentOverloads))]
    internal void InvalidCollectionTest(string signature)
    {
        var overload = _overloads[signature];
        var parameter = overload.GetParameters().Single(IsCollection);
        var elementType = parameter.ParameterType.GenericTypeArguments[0];

        Assert.Equal(parameter.Name, Assert.IsType<ArgumentNullException>(GetException(null)).ParamName);
        Assert.Equal(parameter.Name, Assert.IsType<ArgumentException>(GetException(Array.CreateInstance(elementType, 0))).ParamName);

        if (!elementType.IsValueType)
            Assert.Equal(parameter.Name, Assert.IsType<ArgumentException>(GetException(Array.CreateInstance(elementType, 1))).ParamName);

        Exception? GetException(Array? documents)
        {
            var arguments = overload.GetParameters()
                .Select(object? (x) => x switch
                {
                    _ when IsCollection(x) => documents,
                    { Name: "objectName" } => "Thing",
                    { Name: "language" } => Language.Java,
                    { Name: "options" } => new Json2SharpOptions(),
                    _ => new KeyEmitter()
                })
                .ToArray();

            return Assert.Throws<TargetInvocationException>(() => overload.Invoke(null, arguments)).InnerException;
        }
    }

    [Fact]
    internal void InvalidOptionsTest()
    {
        var options = new Json2SharpOptions()
        {
            TargetLanguage = Language.JavaScript,
            JavaScriptOptions = new() { JsDocLayout = JsDocLayout.Property, IsReadOnly = true }
        };

        var overloads = _overloads.Values
            .Where(x => x.GetParameters().Any(y => y.ParameterType == typeof(Json2SharpOptions)))
            .ToArray();

        Assert.Equal(20, overloads.Length);
        Assert.All(overloads, x =>
        {
            var exception = Assert.Throws<TargetInvocationException>(() => Invoke(x, static y => new(y), options: options)).InnerException;
            Assert.Equal("options", Assert.IsType<ArgumentException>(exception).ParamName);
        });
    }

    /// <summary>
    /// Gets the output an overload should have, based on the parameters it has.
    /// </summary>
    private static string GetExpectedOutput(MethodInfo overload)
    {
        var parameters = overload.GetParameters();
        var name = parameters.Any(x => x.Name is "objectName") ? "Thing" : "Root";

        if (parameters.Any(x => x.ParameterType == typeof(Language)))
            return $"import com.fasterxml.jackson.annotation.JsonProperty;\n\npublic record {name}(\n    @JsonProperty(\"é_id\") Integer éId,\n    @JsonProperty(\"é\") Integer é\n) {{}}";
        else if (parameters.Any(x => x.ParameterType == typeof(Json2SharpOptions)))
            return $"data class {name}(\n    val éId: Int,\n    val é: Int\n)";
        else if (parameters.Any(x => x.ParameterType == typeof(ICodeEmitter)))
            return $"{name}: é_id, é";
        else
            return $"using System.Text.Json.Serialization;\n\npublic sealed record {name}(\n    [property: JsonPropertyName(\"é_id\")] int ÉId,\n    [property: JsonPropertyName(\"é\")] int É\n);";
    }

    /// <summary>
    /// Calls an overload, with normalized line endings.
    /// </summary>
    private static string Invoke(
        MethodInfo overload,
        Func<byte[], ReadOnlySequence<byte>> sequenceFactory,
        string input = _input,
        string objectName = "Thing",
        Json2SharpOptions? options = null
    )
        => Invoke(overload, sequenceFactory, [input], objectName, options);

    /// <summary>
    /// Calls an overload, with normalized line endings. Overloads that receive a single document only use the first input.
    /// </summary>
    private static string Invoke(
        MethodInfo overload,
        Func<byte[], ReadOnlySequence<byte>> sequenceFactory,
        string[] inputs,
        string objectName = "Thing",
        Json2SharpOptions? options = null
    )
    {
        var input = inputs[0];
        var allBytes = inputs.Select(Encoding.UTF8.GetBytes).ToArray();
        var bytes = allBytes[0];
        var arguments = overload.GetParameters().Select(GetArgument).ToArray();

        return ((string)overload.Invoke(null, arguments)!).ReplaceLineEndings("\n");

        object GetArgument(ParameterInfo parameter)
        {
            return parameter.ParameterType switch
            {
                var x when x == typeof(string) => (parameter.Name is "objectName") ? objectName : input,
                var x when x == typeof(Stream) => new MemoryStream(bytes),
                var x when x == typeof(ReadOnlyMemory<char>) => input.AsMemory(),
                var x when x == typeof(ReadOnlyMemory<byte>) => new ReadOnlyMemory<byte>(bytes),
                var x when x == typeof(ReadOnlySequence<byte>) => sequenceFactory(bytes),
                var x when x == typeof(IEnumerable<string>) => inputs,
                var x when x == typeof(IEnumerable<Stream>) => allBytes.Select(y => new MemoryStream(y)),
                var x when x == typeof(IEnumerable<ReadOnlyMemory<char>>) => inputs.Select(y => y.AsMemory()),
                var x when x == typeof(IEnumerable<ReadOnlyMemory<byte>>) => allBytes.Select(y => new ReadOnlyMemory<byte>(y)),
                var x when x == typeof(IEnumerable<ReadOnlySequence<byte>>) => allBytes.Select(sequenceFactory),
                var x when x == typeof(Language) => Language.Java,
                var x when x == typeof(Json2SharpOptions) => options ?? new Json2SharpOptions()
                {
                    TargetLanguage = Language.Kotlin,
                    KotlinOptions = new() { SerializationAnnotation = KotlinSerializationAnnotation.NoAnnotation }
                },
                var x when x == typeof(ICodeEmitter) => new KeyEmitter(),
                _ => throw new InvalidOperationException($"The parameter {parameter} is unknown.")
            };
        }
    }

    /// <summary>
    /// Creates a sequence with one segment per byte.
    /// </summary>
    private static ReadOnlySequence<byte> CreateSegments(byte[] bytes)
    {
        var first = new Segment(bytes.AsMemory(0, 1), null);
        var last = Enumerable.Range(1, bytes.Length - 1).Aggregate(first, (x, y) => new Segment(bytes.AsMemory(y, 1), x));

        return new(first, 0, last, 1);
    }

    /// <summary>
    /// Gets the reason why a single document is not valid. The overloads that receive a collection wrap it.
    /// </summary>
    private static Exception? GetReason(TargetInvocationException exception)
        => (exception.InnerException is AggregateException aggregate) ? Assert.Single(aggregate.InnerExceptions) : exception.InnerException;

    private static bool HasDocuments(MethodInfo overload)
        => overload.GetParameters().Any(IsCollection);

    private static bool IsCollection(ParameterInfo parameter)
        => parameter.ParameterType.IsGenericType && parameter.ParameterType.GetGenericTypeDefinition() == typeof(IEnumerable<>);

    private static string GetTypeName(Type type)
        => type.IsGenericType ? $"{type.Name.Split('`')[0]}<{GetTypeName(type.GenericTypeArguments[0])}>" : type.Name;

    private sealed class KeyEmitter : ICodeEmitter
    {
        public string Parse(string objectName, JsonElement jsonElement)
            => $"{objectName}: {string.Join(", ", jsonElement.EnumerateObject().Select(x => x.Name))}";
    }

    private sealed class Segment : ReadOnlySequenceSegment<byte>
    {
        public Segment(ReadOnlyMemory<byte> memory, Segment? previous)
        {
            Memory = memory;

            if (previous is null)
                return;

            RunningIndex = previous.RunningIndex + previous.Memory.Length;
            previous.Next = this;
        }
    }
}
