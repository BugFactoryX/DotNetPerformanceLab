namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class DictionaryLookupWorkloadTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    [InlineData(4096)]
    public void MapsPreserveEntriesAndReturnTheSameProbeResults(int size)
    {
        var keys = MembershipWorkload.CreateKeys(size);
        var entries = DictionaryLookupWorkload.CreateEntries(keys);
        var expected = entries.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        var probes = MembershipWorkload.CreateProbes(keys, size == 0 ? 0 : 50);
        var dictionary = DictionaryLookupWorkload.BuildDictionary(entries);
        var frozen = DictionaryLookupWorkload.BuildFrozen(entries);
        var immutable = DictionaryLookupWorkload.BuildImmutable(entries);

        Assert.Equal(size, dictionary.Count);
        Assert.Equal(size, frozen.Count);
        Assert.Equal(size, immutable.Count);
        foreach (var (key, value) in entries)
        {
            Assert.Equal(value, DictionaryLookupWorkload.Lookup(dictionary, key));
            Assert.Equal(value, DictionaryLookupWorkload.Lookup(frozen, key));
            Assert.Equal(value, DictionaryLookupWorkload.Lookup(immutable, key));
        }

        foreach (var probe in probes)
        {
            int? match = expected.TryGetValue(probe, out var value) ? value : null;
            Assert.Equal(match, DictionaryLookupWorkload.Lookup(dictionary, probe));
            Assert.Equal(match, DictionaryLookupWorkload.Lookup(frozen, probe));
            Assert.Equal(match, DictionaryLookupWorkload.Lookup(immutable, probe));
        }

        var sum = probes.Sum(probe => (long)expected.GetValueOrDefault(probe));
        Assert.Equal(sum, DictionaryLookupWorkload.SumMatches(dictionary, probes));
        Assert.Equal(sum, DictionaryLookupWorkload.SumMatches(frozen, probes));
        Assert.Equal(sum, DictionaryLookupWorkload.SumMatches(immutable, probes));
    }

    [Fact]
    public void OrdinalLookupsDistinguishCasingAndZeroFromAMiss()
    {
        KeyValuePair<string, int>[] entries = [new("Key", 0), new("key", -5)];
        var dictionary = DictionaryLookupWorkload.BuildDictionary(entries);
        var frozen = DictionaryLookupWorkload.BuildFrozen(entries);
        var immutable = DictionaryLookupWorkload.BuildImmutable(entries);

        Assert.Equal(0, DictionaryLookupWorkload.Lookup(dictionary, "Key"));
        Assert.Equal(0, DictionaryLookupWorkload.Lookup(frozen, "Key"));
        Assert.Equal(0, DictionaryLookupWorkload.Lookup(immutable, "Key"));
        Assert.Equal(-5, DictionaryLookupWorkload.Lookup(dictionary, "key"));
        Assert.Equal(-5, DictionaryLookupWorkload.Lookup(frozen, "key"));
        Assert.Equal(-5, DictionaryLookupWorkload.Lookup(immutable, "key"));
        Assert.Null(DictionaryLookupWorkload.Lookup(dictionary, "KEY"));
        Assert.Null(DictionaryLookupWorkload.Lookup(frozen, "KEY"));
        Assert.Null(DictionaryLookupWorkload.Lookup(immutable, "KEY"));
    }
}
