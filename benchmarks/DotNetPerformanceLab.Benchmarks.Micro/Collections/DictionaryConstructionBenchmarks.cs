namespace DotNetPerformanceLab.Benchmarks.Micro.Collections;

[MemoryDiagnoser]
public class DictionaryConstructionBenchmarks
{
    private KeyValuePair<string, int>[] _entries = [];

    [Params(16, 4096)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp() => _entries = DictionaryLookupWorkload.CreateEntries(MembershipWorkload.CreateKeys(Size));

    [Benchmark(Baseline = true)]
    public Dictionary<string, int> Dictionary() => DictionaryLookupWorkload.BuildDictionary(_entries);

    [Benchmark]
    public FrozenDictionary<string, int> Frozen() => DictionaryLookupWorkload.BuildFrozen(_entries);

    [Benchmark]
    public ImmutableDictionary<string, int> Immutable() => DictionaryLookupWorkload.BuildImmutable(_entries);
}
