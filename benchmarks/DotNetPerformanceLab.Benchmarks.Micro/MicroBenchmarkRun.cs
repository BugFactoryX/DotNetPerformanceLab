namespace DotNetPerformanceLab.Benchmarks.Micro;

internal static class MicroBenchmarkRun
{
    private const int MinimumWarmupIterations = 6;
    private const int MaximumWarmupIterations = 9;
    private const int MinimumMeasurementIterations = 12;
    private const int MaximumMeasurementIterations = 18;
    private const int IterationMilliseconds = 250;

    public static ExitCode Run(BenchmarkScenario scenario, bool smoke, string outputDirectory)
    {
        var assembly = typeof(MicroBenchmarkRun).Assembly;
        var types = scenario.Groups.Select(group => assembly.GetType(group.TypeName, throwOnError: true)!).ToArray();
        var job = smoke
            ? Job.Dry.WithRuntime(CoreRuntime.Core10_0).WithId("smoke")
            : Job.Default.WithRuntime(CoreRuntime.Core10_0).WithId("standard")
                .WithLaunchCount(1)
                .WithMinWarmupCount(MinimumWarmupIterations).WithMaxWarmupCount(MaximumWarmupIterations)
                .WithMinIterationCount(MinimumMeasurementIterations).WithMaxIterationCount(MaximumMeasurementIterations)
                .WithIterationTime(TimeInterval.FromMilliseconds(IterationMilliseconds));
        if (!smoke && scenario.UsesBoundedIoIterations)
        {
            job = Job.Default.WithRuntime(CoreRuntime.Core10_0).WithId("cached-file-io")
                .WithStrategy(RunStrategy.Monitoring).WithLaunchCount(1)
                .WithWarmupCount(MinimumWarmupIterations).WithIterationCount(15)
                .WithInvocationCount(1).WithUnrollFactor(1);
        }

        var config = ManualConfig.Create(DefaultConfig.Instance)
            .WithArtifactsPath(Path.Combine(outputDirectory, "raw", "benchmarkdotnet"))
            .AddExporter(JsonExporter.Full);
        var baselineJob = AssignJobs(config, job, scenario);

        List<IFilter> filters = [new InstructionSetFilter()];
        if (smoke)
        {
            filters.Add(new SmokeCaseFilter());
        }

        config.AddFilter(filters.ToArray());
        var expectedCases = types.SelectMany(type => BenchmarkConverter.TypeToBenchmarks(type, config).BenchmarksCases)
            .Where(benchmarkCase => filters.All(filter => filter.Predicate(benchmarkCase)))
            .Select(CaseIdentity).ToHashSet();
        var summaries = BenchmarkSwitcher.FromTypes(types).RunAll(config).ToArray();
        var reports = summaries.SelectMany(summary => summary.Reports).ToArray();
        if (expectedCases.Count == 0 || reports.Length != expectedCases.Count ||
            !expectedCases.SetEquals(reports.Select(report => CaseIdentity(report.BenchmarkCase))) ||
            summaries.Any(summary => summary.HasCriticalValidationErrors) ||
            reports.Any(report => !report.Success || report.ResultStatistics is null))
        {
            Console.Error.WriteLine("BenchmarkDotNet did not complete all selected benchmarks.");
            return ExitCode.ExecutionFailed;
        }

        var metrics = new List<BenchmarkMetric>();
        foreach (var comparable in reports.GroupBy(report =>
            (report.BenchmarkCase.Descriptor.Type, report.BenchmarkCase.Parameters.DisplayInfo)))
        {
            var group = scenario.Groups.Single(group => group.TypeName == comparable.Key.Type.FullName);
            var baseline = comparable.Single(report => IsBaseline(report.BenchmarkCase, baselineJob)).ResultStatistics
                ?? throw new InvalidOperationException("Missing baseline statistics.");
            foreach (var report in comparable)
            {
                var stats = report.ResultStatistics ?? throw new InvalidOperationException("Missing measurement statistics.");
                var interval = stats.ConfidenceInterval;
                var gc = report.GcStats;
                metrics.Add(new BenchmarkMetric(group.Name, group.OperationUnit, comparable.Key.DisplayInfo,
                    baselineJob is not null ? report.BenchmarkCase.Job.Id : report.BenchmarkCase.Descriptor.WorkloadMethod.Name,
                    IsBaseline(report.BenchmarkCase, baselineJob),
                    stats.N,
                    report.AllMeasurements.Count(value => value.IterationMode == IterationMode.Workload &&
                        value.IterationStage == IterationStage.Warmup),
                    report.AllMeasurements.Count(value => value.IterationMode == IterationMode.Workload &&
                        value.IterationStage == IterationStage.Actual),
                    stats.Mean, stats.Median, Finite((interval.Upper - interval.Lower) / 2), Finite(stats.StandardDeviation),
                    baseline.Mean > 0 ? Finite(stats.Mean / baseline.Mean) : null,
                    gc.GetBytesAllocatedPerOperation(report.BenchmarkCase),
                    NormalizeCollections(gc.Gen0Collections, gc.TotalOperations),
                    NormalizeCollections(gc.Gen1Collections, gc.TotalOperations),
                    NormalizeCollections(gc.Gen2Collections, gc.TotalOperations)));
            }
        }

        MeasurementOutput.WriteResults(outputDirectory, summaries[0].HostEnvironmentInfo, metrics);
        return ExitCode.Success;
    }

    private static string? AssignJobs(ManualConfig config, Job job, BenchmarkScenario scenario)
    {
        if (scenario.CompareGcModes)
        {
            config.AddJob(job.WithId(RuntimeEvidence.Workstation).WithGcServer(false).AsBaseline()
                .WithEnvironmentVariable(RuntimeEvidence.ExpectedGcVariable, RuntimeEvidence.Workstation));
            config.AddJob(job.WithId(RuntimeEvidence.Server).WithGcServer(true)
                .WithEnvironmentVariable(RuntimeEvidence.ExpectedGcVariable, RuntimeEvidence.Server));
            return RuntimeEvidence.Workstation;
        }

        switch (scenario.Compilation)
        {
            case CompilationComparison.TieredCompilation:
                return AddComparison(config, job, CompilationRuntime.TieredOff, CompilationRuntime.TieredOn);
            case CompilationComparison.DynamicPgo:
                return AddComparison(config, job, CompilationRuntime.PgoOff, CompilationRuntime.PgoOn);
            case CompilationComparison.MethodDispatch:
                config.AddJob(CompilationRuntime.TieredOff.Apply(job));
                break;
            default:
                config.AddJob(job);
                break;
        }

        return null;
    }

    private static string AddComparison(ManualConfig config, Job job, CompilationRuntime baseline, CompilationRuntime alternative)
    {
        config.AddJob(baseline.Apply(job.WithId(baseline.Id)).AsBaseline(),
            alternative.Apply(job.WithId(alternative.Id)));
        return baseline.Id;
    }

    private static (Type Type, string Method, string Parameters, string Job) CaseIdentity(BenchmarkCase benchmarkCase) =>
        (benchmarkCase.Descriptor.Type, benchmarkCase.Descriptor.WorkloadMethod.Name,
            benchmarkCase.Parameters.DisplayInfo, benchmarkCase.Job.Id);

    private static bool IsBaseline(BenchmarkCase benchmarkCase, string? baselineJob) =>
        baselineJob is not null ? benchmarkCase.Job.Id == baselineJob : benchmarkCase.Descriptor.Baseline;

    private static double? Finite(double metric) => double.IsFinite(metric) ? metric : null;

    private static double? NormalizeCollections(int collections, long operations) =>
        operations > 0 ? collections * 1000d / operations : null;
}
