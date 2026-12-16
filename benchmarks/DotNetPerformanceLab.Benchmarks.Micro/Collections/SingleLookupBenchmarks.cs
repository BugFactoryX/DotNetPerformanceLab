namespace DotNetPerformanceLab.Benchmarks.Micro.Collections;

[MemoryDiagnoser]
public class SingleLookupBenchmarks
{
    private List<string> _list = [];
    private HashSet<string> _set = new(StringComparer.Ordinal);
    private string _probe = string.Empty;

    [Params(16, 1024, 65536)]
    public int Size { get; set; }

    [Params(false, true)]
    public bool Hit { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        var keys = MembershipWorkload.CreateKeys(Size);
        _list = MembershipWorkload.BuildList(keys);
        _set = MembershipWorkload.BuildHashSet(keys);
        _probe = Hit ? new string(keys[Size / 2].AsSpan()) : FormattableString.Invariant($"key-{Size:D8}");
    }

    [Benchmark(Baseline = true)]
    public bool ListContains() => _list.Contains(_probe);

    [Benchmark]
    public bool HashSetContains() => _set.Contains(_probe);
}
