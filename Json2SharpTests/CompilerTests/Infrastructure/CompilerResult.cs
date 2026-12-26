using System.Text;
using System.Text.RegularExpressions;

namespace Json2SharpTests.CompilerTests.Infrastructure;

/// <summary>
/// Represents the result of compiling several pieces of generated code at once.
/// </summary>
/// <param name="IsSuccess">Whether the compiler accepted all of the code.</param>
/// <param name="Log">The messages of the compiler.</param>
internal sealed partial record CompilerResult(bool IsSuccess, string Log)
{
    /// <summary>
    /// The maximum amount of rejected outputs to describe.
    /// </summary>
    private const int _maxAmount = 10;

    /// <summary>
    /// The maximum amount of lines to show for each rejected output.
    /// </summary>
    private const int _maxLines = 15;

    /// <summary>
    /// Describes the code that was rejected by the compiler.
    /// </summary>
    /// <param name="outputs">The code that was compiled.</param>
    /// <returns>The input, the options and the compiler messages of the rejected code or an empty string if everything was accepted.</returns>
    public string Describe(IReadOnlyList<GeneratedCode> outputs)
    {
        if (IsSuccess)
            return string.Empty;

        var outputsById = outputs.ToDictionary(x => x.Id);
        var messages = new Dictionary<GeneratedCode, List<string>>();
        List<string>? current = null;

        // Lines that do not mention any output are the continuation of the previous message.
        foreach (var line in Log.ReplaceLineEndings("\n").Split('\n'))
        {
            if (IdRegex().Match(line) is { Success: true } match && outputsById.TryGetValue(match.Value, out var output) && !messages.TryGetValue(output, out current))
                messages.Add(output, current = []);

            current?.Add(line);
        }

        // The compiler can also fail for reasons unrelated to the code.
        if (messages.Count is 0)
            return $"The compiler failed:{Environment.NewLine}{Log}";

        var stringBuilder = new StringBuilder($"The compiler rejected {messages.Count} of {outputs.Count} outputs.");

        foreach (var (output, lines) in messages.Take(_maxAmount))
        {
            stringBuilder.AppendLine().AppendLine().AppendLine($"[{output.Description}]");
            stringBuilder.AppendJoin(Environment.NewLine, lines.Take(_maxLines));
        }

        return stringBuilder.ToString();
    }

    [GeneratedRegex($@"\b{GeneratedCode.IdPrefix}\d+\b")]
    private static partial Regex IdRegex();
}
