switch (args)
{
    case [] or ["--help"]:
        Console.WriteLine("""
            DotNetPerformanceLab microbenchmark host

            Use --info to inspect the BenchmarkDotNet engine, target and catalog size.
            """);
        return (int)ExitCode.Success;
    case ["--info"]:
        var runtime = CoreRuntime.Core10_0;
        var engineVersion = typeof(CoreRuntime).Assembly.GetName().Version?.ToString();
        var info = new RunnerInfo("BenchmarkDotNet", engineVersion, runtime.MsBuildMoniker,
            BenchmarkCatalog.Default.Benchmarks.Count);
        Console.WriteLine(JsonSerializer.Serialize(info, JsonSerializerOptions.Web));
        return (int)ExitCode.Success;
    case ["--runtime-capabilities"]:
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            architecture = RuntimeInformation.ProcessArchitecture.ToString(),
            numericsVector = VectorAggregationWorkload.SupportsVector,
            vector128 = VectorAggregationWorkload.SupportsVector128,
            vector256 = VectorAggregationWorkload.SupportsVector256
        }, JsonSerializerOptions.Web));
        return (int)ExitCode.Success;
    case ["--measure", var id, var profile, var directory]
        when profile is "smoke" or "standard" && BenchmarkCatalog.Default.Find(id)?.Scenario is { } scenario &&
            Path.IsPathFullyQualified(directory) && Directory.Exists(directory):
        try
        {
            return (int)await MeasureAsync(id, scenario, profile == "smoke", directory);
        }
        catch (Exception exception) when (exception is IOException or InvalidOperationException or InvalidDataException or
            OperationCanceledException or System.ComponentModel.Win32Exception)
        {
            Console.Error.WriteLine(exception.Message);
            return (int)ExitCode.ExecutionFailed;
        }
    default:
        Console.Error.WriteLine("Invalid arguments. Use --help.");
        return (int)ExitCode.InvalidInvocation;
}

static async Task<ExitCode> MeasureAsync(string id, BenchmarkScenario scenario, bool smoke, string directory)
{
    switch (scenario.Measurement)
    {
        case BenchmarkMeasurement.FirstUse:
            return await RuntimeProcessMeasurement.RunFirstUseAsync(scenario, smoke, directory);
        case BenchmarkMeasurement.Deployment:
            return await DeploymentMeasurement.RunAsync(scenario, smoke, directory);
        case BenchmarkMeasurement.JsonFirstUse:
            return await JsonProcessMeasurement.RunFirstUseAsync(scenario, smoke, directory);
    }

    if (!smoke)
    {
        if (scenario.Compilation != CompilationComparison.None)
        {
            await RuntimeDiagnostics.RunCompilationAsync(scenario.Compilation, directory);
        }

        if (id == "runtime.simd")
        {
            await RuntimeDiagnostics.RunSimdAsync(directory);
        }

        if (id == "serialization.streaming")
        {
            await JsonProcessMeasurement.RecordStreamingDiagnosticsAsync(directory);
        }
    }

    return MicroBenchmarkRun.Run(scenario, smoke, directory);
}
