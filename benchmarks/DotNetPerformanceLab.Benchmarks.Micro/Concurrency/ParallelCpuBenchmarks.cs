namespace DotNetPerformanceLab.Benchmarks.Micro.Concurrency;

[MemoryDiagnoser]
public class ParallelCpuBenchmarks
{
    private const int Rounds = 256;
    private int[] _input = [];

    [Params(16, 512)]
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
    public long Sequential() => ParallelWorkload.Sequential(_input, Rounds);

    [Benchmark]
    public long ParallelForEach() => ParallelWorkload.ParallelForEach(_input, Rounds, Degree);
}
