namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

[MemoryDiagnoser]
public class JsonLibraryWriteBenchmarks
{
    private object _value = null!;
    private Type _type = null!;
    private JsonSerializerOptions _system = null!;
    private Newtonsoft.Json.JsonSerializerSettings _newtonsoft = null!;

    [Params(DataShape.Dto, DataShape.Nested, DataShape.LargeGraph)]
    public DataShape Shape { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _value = DataFixture.Create(Shape);
        _type = _value.GetType();
        _system = JsonDataWorkload.CreateOptions();
        _newtonsoft = CodecConfiguration.CreateNewtonsoftSettings();
        SerializationEvidence.Payload("SystemTextJson", Encoding.UTF8.GetByteCount(SystemTextJson()));
        SerializationEvidence.Payload("NewtonsoftJson", Encoding.UTF8.GetByteCount(NewtonsoftJson()));
    }

    [Benchmark(Baseline = true)]
    public string SystemTextJson() => JsonSerializer.Serialize(_value, _type, _system);

    [Benchmark]
    public string NewtonsoftJson() => JsonNet.SerializeObject(_value, _type, _newtonsoft);
}
