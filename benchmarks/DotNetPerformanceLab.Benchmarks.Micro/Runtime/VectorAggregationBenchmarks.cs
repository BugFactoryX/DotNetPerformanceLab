namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

[MemoryDiagnoser]
public class VectorAggregationBenchmarks
{
    private int[] _input = [];

    [Params(16, 1031, 32771)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _input = VectorAggregationWorkload.CreateInput(Size);
        CompilationRuntime.RecordInstructionSets();
    }

    [Benchmark(Baseline = true)]
    public long Scalar() => VectorAggregationWorkload.SumScalar(_input);

    [Benchmark]
    public long NumericsVector() => VectorAggregationWorkload.SumVector(_input);

    [Benchmark]
    public long Intrinsic128() => VectorAggregationWorkload.SumVector128(_input);

    [Benchmark]
    public long Intrinsic256() => VectorAggregationWorkload.SumVector256(_input);
}
