namespace DotNetPerformanceLab.Core.Results;

internal sealed record ProcessBenchmarkEvidence(BenchmarkMeasurement Measurement, IReadOnlyList<ProcessBenchmarkCase> Cases)
{
    public const string DirectoryName = "runtime-process";
    public const string FileName = "observations.json";

    public IReadOnlyList<BenchmarkMetric> Summarize(IReadOnlyList<BenchmarkGroup> groups)
    {
        if (Cases is null || Cases.Count == 0 || Cases.Any(item => item is null ||
            string.IsNullOrWhiteSpace(item.Parameters) || string.IsNullOrWhiteSpace(item.Variant) ||
            !groups.Any(group => item.Group == group.Name) || item.Samples is null || item.Samples.Count == 0 ||
            item.Samples.Any(sample => sample is null || !double.IsFinite(sample.ElapsedNs) || sample.ElapsedNs <= 0 ||
                sample.Operations <= 0 || sample.AllocatedBytes < 0 || sample.Gen0 < 0 || sample.Gen1 < 0 || sample.Gen2 < 0 ||
                sample.CpuNs is { } cpu && (!double.IsFinite(cpu) || cpu < 0) || sample.WorkingSetBytes < 0)))
        {
            throw new InvalidDataException("The child process evidence contains invalid samples.");
        }

        var metrics = new List<BenchmarkMetric>();
        foreach (var group in groups)
        {
            var observed = Cases.Where(item => item.Group == group.Name).GroupBy(item => item.Parameters).ToArray();
            if (observed.Length == 0)
            {
                throw new InvalidDataException($"No process cases were measured for {group.Name}.");
            }

            foreach (var comparable in observed)
            {
                var cases = comparable.ToArray();
                if (cases.Length < group.MinimumVariants || cases.Count(item => item.Baseline) != 1 ||
                    cases.Select(item => item.Variant).Distinct(StringComparer.Ordinal).Count() != cases.Length ||
                    cases.Any(item => item.PerOperation != cases[0].PerOperation))
                {
                    throw new InvalidDataException($"Invalid baseline or variants for the {group.Name} process cases.");
                }

                var baseline = cases.Single(item => item.Baseline);
                var baselineMean = baseline.Samples.Average(sample => sample.ElapsedNs / Divisor(baseline, sample));
                metrics.AddRange(cases.Select(item => SummarizeCase(group, item, baselineMean)));
            }
        }

        return metrics;
    }

    private static BenchmarkMetric SummarizeCase(BenchmarkGroup group, ProcessBenchmarkCase item, double baselineMean)
    {
        var times = item.Samples.Select(sample => sample.ElapsedNs / Divisor(item, sample)).Order().ToArray();
        var mean = times.Average();
        var median = (times[(times.Length - 1) / 2] + times[times.Length / 2]) / 2;
        var deviation = times.Length == 1
            ? (double?)null
            : Math.Sqrt(times.Sum(value => (value - mean) * (value - mean)) / (times.Length - 1));
        var allocation = Average(item, sample => sample.AllocatedBytes);
        return new BenchmarkMetric(group.Name, group.OperationUnit, item.Parameters, item.Variant, item.Baseline,
            times.Length, 0, times.Length, mean, median, null, deviation, mean / baselineMean,
            allocation is { } bytes ? checked((long)Math.Round(bytes)) : null,
            Average(item, sample => sample.Gen0) * 1000, Average(item, sample => sample.Gen1) * 1000,
            Average(item, sample => sample.Gen2) * 1000);
    }

    private static double? Average(ProcessBenchmarkCase item, Func<ProcessBenchmarkSample, double?> select)
    {
        var values = item.Samples.Select(sample => select(sample) / Divisor(item, sample)).ToArray();
        return values.Any(value => value is null) ? null : values.Average();
    }

    private static double Divisor(ProcessBenchmarkCase item, ProcessBenchmarkSample sample) =>
        item.PerOperation ? sample.Operations : 1;
}
