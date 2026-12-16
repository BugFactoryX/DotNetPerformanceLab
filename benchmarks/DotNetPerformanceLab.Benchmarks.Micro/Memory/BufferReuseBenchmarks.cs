namespace DotNetPerformanceLab.Benchmarks.Micro.Memory;

[MemoryDiagnoser]
public class BufferReuseBenchmarks
{
    private byte[] _array = [];
    private byte[]? _leased;

    [Params(257, 131073)]
    public int Length { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _array = new byte[Length];
        _leased = ArrayPool<byte>.Shared.Rent(Length);
    }

    [GlobalCleanup]
    public void CleanUp()
    {
        if (_leased is { } buffer)
        {
            _leased = null;
            ArrayPool<byte>.Shared.Return(buffer, clearArray: true);
        }
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = BufferPoolWorkload.ReuseCount)]
    public long RetainedArray() => BufferPoolWorkload.ProcessRepeatedly(_array.AsSpan(0, Length));

    [Benchmark(OperationsPerInvoke = BufferPoolWorkload.ReuseCount)]
    public long RetainedLease() => BufferPoolWorkload.ProcessRepeatedly(_leased.AsSpan(0, Length));
}
