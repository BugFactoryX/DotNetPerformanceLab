namespace DotNetPerformanceLab.Core.Results;

internal sealed record ProcessBenchmarkSample(
    double ElapsedNs,
    int Operations,
    long? AllocatedBytes,
    int? Gen0,
    int? Gen1,
    int? Gen2,
    double? CpuNs = null,
    long? WorkingSetBytes = null);
