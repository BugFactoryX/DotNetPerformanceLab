namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

[MemoryDiagnoser]
public class JsonLibraryReadBenchmarks
{
    private string _json = string.Empty;
    private Type _type = null!;
    private JsonSerializerOptions _system = null!;
    private Newtonsoft.Json.JsonSerializerSettings _newtonsoft = null!;

    [Params(DataShape.Dto, DataShape.Nested, DataShape.LargeGraph)]
    public DataShape Shape { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        var sample = DataFixture.Create(Shape);
        _type = sample.GetType();
        _system = JsonDataWorkload.CreateOptions();
        _newtonsoft = CodecConfiguration.CreateNewtonsoftSettings();
        _json = JsonSerializer.Serialize(sample, _type, _system);
        SerializationEvidence.Payload("CommonJson", Encoding.UTF8.GetByteCount(_json));
    }

    [Benchmark(Baseline = true)]
    public object SystemTextJson() => JsonSerializer.Deserialize(_json, _type, _system)
        ?? throw new JsonException("Expected a JSON object.");

    [Benchmark]
    public object NewtonsoftJson() => JsonNet.DeserializeObject(_json, _type, _newtonsoft)
        ?? throw new Newtonsoft.Json.JsonSerializationException("Expected a JSON object.");
}
