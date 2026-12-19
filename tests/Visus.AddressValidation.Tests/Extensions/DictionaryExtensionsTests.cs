namespace Visus.AddressValidation.Tests.Extensions;

using AddressValidation.Extensions;

internal sealed class DictionaryExtensionsTests
{
    [Test]
    public void Merge_ConcreteDictionary_AddsMissingKeysAndKeepsExistingValues()
    {
        Dictionary<string, int> source = new(StringComparer.Ordinal)
        {
            ["a"] = 1,
        };

        Dictionary<string, int> other = new(StringComparer.Ordinal)
        {
            ["a"] = 100,
            ["b"] = 2,
        };

        source.Merge(other);

        source.Should().BeEquivalentTo(new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["a"] = 1,
            ["b"] = 2,
        });
    }

    [Test]
    public void Merge_NonDictionaryImplementation_AddsMissingKeysAndKeepsExistingValues()
    {
        SortedDictionary<string, int> source = new(StringComparer.Ordinal)
        {
            ["a"] = 1,
        };

        Dictionary<string, int> other = new(StringComparer.Ordinal)
        {
            ["a"] = 100,
            ["b"] = 2,
        };

        source.Merge(other);

        source.Should().BeEquivalentTo(new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["a"] = 1,
            ["b"] = 2,
        });
    }

    [Test]
    public void Merge_NullDictionary_ThrowsArgumentNullException()
    {
        Dictionary<string, int> source = new(StringComparer.Ordinal);

        Action act = () => source.Merge(null!);

        act.Should().Throw<ArgumentNullException>().WithParameterName("dictionary");
    }

    [Test]
    public void Merge_NullSource_ThrowsArgumentNullException()
    {
        IDictionary<string, int> source = null!;

        Action act = () => source.Merge(new Dictionary<string, int>(StringComparer.Ordinal));

        act.Should().Throw<ArgumentNullException>().WithParameterName("source");
    }
}
