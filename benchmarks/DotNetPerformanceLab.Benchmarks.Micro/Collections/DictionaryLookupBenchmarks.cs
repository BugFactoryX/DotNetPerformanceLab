namespace DotNetPerformanceLab.Benchmarks.Micro.Collections;

[MemoryDiagnoser]
public class DictionaryLookupBenchmarks
{
    private Dictionary<string, int> _dictionary = new(StringComparer.Ordinal);
    private FrozenDictionary<string, int> _frozen = FrozenDictionary<string, int>.Empty;
    private ImmutableDictionary<string, int> _immutable = ImmutableDictionary<string, int>.Empty;
    private string _probe = string.Empty;

    [Params(16, 4096)]
    public int Size { get; set; }

    [Params(false, true)]
    public bool Hit { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        var keys = MembershipWorkload.CreateKeys(Size);
        var entries = DictionaryLookupWorkload.CreateEntries(keys);
        _dictionary = DictionaryLookupWorkload.BuildDictionary(entries);
        _frozen = DictionaryLookupWorkload.BuildFrozen(entries);
        _immutable = DictionaryLookupWorkload.BuildImmutable(entries);
        _probe = Hit ? new string(keys[Size / 2].AsSpan()) : FormattableString.Invariant($"key-{Size:D8}");
    }

    [Benchmark(Baseline = true)]
    public int? Dictionary() => DictionaryLookupWorkload.Lookup(_dictionary, _probe);

    [Benchmark]
    public int? Frozen() => DictionaryLookupWorkload.Lookup(_frozen, _probe);

    [Benchmark]
    public int? Immutable() => DictionaryLookupWorkload.Lookup(_immutable, _probe);
}
