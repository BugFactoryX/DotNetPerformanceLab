namespace DotNetPerformanceLab.Benchmarks.Micro.Collections;

[MemoryDiagnoser]
public class ListCapacityBenchmarks
{
    private int[] _input = [];

    [Params(16, 4100)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp() => _input = SequenceWorkload.CreateInput(Size);

    [Benchmark(Baseline = true)]
    public List<int> DefaultCapacity() => CapacityWorkload.BuildList(_input, presize: false);

    [Benchmark]
    public List<int> Presized() => CapacityWorkload.BuildList(_input, presize: true);
}
