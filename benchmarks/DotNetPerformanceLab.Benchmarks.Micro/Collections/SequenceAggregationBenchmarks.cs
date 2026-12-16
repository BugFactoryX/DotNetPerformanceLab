namespace DotNetPerformanceLab.Benchmarks.Micro.Collections;

[MemoryDiagnoser]
public class SequenceAggregationBenchmarks
{
    private int[] _input = [];

    [Params(16, 4096)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp() => _input = SequenceWorkload.CreateInput(Size);

    [Benchmark(Baseline = true)]
    public long ForLoop() => SequenceWorkload.SumWithFor(_input);

    [Benchmark]
    public long ForeachLoop() => SequenceWorkload.SumWithForeach(_input);

    [Benchmark]
    public long Linq() => SequenceWorkload.SumWithLinq(_input);
}
