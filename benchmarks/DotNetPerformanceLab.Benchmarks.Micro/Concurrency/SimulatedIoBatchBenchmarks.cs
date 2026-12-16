namespace DotNetPerformanceLab.Benchmarks.Micro.Concurrency;

[MemoryDiagnoser]
public class SimulatedIoBatchBenchmarks
{
    private const int ConcurrencyLimit = 4;
    private int[] _input = [];

    [Params(16, 64)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _input = ParallelWorkload.CreateInput(Size);
        RuntimeEvidence.Record();
    }

    [Benchmark(Baseline = true)]
    public Task<long> Sequential() => BatchSchedulingWorkload.SequentialAsync(_input, CompletionWorkload.SimulateIoAsync);

    [Benchmark]
    public Task<long> WhenAll() => BatchSchedulingWorkload.ConcurrentAsync(_input, CompletionWorkload.SimulateIoAsync);

    [Benchmark]
    public Task<long> Bounded() => BatchSchedulingWorkload.BoundedAsync(_input, CompletionWorkload.SimulateIoAsync, ConcurrencyLimit);
}
