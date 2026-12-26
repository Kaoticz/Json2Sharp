namespace Json2SharpTests;

/// <summary>
/// Contains methods that read the environment variables that change how the tests run.
/// </summary>
internal static class TestEnvironment
{
    /// <summary>
    /// The environment variable that makes tests rewrite the expected outputs.
    /// </summary>
    public const string UpdateExpectedVariable = "JSON2SHARP_UPDATE_EXPECTED";

    /// <summary>
    /// Whether the expected outputs should be rewritten.
    /// </summary>
    public static bool IsUpdatingExpected
        => IsEnabled(Environment.GetEnvironmentVariable(UpdateExpectedVariable));

    /// <summary>
    /// Whether the tests are running in a continuous integration service.
    /// </summary>
    public static bool IsContinuousIntegration
        => new[] { "CI", "GITHUB_ACTIONS", "TF_BUILD" }.Any(x => IsEnabled(Environment.GetEnvironmentVariable(x)));

    /// <summary>
    /// Checks if the value of an environment variable enables it.
    /// </summary>
    /// <param name="value">The value of the environment variable.</param>
    /// <returns><see langword="true"/> if it is enabled, <see langword="false"/> otherwise.</returns>
    public static bool IsEnabled(string? value)
        => value?.Trim() is "1" || (bool.TryParse(value, out var isEnabled) && isEnabled);
}
