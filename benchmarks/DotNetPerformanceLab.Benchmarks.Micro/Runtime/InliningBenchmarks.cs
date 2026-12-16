namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

[MemoryDiagnoser]
public class InliningBenchmarks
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

    [Benchmark(Baseline = true)]
    public long NoInlining() => DispatchWorkload.SumWithoutInlining(_input);

    [Benchmark]
    public long AggressiveInlining() => DispatchWorkload.SumWithInlineHint(_input);
}
