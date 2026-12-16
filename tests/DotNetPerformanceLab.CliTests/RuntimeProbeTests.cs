namespace DotNetPerformanceLab.CliTests;

public sealed class RuntimeProbeTests
{
    private const string Probe = "DotNetPerformanceLab.RuntimeProbe";
    private static string DotNet => Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";

    [Theory]
    [InlineData("0")]
    [InlineData("1")]
    public async Task FirstUseProbeObservesTieringConfigurationAndEmitsSeparatePhases(string tiered)
    {
        var root = LocateWorkspace();
        var configuration = typeof(RuntimeProbeTests).Assembly.GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration
            ?? "Release";
        var probe = Path.Combine(root, "benchmarks", Probe, "bin", configuration, "net10.0", Probe + ".dll");
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var environment = new Dictionary<string, string>
        {
            ["DOTNETLAB_RUNTIME_COMPARISON"] = "ProbeTest",
            ["DOTNET_TieredCompilation"] = tiered,
            ["COMPlus_TieredCompilation"] = tiered,
            ["DOTNET_TieredPGO"] = "0",
            ["COMPlus_TieredPGO"] = "0",
            ["DOTNET_ReadyToRun"] = "0",
            ["COMPlus_ReadyToRun"] = "0"
        };

        var result = await CapturedProcess.RunAsync(DotNet, root, [probe, "--first-use", "16"], limit.Token, environment);

        Assert.Equal(0, result.ExitCode);
        Assert.Empty(result.Error);
        Assert.Contains($"CONFIG\tProbeTest\t{tiered}\t0\t0", result.Output);
        Assert.Contains("SAMPLE\tfirst\t", result.Output);
        Assert.Contains("SAMPLE\twarmup\t", result.Output);
        Assert.Contains("SAMPLE\tsteady\t", result.Output);
    }

    [Fact]
    public async Task DiagnosticOutputDoesNotCountAsDeploymentReadiness()
    {
        var root = LocateWorkspace();
        var configuration = typeof(RuntimeProbeTests).Assembly.GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration
            ?? "Release";
        var probe = Path.Combine(root, "benchmarks", Probe, "bin", configuration, "net10.0", Probe + ".dll");
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var result = await CapturedProcess.RunAsync(DotNet, root, [probe, "--diagnose", "16", "tiered"], limit.Token,
            handshake: new ReadinessHandshake("READY\t", "measure"));

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("DIAGNOSTIC\ttiered\t", result.Output);
        Assert.Null(result.Readiness);
    }

    [Fact]
    public async Task RuntimeHostReportsDisabledVectorAccelerationWithoutRequiringAnInstructionSet()
    {
        var environment = new Dictionary<string, string>
        {
            ["DOTNET_EnableHWIntrinsic"] = "0",
            ["COMPlus_EnableHWIntrinsic"] = "0"
        };
        var assembly = Path.Combine(AppContext.BaseDirectory, "DotNetPerformanceLab.Benchmarks.Micro.dll");
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var result = await CapturedProcess.RunAsync(DotNet, Path.GetTempPath(),
            [assembly, "--runtime-capabilities"], limit.Token, environment);

        Assert.Equal(0, result.ExitCode);
        Assert.Empty(result.Error);
        using var json = JsonDocument.Parse(result.Output);
        Assert.False(json.RootElement.GetProperty("numericsVector").GetBoolean());
        Assert.False(json.RootElement.GetProperty("vector128").GetBoolean());
        Assert.False(json.RootElement.GetProperty("vector256").GetBoolean());
    }

    [Fact]
    public async Task PublishedFrameworkProbeReportsReadinessAndMatchesTheKernelChecksum()
    {
        var root = LocateWorkspace();
        var project = Path.Combine(root, "benchmarks", Probe, Probe + ".csproj");
        var directory = Directory.CreateTempSubdirectory("DotNetPerformanceLab runtime probe ő ");
        using var limit = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        try
        {
            var publish = await CapturedProcess.RunAsync(DotNet, root,
                ["publish", project, "-c", "Release", "--no-restore", "-o", directory.FullName], limit.Token);
            Assert.True(publish.ExitCode == 0, publish.Output + publish.Error);
            var path = Path.Combine(directory.FullName, Probe + ".dll");

            var result = await CapturedProcess.RunAsync(DotNet, directory.FullName,
                [path, "--deployment", "256"], limit.Token, handshake: new ReadinessHandshake("READY\t", "measure"));

            Assert.Equal(0, result.ExitCode);
            Assert.Empty(result.Error);
            Assert.StartsWith("READY\t263188689196\tTrue\tTrue\t.NET", result.Output, StringComparison.Ordinal);
            Assert.Contains("SAMPLE\tsteady\t", result.Output);
            Assert.Contains("CPU\t", result.Output);
            Assert.True(result.Readiness is { ElapsedNs: > 0, WorkingSetBytes: > 0 });
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    private static string LocateWorkspace()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "DotNetPerformanceLab.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException("The test workspace could not be located.");
    }
}
