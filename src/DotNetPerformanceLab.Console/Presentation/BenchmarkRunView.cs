namespace DotNetPerformanceLab.Console.Presentation;

internal static class BenchmarkRunView
{
    private const int PreviewRows = 10;

    public static void Write(IAnsiConsole terminal, BenchmarkProfile profile, BenchmarkRunOutcome outcome)
    {
        if (outcome is not { Results: { } result, ArtifactDirectory: { } directory })
        {
            terminal.WriteLine(outcome.Message ?? outcome.Status);
            if (outcome.ArtifactDirectory is { } partialBundle)
            {
                terminal.WriteLine($"Artifacts — {partialBundle}");
            }

            return;
        }

        terminal.WriteLine(FormattableString.Invariant(
            $"{profile} results · {result.Environment.Runtime} · {result.Metrics.Count} measured cases"));
        var table = new Table().Border(TableBorder.Rounded)
            .AddColumn("Group / parameters")
            .AddColumn("Variant")
            .AddColumn(new TableColumn("Mean (ns)").RightAligned())
            .AddColumn(new TableColumn("Allocated (B)").RightAligned());
        foreach (var metric in result.Metrics.Take(PreviewRows))
        {
            table.AddRow(
                new Text($"{metric.Group} {metric.Parameters}"),
                new Text(metric.Baseline ? $"{metric.Variant} (baseline)" : metric.Variant),
                new Text(metric.MeanNs.ToString("G5", CultureInfo.InvariantCulture)),
                new Text(metric.AllocatedBytes?.ToString(CultureInfo.InvariantCulture) ?? "—"));
        }

        terminal.Write(table);
        if (result.Metrics.Count > PreviewRows)
        {
            terminal.WriteLine(FormattableString.Invariant($"The report includes all {result.Metrics.Count} cases."));
        }

        terminal.WriteLine($"Report — {Path.Combine(directory, "report.md")}");
        terminal.WriteLine($"Evidence — {Path.Combine(directory, "results.json")}");
    }
}
