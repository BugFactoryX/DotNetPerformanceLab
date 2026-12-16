namespace DotNetPerformanceLab.CliTests;

public sealed class CommandLineTests
{
    private const string CliAssembly = "DotNetPerformanceLab.Cli";
    private const string ConsoleAssembly = "DotNetPerformanceLab.Console";
    private const string MicroAssembly = "DotNetPerformanceLab.Benchmarks.Micro";

    [Fact]
    public async Task CliListReturnsTheRegisteredDescriptorsWithoutTerminalOutput()
    {
        var result = await ApplicationProcess.RunAsync(CliAssembly, "list", "--format", "json");

        Assert.Equal((int)ExitCode.Success, result.ExitCode);
        Assert.Empty(result.Error);
        using var output = JsonDocument.Parse(result.Output);
        Assert.Equal(JsonValueKind.Array, output.RootElement.ValueKind);
        Assert.Equal(32, output.RootElement.GetArrayLength());
        Assert.Contains(output.RootElement.EnumerateArray(), benchmark =>
            benchmark.GetProperty("id").GetString() == "collections.membership" &&
            benchmark.GetProperty("categoryId").GetString() == "collections");
    }

    [Fact]
    public async Task CliReportsCategoryIdsAndRegisteredCounts()
    {
        var result = await ApplicationProcess.RunAsync(CliAssembly, "categories", "--format", "json");

        Assert.Equal((int)ExitCode.Success, result.ExitCode);
        Assert.Empty(result.Error);
        using var output = JsonDocument.Parse(result.Output);
        Assert.Contains(output.RootElement.EnumerateArray(), category =>
            category.GetProperty("id").GetString() == "collections" &&
            category.GetProperty("registeredBenchmarks").GetInt32() == 4);
        Assert.Contains(output.RootElement.EnumerateArray(), category =>
            category.GetProperty("id").GetString() == "gc" &&
            category.GetProperty("registeredBenchmarks").GetInt32() == 3);
        Assert.Contains(output.RootElement.EnumerateArray(), category =>
            category.GetProperty("id").GetString() == "concurrency" &&
            category.GetProperty("registeredBenchmarks").GetInt32() == 6);
        Assert.Contains(output.RootElement.EnumerateArray(), category =>
            category.GetProperty("id").GetString() == "runtime" &&
            category.GetProperty("registeredBenchmarks").GetInt32() == 7);
        Assert.Contains(output.RootElement.EnumerateArray(), category =>
            category.GetProperty("id").GetString() == "serialization" &&
            category.GetProperty("registeredBenchmarks").GetInt32() == 7);
    }

    [Theory]
    [InlineData(CliAssembly)]
    [InlineData(ConsoleAssembly)]
    [InlineData(MicroAssembly)]
    public async Task HelpSucceedsWithRedirectedInputAndOutput(string assemblyName)
    {
        var result = await ApplicationProcess.RunAsync(assemblyName, "--help");

        Assert.Equal((int)ExitCode.Success, result.ExitCode);
        Assert.Contains("DotNetPerformanceLab", result.Output);
        Assert.DoesNotContain('\u001b', result.Output);
        Assert.Empty(result.Error);
    }

    [Theory]
    [InlineData(CliAssembly)]
    [InlineData(ConsoleAssembly)]
    [InlineData(MicroAssembly)]
    public async Task UnknownArgumentsReturnUsageErrorOnStderr(string assemblyName)
    {
        var result = await ApplicationProcess.RunAsync(assemblyName, "unknown", "collections.membership");

        Assert.Equal((int)ExitCode.InvalidInvocation, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.Contains("--help", result.Error);
        Assert.DoesNotContain('\u001b', result.Error);
    }

    [Fact]
    public async Task CliRejectsAnUnsupportedFormat()
    {
        var result = await ApplicationProcess.RunAsync(CliAssembly, "list", "--format", "yaml");

        Assert.Equal((int)ExitCode.InvalidInvocation, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.Contains("Invalid", result.Error);
    }

    [Fact]
    public async Task ConsoleListRemainsPlainTextUnderGitHubActions()
    {
        var result = await ApplicationProcess.RunAsync(ConsoleAssembly, "--list");

        Assert.Equal((int)ExitCode.Success, result.ExitCode);
        Assert.Contains("Collections & Algorithms  (4 registered)", result.Output);
        Assert.DoesNotContain('\u001b', result.Output);
        Assert.Empty(result.Error);
    }

    [Fact]
    public async Task RedirectedConsoleWithoutArgumentsPrintsInstructionsAndExits()
    {
        var result = await ApplicationProcess.RunAsync(ConsoleAssembly);

        Assert.Equal((int)ExitCode.InvalidInvocation, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.Contains("--list", result.Error);
        Assert.DoesNotContain('\u001b', result.Error);
    }

    [Fact]
    public async Task MicroHostReportsTheNet10EngineWithoutRunningMeasurements()
    {
        var result = await ApplicationProcess.RunAsync(MicroAssembly, "--info");

        Assert.Equal((int)ExitCode.Success, result.ExitCode);
        Assert.Empty(result.Error);
        using var output = JsonDocument.Parse(result.Output);
        Assert.Equal("BenchmarkDotNet", output.RootElement.GetProperty("engine").GetString());
        Assert.True(Version.TryParse(output.RootElement.GetProperty("engineVersion").GetString(), out _));
        Assert.Equal("net10.0", output.RootElement.GetProperty("targetFramework").GetString());
        Assert.Equal(32, output.RootElement.GetProperty("registeredBenchmarks").GetInt32());
    }

    [Theory]
    [InlineData("collections.membership", "HashSet hits: 32")]
    [InlineData("memory.segment-parse", "span 82")]
    [InlineData("text.compose", "Concat: net10-lab")]
    [InlineData("collections.linq-loops", "Filter matches: LINQ 4")]
    [InlineData("collections.dictionary-lookup", "Frozen sum: 272")]
    [InlineData("collections.capacity", "18 presized")]
    [InlineData("memory.array-pool", "Pooled checksum: 283")]
    [InlineData("memory.stack-buffer", "Stack span sum:")]
    [InlineData("memory.boxing", "Interface sum: 1544")]
    [InlineData("runtime.invocation", "Compiled expression sum:")]
    [InlineData("gc.allocation-lifetime", "Allocation checksums:")]
    [InlineData("gc.large-object-heap", "Buffer checksums:")]
    [InlineData("gc.collector-mode", "Active collector:")]
    [InlineData("concurrency.task-valuetask", "Scheduled ValueTask:")]
    [InlineData("concurrency.await-overhead", "Pipeline sums:")]
    [InlineData("concurrency.task-scheduling", "Bounded sum:")]
    [InlineData("concurrency.parallel-loops", "Parallel CPU sum:")]
    [InlineData("concurrency.counter-contention", "Interlocked updates:")]
    [InlineData("concurrency.channels", "Bounded consumed: 16")]
    [InlineData("runtime.jit-first-use", "First-use checksum:")]
    [InlineData("runtime.tiered-compilation", "Tiered workload checksum:")]
    [InlineData("runtime.dynamic-pgo", "Monomorphic checksum:")]
    [InlineData("runtime.simd", "Scalar checksum:")]
    [InlineData("runtime.method-dispatch", "Direct checksum:")]
    [InlineData("runtime.deployment", "Deployment checksum:")]
    [InlineData("serialization.json-libraries", "JSON round trip:")]
    [InlineData("serialization.source-generation", "Generated round trip:")]
    [InlineData("serialization.json-first-use", "Generated round trip:")]
    [InlineData("serialization.streaming", "Rows processed:")]
    [InlineData("serialization.utf8", "UTF-8 bytes:")]
    [InlineData("serialization.file-io", "File bytes verified:")]
    [InlineData("serialization.json-binary", "Shared snapshot rows:")]
    public async Task CliDemonstratesAndFindsThePackagedGuide(string id, string expected)
    {
        var demo = await ApplicationProcess.RunAsync(CliAssembly, "demo", id);
        var guide = await ApplicationProcess.RunAsync(CliAssembly, "docs", id);

        Assert.Equal((int)ExitCode.Success, demo.ExitCode);
        Assert.Contains("Demonstration", demo.Output);
        Assert.Contains(expected, demo.Output);
        Assert.Equal((int)ExitCode.Success, guide.ExitCode);
        var guidePath = guide.Output.Trim();
        Assert.True(File.Exists(guidePath), $"Expected an existing packaged guide for {id}, received <{guidePath}>.");
        Assert.Contains("## Actual measured results", File.ReadAllText(guidePath), StringComparison.Ordinal);
    }

    [Fact]
    public async Task CliRejectsAnInvalidProfileWithoutStartingTheHost()
    {
        var result = await ApplicationProcess.RunAsync(CliAssembly, "run", "collections.membership", "--profile", "other");

        Assert.Equal((int)ExitCode.InvalidInvocation, result.ExitCode);
        Assert.Empty(result.Output);
    }

    [Fact]
    public async Task CliReturnsPrerequisiteErrorWhenSourceWorkspaceIsMissing()
    {
        var result = await ApplicationProcess.RunAsync(CliAssembly, "run", "collections.membership", "--workspace", "missing");

        Assert.Equal((int)ExitCode.MissingPrerequisite, result.ExitCode);
        using var output = JsonDocument.Parse(result.Output);
        Assert.Equal("failed", output.RootElement.GetProperty("status").GetString());
        Assert.Contains("--workspace", result.Error);
    }
}
