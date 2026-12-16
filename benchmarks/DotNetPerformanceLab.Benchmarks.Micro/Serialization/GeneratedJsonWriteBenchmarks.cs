namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

[MemoryDiagnoser]
public class GeneratedJsonWriteBenchmarks
{
    private DataSnapshot _snapshot = null!;
    private JsonSerializerOptions _reflection = null!;

    [Params(16, 512)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _snapshot = DataFixture.CreateSnapshot(Size);
        _reflection = JsonDataWorkload.CreateOptions();
        SerializationEvidence.Payload("Reflection", Reflection().Length);
        SerializationEvidence.Payload("Generated", Generated().Length);
    }

    [Benchmark(Baseline = true)]
    public byte[] Reflection() => JsonSerializer.SerializeToUtf8Bytes(_snapshot, _reflection);

    [Benchmark]
    public byte[] Generated() => JsonSerializer.SerializeToUtf8Bytes(_snapshot, LabJsonContext.Default.DataSnapshot);
}
