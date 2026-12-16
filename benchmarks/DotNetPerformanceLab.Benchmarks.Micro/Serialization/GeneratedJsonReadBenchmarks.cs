namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

[MemoryDiagnoser]
public class GeneratedJsonReadBenchmarks
{
    private byte[] _input = [];
    private JsonSerializerOptions _reflection = null!;

    [Params(16, 512)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _input = JsonSerializer.SerializeToUtf8Bytes(DataFixture.CreateSnapshot(Size), LabJsonContext.Default.DataSnapshot);
        _reflection = JsonDataWorkload.CreateOptions();
        SerializationEvidence.Payload("CommonJson", _input.Length);
    }

    [Benchmark(Baseline = true)]
    public DataSnapshot Reflection() => JsonSerializer.Deserialize<DataSnapshot>(_input, _reflection)
        ?? throw new JsonException("Expected a JSON snapshot.");

    [Benchmark]
    public DataSnapshot Generated() => JsonSerializer.Deserialize(_input, LabJsonContext.Default.DataSnapshot)
        ?? throw new JsonException("Expected a JSON snapshot.");
}
