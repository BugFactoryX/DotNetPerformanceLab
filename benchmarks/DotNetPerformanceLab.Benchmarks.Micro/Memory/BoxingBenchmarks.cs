namespace DotNetPerformanceLab.Benchmarks.Micro.Memory;

[MemoryDiagnoser]
public class BoxingBenchmarks
{
    private NumericSample[] _input = [];

    [Params(16, 512)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp() => _input = BoxingWorkload.CreateInput(Size);

    [Benchmark(Baseline = true)]
    public long ValueType() => BoxingWorkload.SumValues(_input);

    [Benchmark]
    public long ConstrainedGeneric() => BoxingWorkload.SumGenerically(_input);

    [Benchmark]
    public long BoxAndUnbox() => BoxingWorkload.SumWithUnboxing(_input);

    [Benchmark]
    public long BoxToInterface() => BoxingWorkload.SumThroughInterface(_input);
}
