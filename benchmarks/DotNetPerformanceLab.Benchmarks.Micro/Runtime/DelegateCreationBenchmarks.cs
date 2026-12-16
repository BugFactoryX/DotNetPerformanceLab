namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

[MemoryDiagnoser]
public class DelegateCreationBenchmarks
{
    private MethodInfo _method = null!;

    [Params(nameof(InvocationWorkload.Mix), nameof(InvocationWorkload.Offset))]
    public string MethodName { get; set; } = nameof(InvocationWorkload.Mix);

    [GlobalSetup]
    public void SetUp() => _method = InvocationWorkload.ResolveBySignature(MethodName);

    [Benchmark(Baseline = true)]
    public Func<int, int> CreateDelegate() => InvocationWorkload.BindDelegate(_method);

    [Benchmark]
    public Func<int, int> CompileExpression() => InvocationWorkload.CompileExpression(_method);
}
