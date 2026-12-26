namespace Json2SharpTests.CompilerTests.Infrastructure;

/// <summary>
/// Decides what happens to the tests whose compiler is not available.
/// </summary>
internal static class CompilerRequirement
{
    /// <summary>
    /// The category of the tests that need an external compiler.
    /// </summary>
    public const string Category = "Compilers";

    /// <summary>
    /// The environment variable that makes missing compilers fail the tests.
    /// </summary>
    public const string VariableName = "JSON2SHARP_REQUIRE_COMPILERS";

    /// <summary>
    /// Checks if the value of an environment variable enables it.
    /// </summary>
    /// <param name="value">The value of the environment variable.</param>
    /// <returns><see langword="true"/> if it is enabled, <see langword="false"/> otherwise.</returns>
    public static bool IsEnabled(string? value)
        => value?.Trim() is "1" || (bool.TryParse(value, out var isEnabled) && isEnabled);

    /// <summary>
    /// Skips the current test, or fails it if compilers are required.
    /// </summary>
    /// <param name="exception">The reason why the compiler is not available.</param>
    /// <param name="variableValue">The value of the environment variable that makes compilers required.</param>
    public static void SkipOrFail(CompilerUnavailableException exception, string? variableValue)
    {
        if (IsEnabled(variableValue))
            Assert.Fail($"{exception.Message} This is a failure because {VariableName} is enabled.");

        Assert.Skip(exception.Message);
    }
}
