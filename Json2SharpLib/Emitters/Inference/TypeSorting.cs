namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Contains methods that define the order generated types are emitted in.
/// </summary>
internal static class TypeSorting
{
    /// <summary>
    /// Sorts types so that each one comes after all types it refers to.
    /// </summary>
    /// <param name="types">The types, starting with the root. They must have been named beforehand.</param>
    /// <returns>The sorted types.</returns>
    public static IReadOnlyList<InferredObject> SortByDependency(IReadOnlyList<InferredObject> types)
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
