namespace DotNetPerformanceLab.Core.Results;

public sealed record BenchmarkResults(BenchmarkEnvironment Environment, IReadOnlyList<BenchmarkMetric> Metrics);
