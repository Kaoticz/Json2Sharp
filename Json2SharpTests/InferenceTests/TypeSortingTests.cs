using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Emitters.Rust;
using Json2SharpLib.Models.LanguageOptions;
using System.Text.Json;

namespace Json2SharpTests.InferenceTests;

public sealed class TypeSortingTests
{
    [Theory]
    [InlineData("""{"x":1}""", false, "Root")]
    [InlineData("""{"a":{"b":{"c":{"x":1}}}}""", false, "C", "B", "A", "Root")]
    // Containers
    [InlineData("""{"a":[[{"b":{"1":{"x":1}}}]]}""", false, "BItem", "AItem", "Root")]
    // A shared type that is first used by a type that comes before another one that also needs it
    [InlineData("""{"a":{"tag":{"x":1}},"b":{"tag":{"x":2}}}""", false, "Tag", "B", "A", "Root")]
    // A shared type that is used at different depths
    [InlineData("""{"tag":{"x":1},"a":{"b":{"tag":{"x":2}}}}""", false, "Tag", "B", "A", "Root")]
    [InlineData("""{"a":{"b":{"tag":{"x":2}}},"tag":{"x":1}}""", false, "Tag", "B", "A", "Root")]
    // Types that are only shared because they were merged
    [InlineData("""{"first":{"x":1},"a":{"b":{"second":{"x":2}}}}""", true, "First", "B", "A", "Root")]
    internal void SortTest(string input, bool mergeIdenticalTypes, params string[] expectedNames)
    {
        var rules = new RustRules(new Json2SharpRustOptions() { MergeIdenticalTypes = mergeIdenticalTypes });
        var shape = new JsonShape(rules);
        shape.Add(JsonElement.Parse(input));

        var types = TypeNaming.AssignTypeNames(shape.ToObject("Root")!, rules);
        var sortedTypes = TypeSorting.SortByDependency(types);
        var sortedNames = sortedTypes.Select(x => x.Name).ToList();

        Assert.Equal(expectedNames, sortedNames);
        Assert.Equal(types.Count, sortedTypes.Count);
        Assert.All(sortedTypes, x => Assert.All(x.Dependencies, y => Assert.True(sortedNames.IndexOf(y.Name) < sortedNames.IndexOf(x.Name))));
    }
}
