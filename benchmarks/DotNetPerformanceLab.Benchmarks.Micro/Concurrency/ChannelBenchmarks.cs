namespace DotNetPerformanceLab.Benchmarks.Micro.Concurrency;

[MemoryDiagnoser]
public class ChannelBenchmarks
{
    private const int Capacity = 8;
    private int[] _input = [];

    [Params(16, 256)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _input = ParallelWorkload.CreateInput(Size);
        RuntimeEvidence.Record();
    }

    [Benchmark(Baseline = true)]
    public Task<ChannelBatchResult> Unbounded() => ChannelWorkload.RunAsync(_input, capacity: null, ChannelWorkload.Process);

    [Benchmark]
    public Task<ChannelBatchResult> Bounded() => ChannelWorkload.RunAsync(_input, Capacity, ChannelWorkload.Process);
}
