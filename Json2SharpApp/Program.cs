using Json2SharpApp.Common;
using Json2SharpApp.Enums;
using Json2SharpApp.Handlers;
using System.CommandLine;
using System.CommandLine.Parsing;

namespace Json2SharpApp;

/// <summary>
/// Entry point class.
/// </summary>
internal sealed class Program
{
    /// <summary>
    /// Entry point.
    /// </summary>
    /// <param name="args">CLI arguments.</param>
    /// <returns>Exit code.</returns>
    private static async Task<int> Main(string[] args)
    {
        var inputOption = new Option<FileInfo?>("--input", "-i") { Description = "The relative path to the JSON file in the file system.", CustomParser = ParseInputFile };
        var outputOption = new Option<string?>("--output", "-o") { Description = "The relative path to the resulting file in the file system." };
        var nameOption = new Option<string?>("--name", "-n") { Description = "The name of the root object." };
        var jsonOption = new Option<string?>("--json", "-j") { Description = "The JSON object to convert." };
        var configOption = new Option<string?>("--config", "-c") { Description = "The conversion options." };
        var rootCommand = new RootCommand("Convert a JSON object to a language type definition.")
        {
            inputOption,
            outputOption,
            nameOption,
            jsonOption,
            configOption
        };

        rootCommand.SetAction(async (parseResult, cancellationToken) =>
        {
            var inputFile = parseResult.GetValue(inputOption);
            var outputPath = parseResult.GetValue(outputOption);
            var name = parseResult.GetValue(nameOption);
            var json = parseResult.GetValue(jsonOption);
            var config = parseResult.GetValue(configOption);
            await RootHandlerAsync(rootCommand, inputFile, outputPath, name, json, config);
        });

        return await rootCommand.Parse(args).InvokeAsync();
    }

    /// <summary>
    /// Handles invocation of the root command.
    /// </summary>
    /// <param name="rootCommand">The root command.</param>
    /// <param name="inputFile">The file that contains the JSON data or <see langword="null"/> if it was not provided.</param>
    /// <param name="outputPath">
    /// The path where the file should be created or <see langword="null"/>
    /// if the output should be printed to stdout.
    /// </param>
    /// <param name="rootObjectName">The name of the root object or <see langword="null"/> if it was not provided.</param>
    /// <param name="jsonString">The raw JSON data or <see langword="null"/> if it was not provided.</param>
    /// <param name="configOptions">The command-line configuration options.</param>
    private static async Task RootHandlerAsync(RootCommand rootCommand, FileInfo? inputFile, string? outputPath, string? rootObjectName, string? jsonString, string? configOptions)
    {
        var rawOptions = configOptions?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries) ?? [];

        var isLanguageKnown = SharedStatics.Languages.TryGetValue(rawOptions, out var language);
        var rules = (isLanguageKnown) ? ConfigHandler.GetLanguageRules(rawOptions, language) : null;
        var flagErrors = FlagHandler.GetErrors(inputFile, outputPath, rootObjectName, jsonString, configOptions, (isLanguageKnown) ? language : null, rules);

        // All problems must be reported together, before any input is read.
        if (!ConfigHandler.Handle(rawOptions, out var options, out var optionErrors) || flagErrors.Count is not 0)
        {
            await OutputHandler.StderrWriteAsync(string.Join(Environment.NewLine, flagErrors.Concat(optionErrors)), ConsoleColor.Red);
            Environment.Exit((int)ExitCode.OptionError);
        }

        // The language is always known if there are no errors.
        var rootName = NameHandler.GetRootName(rootObjectName, outputPath, inputFile, language, rules!);
        options = options with { DartOptions = options.DartOptions with { FileName = OutputHandler.GetFileName(outputPath, language) } };

        var inputSuccessful = InputHandler.Handle(inputFile, rootName, jsonString, options, out var typeDefinition);

        if (inputSuccessful is null)
        {
            await OutputHandler.StderrWriteAsync("Error: no valid input was provided." + Environment.NewLine, ConsoleColor.Red);
            await rootCommand.Parse("--help").InvokeAsync();
            Environment.Exit((int)ExitCode.InvalidInput);
        }

        if (!inputSuccessful.Value)
        {
            await OutputHandler.StderrWriteAsync(typeDefinition, ConsoleColor.Red);
            Environment.Exit((int)ExitCode.InvalidInput);
        }

        var outputError = await OutputHandler.HandleAsync(outputPath, typeDefinition, options.TargetLanguage);

        if (outputError is not null)
        {
            await OutputHandler.StderrWriteAsync(outputError, ConsoleColor.Red);
            Environment.Exit((int)ExitCode.NoWritePermission);
        }
    }

    /// <summary>
    /// Converts the value of the input flag to a file.
    /// </summary>
    /// <param name="result">The result of parsing the flag.</param>
    /// <returns>The file or <see langword="null"/> if the value is not a valid path.</returns>
    /// <remarks>
    /// The default parser of the library does not handle the exceptions thrown by invalid paths, such as blank paths on Windows.
    /// </remarks>
    private static FileInfo? ParseInputFile(ArgumentResult result)
    {
        var path = result.Tokens[0].Value;

        try
        {
            return new(path);
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or NotSupportedException)
        {
            result.AddError($"Cannot parse argument '{path}' for option '--input' as expected type '{typeof(FileInfo)}'.");
            return null;
        }
    }
}