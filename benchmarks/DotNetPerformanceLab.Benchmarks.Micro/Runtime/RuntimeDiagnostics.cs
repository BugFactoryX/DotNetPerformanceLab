namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

internal static class RuntimeDiagnostics
{
    public static async Task RunCompilationAsync(CompilationComparison comparison, string outputDirectory)
    {
        var directory = Directory.CreateDirectory(Path.Combine(outputDirectory, "raw", "jit-diagnostics")).FullName;
        switch (comparison)
        {
            case CompilationComparison.TieredCompilation:
                await RecordDisassemblyAsync(directory, CompilationRuntime.TieredOff, "tiered", "Sum");
                await RecordDisassemblyAsync(directory, CompilationRuntime.TieredOn, "tiered", "Sum");
                break;
            case CompilationComparison.DynamicPgo:
                foreach (var shape in new[] { "monomorphic", "polymorphic" })
                {
                    await RecordDisassemblyAsync(directory, CompilationRuntime.PgoOff, shape, "SumAtCallSite");
                    await RecordDisassemblyAsync(directory, CompilationRuntime.PgoOn, shape, "SumAtCallSite");
                }

                break;
            case CompilationComparison.MethodDispatch:
                await RecordDisassemblyAsync(directory, CompilationRuntime.TieredOff, "dispatch",
                    "SumDirect SumStatic SumVirtual SumInterface SumGeneric SumWithInlineHint SumWithoutInlining InlineTransform CallTransform");
                break;
        }
    }

    public static async Task RunSimdAsync(string outputDirectory)
    {
        var directory = Directory.CreateDirectory(Path.Combine(outputDirectory, "raw", "simd-diagnostics")).FullName;
        var transcripts = new List<object>();
        foreach (var variant in new[] { "Scalar", "NumericsVector", "Intrinsic128", "Intrinsic256" })
        {
            var result = await RuntimeProbeProcess.RunBuildOutputAsync(["--simd", "32771", variant]);
            var fields = RuntimeProbeProcess.Fields(result.Output, "SIMD", variant);
            var status = fields[2];
            var supported = variant switch
            {
                "NumericsVector" => VectorAggregationWorkload.SupportsVector,
                "Intrinsic128" => VectorAggregationWorkload.SupportsVector128,
                "Intrinsic256" => VectorAggregationWorkload.SupportsVector256,
                _ => true
            };
            if (supported ? status != "PASS" || fields.Length != 8 : status != "NOT SUPPORTED" || fields.Length != 3)
            {
                throw new InvalidDataException($"The SIMD probe disagreed with the benchmark host hardware for {variant}.");
            }

            transcripts.Add(new { Variant = variant, Status = status, result.Output, result.Error });
        }

        MeasurementOutput.Write(Path.Combine(directory, "cpu-time.json"), transcripts);
    }

    private static async Task RecordDisassemblyAsync(string directory, CompilationRuntime mode, string workload, string method)
    {
        var basename = $"{workload}-{mode.Id}";
        var path = Path.Combine(directory, basename + ".asm");
        var settings = new Dictionary<string, string>(mode.EnvironmentSettings(), StringComparer.Ordinal)
        {
            ["DOTNET_JitDisasm"] = method,
            ["COMPlus_JitDisasm"] = method,
            ["DOTNET_JitDisasmAssemblies"] = "DotNetPerformanceLab.Workloads",
            ["DOTNET_JitStdOutFile"] = path,
            ["COMPlus_JitStdOutFile"] = path,
            ["DOTNET_JitDisasmDiffable"] = "1"
        };
        var result = await RuntimeProbeProcess.RunBuildOutputAsync(["--diagnose", "256", workload], settings);
        File.WriteAllText(Path.Combine(directory, basename + ".log"), result.Output + result.Error);
        RuntimeProbeProcess.CheckConfiguration(result.Output, mode);
        if (!File.Exists(path) && result.Output.Contains("Assembly listing for method", StringComparison.Ordinal))
        {
            File.WriteAllText(path, result.Output);
        }

        if (!File.Exists(path))
        {
            throw new InvalidDataException($"The runtime produced no JIT disassembly for {basename}.");
        }

        var disassembly = File.ReadAllText(path);
        var instrumentation = disassembly.Contains("Instrumented Tier", StringComparison.Ordinal) ||
            disassembly.Contains("CORINFO_HELP_CLASSPROFILE", StringComparison.Ordinal);
        var dynamicProfileUsed = disassembly.Contains("optimized using Dynamic PGO", StringComparison.OrdinalIgnoreCase);
        var synthesizedProfileUsed = disassembly.Contains("optimized using Synthesized PGO", StringComparison.OrdinalIgnoreCase);
        var actualTiering = disassembly.Contains("Tier0", StringComparison.Ordinal) &&
            disassembly.Contains("Tier1", StringComparison.Ordinal);
        if ((mode.Tiered ? !actualTiering : !disassembly.Contains("FullOpts", StringComparison.Ordinal) || actualTiering) ||
            (instrumentation || dynamicProfileUsed) != mode.Pgo)
        {
            throw new InvalidDataException($"The actual JIT diagnostic does not confirm {basename}. See {path}.");
        }

        MeasurementOutput.Write(Path.Combine(directory, basename + ".json"),
            new { mode.Id, workload, actualTiering, instrumentation, dynamicProfileUsed, synthesizedProfileUsed });
    }
}
