namespace DotNetPerformanceLab.Core.Catalog;

public static class BenchmarkGuide
{
    public static string? Locate(BenchmarkDescriptor benchmark)
    {
        if (benchmark.Scenario is not { } scenario)
        {
            return null;
        }

        var path = Path.GetFullPath(scenario.GuidePath, AppContext.BaseDirectory);
        return File.Exists(path) ? path : null;
    }
}
