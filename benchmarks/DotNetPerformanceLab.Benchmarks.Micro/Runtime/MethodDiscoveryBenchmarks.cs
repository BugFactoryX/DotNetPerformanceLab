namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

[MemoryDiagnoser]
public class MethodDiscoveryBenchmarks
{
    [Params(nameof(InvocationWorkload.Mix), nameof(InvocationWorkload.Offset))]
    public string MethodName { get; set; } = nameof(InvocationWorkload.Mix);

    [Benchmark(Baseline = true)]
    public MethodInfo ByName() => InvocationWorkload.ResolveByName(MethodName);

    [Benchmark]
    public MethodInfo BySignature() => InvocationWorkload.ResolveBySignature(MethodName);
}
