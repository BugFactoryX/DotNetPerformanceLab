namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

[MemoryDiagnoser]
public class BinaryReadBenchmarks
{
    private RuntimeTypeModel _model = null!;
    private byte[] _json = [];
    private byte[] _protobuf = [];

    [Params(16, 512)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        var snapshot = DataFixture.CreateSnapshot(Size);
        _model = CodecConfiguration.CreateProtobufModel();
        _json = CodecConfiguration.SerializeJson(snapshot);
        _protobuf = CodecConfiguration.SerializeProtobuf(_model, snapshot);
        SerializationEvidence.Payload("Json", _json.Length);
        SerializationEvidence.Payload("Protobuf", _protobuf.Length);
    }

    [Benchmark(Baseline = true)]
    public DataSnapshot Json() => CodecConfiguration.DeserializeJson(_json);

    [Benchmark]
    public DataSnapshot Protobuf() => CodecConfiguration.DeserializeProtobuf(_model, _protobuf);
}
