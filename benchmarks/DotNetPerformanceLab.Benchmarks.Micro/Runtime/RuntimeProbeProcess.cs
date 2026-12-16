namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

internal static class RuntimeProbeProcess
{
    public const string ProjectPath = "benchmarks/DotNetPerformanceLab.RuntimeProbe/DotNetPerformanceLab.RuntimeProbe.csproj";
    public const string AssemblyName = "DotNetPerformanceLab.RuntimeProbe";

    public static string DotNet => Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";

    public static async Task<CapturedProcess> RunBuildOutputAsync(
        IReadOnlyList<string> arguments, IReadOnlyDictionary<string, string>? environment = null)
    {
        var path = Path.Combine(Path.GetDirectoryName(ProjectPath)!, "bin", "Release", "net10.0", AssemblyName + ".dll");
        return await RunAsync(DotNet, [Path.GetFullPath(path), .. arguments], environment);
    }

    public static async Task<CapturedProcess> RunAsync(string executable, IReadOnlyList<string> arguments,
        IReadOnlyDictionary<string, string>? environment, ReadinessHandshake? handshake = null)
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var result = await CapturedProcess.RunAsync(executable, Directory.GetCurrentDirectory(),
            arguments, limit.Token, environment, handshake);
        if (result.ExitCode != 0)
        {
            throw new InvalidDataException($"The runtime probe returned {result.ExitCode}. {result.Error}");
        }

        return result;
    }

    public static string[] Fields(string output, string marker, string? label = null)
    {
        var prefix = label is null ? marker + "\t" : marker + "\t" + label + "\t";
        var matches = output.Split('\n').Where(line => line.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
        if (matches.Length != 1)
        {
            throw new InvalidDataException($"The runtime probe did not emit exactly one {label ?? marker} record.");
        }

        return matches[0].TrimEnd('\r').Split('\t');
    }

    public static KernelTrial ReadKernel(string output, string phase)
    {
        var fields = Fields(output, "SAMPLE", phase);
        if (fields.Length != 9 || !double.TryParse(fields[2], CultureInfo.InvariantCulture, out var elapsed) ||
            !int.TryParse(fields[3], CultureInfo.InvariantCulture, out var operations) ||
            !long.TryParse(fields[4], CultureInfo.InvariantCulture, out var checksum) ||
            !long.TryParse(fields[5], CultureInfo.InvariantCulture, out var allocated) ||
            !int.TryParse(fields[6], CultureInfo.InvariantCulture, out var gen0) ||
            !int.TryParse(fields[7], CultureInfo.InvariantCulture, out var gen1) ||
            !int.TryParse(fields[8], CultureInfo.InvariantCulture, out var gen2))
        {
            throw new InvalidDataException($"The runtime probe returned an invalid {phase} sample.");
        }

        return new KernelTrial(new ProcessBenchmarkSample(elapsed, operations, allocated, gen0, gen1, gen2), checksum);
    }

    public static void CheckConfiguration(string output, CompilationRuntime mode)
    {
        if (Fields(output, "CONFIG") is not ["CONFIG", var id, var tiered, var pgo, "0"] ||
            id != mode.Id || tiered != (mode.Tiered ? "1" : "0") || pgo != (mode.Pgo ? "1" : "0"))
        {
            throw new InvalidDataException($"The runtime probe did not start with the requested {mode.Id} environment.");
        }
    }

    public static void CheckChecksum(KernelTrial trial, long expected)
    {
        if (trial.Sample.Operations <= 0 || trial.Checksum != unchecked(expected * trial.Sample.Operations))
        {
            throw new InvalidDataException("A child process returned a different workload checksum.");
        }
    }
}
