namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

internal static class JsonProcessMeasurement
{
    private const string ProjectPath = "benchmarks/DotNetPerformanceLab.JsonProbe/DotNetPerformanceLab.JsonProbe.csproj";
    private const string AssemblyName = "DotNetPerformanceLab.JsonProbe";
    private static readonly string[] Operations = ["Serialize", "Deserialize"];
    private static readonly string[] Modes = ["Reflection", "Generated"];

    public static async Task<ExitCode> RunFirstUseAsync(BenchmarkScenario scenario, bool smoke, string outputDirectory)
    {
        var raw = RuntimeProcessMeasurement.EvidenceDirectory(outputDirectory);
        var cases = new List<ProcessBenchmarkCase>();
        var transcripts = new List<object>();
        int[] sizes = smoke ? [16] : [16, 512];
        foreach (var size in sizes)
        {
            var fixture = MakeFixture(raw, size);
            for (var operation = 0; operation < Operations.Length; operation++)
            {
                var name = Operations[operation];
                var samples = Modes.ToDictionary(mode => mode, _ => new List<ProcessBenchmarkSample>(), StringComparer.Ordinal);
                var launches = smoke ? 1 : 12;
                for (var launch = 0; launch < launches; launch++)
                {
                    foreach (var mode in Modes)
                    {
                        var result = await RunBuildAsync(FirstArguments(name, mode, size, fixture.Path));
                        samples[mode].Add(VerifySample(result, name, fixture.Bytes, fixture.Sha256, true, true));
                        transcripts.Add(new { size, operation = name, mode, launch, result.Output, result.Error });
                    }
                }

                foreach (var mode in Modes)
                {
                    cases.Add(new ProcessBenchmarkCase(scenario.Groups[operation].Name,
                        FormattableString.Invariant($"Size={size}"), mode, mode == Modes[0], true, samples[mode]));
                }
            }
        }

        MeasurementOutput.Write(Path.Combine(raw, "json-first-use-transcripts.json"), transcripts);
        if (!smoke)
        {
            await VerifyPublishModesAsync(outputDirectory);
        }

        return RuntimeProcessMeasurement.Complete(scenario, outputDirectory, cases);
    }

    public static async Task RecordStreamingDiagnosticsAsync(string outputDirectory)
    {
        var raw = Directory.CreateDirectory(Path.Combine(outputDirectory, "raw", "streaming-diagnostics")).FullName;
        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsWindows())
        {
            MeasurementOutput.Write(Path.Combine(raw, "status.json"),
                new { Status = "NOT SUPPORTED", Reason = "The process diagnostics support Linux and Windows." });
            return;
        }

        var rows = DataFixture.CreateRows(DataFixture.MaximumRows);
        var expected = DataSummary.FromRows(rows);
        var bytes = JsonSerializer.SerializeToUtf8Bytes(rows, LabJsonContext.Default.DataRowArray);
        var fixture = Path.Combine(raw, "payload.json");
        File.WriteAllBytes(fixture, bytes);
        var peakSamples = new List<object>();
        var cpuSamples = new List<object>();
        string[] variants = ["Buffered", "Document", "Stream", "AsyncEnumerable", "Reader"];
        for (var launch = 0; launch < 3; launch++)
        {
            foreach (var variant in variants)
            {
                var result = await RunBuildAsync(["--peak", variant, fixture]);
                var fields = RuntimeProbeProcess.Fields(result.Output, "PEAK", variant);
                if (fields.Length != 9 || !long.TryParse(fields[2], CultureInfo.InvariantCulture, out var initial) ||
                    !long.TryParse(fields[3], CultureInfo.InvariantCulture, out var peak) || initial <= 0 || peak < initial ||
                    !HasSummary(fields.AsSpan(4), expected))
                {
                    throw new InvalidDataException($"The separate {variant} process returned invalid peak or checksum evidence.");
                }

                peakSamples.Add(new { variant, launch, initialWorkingSet = initial, peakWorkingSet = peak, result.Output });

                var cpuResult = await RunBuildAsync(["--cpu", variant, fixture]);
                fields = RuntimeProbeProcess.Fields(cpuResult.Output, "CPU", variant);
                if (fields.Length != 10 || !int.TryParse(fields[2], CultureInfo.InvariantCulture, out var calls) || calls != 64 ||
                    !double.TryParse(fields[3], CultureInfo.InvariantCulture, out var elapsed) || !double.IsFinite(elapsed) || elapsed <= 0 ||
                    !double.TryParse(fields[4], CultureInfo.InvariantCulture, out var cpu) || !double.IsFinite(cpu) || cpu <= 0 ||
                    !HasSummary(fields.AsSpan(5), expected))
                {
                    throw new InvalidDataException($"The separate {variant} process returned invalid CPU or checksum evidence.");
                }

                cpuSamples.Add(new { variant, launch, calls, elapsedNs = elapsed, cpuNs = cpu, cpuResult.Output });
            }
        }

        MeasurementOutput.Write(Path.Combine(raw, "observations.json"), new
        {
            Status = "PASS",
            Size = rows.Length,
            PayloadBytes = bytes.Length,
            PeakSamples = peakSamples,
            CpuSamples = cpuSamples
        });
    }

    private static bool HasSummary(ReadOnlySpan<string> fields, DataSummary expected) =>
        int.TryParse(fields[0], CultureInfo.InvariantCulture, out var count) &&
        long.TryParse(fields[1], CultureInfo.InvariantCulture, out var idSum) &&
        long.TryParse(fields[2], CultureInfo.InvariantCulture, out var valueSum) &&
        long.TryParse(fields[3], CultureInfo.InvariantCulture, out var labelCharacters) &&
        int.TryParse(fields[4], CultureInfo.InvariantCulture, out var nullLabels) &&
        new DataSummary(count, idSum, valueSum, labelCharacters, nullLabels) == expected;

    private static async Task VerifyPublishModesAsync(string outputDirectory)
    {
        var raw = Directory.CreateDirectory(Path.Combine(outputDirectory, "raw", "json-compatibility")).FullName;
        const int size = 16;
        var fixture = MakeFixture(raw, size);
        var builds = new List<object>();
        var transcripts = new List<object>();
        foreach (var native in new[] { false, true })
        {
            var mode = native ? "NativeAot" : "Trimmed";
            var buildRoot = Path.Combine("artifacts", "json-publications", Guid.NewGuid().ToString("N"));
            var output = Path.GetFullPath(Path.Combine(buildRoot, mode, "publish"));
            string[] args =
            [
                "publish", ProjectPath, "-c", "Release", "-r", RuntimeInformation.RuntimeIdentifier, "--self-contained", "true",
                "--artifacts-path", Path.GetFullPath(Path.Combine(buildRoot, mode, "build")), "-o", output,
                "-p:PublishTrimmed=true", native ? "-p:PublishAot=true" : "-p:PublishAot=false",
                $"-p:RuntimeFrameworkVersion={Environment.Version.ToString(3)}"
            ];
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(6));
            var publish = await CapturedProcess.RunAsync(RuntimeProbeProcess.DotNet, Directory.GetCurrentDirectory(), args, timeout.Token);
            var log = publish.Output + publish.Error;
            File.WriteAllText(Path.Combine(raw, $"{mode}.publish.log"), log);
            if (publish.ExitCode != 0 && MissingPrerequisite(log))
            {
                builds.Add(new { mode, status = "NOT SUPPORTED", reason = "The toolchain or an applicable runtime pack is missing." });
                continue;
            }

            if (publish.ExitCode != 0 || log.Contains("warning IL", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException($"The {mode} JSON probe did not publish cleanly with trimming enabled.");
            }

            builds.Add(new { mode, status = "PASS", directory = Path.GetRelativePath(Directory.GetCurrentDirectory(), output) });
            var executable = Path.Combine(output, AssemblyName + (OperatingSystem.IsWindows() ? ".exe" : string.Empty));
            foreach (var operation in Operations)
            {
                var generated = await RuntimeProbeProcess.RunAsync(executable,
                    FirstArguments(operation, "Generated", size, fixture.Path), null);
                var measured = VerifySample(generated, operation, fixture.Bytes, fixture.Sha256, false, !native);
                if (measured.ElapsedNs <= 0)
                {
                    throw new InvalidDataException($"The {mode} source-generated probe returned no observation.");
                }

                var reflection = await RuntimeProbeProcess.RunAsync(executable,
                    FirstArguments(operation, "Reflection", size, fixture.Path), null);
                if (RuntimeProbeProcess.Fields(reflection.Output, "STATUS") is not ["STATUS", "NOT SUPPORTED", "False", var dynamic] ||
                    dynamic != (native ? "False" : "True") ||
                    reflection.Output.Contains("SAMPLE\t", StringComparison.Ordinal))
                {
                    throw new InvalidDataException($"The {mode} probe did not disable the reflection comparison.");
                }

                transcripts.Add(new { mode, operation, generated = generated.Output, reflection = reflection.Output });
            }
        }

        MeasurementOutput.Write(Path.Combine(raw, "publications.json"), new
        {
            Rid = RuntimeInformation.RuntimeIdentifier,
            Builds = builds,
            Checks = transcripts
        });
    }

    private static (string Path, int Bytes, string Sha256) MakeFixture(string directory, int size)
    {
        var payload = JsonSerializer.SerializeToUtf8Bytes(DataFixture.CreateSnapshot(size), LabJsonContext.Default.DataSnapshot);
        var path = Path.Combine(directory, FormattableString.Invariant($"snapshot-{size}.json"));
        File.WriteAllBytes(path, payload);
        return (path, payload.Length, Convert.ToHexStringLower(SHA256.HashData(payload)));
    }

    private static Task<CapturedProcess> RunBuildAsync(IReadOnlyList<string> args)
    {
        var assembly = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(ProjectPath)!, "bin", "Release", "net10.0",
            AssemblyName + ".dll"));
        return RuntimeProbeProcess.RunAsync(RuntimeProbeProcess.DotNet, [assembly, .. args], null);
    }

    private static string[] FirstArguments(string operation, string mode, int size, string path) =>
        ["--first", operation, mode, size.ToString(CultureInfo.InvariantCulture), path];

    private static ProcessBenchmarkSample VerifySample(CapturedProcess result, string operation, int bytes, string digest,
        bool reflectionEnabled, bool dynamicCode)
    {
        if (RuntimeProbeProcess.Fields(result.Output, "STATUS") is not ["STATUS", "PASS", var reflection, var dynamic] ||
            reflection != reflectionEnabled.ToString() || dynamic != dynamicCode.ToString())
        {
            throw new InvalidDataException("The JSON probe did not report the required serializer runtime capabilities.");
        }

        var fields = RuntimeProbeProcess.Fields(result.Output, "SAMPLE", operation);
        if (fields.Length != 9 || !double.TryParse(fields[2], CultureInfo.InvariantCulture, out var elapsed) ||
            !long.TryParse(fields[3], CultureInfo.InvariantCulture, out var allocated) ||
            !int.TryParse(fields[4], CultureInfo.InvariantCulture, out var gen0) ||
            !int.TryParse(fields[5], CultureInfo.InvariantCulture, out var gen1) ||
            !int.TryParse(fields[6], CultureInfo.InvariantCulture, out var gen2) ||
            !int.TryParse(fields[7], CultureInfo.InvariantCulture, out var observedBytes) ||
            observedBytes != bytes || fields[8] != digest)
        {
            throw new InvalidDataException("The JSON probe did not produce the reference payload.");
        }

        return new ProcessBenchmarkSample(elapsed, 1, allocated, gen0, gen1, gen2);
    }

    private static bool MissingPrerequisite(string log) =>
        log.Contains("Platform linker not found", StringComparison.OrdinalIgnoreCase) ||
        log.Contains("clang: not found", StringComparison.OrdinalIgnoreCase) ||
        log.Contains("NETSDK1203", StringComparison.Ordinal) ||
        log.Contains("NU1301", StringComparison.Ordinal) || log.Contains("NETSDK1112", StringComparison.Ordinal);
}
