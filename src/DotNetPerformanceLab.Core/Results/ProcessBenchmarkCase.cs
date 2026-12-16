namespace DotNetPerformanceLab.Core.Results;

internal sealed record ProcessBenchmarkCase(
    string Group,
    string Parameters,
    string Variant,
    bool Baseline,
    bool PerOperation,
    IReadOnlyList<ProcessBenchmarkSample> Samples);
