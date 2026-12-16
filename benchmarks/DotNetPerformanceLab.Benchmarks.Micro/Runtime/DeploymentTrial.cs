namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

internal sealed record DeploymentTrial(ProcessBenchmarkSample Startup, ProcessBenchmarkSample Steady, string Runtime, bool DynamicCode);
