namespace DotNetPerformanceLab.Benchmarks.Micro;

internal sealed record RunnerInfo(string Engine, string? EngineVersion, string TargetFramework, int RegisteredBenchmarks);
