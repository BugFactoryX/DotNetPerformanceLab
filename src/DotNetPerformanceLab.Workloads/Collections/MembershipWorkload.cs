namespace DotNetPerformanceLab.Workloads.Collections;

public static class MembershipWorkload
{
    public const int BatchSize = 64;

    public static string[] CreateKeys(int size)
    {
        var keys = new string[size];
        for (var index = 0; index < keys.Length; index++)
        {
            keys[index] = FormattableString.Invariant($"key-{index:D8}");
        }

        return keys;
    }

    public static string[] CreateProbes(string[] keys, int hitPercent)
    {
        var hitCount = BatchSize * hitPercent / 100;
        var probes = new string[BatchSize];
        for (var index = 0; index < probes.Length; index++)
        {
            // The permutation spreads hits and misses through the same deterministic batch.
            var position = (index * 17) % BatchSize;
            probes[index] = position < hitCount
                ? new string(keys[(int)((long)position * keys.Length / hitCount)].AsSpan())
                : FormattableString.Invariant($"key-{(long)keys.Length + position:D8}");
        }

        return probes;
    }

    public static List<string> BuildList(string[] keys) => new(keys);

    public static HashSet<string> BuildHashSet(string[] keys) => new(keys, StringComparer.Ordinal);

    public static int CountListHits(List<string> keys, string[] probes)
    {
        var hits = 0;
        foreach (var probe in probes)
        {
            if (keys.Contains(probe))
            {
                hits++;
            }
        }

        return hits;
    }

    public static int CountHashSetHits(HashSet<string> keys, string[] probes)
    {
        var hits = 0;
        foreach (var probe in probes)
        {
            if (keys.Contains(probe))
            {
                hits++;
            }
        }

        return hits;
    }
}
