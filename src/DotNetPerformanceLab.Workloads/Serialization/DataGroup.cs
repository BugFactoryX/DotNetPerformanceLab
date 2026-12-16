namespace DotNetPerformanceLab.Workloads.Serialization;

public sealed record DataGroup
{
    public string Name { get; set; } = string.Empty;
    public DataRow[] Items { get; set; } = [];
}
