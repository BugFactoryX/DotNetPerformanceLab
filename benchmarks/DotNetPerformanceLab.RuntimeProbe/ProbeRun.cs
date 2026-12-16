namespace DotNetPerformanceLab.RuntimeProbe;

internal static class ProbeRun
{
    private const int WarmBlockCalls = 512;
    private const int SteadyCalls = 16384;
    private const int SimdCalls = 32768;
    private static readonly double NanosecondsPerTick = 1e9 / Stopwatch.Frequency;
    private static readonly long WarmupTicks = Stopwatch.Frequency / 4;

    public static void FirstUse(int size)
    {
        var input = SequenceWorkload.CreateInput(size);
        var firstCounters = ProbeCounters.Read();
        var firstStart = Stopwatch.GetTimestamp();
        var checksum = TieredCompilationWorkload.Sum(input);
        var firstEnd = Stopwatch.GetTimestamp();
        var firstChanges = ProbeCounters.Read().ChangesSince(firstCounters);

        var warmCounters = ProbeCounters.Read();
        var warmStart = Stopwatch.GetTimestamp();
        var (warmCalls, warmChecksum) = WarmKernel(input, warmStart);
        var warmEnd = Stopwatch.GetTimestamp();
        var warmChanges = ProbeCounters.Read().ChangesSince(warmCounters);

        var steadyCounters = ProbeCounters.Read();
        var steadyStart = Stopwatch.GetTimestamp();
        var steadyChecksum = SumRepeatedly(input, SteadyCalls);
        var steadyEnd = Stopwatch.GetTimestamp();
        var steadyChanges = ProbeCounters.Read().ChangesSince(steadyCounters);

        WriteSample("first", firstEnd - firstStart, 1, checksum, firstChanges);
        WriteSample("warmup", warmEnd - warmStart, warmCalls, warmChecksum, warmChanges);
        WriteSample("steady", steadyEnd - steadyStart, SteadyCalls, steadyChecksum, steadyChanges);
        WriteConfiguration();
    }

    public static int Deployment(int size)
    {
        var input = SequenceWorkload.CreateInput(size);
        var checksum = TieredCompilationWorkload.Sum(input);
        Console.WriteLine(FormattableString.Invariant(
            $"READY\t{checksum}\t{RuntimeFeature.IsDynamicCodeSupported}\t{RuntimeFeature.IsDynamicCodeCompiled}\t{RuntimeInformation.FrameworkDescription}"));
        Console.Out.Flush();
        if (Console.ReadLine() != "measure")
        {
            Console.Error.WriteLine("The runtime probe did not receive its measurement signal.");
            return 2;
        }

        var warmStart = Stopwatch.GetTimestamp();
        var (warmCalls, warmChecksum) = WarmKernel(input, warmStart);
        if (warmChecksum != checksum * warmCalls)
        {
            Console.Error.WriteLine("The warm-up checksum changed.");
            return 3;
        }

        using var process = Process.GetCurrentProcess();
        var cpuStart = process.TotalProcessorTime;
        var counters = ProbeCounters.Read();
        var start = Stopwatch.GetTimestamp();
        var combined = SumRepeatedly(input, SteadyCalls);
        var end = Stopwatch.GetTimestamp();
        var changes = ProbeCounters.Read().ChangesSince(counters);
        process.Refresh();
        var cpu = process.TotalProcessorTime - cpuStart;
        WriteSample("steady", end - start, SteadyCalls, combined, changes);
        Console.WriteLine(FormattableString.Invariant($"CPU\t{cpu.TotalNanoseconds:R}"));
        return 0;
    }

    public static void Diagnose(int size, string diagnostic)
    {
        var input = SequenceWorkload.CreateInput(size);
        var start = Stopwatch.GetTimestamp();
        long checksum = 0;
        var receivers = diagnostic is "monomorphic" or "polymorphic"
            ? DispatchWorkload.CreateReceivers(size, diagnostic == "polymorphic")
            : [];
        var direct = new PrimaryRuntimeOperation();
        var virtualReceiver = DispatchWorkload.CreateReceiver(alternate: true);
        do
        {
            for (var index = 0; index < WarmBlockCalls; index++)
            {
                checksum = unchecked(checksum + (diagnostic switch
                {
                    "tiered" => TieredCompilationWorkload.Sum(input),
                    "dispatch" => DispatchWorkload.SumDirect(input, direct) + DispatchWorkload.SumStatic(input) +
                        DispatchWorkload.SumVirtual(input, virtualReceiver) + DispatchWorkload.SumInterface(input, virtualReceiver) +
                        DispatchWorkload.SumGeneric(input, new ValueRuntimeOperation()) +
                        DispatchWorkload.SumWithInlineHint(input) + DispatchWorkload.SumWithoutInlining(input),
                    _ => DispatchWorkload.SumAtCallSite(input, receivers)
                }));
            }
        } while (Stopwatch.GetTimestamp() - start < WarmupTicks * 3);

        Console.WriteLine(FormattableString.Invariant($"DIAGNOSTIC\t{diagnostic}\t{checksum}"));
        WriteConfiguration();
    }

    public static int SimdCpu(int size, string variant)
    {
        var input = VectorAggregationWorkload.CreateInput(size);
        Func<long>? sum = variant switch
        {
            "Scalar" => () => VectorAggregationWorkload.SumScalar(input),
            "NumericsVector" when VectorAggregationWorkload.SupportsVector => () => VectorAggregationWorkload.SumVector(input),
            "Intrinsic128" when VectorAggregationWorkload.SupportsVector128 => () => VectorAggregationWorkload.SumVector128(input),
            "Intrinsic256" when VectorAggregationWorkload.SupportsVector256 => () => VectorAggregationWorkload.SumVector256(input),
            _ => null
        };
        if (sum is null)
        {
            Console.WriteLine($"SIMD\t{variant}\tNOT SUPPORTED");
            return 0;
        }

        var expected = VectorAggregationWorkload.SumScalar(input);
        var warmStart = Stopwatch.GetTimestamp();
        var warmChecksum = sum();
        while (Stopwatch.GetTimestamp() - warmStart < WarmupTicks)
        {
            warmChecksum = sum();
        }

        using var process = Process.GetCurrentProcess();
        var cpuStart = process.TotalProcessorTime;
        var start = Stopwatch.GetTimestamp();
        long checksum = 0;
        for (var call = 0; call < SimdCalls; call++)
        {
            checksum = unchecked(checksum + sum());
        }

        var end = Stopwatch.GetTimestamp();
        process.Refresh();
        var cpu = process.TotalProcessorTime - cpuStart;
        if (warmChecksum != expected || checksum != unchecked(expected * SimdCalls))
        {
            Console.Error.WriteLine("The SIMD checksum changed.");
            return 3;
        }

        Console.WriteLine(FormattableString.Invariant(
            $"SIMD\t{variant}\tPASS\t{size}\t{SimdCalls}\t{(end - start) * NanosecondsPerTick:R}\t{cpu.TotalNanoseconds:R}\t{checksum}"));
        return 0;
    }

    private static (int Calls, long Checksum) WarmKernel(int[] input, long start)
    {
        var calls = 0;
        long checksum = 0;
        do
        {
            checksum += SumRepeatedly(input, WarmBlockCalls);
            calls += WarmBlockCalls;
        } while (Stopwatch.GetTimestamp() - start < WarmupTicks);

        return (calls, checksum);
    }

    private static long SumRepeatedly(ReadOnlySpan<int> input, int calls)
    {
        long checksum = 0;
        for (var call = 0; call < calls; call++)
        {
            checksum += TieredCompilationWorkload.Sum(input);
        }

        return checksum;
    }

    private static void WriteSample(string phase, long ticks, int calls, long checksum, ProbeCounters counters) =>
        Console.WriteLine(FormattableString.Invariant(
            $"SAMPLE\t{phase}\t{ticks * NanosecondsPerTick:R}\t{calls}\t{checksum}\t{counters.Allocated}\t{counters.Gen0}\t{counters.Gen1}\t{counters.Gen2}"));

    private static void WriteConfiguration() =>
        Console.WriteLine($"CONFIG\t{Environment.GetEnvironmentVariable("DOTNETLAB_RUNTIME_COMPARISON")}\t{Environment.GetEnvironmentVariable("DOTNET_TieredCompilation")}\t{Environment.GetEnvironmentVariable("DOTNET_TieredPGO")}\t{Environment.GetEnvironmentVariable("DOTNET_ReadyToRun")}");
}
