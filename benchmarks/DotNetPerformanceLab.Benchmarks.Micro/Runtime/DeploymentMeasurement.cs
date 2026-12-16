namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

internal static class DeploymentMeasurement
{
    private const int InputSize = 256;
    private static readonly DeploymentVariant FrameworkJit = new("FrameworkJit", false, false, false);
    private static readonly DeploymentVariant StandaloneJit = new("SelfContainedJit", true, false, false);
    private static readonly DeploymentVariant ReadyToRun = new("ReadyToRun", true, true, false);
    private static readonly DeploymentVariant NativeAot = new("NativeAot", true, false, true);

    public static async Task<ExitCode> RunAsync(BenchmarkScenario scenario, bool smoke, string outputDirectory)
    {
        var raw = RuntimeProcessMeasurement.EvidenceDirectory(outputDirectory);
        var publishRoot = Directory.CreateDirectory(Path.Combine("artifacts", "runtime-publications", Guid.NewGuid().ToString("N"))).FullName;
        var rid = RuntimeInformation.RuntimeIdentifier;
        DeploymentVariant[] variants = smoke ? [FrameworkJit] : [FrameworkJit, StandaloneJit, ReadyToRun, NativeAot];
        var publications = new List<DeploymentPublication>();
        foreach (var variant in variants)
        {
            publications.Add(await PublishAsync(publishRoot, raw, rid, variant));
        }

        MeasurementOutput.Write(Path.Combine(raw, "publications.json"), new
        {
            RuntimeIdentifier = rid,
            RuntimeFrameworkVersion = Environment.Version.ToString(3),
            Publications = publications.Select(publication => new
            {
                publication.Variant,
                publication.Status,
                publication.Reason,
                Directory = Path.GetRelativePath(Directory.GetCurrentDirectory(), publication.Directory),
                publication.FileCount,
                publication.TotalBytes,
                publication.SymbolBytes
            })
        });
        if (publications[0].Status != DeploymentPublication.Pass ||
            publications.Any(publication => publication.Status == DeploymentPublication.Fail))
        {
            Console.Error.WriteLine("A deployment variant failed to publish. Inspect the publication logs.");
            return ExitCode.ExecutionFailed;
        }

        var supported = publications.Where(publication => publication.Status == DeploymentPublication.Pass).ToArray();
        var baseline = supported.Any(publication => publication.Variant == StandaloneJit) ? StandaloneJit : FrameworkJit;
        var trials = supported.ToDictionary(publication => publication.Variant, _ => new List<DeploymentTrial>());
        var launches = smoke ? 2 : 11;
        var checksum = TieredCompilationWorkload.Sum(SequenceWorkload.CreateInput(InputSize));
        for (var launch = 0; launch < launches; launch++)
        {
            foreach (var publication in supported)
            {
                trials[publication.Variant].Add(await MeasureAsync(publication, checksum));
            }
        }

        foreach (var publication in supported)
        {
            WriteFileDigests(raw, publication);
        }

        MeasurementOutput.Write(Path.Combine(raw, "deployment-trials.json"),
            trials.Select(item => new { Variant = item.Key.Name, Launches = item.Value }));
        var cases = new List<ProcessBenchmarkCase>();
        var parameters = FormattableString.Invariant($"Size={InputSize}");
        foreach (var (variant, observations) in trials)
        {
            cases.Add(new ProcessBenchmarkCase(scenario.Groups[0].Name, parameters, variant.Name, variant == baseline,
                false, [observations[0].Startup]));
            cases.Add(new ProcessBenchmarkCase(scenario.Groups[1].Name, parameters, variant.Name, variant == baseline,
                false, observations.Skip(1).Select(item => item.Startup).ToArray()));
            cases.Add(new ProcessBenchmarkCase(scenario.Groups[2].Name, parameters, variant.Name, variant == baseline,
                true, observations.Select(item => item.Steady).ToArray()));
        }

        return RuntimeProcessMeasurement.Complete(scenario, outputDirectory, cases);
    }

    private static async Task<DeploymentPublication> PublishAsync(string root, string evidenceDirectory, string rid, DeploymentVariant variant)
    {
        var directory = Path.Combine(root, variant.Name, "publish");
        var build = Path.Combine(root, variant.Name, "build");
        List<string> args =
        [
            "publish", RuntimeProbeProcess.ProjectPath, "-c", "Release", "--self-contained",
            variant.SelfContained ? "true" : "false", "--artifacts-path", build, "-o", directory,
            $"-p:PublishReadyToRun={variant.ReadyToRun.ToString().ToLowerInvariant()}",
            $"-p:PublishAot={variant.NativeAot.ToString().ToLowerInvariant()}",
            $"-p:RuntimeFrameworkVersion={Environment.Version.ToString(3)}"
        ];
        if (variant.SelfContained)
        {
            args.AddRange(["-r", rid]);
        }

        using var limit = new CancellationTokenSource(TimeSpan.FromMinutes(6));
        var result = await CapturedProcess.RunAsync(RuntimeProbeProcess.DotNet, Directory.GetCurrentDirectory(), args, limit.Token);
        File.WriteAllText(Path.Combine(evidenceDirectory, $"{variant.Name}-publish.log"), result.Output + result.Error);
        if (result.ExitCode != 0)
        {
            var failure = result.Output + result.Error;
            var reason = variant.SelfContained ? UnsupportedReason(failure) : null;
            return new DeploymentPublication(variant, reason is null ? DeploymentPublication.Fail : DeploymentPublication.NotSupported,
                reason ?? $"dotnet publish exited with code {result.ExitCode}.", directory, 0, 0, 0);
        }

        var extension = OperatingSystem.IsWindows() ? ".exe" : string.Empty;
        var assembly = Path.Combine(directory, RuntimeProbeProcess.AssemblyName + ".dll");
        var workload = Path.Combine(directory, "DotNetPerformanceLab.Workloads.dll");
        var executable = Path.Combine(directory, RuntimeProbeProcess.AssemblyName + extension);
        if (variant.SelfContained && !File.Exists(executable) ||
            variant.NativeAot && (File.Exists(assembly) || File.Exists(workload)) ||
            !variant.NativeAot && (!File.Exists(assembly) || !File.Exists(workload) ||
                IsReadyToRun(assembly) != variant.ReadyToRun || IsReadyToRun(workload) != variant.ReadyToRun))
        {
            return new DeploymentPublication(variant, DeploymentPublication.Fail,
                "The published files do not match the requested deployment format.", directory, 0, 0, 0);
        }

        var files = new DirectoryInfo(directory).EnumerateFiles("*", SearchOption.AllDirectories)
            .OrderBy(file => file.FullName, StringComparer.Ordinal).ToArray();
        var symbols = files.Where(file => file.Extension is ".pdb" or ".dbg").Sum(file => file.Length);
        return new DeploymentPublication(variant, DeploymentPublication.Pass, null, directory, files.Length,
            files.Sum(file => file.Length), symbols);
    }

    private static void WriteFileDigests(string evidenceDirectory, DeploymentPublication publication)
    {
        var files = new DirectoryInfo(publication.Directory).EnumerateFiles("*", SearchOption.AllDirectories);
        MeasurementOutput.Write(Path.Combine(evidenceDirectory, $"{publication.Variant.Name}-files.json"),
            files.OrderBy(file => file.FullName, StringComparer.Ordinal).Select(file =>
            {
                using var stream = file.OpenRead();
                return new
                {
                    Path = Path.GetRelativePath(publication.Directory, file.FullName).Replace('\\', '/'),
                    Bytes = file.Length,
                    Sha256 = Convert.ToHexStringLower(SHA256.HashData(stream))
                };
            }));
    }

    private static async Task<DeploymentTrial> MeasureAsync(DeploymentPublication publication, long checksum)
    {
        var variant = publication.Variant;
        var extension = OperatingSystem.IsWindows() ? ".exe" : string.Empty;
        var app = Path.Combine(publication.Directory, RuntimeProbeProcess.AssemblyName + (variant.SelfContained ? extension : ".dll"));
        var size = InputSize.ToString(CultureInfo.InvariantCulture);
        string[] arguments = variant.SelfContained ? ["--deployment", size] : [app, "--deployment", size];
        var environment = new Dictionary<string, string>(CompilationRuntime.TieredOff.EnvironmentSettings(), StringComparer.Ordinal)
        {
            ["DOTNET_ReadyToRun"] = "1",
            ["COMPlus_ReadyToRun"] = "1"
        };
        var result = await RuntimeProbeProcess.RunAsync(variant.SelfContained ? app : RuntimeProbeProcess.DotNet,
            arguments, environment, new ReadinessHandshake("READY\t", "measure"));
        var ready = RuntimeProbeProcess.Fields(result.Output, "READY");
        if (ready is not ["READY", var readyChecksum, var dynamicSupport, var dynamicCompiled, var runtime] ||
            !long.TryParse(readyChecksum, CultureInfo.InvariantCulture, out var actual) || actual != checksum ||
            !bool.TryParse(dynamicSupport, out var canGenerate) || !bool.TryParse(dynamicCompiled, out var canCompile) ||
            canGenerate == variant.NativeAot || canCompile == variant.NativeAot || result.Readiness is not { WorkingSetBytes: > 0 } observed)
        {
            throw new InvalidDataException($"The {variant.Name} probe did not confirm the requested deployment and checksum.");
        }

        var steady = RuntimeProbeProcess.ReadKernel(result.Output, "steady");
        RuntimeProbeProcess.CheckChecksum(steady, checksum);
        if (RuntimeProbeProcess.Fields(result.Output, "CPU") is not ["CPU", var timing] ||
            !double.TryParse(timing, CultureInfo.InvariantCulture, out var cpu))
        {
            throw new InvalidDataException($"The {variant.Name} probe returned no steady-state CPU time.");
        }

        var startup = new ProcessBenchmarkSample(observed.ElapsedNs, 1, null, null, null, null,
            observed.CpuNs, observed.WorkingSetBytes);
        return new DeploymentTrial(startup, steady.Sample with { CpuNs = cpu }, runtime, canGenerate);
    }

    private static bool IsReadyToRun(string assembly)
    {
        using var file = File.OpenRead(assembly);
        using var pe = new PEReader(file);
        return pe.PEHeaders.CorHeader is { ManagedNativeHeaderDirectory.Size: > 0 };
    }

    private static string? UnsupportedReason(string failure)
    {
        if (failure.Contains("NU1301", StringComparison.Ordinal) || failure.Contains("NU1101", StringComparison.Ordinal) ||
            failure.Contains("NETSDK1112", StringComparison.Ordinal))
        {
            return "The required runtime or compiler packs could not be restored.";
        }

        if (failure.Contains("Platform linker not found", StringComparison.OrdinalIgnoreCase) ||
            failure.Contains("C++ build tools", StringComparison.OrdinalIgnoreCase) ||
            failure.Contains("clang: not found", StringComparison.OrdinalIgnoreCase) ||
            failure.Contains("NETSDK1203", StringComparison.Ordinal))
        {
            return "This host does not provide the required Native AOT toolchain for the current runtime identifier.";
        }

        return null;
    }
}
