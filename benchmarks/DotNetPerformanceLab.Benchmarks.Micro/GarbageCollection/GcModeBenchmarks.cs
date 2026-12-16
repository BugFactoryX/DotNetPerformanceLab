namespace DotNetPerformanceLab.Benchmarks.Micro.GarbageCollection;

[MemoryDiagnoser]
public class GcModeBenchmarks
{
    private AllocationCell[] _roots = [];

    [Params(64, AllocationLifetimeWorkload.MaxAllocations)]
    public int Allocations { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        RuntimeEvidence.CheckGcMode();
        _roots = AllocationLifetimeWorkload.CreateSlots(AllocationLifetimeWorkload.RetainedSlots);
    }

    [Benchmark]
    public long Allocate() => AllocationLifetimeWorkload.Allocate(Allocations, _roots);
}
