namespace DotNetPerformanceLab.Workloads.GarbageCollection;

public sealed class AllocationCell(int value)
{
    public int Value { get; set; } = value;
}
