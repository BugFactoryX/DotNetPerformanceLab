namespace DotNetPerformanceLab.Workloads.Collections;

public static class DictionaryLookupWorkload
{
    public static KeyValuePair<string, int>[] CreateEntries(string[] keys)
    {
        var entries = new KeyValuePair<string, int>[keys.Length];
        for (var index = 0; index < keys.Length; index++)
        {
            entries[index] = new KeyValuePair<string, int>(keys[index], index + 1);
        }

        return entries;
    }

    public static Dictionary<string, int> BuildDictionary(KeyValuePair<string, int>[] entries) =>
        new(entries, StringComparer.Ordinal);

    public static FrozenDictionary<string, int> BuildFrozen(KeyValuePair<string, int>[] entries) =>
        entries.ToFrozenDictionary(StringComparer.Ordinal);

    public static ImmutableDictionary<string, int> BuildImmutable(KeyValuePair<string, int>[] entries) =>
        entries.ToImmutableDictionary(StringComparer.Ordinal);

    public static int? Lookup(Dictionary<string, int> map, string probe) =>
        map.TryGetValue(probe, out var value) ? value : null;

    public static int? Lookup(FrozenDictionary<string, int> map, string probe) =>
        map.TryGetValue(probe, out var value) ? value : null;

    public static int? Lookup(ImmutableDictionary<string, int> map, string probe) =>
        map.TryGetValue(probe, out var value) ? value : null;

    public static long SumMatches(Dictionary<string, int> map, string[] probes)
    {
        long sum = 0;
        foreach (var probe in probes)
        {
            if (map.TryGetValue(probe, out var value))
            {
                sum += value;
            }
        }

        return sum;
    }

    public static long SumMatches(FrozenDictionary<string, int> map, string[] probes)
    {
        long sum = 0;
        foreach (var probe in probes)
        {
            if (map.TryGetValue(probe, out var value))
            {
                sum += value;
            }
        }

        return sum;
    }

    public static long SumMatches(ImmutableDictionary<string, int> map, string[] probes)
    {
        long sum = 0;
        foreach (var probe in probes)
        {
            if (map.TryGetValue(probe, out var value))
            {
                sum += value;
            }
        }

        return sum;
    }
}
