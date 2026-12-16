namespace DotNetPerformanceLab.Core.Results;

public sealed record BenchmarkEnvironment(
    string BenchmarkDotNetVersion,
    string OperatingSystem,
    string Cpu,
    string Architecture,
    int AvailableProcessors,
    long? OsVisibleRamBytes,
    long RuntimeMemoryBudgetBytes,
    string Sdk,
    string Runtime,
    string TargetFramework,
    string Configuration,
    bool InContainer)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProcessMeasurement { get; init; }
}
