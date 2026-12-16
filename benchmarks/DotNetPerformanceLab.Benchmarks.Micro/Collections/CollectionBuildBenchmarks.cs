namespace DotNetPerformanceLab.Benchmarks.Micro.Collections;

[MemoryDiagnoser]
public class CollectionBuildBenchmarks
{
    private string[] _keys = [];

    [Params(16, 1024, 65536)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp() => _keys = MembershipWorkload.CreateKeys(Size);

    [Benchmark(Baseline = true)]
    public List<string> BuildList() => MembershipWorkload.BuildList(_keys);

    [Benchmark]
    public HashSet<string> BuildHashSet() => MembershipWorkload.BuildHashSet(_keys);
}
