using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Globalization;
using System.Text;

namespace Json2SharpLib.Emitters.Python;

/// <summary>
/// Contains the logic shared by all Python emitters.
/// </summary>
/// <param name="options">The parsing options.</param>
/// <param name="isPydantic">Whether the classes are Pydantic models.</param>
/// <param name="reservedMemberNames">The member names that are not keywords, but would break the generated code.</param>
internal abstract class PythonEmitter(Json2SharpPythonOptions options, bool isPydantic, FrozenSet<string> reservedMemberNames)
    : MultiSampleCodeEmitter(new PythonRules(options, options.UseOptional, isPydantic, reservedMemberNames))
{
    private readonly bool _useOptional = options.UseOptional;

    /// <summary>
    /// The text that comes before member declarations.
    /// </summary>
    protected string IndentationPadding { get; } = new(
        options.IndentationPaddingCharacter is IndentationCharacterType.Space ? ' ' : '\t',
        options.IndentationCharacterAmount
    );

    /// <summary>
    /// The import of the library the classes depend on or <see langword="null"/> if there is none.
    /// </summary>
    protected virtual string? LibraryImport
        => null;

    /// <inheritdoc />
    protected override string Emit(IReadOnlyList<InferredObject> types)
    {
        var stringBuilder = new StringBuilder();
        var classesBuilder = new StringBuilder();

        AppendImports(stringBuilder, types);

        foreach (var type in SortByDependency(types))
        {
            if (classesBuilder.Length is not 0)
                classesBuilder.AppendLine().AppendLine();

            AppendClass(classesBuilder, type);
        }

        // Remove the last line break
        classesBuilder.Length -= Environment.NewLine.Length;

        return stringBuilder
            .Append(classesBuilder)
            .ToStringAndClear();
    }

    /// <summary>
    /// Appends a class declaration.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the class to.</param>
    /// <param name="type">The type to be appended.</param>
    protected abstract void AppendClass(StringBuilder stringBuilder, InferredObject type);

    /// <summary>
    /// Gets the names that should be imported from the "typing" module.
    /// </summary>
    /// <param name="hasOptional">Whether the type hints use "Optional".</param>
    /// <returns>The names, in order.</returns>
    protected virtual IEnumerable<string> GetTypingImports(bool hasOptional)
        => (hasOptional) ? ["Optional", "Any", "Self"] : ["Any", "Self"];

    /// <summary>
    /// Appends the from_json() method.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the method to.</param>
    /// <param name="members">The members of the class and their identifiers.</param>
    /// <param name="addTypeHints">Whether the method should have type hints.</param>
    protected void AppendFromJsonMethod(StringBuilder stringBuilder, IEnumerable<(InferredMember Member, string Identifier)> members, bool addTypeHints)
    {
        stringBuilder.AppendLine();
        stringBuilder.AppendIndentedLine("@classmethod", IndentationPadding, 1);

        if (addTypeHints)
        {
            stringBuilder.AppendIndentedLine("def from_json(cls, json_dict: dict[str, Any]) -> Self:", IndentationPadding, 1);
            stringBuilder.AppendIndentedLine("data: dict[str, Any] = {", IndentationPadding, 2);
        }
        else
        {
            stringBuilder.AppendIndentedLine("def from_json(cls, json_dict):", IndentationPadding, 1);
            stringBuilder.AppendIndentedLine("data = {", IndentationPadding, 2);
        }

        foreach (var (member, identifier) in members)
        {
            stringBuilder.AppendIndentedLine($"'{identifier}': {GetMemberValue(member)},", IndentationPadding, 3);
        }

        stringBuilder.AppendIndentedLine("}", IndentationPadding, 2);
        stringBuilder.AppendLine();
        stringBuilder.AppendIndentedLine("return cls(**data)", IndentationPadding, 2);
    }

    /// <summary>
    /// Gets the code that reads the value of a member from the JSON data.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <returns>The code.</returns>
    private string GetMemberValue(InferredMember member)
    {
        var key = $"'{Rules.EscapeString(member.JsonName)}'";
        var value = $"json_dict[{key}]";
        var nullableValue = (member.CanBeMissing) ? $"json_dict.get({key})" : value;

        return (NeedsConversion(member.Type))
            ? GetConversion(member.Type, value, nullableValue, 1)
            : nullableValue;
    }

    /// <summary>
    /// Gets the code that converts a JSON value to its type.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <param name="value">The code of the JSON value.</param>
    /// <param name="nullableValue">The code of the JSON value that is compared with null.</param>
    /// <param name="depth">The amount of arrays and dictionaries around the value, plus one.</param>
    /// <returns>The code.</returns>
    private static string GetConversion(InferredType type, string value, string nullableValue, int depth)
    {
        var suffix = (depth is 1) ? string.Empty : depth.ToString(CultureInfo.InvariantCulture);
        var conversion = type switch
        {
            _ when !NeedsConversion(type) => value,
            { IsDictionary: true } => $"{{key{suffix}: {GetElementConversion("value")} for key{suffix}, value{suffix} in {value}.items()}}",
            { IsArray: true } => $"[{GetElementConversion("item")} for item{suffix} in {value}]",
            { Object: not null } => $"{type.Object.Name}.from_json({value})",
            { Scalar: PythonRules.DateTime } => $"{PythonRules.DateTime}.fromisoformat({value})",
            _ => $"{PythonRules.Uuid}({value})"
        };

        return (type.IsNullable && conversion != value)
            ? $"{conversion} if {nullableValue} is not None else None"
            : conversion;

        string GetElementConversion(string variable)
            => GetConversion(type.Element!, variable + suffix, variable + suffix, depth + 1);
    }

    /// <summary>
    /// Checks if the JSON values of a type are different from the values the type represents.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> if the values have to be converted, <see langword="false"/> otherwise.</returns>
    private static bool NeedsConversion(InferredType type)
        => type.Innermost is { Object: not null } or { Scalar: PythonRules.DateTime or PythonRules.Uuid };

    /// <summary>
    /// Appends the imports needed by the specified types.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the imports to.</param>
    /// <param name="types">The types that will be emitted.</param>
    private void AppendImports(StringBuilder stringBuilder, IReadOnlyList<InferredObject> types)
    {
        var memberTypes = types
            .SelectMany(x => x.Members)
            .SelectMany(x => x.Type.Levels)
            .ToArray();

        if (LibraryImport is not null)
            stringBuilder.AppendLine(LibraryImport);

        var typingImports = string.Join(", ", GetTypingImports(_useOptional && memberTypes.Any(x => x.IsNullable)));

        if (typingImports.Length is not 0)
            stringBuilder.AppendLine($"from typing import {typingImports}");

        if (memberTypes.Any(x => x.Scalar is PythonRules.DateTime))
            stringBuilder.AppendLine("from datetime import datetime");

        if (memberTypes.Any(x => x.Scalar is PythonRules.Uuid))
            stringBuilder.AppendLine("from uuid import UUID");

        if (stringBuilder.Length is not 0)
            stringBuilder.AppendLine().AppendLine();
    }

    /// <summary>
    /// Sorts types so that each one comes after all types it refers to.
    /// </summary>
    /// <param name="types">The types, starting with the root.</param>
    /// <returns>The sorted types.</returns>
    private static IReadOnlyList<InferredObject> SortByDependency(IReadOnlyList<InferredObject> types)
    {
        var result = new List<InferredObject>(types.Count);
        var typesByName = types.ToDictionary(x => x.Name, StringComparer.Ordinal);

        AddWithDependencies(types[0]);

        return result;

        void AddWithDependencies(InferredObject type)
        {
            // Types can be shared by multiple parents, but should only be added once.
            if (!typesByName.Remove(type.Name, out var emittedType))
                return;

            foreach (var dependency in emittedType.Dependencies.Reverse())
                AddWithDependencies(dependency);

            result.Add(emittedType);
        }
    }
}
