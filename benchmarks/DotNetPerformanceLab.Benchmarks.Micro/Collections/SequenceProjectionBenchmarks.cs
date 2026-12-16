namespace DotNetPerformanceLab.Benchmarks.Micro.Collections;

[MemoryDiagnoser]
public class SequenceProjectionBenchmarks
{
    private int[] _input = [];

    [Params(16, 4096)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp() => _input = SequenceWorkload.CreateInput(Size);

    [Benchmark(Baseline = true)]
    public int[] ForLoop() => SequenceWorkload.ProjectWithFor(_input);

    [Benchmark]
    public int[] ForeachLoop() => SequenceWorkload.ProjectWithForeach(_input);

    [Benchmark]
    public int[] Linq() => SequenceWorkload.ProjectWithLinq(_input);
}
