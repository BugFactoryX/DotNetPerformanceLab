namespace DotNetPerformanceLab.RuntimeProbe;

internal readonly record struct ProbeCounters(long Allocated, int Gen0, int Gen1, int Gen2)
{
    public static ProbeCounters Read() =>
        new(GC.GetAllocatedBytesForCurrentThread(), GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2));

    public ProbeCounters ChangesSince(ProbeCounters start) =>
        new(Allocated - start.Allocated, Gen0 - start.Gen0, Gen1 - start.Gen1, Gen2 - start.Gen2);
}
