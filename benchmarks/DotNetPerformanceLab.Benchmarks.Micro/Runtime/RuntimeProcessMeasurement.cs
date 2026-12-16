namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

internal static class RuntimeProcessMeasurement
{
    internal static string EvidenceDirectory(string outputDirectory) =>
        Directory.CreateDirectory(Path.Combine(outputDirectory, "raw", ProcessBenchmarkEvidence.DirectoryName)).FullName;

    public static async Task<ExitCode> RunFirstUseAsync(BenchmarkScenario scenario, bool smoke, string outputDirectory)
    {
        var evidenceDirectory = EvidenceDirectory(outputDirectory);
        if (!smoke)
        {
            await RuntimeDiagnostics.RunCompilationAsync(CompilationComparison.TieredCompilation, outputDirectory);
        }

        var cases = new List<ProcessBenchmarkCase>();
        var records = new List<object>();
        var modes = new[] { CompilationRuntime.TieredOff, CompilationRuntime.TieredOn };
        int[] sizes = smoke ? [16] : [16, 256];
        var launches = smoke ? 1 : 12;
        foreach (var size in sizes)
        {
            var input = SequenceWorkload.CreateInput(size);
            var checksum = TieredCompilationWorkload.Sum(input);
            var sizeText = size.ToString(CultureInfo.InvariantCulture);
            var samples = modes.ToDictionary(mode => mode.Id, _ => new Dictionary<string, List<ProcessBenchmarkSample>>
            {
                ["first"] = [],
                ["warmup"] = [],
                ["steady"] = []
            }, StringComparer.Ordinal);

            for (var launch = 0; launch < launches; launch++)
            {
                foreach (var mode in modes)
                {
                    var process = await RuntimeProbeProcess.RunBuildOutputAsync(["--first-use", sizeText], mode.EnvironmentSettings());
                    RuntimeProbeProcess.CheckConfiguration(process.Output, mode);
                    foreach (var (phase, observations) in samples[mode.Id])
                    {
                        var trial = RuntimeProbeProcess.ReadKernel(process.Output, phase);
                        RuntimeProbeProcess.CheckChecksum(trial, checksum);
                        observations.Add(trial.Sample);
                    }

                    records.Add(new { size, mode = mode.Id, launch, process.Output, process.Error });
                }
            }

            foreach (var mode in modes)
            {
                var phases = samples[mode.Id];
                var parameters = $"Size={sizeText}";
                var baseline = mode == CompilationRuntime.TieredOff;
                cases.Add(new ProcessBenchmarkCase(scenario.Groups[0].Name, parameters, mode.Id, baseline, true, phases["first"]));
                cases.Add(new ProcessBenchmarkCase(scenario.Groups[1].Name, parameters, mode.Id, baseline, false, phases["warmup"]));
                cases.Add(new ProcessBenchmarkCase(scenario.Groups[2].Name, parameters, mode.Id, baseline, true, phases["steady"]));
            }
        }

        MeasurementOutput.Write(Path.Combine(evidenceDirectory, "first-use-transcripts.json"), records);
        return Complete(scenario, outputDirectory, cases);
    }

    public static ExitCode Complete(BenchmarkScenario scenario, string outputDirectory, IReadOnlyList<ProcessBenchmarkCase> cases)
    {
        var evidence = new ProcessBenchmarkEvidence(scenario.Measurement, cases);
        var metrics = evidence.Summarize(scenario.Groups);
        MeasurementOutput.Write(Path.Combine(EvidenceDirectory(outputDirectory), ProcessBenchmarkEvidence.FileName), evidence);
        MeasurementOutput.WriteResults(outputDirectory, HostEnvironmentInfo.GetCurrent(), metrics, scenario.Measurement.ToString());
        return ExitCode.Success;
    }
}
