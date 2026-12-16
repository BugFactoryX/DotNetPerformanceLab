namespace DotNetPerformanceLab.Core.Catalog;

public sealed record BenchmarkGroup(string TypeName, string Name, string OperationUnit, int StandardCases, int SmokeCases)
{
    public int MinimumVariants { get; init; } = 2;
}
