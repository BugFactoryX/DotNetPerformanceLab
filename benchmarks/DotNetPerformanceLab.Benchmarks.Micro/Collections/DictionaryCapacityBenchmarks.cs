namespace DotNetPerformanceLab.Benchmarks.Micro.Collections;

[MemoryDiagnoser]
public class DictionaryCapacityBenchmarks
{
    private int[] _input = [];

    [Params(16, 4100)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp() => _input = SequenceWorkload.CreateInput(Size);

    [Benchmark(Baseline = true)]
    public Dictionary<int, int> DefaultCapacity() => CapacityWorkload.BuildDictionary(_input, presize: false);

    [Benchmark]
    public Dictionary<int, int> Presized() => CapacityWorkload.BuildDictionary(_input, presize: true);
}
