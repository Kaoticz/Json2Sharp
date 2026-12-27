using System.CommandLine;
using System.CommandLine.Help;
using System.CommandLine.Invocation;

namespace Json2SharpApp.Handlers;

/// <summary>
/// Represents the action that shows the default help followed by the help about the conversion options.
/// </summary>
/// <param name="defaultAction">The action that shows the default help.</param>
/// <param name="configOption">The flag that receives the conversion options.</param>
internal sealed class ConfigHelpAction(HelpAction defaultAction, Option<string?> configOption) : SynchronousCommandLineAction
{
    /// <inheritdoc />
    public override bool ClearsParseErrors
        => true;

    /// <inheritdoc />
    public override int Invoke(ParseResult parseResult)
    {
        // The value may be missing or repeated, so it cannot be converted.
        var values = parseResult.GetResult(configOption)?.Tokens ?? [];
        var tokens = (values.Count is 1) ? values[0].Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries) : [];
        var exitCode = defaultAction.Invoke(parseResult);

        foreach (var line in HelpHandler.GetHelp(tokens))
            parseResult.InvocationConfiguration.Output.WriteLine(line);

        return exitCode;
    }
}
