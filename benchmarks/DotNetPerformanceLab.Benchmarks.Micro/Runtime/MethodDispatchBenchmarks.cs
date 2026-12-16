namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

[MemoryDiagnoser]
public class MethodDispatchBenchmarks
{
    private int[] _input = [];
    private readonly PrimaryRuntimeOperation _direct = new();
    private RuntimeOperation _virtual = null!;

    [Params(16, 256)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _input = SequenceWorkload.CreateInput(Size);
        _virtual = DispatchWorkload.CreateReceiver(alternate: true);
        CompilationRuntime.RecordConfiguredChild();
    }

    [Benchmark(Baseline = true)]
    public long Direct() => DispatchWorkload.SumDirect(_input, _direct);

    [Benchmark]
    public long Static() => DispatchWorkload.SumStatic(_input);

    [Benchmark]
    public long Virtual() => DispatchWorkload.SumVirtual(_input, _virtual);

    [Benchmark]
    public long Interface() => DispatchWorkload.SumInterface(_input, _virtual);

    [Benchmark]
    public long Generic() => DispatchWorkload.SumGeneric(_input, new ValueRuntimeOperation());
}
