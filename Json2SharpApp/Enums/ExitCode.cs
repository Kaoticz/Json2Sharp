namespace Json2SharpApp.Enums;

/// <summary>
/// The exit codes for the application.
/// </summary>
internal enum ExitCode
{
    /// <summary>
    /// The application executed successfully.
    /// </summary>
    Success,

    /// <summary>
    /// The application was not given any input or could not convert it.
    /// </summary>
    InvalidInput,

    /// <summary>
    /// The application could not write the output, because of missing permissions or any other file system error.
    /// </summary>
    NoWritePermission,

    /// <summary>
    /// The application was given invalid conversion options, or flags that are unknown, blank, repeated, without a value, or that contradict each other.
    /// Only the input flag can be repeated.
    /// </summary>
    OptionError
}