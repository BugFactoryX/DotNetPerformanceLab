namespace DotNetPerformanceLab.Benchmarks.Micro.Memory;

[MemoryDiagnoser]
public class BufferLifecycleBenchmarks
{
    [Params(257, 131073)]
    public int Length { get; set; }

    [Params(1, BufferPoolWorkload.ReuseCount)]
    public int Repetitions { get; set; }

    [Benchmark(Baseline = true)]
    public long Allocate()
    {
        long total = 0;
        for (var pass = 0; pass < Repetitions; pass++)
        {
            total += BufferPoolWorkload.AllocateAndProcess(Length, (byte)(13 + pass));
        }

        return total;
    }

    [Benchmark]
    public long RentAndClearOnReturn()
    {
        long total = 0;
        for (var pass = 0; pass < Repetitions; pass++)
        {
            total += BufferPoolWorkload.RentAndProcess(ArrayPool<byte>.Shared, Length, (byte)(13 + pass));
        }

        return total;
    }
}
