namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

internal sealed record DeploymentPublication(
    DeploymentVariant Variant,
    string Status,
    string? Reason,
    string Directory,
    int FileCount,
    long TotalBytes,
    long SymbolBytes)
{
    public const string Pass = "PASS";
    public const string Fail = "FAIL";
    public const string NotSupported = "NOT SUPPORTED";
}
