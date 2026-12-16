namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

internal sealed class InstructionSetFilter : IFilter
{
    public bool Predicate(BenchmarkCase benchmarkCase)
    {
        if (benchmarkCase.Descriptor.Type != typeof(VectorAggregationBenchmarks))
        {
            return true;
        }

        return benchmarkCase.Descriptor.WorkloadMethod.Name switch
        {
            nameof(VectorAggregationBenchmarks.NumericsVector) => VectorAggregationWorkload.SupportsVector,
            nameof(VectorAggregationBenchmarks.Intrinsic128) => VectorAggregationWorkload.SupportsVector128,
            nameof(VectorAggregationBenchmarks.Intrinsic256) => VectorAggregationWorkload.SupportsVector256,
            _ => true
        };
    }
}
