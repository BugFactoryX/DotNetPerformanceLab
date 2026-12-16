namespace DotNetPerformanceLab.Workloads.Memory;

public readonly record struct ParseResult(bool Success, int Count, long Sum)
{
    public static ParseResult Invalid => new(false, 0, 0);
}
