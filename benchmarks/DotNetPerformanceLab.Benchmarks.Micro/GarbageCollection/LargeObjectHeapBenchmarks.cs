namespace DotNetPerformanceLab.Benchmarks.Micro.GarbageCollection;

[MemoryDiagnoser]
public class LargeObjectHeapBenchmarks
{
    private const int MaximumBufferBytes = 131072;
    private byte[] _retained = [];

    [Params(4096, 84960, 85008, MaximumBufferBytes)]
    public int BufferBytes { get; set; }

    [GlobalSetup(Target = nameof(AllocateRepeatedly))]
    public void SetUpAllocation()
    {
        var sample = CreateBuffer();
        RecordPlacement(sample);
    }

    [GlobalSetup(Target = nameof(Reuse))]
    public void SetUpReuse()
    {
        _retained = CreateBuffer();
        RecordPlacement(_retained);
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = BufferPoolWorkload.ReuseCount)]
    public long AllocateRepeatedly() => BufferPoolWorkload.AllocateRepeatedly(BufferBytes);

    [Benchmark(OperationsPerInvoke = BufferPoolWorkload.ReuseCount)]
    public long Reuse() => BufferPoolWorkload.ProcessRepeatedly(_retained);

    private byte[] CreateBuffer()
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(BufferBytes, MaximumBufferBytes);
        return new byte[BufferBytes];
    }

    private static void RecordPlacement(byte[] buffer)
    {
        Console.WriteLine(FormattableString.Invariant(
            $"ETAP4-AllocationPlacement payloadBytes={buffer.Length} immediateGeneration={GC.GetGeneration(buffer)}"));
        RuntimeEvidence.Record();
    }
}
