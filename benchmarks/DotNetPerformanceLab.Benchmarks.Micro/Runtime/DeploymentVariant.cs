namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

internal sealed record DeploymentVariant(string Name, bool SelfContained, bool ReadyToRun, bool NativeAot);
