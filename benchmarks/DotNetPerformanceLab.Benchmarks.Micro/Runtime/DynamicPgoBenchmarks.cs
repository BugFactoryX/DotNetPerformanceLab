namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

[MemoryDiagnoser]
public class DynamicPgoBenchmarks
{
    private int[] _input = [];
    private IRuntimeOperation[] _receivers = [];

    [Params(16, 256)]
    public int Size { get; set; }

    [Params(false, true)]
    public bool Polymorphic { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _input = SequenceWorkload.CreateInput(Size);
        _receivers = DispatchWorkload.CreateReceivers(Size, Polymorphic);
        CompilationRuntime.RecordConfiguredChild();
    }

    [Benchmark]
    public long Dispatch() => DispatchWorkload.SumAtCallSite(_input, _receivers);
}
