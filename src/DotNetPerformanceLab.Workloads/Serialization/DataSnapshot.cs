namespace DotNetPerformanceLab.Workloads.Serialization;

public sealed record DataSnapshot
{
    public string Name { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DataGroup[] Groups { get; set; } = [];
}
