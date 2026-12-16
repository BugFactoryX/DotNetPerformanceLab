namespace DotNetPerformanceLab.Benchmarks.Micro.Runtime;

internal sealed record CompilationRuntime(string Id, bool Tiered, bool Pgo)
{
    public static readonly CompilationRuntime TieredOff = new("TieredDisabled", false, false);
    public static readonly CompilationRuntime TieredOn = new("TieredEnabled", true, false);
    public static readonly CompilationRuntime PgoOff = new("PgoDisabled", true, false);
    public static readonly CompilationRuntime PgoOn = new("PgoEnabled", true, true);

    private const string ExpectedSetting = "DOTNETLAB_RUNTIME_COMPARISON";

    public IReadOnlyDictionary<string, string> EnvironmentSettings()
    {
        var settings = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [ExpectedSetting] = Id
        };
        AddSetting(settings, "TieredCompilation", Tiered ? "1" : "0");
        AddSetting(settings, "TieredPGO", Pgo ? "1" : "0");
        AddSetting(settings, "ReadyToRun", "0");
        AddSetting(settings, "TC_QuickJit", "1");
        AddSetting(settings, "TC_QuickJitForLoops", "1");
        AddSetting(settings, "TC_OnStackReplacement", "1");
        return settings;
    }

    public Job Apply(Job job)
    {
        foreach (var (name, value) in EnvironmentSettings())
        {
            job = job.WithEnvironmentVariable(name, value);
        }

        return job;
    }

    public static void RecordConfiguredChild()
    {
        var expected = Environment.GetEnvironmentVariable(ExpectedSetting);
        var mode = expected switch
        {
            "TieredDisabled" => TieredOff,
            "TieredEnabled" => TieredOn,
            "PgoDisabled" => PgoOff,
            "PgoEnabled" => PgoOn,
            _ => throw new InvalidOperationException("The generated process has no expected compilation mode.")
        };
        foreach (var (name, value) in mode.EnvironmentSettings())
        {
            if (Environment.GetEnvironmentVariable(name) != value)
            {
                throw new InvalidOperationException($"The generated process does not have the requested {name} setting.");
            }
        }

        Console.WriteLine(FormattableString.Invariant(
            $"ETAP5-Compilation mode={mode.Id} tiered={mode.Tiered} pgo={mode.Pgo} readyToRun=False quickJit=True quickJitLoops=True osr=True"));
        RecordInstructionSets();
        RuntimeEvidence.Record();
    }

    public static void RecordInstructionSets()
    {
        Console.WriteLine(FormattableString.Invariant(
            $"ETAP5-ISA arch={RuntimeInformation.ProcessArchitecture} vector={VectorAggregationWorkload.SupportsVector} width={Vector<int>.Count} vector128={VectorAggregationWorkload.SupportsVector128} vector256={VectorAggregationWorkload.SupportsVector256} sse2={Sse2.IsSupported} avx={Avx.IsSupported} avx2={Avx2.IsSupported} avx512f={Avx512F.IsSupported} advSimd={AdvSimd.IsSupported}"));
    }

    private static void AddSetting(Dictionary<string, string> settings, string name, string value)
    {
        settings.Add($"DOTNET_{name}", value);
        settings.Add($"COMPlus_{name}", value);
    }
}
