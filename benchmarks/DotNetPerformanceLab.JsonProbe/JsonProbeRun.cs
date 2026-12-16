namespace DotNetPerformanceLab.JsonProbe;

internal static class JsonProbeRun
{
    public static int FirstUse(string operation, string variant, int count, string path)
    {
        var reflect = variant == "Reflection";
#if GENERATED_JSON_ONLY
        if (reflect)
#else
        var reflectionEnabled = JsonSerializer.IsReflectionEnabledByDefault;
        if (reflect && !reflectionEnabled)
#endif
        {
            WriteStatus("NOT SUPPORTED");
            return 0;
        }

        var serialize = operation == "Serialize";
        var sample = serialize ? DataFixture.CreateSnapshot(count) : null;
        var input = serialize ? [] : ReadPayload(path);
        var gc0 = GC.CollectionCount(0);
        var gc1 = GC.CollectionCount(1);
        var gc2 = GC.CollectionCount(2);
        var allocated = GC.GetAllocatedBytesForCurrentThread();
        var start = Stopwatch.GetTimestamp();
#if GENERATED_JSON_ONLY
        object result = serialize ? WriteGenerated(sample!) : ReadGenerated(input);
#else
        object result = serialize
            ? reflect ? WriteReflection(sample!) : WriteGenerated(sample!)
            : reflect ? ReadReflection(input) : ReadGenerated(input);
#endif
        var elapsed = Stopwatch.GetElapsedTime(start).TotalNanoseconds;
        var bytesAllocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
        var gen0 = GC.CollectionCount(0) - gc0;
        var gen1 = GC.CollectionCount(1) - gc1;
        var gen2 = GC.CollectionCount(2) - gc2;
        var bytes = result is byte[] output ? output : WriteGenerated((DataSnapshot)result);
        var digest = Convert.ToHexStringLower(SHA256.HashData(bytes));
        Console.WriteLine(FormattableString.Invariant(
            $"SAMPLE\t{operation}\t{elapsed:R}\t{bytesAllocated}\t{gen0}\t{gen1}\t{gen2}\t{bytes.Length}\t{digest}"));
        WriteStatus("PASS");
        return 0;
    }

    public static async Task<int> PeakAsync(string variant, string path)
    {
        var bytes = ReadPayload(path);
        using var process = Process.GetCurrentProcess();
        var initial = process.WorkingSet64;
        var result = await AggregateAsync(variant, bytes).ConfigureAwait(false);
        process.Refresh();
        var peak = process.PeakWorkingSet64;
        Console.WriteLine(FormattableString.Invariant(
            $"PEAK\t{variant}\t{initial}\t{peak}\t{SummaryFields(result)}"));
        return 0;
    }

    public static async Task<int> MeasureCpuAsync(string variant, string path)
    {
        const int calls = 64;
        var bytes = ReadPayload(path);
        for (var warmup = 0; warmup < 8; warmup++)
        {
            await AggregateAsync(variant, bytes).ConfigureAwait(false);
        }

        using var process = Process.GetCurrentProcess();
        var result = new DataSummary();
        var cpuStart = process.TotalProcessorTime;
        var start = Stopwatch.GetTimestamp();
        for (var call = 0; call < calls; call++)
        {
            result = await AggregateAsync(variant, bytes).ConfigureAwait(false);
        }

        var elapsed = Stopwatch.GetElapsedTime(start).TotalNanoseconds;
        var cpu = (process.TotalProcessorTime - cpuStart).TotalNanoseconds;
        Console.WriteLine(FormattableString.Invariant(
            $"CPU\t{variant}\t{calls}\t{elapsed:R}\t{cpu:R}\t{SummaryFields(result)}"));
        return 0;
    }

    private static string SummaryFields(DataSummary result) => FormattableString.Invariant(
        $"{result.Count}\t{result.IdSum}\t{result.ValueSum}\t{result.LabelCharacters}\t{result.NullLabels}");

    private static byte[] ReadPayload(string path)
    {
        var length = new FileInfo(path).Length;
        ArgumentOutOfRangeException.ThrowIfGreaterThan(length, FileFixture.MaximumBytes);
        return File.ReadAllBytes(path);
    }

    private static ValueTask<DataSummary> AggregateAsync(string variant, byte[] bytes) => variant switch
    {
        "Buffered" => ValueTask.FromResult(JsonDataWorkload.ReadBuffered(bytes)),
        "Document" => ValueTask.FromResult(JsonDataWorkload.ReadDocument(bytes)),
        "Reader" => ValueTask.FromResult(JsonDataWorkload.ReadUtf8(bytes, LabJsonContext.Default)),
        _ => ReadStreamAsync(bytes, variant == "AsyncEnumerable")
    };

    private static async ValueTask<DataSummary> ReadStreamAsync(byte[] bytes, bool incremental)
    {
        using var stream = new MemoryStream(bytes, writable: false);
        return incremental
            ? await JsonDataWorkload.ReadAsyncEnumerable(stream).ConfigureAwait(false)
            : JsonDataWorkload.ReadStream(stream);
    }

    private static void WriteStatus(string status) =>
        Console.WriteLine($"STATUS\t{status}\t{JsonSerializer.IsReflectionEnabledByDefault}\t{RuntimeFeature.IsDynamicCodeSupported}");

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static byte[] WriteGenerated(DataSnapshot value) =>
        JsonSerializer.SerializeToUtf8Bytes(value, LabJsonContext.Default.DataSnapshot);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static DataSnapshot ReadGenerated(byte[] bytes) =>
        JsonSerializer.Deserialize(bytes, LabJsonContext.Default.DataSnapshot) ?? throw new JsonException("Expected a JSON snapshot.");

#if !GENERATED_JSON_ONLY
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static byte[] WriteReflection(DataSnapshot value) =>
        JsonSerializer.SerializeToUtf8Bytes(value, JsonDataWorkload.CreateOptions());

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static DataSnapshot ReadReflection(byte[] bytes) =>
        JsonSerializer.Deserialize<DataSnapshot>(bytes, JsonDataWorkload.CreateOptions()) ?? throw new JsonException("Expected a JSON snapshot.");
#endif
}
