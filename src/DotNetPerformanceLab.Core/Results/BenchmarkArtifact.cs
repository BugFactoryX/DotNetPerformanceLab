namespace DotNetPerformanceLab.Core.Results;

internal static class BenchmarkArtifact
{
    public const string ResultsFileName = "results.json";

    private const int WindowsRenameAttempts = 8;
    private const int AccessDenied = unchecked((int)0x80070005);
    private const int SharingViolation = unchecked((int)0x80070020);
    private const int LockViolation = unchecked((int)0x80070021);
    private static readonly TimeSpan WindowsRenameRetryDelay = TimeSpan.FromMilliseconds(250);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public static BenchmarkResults ReadResults(string directory, IReadOnlyList<BenchmarkGroup> groups, BenchmarkProfile profile,
        BenchmarkMeasurement measurement = BenchmarkMeasurement.Microbenchmark)
    {
        using var stream = File.OpenRead(Path.Combine(directory, ResultsFileName));
        var result = JsonSerializer.Deserialize<BenchmarkResults>(stream, JsonOptions);
        if (result is not { Environment.Configuration: "Release", Environment.TargetFramework: "net10.0", Metrics.Count: > 0 } ||
            result.Metrics.Any(row => row is null))
        {
            throw new InvalidDataException("The benchmark host produced an incomplete result set.");
        }

        if (measurement != BenchmarkMeasurement.Microbenchmark)
        {
            using var evidence = File.OpenRead(Path.Combine(directory, "raw", ProcessBenchmarkEvidence.DirectoryName,
                ProcessBenchmarkEvidence.FileName));
            var observations = JsonSerializer.Deserialize<ProcessBenchmarkEvidence>(evidence, JsonOptions);
            if (observations?.Measurement != measurement || result.Environment.ProcessMeasurement != measurement.ToString() ||
                !observations.Summarize(groups).SequenceEqual(result.Metrics))
            {
                throw new InvalidDataException("The normalized metrics differ from the child process evidence.");
            }

            return result;
        }

        if (result.Metrics.Count != groups.Sum(group => profile == BenchmarkProfile.Smoke ? group.SmokeCases : group.StandardCases))
        {
            throw new InvalidDataException("The benchmark host produced an incomplete result set.");
        }

        foreach (var group in groups)
        {
            var groupRows = result.Metrics.Where(row => row.Group == group.Name).ToArray();
            if (groupRows.Length != (profile == BenchmarkProfile.Smoke ? group.SmokeCases : group.StandardCases) ||
                groupRows.Any(row => row.Unit != group.OperationUnit || !IsValidMicrobenchmarkMetric(row)) ||
                groupRows.GroupBy(row => row.Parameters).Any(rows =>
                    rows.Count(row => row.Baseline) != 1 || rows.Count() < group.MinimumVariants ||
                    rows.Select(row => row.Variant).Distinct(StringComparer.Ordinal).Count() != rows.Count()))
            {
                throw new InvalidDataException($"The benchmark host produced invalid cases for {group.Name}.");
            }
        }

        var nativeDirectory = Path.Combine(directory, "raw", "benchmarkdotnet", "results");
        var nativeRows = 0;
        foreach (var report in Directory.EnumerateFiles(nativeDirectory, "*-report-full.json"))
        {
            using var nativeStream = File.OpenRead(report);
            using var native = JsonDocument.Parse(nativeStream);
            if (native.RootElement.ValueKind != JsonValueKind.Object ||
                !native.RootElement.TryGetProperty("Benchmarks", out var rows) || rows.ValueKind != JsonValueKind.Array ||
                rows.EnumerateArray().Any(row => row.ValueKind != JsonValueKind.Object ||
                    !row.TryGetProperty("Measurements", out var samples) ||
                    samples.ValueKind != JsonValueKind.Array || samples.GetArrayLength() == 0))
            {
                throw new InvalidDataException("A native BenchmarkDotNet report is missing its measurements.");
            }

            nativeRows += rows.GetArrayLength();
        }

        if (nativeRows != result.Metrics.Count)
        {
            throw new InvalidDataException("The native BenchmarkDotNet exports do not cover the result set.");
        }

        return result;
    }

    public static async Task FinalizeAsync(string pendingDirectory, string finalDirectory, BenchmarkManifest manifest, BenchmarkResults? results)
    {
        File.WriteAllText(Path.Combine(pendingDirectory, "manifest.json"), JsonSerializer.Serialize(manifest, JsonOptions) + "\n");
        if (results is not null)
        {
            File.WriteAllText(Path.Combine(pendingDirectory, "report.md"), RenderReport(manifest, results));
        }

        var checksums = new StringBuilder();
        foreach (var file in Directory.EnumerateFiles(pendingDirectory, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            using var stream = File.OpenRead(file);
            var relativePath = Path.GetRelativePath(pendingDirectory, file).Replace('\\', '/');
            checksums.Append(Convert.ToHexStringLower(SHA256.HashData(stream))).Append("  ").Append(relativePath).Append('\n');
        }

        File.WriteAllText(Path.Combine(pendingDirectory, "checksums.sha256"), checksums.ToString());

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                Directory.Move(pendingDirectory, finalDirectory);
                return;
            }
            catch (Exception exception) when (OperatingSystem.IsWindows() && attempt < WindowsRenameAttempts &&
                exception is IOException or UnauthorizedAccessException &&
                exception.HResult is AccessDenied or SharingViolation or LockViolation && !Directory.Exists(finalDirectory))
            {
                // A short-lived handle can prevent Windows from renaming the complete bundle.
                await Task.Delay(WindowsRenameRetryDelay);
            }
        }
    }

    private static bool IsValidMicrobenchmarkMetric(BenchmarkMetric row) =>
        row.Samples > 0 && row.MeasuredIterations >= row.Samples && row.WarmupIterations >= 0 &&
        !string.IsNullOrWhiteSpace(row.Variant) && !string.IsNullOrWhiteSpace(row.Parameters) &&
        IsNonnegative(row.MeanNs) && IsNonnegative(row.MedianNs) && row.AllocatedBytes is >= 0 &&
        IsNonnegative(row.ErrorNs) && IsNonnegative(row.StdDevNs) && IsNonnegative(row.Ratio) &&
        IsNonnegative(row.Gen0Per1000) && IsNonnegative(row.Gen1Per1000) && IsNonnegative(row.Gen2Per1000);

    private static bool IsNonnegative(double? value) => value is null || (double.IsFinite(value.Value) && value.Value >= 0);

    private static string RenderReport(BenchmarkManifest manifest, BenchmarkResults results)
    {
        var builder = new StringBuilder();
        builder.Append("# ").AppendLine(manifest.BenchmarkId).AppendLine();
        builder.Append("Run `").Append(manifest.RunId).Append("` · `").Append(manifest.Profile).AppendLine("`").AppendLine();
        builder.Append("Worktree SHA-256 `").Append(manifest.Source?.Sha256).AppendLine("`").AppendLine();
        builder.AppendLine("See [manifest.json](manifest.json) for the environment and [results.json](results.json) for numeric metrics.")
            .AppendLine("Error is the benchmark engine's confidence interval half-width when available. GC columns are collections per 1,000 operations.");
        if (results.Environment.ProcessMeasurement is not null)
        {
            builder.AppendLine("The [child process observations](raw/runtime-process/observations.json) contain the independent samples.");
        }

        builder.AppendLine();

        foreach (var group in results.Metrics.GroupBy(metric => metric.Group))
        {
            builder.Append("## ").AppendLine(group.Key).AppendLine();
            builder.Append("Operation unit is one ").Append(group.First().Unit).AppendLine(".").AppendLine();
            builder.AppendLine("| Parameters | Variant | Mean (ns) | Median (ns) | Error (ns) | StdDev (ns) | Ratio | Allocated (B) | Gen 0 | Gen 1 | Gen 2 | N |")
                .AppendLine("| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |");
            foreach (var row in group)
            {
                builder.AppendLine(FormattableString.Invariant(
                    $"| {row.Parameters} | {row.Variant}{(row.Baseline ? " (baseline)" : "")} | {Format(row.MeanNs)} | {Format(row.MedianNs)} | {Format(row.ErrorNs)} | {Format(row.StdDevNs)} | {Format(row.Ratio)} | {row.AllocatedBytes?.ToString(CultureInfo.InvariantCulture) ?? "—"} | {Format(row.Gen0Per1000)} | {Format(row.Gen1Per1000)} | {Format(row.Gen2Per1000)} | {row.Samples} |"));
            }

            builder.AppendLine();
        }

        return builder.ToString();
    }

    private static string Format(double? value) => value?.ToString("G5", CultureInfo.InvariantCulture) ?? "—";
}
