namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

[MemoryDiagnoser]
public class BinaryWriteBenchmarks
{
    private DataSnapshot _snapshot = null!;
    private RuntimeTypeModel _model = null!;

    [Params(16, 512)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _snapshot = DataFixture.CreateSnapshot(Size);
        _model = CodecConfiguration.CreateProtobufModel();
        SerializationEvidence.Payload("Json", Json().Length);
        SerializationEvidence.Payload("Protobuf", Protobuf().Length);
    }

    [Benchmark(Baseline = true)]
    public byte[] Json() => CodecConfiguration.SerializeJson(_snapshot);

    [Benchmark]
    public byte[] Protobuf() => CodecConfiguration.SerializeProtobuf(_model, _snapshot);
}
