using Json2SharpLib;
using Json2SharpLib.Models;
using Json2SharpTests.ExpectedOutputTests;
using System.Runtime.ExceptionServices;
using System.Text.Json;

namespace Json2SharpTests.InferenceTests;

/// <summary>
/// Tests the maximum depth of the JSON data.
/// </summary>
public sealed class DepthTests
{
    private const int _defaultDepth = 64;
    private const int _highestDepth = 512;

    /// <summary>
    /// The size of the stack of the main thread on Windows, which is the smallest one of the supported systems. <br />
    /// At the time of writing, all conversions work with half of it.
    /// </summary>
    private const int _stackSize = 1024 * 1024;

    public static MatrixTheoryData<string, string> Data
        => new(OutputFileTests.TargetOptions.Keys, ["objects", "arrays", "both", "dictionaries"]);

    [Theory]
    [MemberData(nameof(Data))]
    internal void HighestDepthTest(string target, string kind)
    {
        var options = OutputFileTests.TargetOptions[target](static x => x.DefaultName) with { MaxDepth = _highestDepth };
        var input = CreateInput(kind, _highestDepth);

        foreach (var x in new[] { options, MergeIdenticalTypes(options) })
        {
            Assert.NotEmpty(RunWithSmallStack(() => Json2Sharp.Parse(input, x)));

            // Each of the root objects can have the maximum depth.
            Assert.Equal(
                RunWithSmallStack(() => Json2Sharp.Parse($"[{CreateInput(kind, _highestDepth - 1)},{{}}]", x)),
                RunWithSmallStack(() => Json2Sharp.Parse($"{CreateInput(kind, _highestDepth - 1)}{{}}", x))
            );
            Assert.NotEmpty(RunWithSmallStack(() => Json2Sharp.Parse($"{input}\n{input}", x)));
        }

        Assert.ThrowsAny<JsonException>(() => { _ = Json2Sharp.Parse(CreateInput(kind, _highestDepth + 1), options); });
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(_defaultDepth - 1)]
    [InlineData(_defaultDepth)]
    [InlineData(_defaultDepth + 1)]
    [InlineData(_highestDepth - 1)]
    internal void LimitTest(int maxDepth)
    {
        var options = new Json2SharpOptions() { MaxDepth = maxDepth };
        var validInput = CreateInput("objects", maxDepth);
        var invalidInput = CreateInput("objects", maxDepth + 1);

        foreach (var mergeRootObjects in new[] { true, false })
        {
            Assert.NotEmpty(Json2Sharp.Parse(validInput, options with { MergeRootObjects = mergeRootObjects }));
            AssertDepthError(invalidInput, options with { MergeRootObjects = mergeRootObjects });
        }

        Assert.NotEmpty(Json2Sharp.Parse($"{validInput}\n{validInput}", options));
        AssertDepthError($"{validInput}\n{invalidInput}", options);

        void AssertDepthError(string input, Json2SharpOptions options)
            => Assert.Contains($"maximum configured depth of {maxDepth}", Assert.ThrowsAny<JsonException>(() => { _ = Json2Sharp.Parse(input, options); }).Message);
    }

    [Fact]
    internal void DefaultDepthTest()
    {
        Assert.Equal(_defaultDepth, new Json2SharpOptions().MaxDepth);

        Assert.NotEmpty(Json2Sharp.Parse(CreateInput("both", _defaultDepth)));
        Assert.ThrowsAny<JsonException>(static () => { _ = Json2Sharp.Parse(CreateInput("both", _defaultDepth + 1)); });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(_highestDepth + 1)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    internal void InvalidDepthTest(int maxDepth)
        => Assert.Equal(nameof(Json2SharpOptions.MaxDepth), Assert.Throws<ArgumentOutOfRangeException>(() => new Json2SharpOptions() { MaxDepth = maxDepth }).ParamName);

    /// <summary>
    /// Creates JSON data whose root is an object with the specified depth.
    /// </summary>
    private static string CreateInput(string kind, int depth)
    {
        var (starts, ends) = kind switch
        {
            "objects" => (new[] { "{\"a\":" }, new[] { "}" }),
            "arrays" => (["["], ["]"]),
            "both" => (["[", "{\"a\":"], ["]", "}"]),
            _ => (["{\"1\":"], ["}"])
        };

        var levels = Enumerable.Range(0, depth - 1).ToArray();

        return $"{{\"a\":{string.Concat(levels.Select(x => starts[x % starts.Length]))}1{string.Concat(levels.Reverse().Select(x => ends[x % ends.Length]))}}}";
    }

    /// <summary>
    /// Runs a function in a thread whose stack doesn't depend on the system. If the stack is too small, the whole process is terminated.
    /// </summary>
    private static string RunWithSmallStack(Func<string> function)
    {
        var result = string.Empty;
        ExceptionDispatchInfo? exceptionInfo = null;

        var thread = new Thread(
            () =>
            {
                try
                {
                    result = function();
                }
                catch (Exception exception)
                {
                    exceptionInfo = ExceptionDispatchInfo.Capture(exception);
                }
            },
            _stackSize
        );

        thread.Start();
        thread.Join();
        exceptionInfo?.Throw();

        return result;
    }

    /// <summary>
    /// Enables the merging of identical types in all languages.
    /// </summary>
    private static Json2SharpOptions MergeIdenticalTypes(Json2SharpOptions options)
    {
        return options with
        {
            CSharpOptions = options.CSharpOptions with { MergeIdenticalTypes = true },
            PythonOptions = options.PythonOptions with { MergeIdenticalTypes = true },
            JavaOptions = options.JavaOptions with { MergeIdenticalTypes = true },
            KotlinOptions = options.KotlinOptions with { MergeIdenticalTypes = true },
            RustOptions = options.RustOptions with { MergeIdenticalTypes = true },
            TypeScriptOptions = options.TypeScriptOptions with { MergeIdenticalTypes = true },
            GoOptions = options.GoOptions with { MergeIdenticalTypes = true },
            DartOptions = options.DartOptions with { MergeIdenticalTypes = true },
            JavaScriptOptions = options.JavaScriptOptions with { MergeIdenticalTypes = true }
        };
    }
}
