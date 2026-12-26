namespace Json2SharpTests.CompilerTests.Infrastructure;

/// <summary>
/// Occurs when a compiler, or the libraries needed by the generated code, are not available. <br />
/// It must not be used for code that the compiler rejects.
/// </summary>
/// <param name="reason">What is missing and what was found.</param>
internal sealed class CompilerUnavailableException(string reason) : Exception(reason);
