namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

[MemoryDiagnoser]
public class InvocationBatchBenchmarks
{
    private int[] _input = [];
    private MethodInfo _method = null!;
    private Func<int, int> _delegate = null!;
    private Func<int, int> _expression = null!;

    [Params(16, 256)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _input = SequenceWorkload.CreateInput(Size);
        _method = InvocationWorkload.ResolveBySignature(nameof(InvocationWorkload.Mix));
        _delegate = InvocationWorkload.BindDelegate(_method);
        _expression = InvocationWorkload.CompileExpression(_method);
    }

    [Benchmark(Baseline = true)]
    public long Direct() => InvocationWorkload.SumDirect(_input);

    [Benchmark]
    public long ReflectionWithLookup() => InvocationWorkload.SumWithLookup(_input);

    [Benchmark]
    public long CachedReflection() => InvocationWorkload.SumWithReflection(_input, _method);

    [Benchmark]
    public long Delegate() => InvocationWorkload.SumWithDelegate(_input, _delegate);

    [Benchmark]
    public long CompiledExpression() => InvocationWorkload.SumWithDelegate(_input, _expression);
}
