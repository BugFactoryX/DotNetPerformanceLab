namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

[MemoryDiagnoser]
public class TieredCompilationBenchmarks
{
    private int[] _input = [];

    [Params(16, 256)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _input = SequenceWorkload.CreateInput(Size);
        CompilationRuntime.RecordConfiguredChild();
    }

    [Benchmark]
    public long Sum() => TieredCompilationWorkload.Sum(_input);
}
