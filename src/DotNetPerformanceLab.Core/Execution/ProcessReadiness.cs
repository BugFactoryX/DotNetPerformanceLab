namespace DotNetPerformanceLab.Core.Execution;

internal sealed record ProcessReadiness(double ElapsedNs, double CpuNs, long WorkingSetBytes);
