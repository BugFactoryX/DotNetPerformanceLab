namespace DotNetPerformanceLab.Benchmarks.Micro.Memory;

[MemoryDiagnoser]
public class ScratchBufferBenchmarks
{
    [Params(16, ScratchBufferWorkload.MaxStackLength)]
    public int Size { get; set; }

    [Benchmark(Baseline = true)]
    public long HeapArray() => ScratchBufferWorkload.UseHeapArray(Size);

    [Benchmark]
    public long HeapSpan() => ScratchBufferWorkload.UseHeapSpan(Size);

    [Benchmark]
    public long StackSpan() => ScratchBufferWorkload.UseStackSpan(Size);
}
