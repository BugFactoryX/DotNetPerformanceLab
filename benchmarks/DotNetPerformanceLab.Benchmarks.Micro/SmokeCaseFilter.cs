namespace DotNetPerformanceLab.Benchmarks.Micro;

internal sealed class SmokeCaseFilter : IFilter
{
    public bool Predicate(BenchmarkCase benchmarkCase)
    {
        return benchmarkCase.Parameters.Items.All(parameter => (parameter.Name, parameter.Value) switch
        {
            ("Size", 16 or 8) or ("Hit", true) or ("HitPercent", 50) or ("FragmentLength", 4) => true,
            ("Length", 257) or ("Repetitions", 1) or ("MethodName", nameof(InvocationWorkload.Mix)) => true,
            ("Allocations", 64) or ("BufferBytes", 4096) or ("Steps", 1) or ("Degree", 2) or
                ("UpdatesPerWorker", 128) or ("SharedCounter", true) => true,
            ("Polymorphic", false or true) => true,
            ("Shape", DataShape.Dto) or ("Unicode", false) or ("FileBytes", 4096) => true,
            _ => false
        });
    }
}
