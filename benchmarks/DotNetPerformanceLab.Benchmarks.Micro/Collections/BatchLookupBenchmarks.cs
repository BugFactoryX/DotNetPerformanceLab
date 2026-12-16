namespace DotNetPerformanceLab.Benchmarks.Micro.Collections;

[MemoryDiagnoser]
public class BatchLookupBenchmarks
{
    private List<string> _list = [];
    private HashSet<string> _set = new(StringComparer.Ordinal);
    private string[] _probes = [];

    [Params(16, 1024, 65536)]
    public int Size { get; set; }

    [Params(0, 50, 100)]
    public int HitPercent { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        var keys = MembershipWorkload.CreateKeys(Size);
        _list = MembershipWorkload.BuildList(keys);
        _set = MembershipWorkload.BuildHashSet(keys);
        _probes = MembershipWorkload.CreateProbes(keys, HitPercent);
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = MembershipWorkload.BatchSize)]
    public int ListContains() => MembershipWorkload.CountListHits(_list, _probes);

    [Benchmark(OperationsPerInvoke = MembershipWorkload.BatchSize)]
    public int HashSetContains() => MembershipWorkload.CountHashSetHits(_set, _probes);
}
