namespace DotNetPerformanceLab.Core.Results;

public sealed record BenchmarkMetric(
    string Group,
    string Unit,
    string Parameters,
    string Variant,
    bool Baseline,
    int Samples,
    int WarmupIterations,
    int MeasuredIterations,
    double MeanNs,
    double MedianNs,
    double? ErrorNs,
    double? StdDevNs,
    double? Ratio,
    long? AllocatedBytes,
    double? Gen0Per1000,
    double? Gen1Per1000,
    double? Gen2Per1000);
