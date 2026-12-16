namespace DotNetPerformanceLab.Benchmarks.Micro.GarbageCollection;

[MemoryDiagnoser]
public class AllocationLifetimeBenchmarks
{
    private AllocationCell[] _short = [];
    private AllocationCell[] _retained = [];
    private AllocationCell[] _reused = [];

    [Params(64, AllocationLifetimeWorkload.MaxAllocations)]
    public int Allocations { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _short = AllocationLifetimeWorkload.CreateSlots(1);
        _retained = AllocationLifetimeWorkload.CreateSlots(AllocationLifetimeWorkload.RetainedSlots);
        _reused = AllocationLifetimeWorkload.CreateSlots(AllocationLifetimeWorkload.RetainedSlots);
        RuntimeEvidence.Record();
    }

    [Benchmark(Baseline = true)]
    public long ShortLifetime() => AllocationLifetimeWorkload.Allocate(Allocations, _short);

    [Benchmark]
    public long RetainedRing() => AllocationLifetimeWorkload.Allocate(Allocations, _retained);

    [Benchmark]
    public long ReusedRing() => AllocationLifetimeWorkload.Reuse(Allocations, _reused);

    [GlobalCleanup(Target = nameof(ShortLifetime))]
    public void ObserveShortLifetime() => ObserveRoots(_short);

    [GlobalCleanup(Target = nameof(RetainedRing))]
    public void ObserveRetainedRing() => ObserveRoots(_retained);

    [GlobalCleanup(Target = nameof(ReusedRing))]
    public void ObserveReusedRing() => ObserveRoots(_reused);

    private static void ObserveRoots(AllocationCell[] roots)
    {
        var generations = new int[GC.MaxGeneration + 1];
        foreach (var root in roots)
        {
            generations[GC.GetGeneration(root)]++;
        }

        Console.WriteLine(FormattableString.Invariant(
            $"ETAP4-Lifetime roots={roots.Length} gen0={generations[0]} gen1={generations[1]} gen2={generations[2]}"));
    }
}
