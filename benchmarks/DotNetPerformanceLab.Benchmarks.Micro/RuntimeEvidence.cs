namespace DotNetPerformanceLab.Benchmarks.Micro;

internal static class RuntimeEvidence
{
    public const string Workstation = "Workstation";
    public const string Server = "Server";
    public const string ExpectedGcVariable = "DOTNETLAB_ETAP4_EXPECTED_GC";

    public static void Record()
    {
        ThreadPool.GetMinThreads(out var minWorkers, out var minIo);
        ThreadPool.GetMaxThreads(out var maxWorkers, out var maxIo);
        var gc = GCSettings.IsServerGC ? Server : Workstation;
        Console.WriteLine(FormattableString.Invariant(
            $"ETAP4-Runtime processors={Environment.ProcessorCount} minWorkers={minWorkers} maxWorkers={maxWorkers} minIo={minIo} maxIo={maxIo} gc={gc} latency={GCSettings.LatencyMode}"));
    }

    public static void CheckGcMode()
    {
        var expected = Environment.GetEnvironmentVariable(ExpectedGcVariable);
        var actual = GCSettings.IsServerGC ? Server : Workstation;
        if (expected != actual)
        {
            throw new InvalidOperationException($"Requested GC mode {expected} did not activate. The child process is using {actual} GC.");
        }

        Record();
    }
}
