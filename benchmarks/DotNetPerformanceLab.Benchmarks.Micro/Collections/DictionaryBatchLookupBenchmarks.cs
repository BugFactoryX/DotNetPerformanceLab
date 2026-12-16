namespace DotNetPerformanceLab.Benchmarks.Micro.Collections;

[MemoryDiagnoser]
public class DictionaryBatchLookupBenchmarks
{
    private Dictionary<string, int> _dictionary = new(StringComparer.Ordinal);
    private FrozenDictionary<string, int> _frozen = FrozenDictionary<string, int>.Empty;
    private ImmutableDictionary<string, int> _immutable = ImmutableDictionary<string, int>.Empty;
    private string[] _probes = [];

    [Params(16, 4096)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        var keys = MembershipWorkload.CreateKeys(Size);
        var entries = DictionaryLookupWorkload.CreateEntries(keys);
        _dictionary = DictionaryLookupWorkload.BuildDictionary(entries);
        _frozen = DictionaryLookupWorkload.BuildFrozen(entries);
        _immutable = DictionaryLookupWorkload.BuildImmutable(entries);
        _probes = MembershipWorkload.CreateProbes(keys, hitPercent: 50);
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = MembershipWorkload.BatchSize)]
    public long Dictionary() => DictionaryLookupWorkload.SumMatches(_dictionary, _probes);

    [Benchmark(OperationsPerInvoke = MembershipWorkload.BatchSize)]
    public long Frozen() => DictionaryLookupWorkload.SumMatches(_frozen, _probes);

    [Benchmark(OperationsPerInvoke = MembershipWorkload.BatchSize)]
    public long Immutable() => DictionaryLookupWorkload.SumMatches(_immutable, _probes);
}
