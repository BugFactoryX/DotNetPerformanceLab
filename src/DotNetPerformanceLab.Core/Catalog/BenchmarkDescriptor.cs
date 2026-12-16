namespace DotNetPerformanceLab.Core.Catalog;

public sealed record BenchmarkDescriptor(string Id, string Name, string CategoryId)
{
    [JsonIgnore]
    public BenchmarkScenario? Scenario { get; init; }
}
