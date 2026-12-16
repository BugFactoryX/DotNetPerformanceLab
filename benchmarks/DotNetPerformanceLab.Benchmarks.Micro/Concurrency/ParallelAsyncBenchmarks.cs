namespace DotNetPerformanceLab.Benchmarks.Micro.Concurrency;

[MemoryDiagnoser]
public class ParallelAsyncBenchmarks
{
    private int[] _input = [];

    [Params(16, 64)]
    public int Size { get; set; }

    [Params(2, 4)]
    public int Degree { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _input = ParallelWorkload.CreateInput(Size);
        RuntimeEvidence.Record();
    }

    [Benchmark(Baseline = true)]
    public Task<long> Sequential() => ParallelWorkload.SequentialAsync(_input);

    [Benchmark]
    public Task<long> ParallelForEachAsync() => ParallelWorkload.ParallelForEachAsync(_input, Degree);
}
