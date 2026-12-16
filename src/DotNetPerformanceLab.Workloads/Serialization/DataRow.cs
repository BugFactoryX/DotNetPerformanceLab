namespace DotNetPerformanceLab.Workloads.Serialization;

public sealed record DataRow
{
    public int Id { get; set; }
    public string? Label { get; set; }
    public int Value { get; set; }
}
