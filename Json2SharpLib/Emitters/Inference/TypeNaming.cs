using System.Text;

namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Contains methods that assign unique names to generated types and their members.
/// </summary>
internal static class TypeNaming
{
    /// <summary>
    /// The name of generated types whose requested name has no meaningful characters.
    /// </summary>
    public const string BlankTypeName = "Type";

    /// <summary>
    /// The name of the root type when there is no better one.
    /// </summary>
    public const string DefaultRootName = "Root";

    /// <summary>
    /// Assigns the final name of all types reachable from <paramref name="root"/>. Identical types share the same name. <br />
    /// By default, types are only identical if they also have the same requested name.
    /// </summary>
    /// <param name="root">The root type. Its name is not changed.</param>
    /// <param name="rules">The rules of the target language.</param>
    /// <returns>The types that should be emitted. Each type comes before the ones first used by it.</returns>
    public static IReadOnlyList<InferredObject> AssignTypeNames(InferredObject root, LanguageRules rules)
    {
        var types = new List<InferredObject>() { root };
        var usedNames = new HashSet<string>(StringComparer.Ordinal) { rules.NormalizeTypeName(root.Name) };
        usedNames.UnionWith(rules.GetDerivedTypeNames(root.Name));

        var namesBySignature = new Dictionary<string, string>(StringComparer.Ordinal);
        var namesByStructure = new Dictionary<string, string>(StringComparer.Ordinal);

        AssignNestedNames(root);

        return types;

        void AssignNestedNames(InferredObject parent)
        {
            foreach (var nested in parent.Dependencies)
            {
                var structure = (rules.MergeIdenticalTypes) ? nested.Structure : null;

                if (namesBySignature.TryGetValue(nested.Signature, out var sharedName)
                    || (structure is not null && namesByStructure.TryGetValue(structure, out sharedName)))
                {
                    nested.Name = sharedName;
                    AddSharedName(nested, structure);
                    continue;
                }

                nested.Name = GetUniqueTypeName(nested.RequestedName, parent.Name, IsAvailable, rules);
                usedNames.Add(nested.Name);
                usedNames.UnionWith(rules.GetDerivedTypeNames(nested.Name));
                AddSharedName(nested, structure);
                types.Add(nested);

                AssignNestedNames(nested);
            }
        }

        bool IsAvailable(string name)
            => !usedNames.Contains(name) && !usedNames.Overlaps(rules.GetDerivedTypeNames(name)) && !rules.IsReservedNestedTypeName(name);

        void AddSharedName(InferredObject type, string? structure)
        {
            namesBySignature.TryAdd(type.Signature, type.Name);

            if (structure is not null)
                namesByStructure.TryAdd(structure, type.Name);
        }
    }

    /// <summary>
    /// Converts text to a valid name for the root type, with the default naming convention of nested types.
    /// </summary>
    /// <param name="text">The text, which can have any character.</param>
    /// <param name="rules">The rules of the target language.</param>
    /// <returns>The name of the type.</returns>
    public static string ToRootName(string text, LanguageRules rules)
    {
        // Some systems store accents as separate characters, which are not kept by the conversion.
        // Surrogates are not kept either, but they can't be normalized if they are not in pairs.
        var normalizedText = string.Concat(text.Select(x => (char.IsSurrogate(x)) ? ' ' : x)).Normalize();
        var name = ToTypeName(rules.GetDefaultTypeName(normalizedText), rules);

        return (rules.IsReservedTypeName(name))
            ? rules.AddTypeNamePrefix(DefaultRootName, name)
            : name;
    }

    /// <summary>
    /// Gets the names of the members of a type.
    /// </summary>
    /// <param name="type">The type. It must have been named beforehand.</param>
    /// <param name="rules">The rules of the target language.</param>
    /// <returns>The names in the same order as the members. They may have to be converted to identifiers.</returns>
    public static IReadOnlyList<string> GetMemberNames(InferredObject type, LanguageRules rules)
    {
        var isValid = rules.GetMemberNameValidator(type);

        return GetUniqueNames(
            type.Members.Select(x => rules.GetMemberName(x.JsonName)),
            rules.GetNumberedMemberPrefix,
            (index, name) => isValid(type.Members[index], name)
        );
    }

    /// <summary>
    /// Appends numbers, starting from 2, to the names that are repeated or not valid.
    /// </summary>
    /// <param name="names">The names.</param>
    /// <param name="prefixSelector">Gets the text that comes before the number of a name.</param>
    /// <param name="isValid">Checks if the name at the specified index is valid, regardless of the other names.</param>
    /// <returns>The unique names, in the same order. None of the numbered names is equal to one of the original <paramref name="names"/>.</returns>
    public static IReadOnlyList<string> GetUniqueNames(IEnumerable<string> names, Func<string, string> prefixSelector, Func<int, string, bool> isValid)
    {
        var result = names.ToArray();
        var usedNames = result.ToHashSet(StringComparer.Ordinal);
        var assignedNames = new HashSet<string>(StringComparer.Ordinal);

        for (var index = 0; index < result.Length; index++)
        {
            var name = result[index];

            if (isValid(index, name) && assignedNames.Add(name))
                continue;

            result[index] = AppendNumber(prefixSelector(name), x => !usedNames.Contains(x) && isValid(index, x));
            usedNames.Add(result[index]);
        }

        return result;
    }

    /// <summary>
    /// Checks if a name has no meaningful characters.
    /// </summary>
    /// <param name="name">The name to be checked.</param>
    /// <returns><see langword="true"/> if the name is empty or only has whitespace or underscores, <see langword="false"/> otherwise.</returns>
    public static bool IsBlank(string? name)
        => string.IsNullOrWhiteSpace(name) || name.All(x => x is '_');

    /// <summary>
    /// Fixes a requested type name that is blank or starts with a digit.
    /// </summary>
    /// <param name="requestedName">The requested name.</param>
    /// <param name="rules">The rules of the target language.</param>
    /// <returns>The type name, which can be reserved.</returns>
    private static string ToTypeName(string requestedName, LanguageRules rules)
    {
        return (IsBlank(requestedName)) ? BlankTypeName
            : (char.IsDigit(requestedName[0])) ? '_' + requestedName
            : rules.NormalizeTypeName(requestedName);
    }

    /// <summary>
    /// Gets a type name that is available.
    /// </summary>
    /// <param name="requestedName">The requested name.</param>
    /// <param name="parentName">The final name of the parent type.</param>
    /// <param name="isAvailable">Checks if a name is neither reserved nor in use.</param>
    /// <param name="rules">The rules of the target language.</param>
    /// <returns>The type name.</returns>
    private static string GetUniqueTypeName(string requestedName, string parentName, Func<string, bool> isAvailable, LanguageRules rules)
    {
        var name = ToTypeName(requestedName, rules);

        if (isAvailable(name))
            return name;

        var prefixedName = rules.AddTypeNamePrefix(parentName, name);

        return (isAvailable(prefixedName))
            ? prefixedName
            : AppendNumber(prefixedName, isAvailable);
    }

    /// <summary>
    /// Appends the first number, starting from 2, that makes <paramref name="name"/> available.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="isAvailable">Checks if a name is available.</param>
    /// <returns>The available name.</returns>
    private static string AppendNumber(string name, Func<string, bool> isAvailable)
    {
        var number = 2;

        while (!isAvailable(name + number))
            number++;

        return name + number;
    }
}
