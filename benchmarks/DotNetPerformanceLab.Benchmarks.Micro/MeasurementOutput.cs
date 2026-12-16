namespace DotNetPerformanceLab.Benchmarks.Micro;

internal static class MeasurementOutput
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public static void WriteResults(string directory, HostEnvironmentInfo host, IReadOnlyList<BenchmarkMetric> metrics,
        string? processMeasurement = null)
    {
        var environment = new BenchmarkEnvironment(host.BenchmarkDotNetVersion, RuntimeInformation.OSDescription,
            host.Cpu.Value.ProcessorName ?? "Unknown", RuntimeInformation.ProcessArchitecture.ToString(),
            Environment.ProcessorCount, ReadLinuxMemoryBytes(), GC.GetGCMemoryInfo().TotalAvailableMemoryBytes,
            host.DotNetSdkVersion.Value, RuntimeInformation.FrameworkDescription, "net10.0", "Release",
            Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true")
        {
            ProcessMeasurement = processMeasurement
        };
        Write(Path.Combine(directory, "results.json"), new BenchmarkResults(environment, metrics));
    }

    public static void Write<T>(string path, T data) =>
        File.WriteAllText(path, JsonSerializer.Serialize(data, Options) + "\n");

    private static long? ReadLinuxMemoryBytes()
    {
        const string memInfo = "/proc/meminfo";
        if (!OperatingSystem.IsLinux() || !File.Exists(memInfo))
        {
            return null;
        }

        var memory = File.ReadLines(memInfo).FirstOrDefault(line => line.StartsWith("MemTotal:", StringComparison.Ordinal));
        var fields = memory?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return fields is [_, var kilobytes, "kB"] && long.TryParse(kilobytes, CultureInfo.InvariantCulture, out var value)
            ? value * 1024
            : null;
    }
}
