namespace DotNetPerformanceLab.UnitTests.Results;

public sealed class BenchmarkArtifactTests
{
    [Fact]
    public async Task FinalizePromotesTheWholeBundleAfterAnOpenWindowsFileCloses()
    {
        var directory = Directory.CreateTempSubdirectory("DotNetPerformanceLab artifact ");
        try
        {
            var pending = Directory.CreateDirectory(Path.Combine(directory.FullName, ".test.pending")).FullName;
            var completed = Path.Combine(directory.FullName, "test");
            var raw = Path.Combine(pending, "process.stdout.log");
            File.WriteAllText(raw, "host output");
            var manifest = new BenchmarkManifest(1, "test", "example.case", "fixture", "smoke", "cancelled",
                DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch, null, null, null, null, "Cancelled");
            var heldFile = OperatingSystem.IsWindows()
                ? File.Open(raw, FileMode.Open, FileAccess.Read, FileShare.Read)
                : null;

            Task promotion;
            try
            {
                promotion = BenchmarkArtifact.FinalizeAsync(pending, completed, manifest, results: null);
                if (heldFile is not null)
                {
                    Assert.False(promotion.IsCompleted);
                }
            }
            finally
            {
                heldFile?.Dispose();
            }

            await promotion;

            Assert.False(Directory.Exists(pending));
            Assert.Equal("host output", File.ReadAllText(Path.Combine(completed, "process.stdout.log")));
            var checksums = File.ReadAllText(Path.Combine(completed, "checksums.sha256"));
            Assert.Contains("  manifest.json", checksums, StringComparison.Ordinal);
            Assert.Contains("  process.stdout.log", checksums, StringComparison.Ordinal);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("[null, null]")]
    public void ReadResultsRejectsIncompleteNormalizedMetrics(string metrics)
    {
        var directory = Directory.CreateTempSubdirectory("DotNetPerformanceLab artifact ");
        try
        {
            File.WriteAllText(Path.Combine(directory.FullName, BenchmarkArtifact.ResultsFileName),
                $$"""{"environment":{"configuration":"Release","targetFramework":"net10.0"},"metrics":{{metrics}}}""");

            Assert.Throws<InvalidDataException>(() => BenchmarkArtifact.ReadResults(directory.FullName,
                [new BenchmarkGroup("Example", "Group", "lookup", 6, 2)], BenchmarkProfile.Smoke));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void ReadResultsRejectsNegativeMeasurementsDespiteACompleteNativeExport()
    {
        var directory = Directory.CreateTempSubdirectory("DotNetPerformanceLab artifact ");
        try
        {
            File.WriteAllText(Path.Combine(directory.FullName, BenchmarkArtifact.ResultsFileName), """
                {
                  "environment": { "configuration": "Release", "targetFramework": "net10.0" },
                  "metrics": [
                    { "group": "Group", "unit": "lookup", "parameters": "[Size=16]", "variant": "First", "baseline": true,
                      "samples": 1, "measuredIterations": 1, "meanNs": 10, "medianNs": 10, "allocatedBytes": 0 },
                    { "group": "Group", "unit": "lookup", "parameters": "[Size=16]", "variant": "Second", "baseline": false,
                      "samples": 1, "measuredIterations": 1, "meanNs": -1, "medianNs": 10, "allocatedBytes": 0 }
                  ]
                }
                """);
            var native = Directory.CreateDirectory(Path.Combine(directory.FullName, "raw", "benchmarkdotnet", "results"));
            File.WriteAllText(Path.Combine(native.FullName, "sample-report-full.json"), """
                {"Benchmarks":[{"Measurements":[{}]},{"Measurements":[{}]}]}
                """);

            var error = Assert.Throws<InvalidDataException>(() => BenchmarkArtifact.ReadResults(directory.FullName,
                [new BenchmarkGroup("Example", "Group", "lookup", 6, 2)], BenchmarkProfile.Smoke));

            Assert.Contains("invalid cases for Group", error.Message);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void ReadResultsRejectsNativeRowsWithoutMeasurements()
    {
        var directory = Directory.CreateTempSubdirectory("DotNetPerformanceLab artifact ");
        try
        {
            File.WriteAllText(Path.Combine(directory.FullName, BenchmarkArtifact.ResultsFileName), """
                {
                  "environment": { "configuration": "Release", "targetFramework": "net10.0" },
                  "metrics": [
                    { "group": "Group", "unit": "lookup", "parameters": "[Size=16]", "variant": "First", "baseline": true,
                      "samples": 1, "measuredIterations": 1, "allocatedBytes": 0 },
                    { "group": "Group", "unit": "lookup", "parameters": "[Size=16]", "variant": "Second", "baseline": false,
                      "samples": 1, "measuredIterations": 1, "allocatedBytes": 0 }
                  ]
                }
                """);
            var native = Directory.CreateDirectory(Path.Combine(directory.FullName, "raw", "benchmarkdotnet", "results"));
            File.WriteAllText(Path.Combine(native.FullName, "sample-report-full.json"), """
                {"Benchmarks":[{"Measurements":[{}]},{"Measurements":[]}]}
                """);

            var exception = Assert.Throws<InvalidDataException>(() => BenchmarkArtifact.ReadResults(directory.FullName,
                [new BenchmarkGroup("Example", "Group", "lookup", 6, 2)], BenchmarkProfile.Smoke));

            Assert.Equal("A native BenchmarkDotNet report is missing its measurements.", exception.Message);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
