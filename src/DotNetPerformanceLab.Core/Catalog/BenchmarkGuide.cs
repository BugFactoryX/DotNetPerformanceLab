namespace DotNetPerformanceLab.Core.Catalog;

public static class BenchmarkGuide
{
    private static readonly string GuideDirectory = Path.GetFullPath("Docs/benchmarks/", AppContext.BaseDirectory);
    private static readonly StringComparison PathComparison =
        OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    public static string? Locate(BenchmarkDescriptor benchmark)
    {
        if (benchmark.Scenario is not { GuidePath: { } relativePath } ||
            string.IsNullOrWhiteSpace(relativePath) || Path.IsPathRooted(relativePath))
        {
            return null;
        }

        try
        {
            var path = Path.GetFullPath(relativePath, AppContext.BaseDirectory);
            return path.StartsWith(GuideDirectory, PathComparison) && File.Exists(path) ? path : null;
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or NotSupportedException)
        {
            return null;
        }
    }
}
