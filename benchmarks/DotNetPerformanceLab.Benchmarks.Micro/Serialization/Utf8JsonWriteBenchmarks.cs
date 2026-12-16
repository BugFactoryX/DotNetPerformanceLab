namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

[MemoryDiagnoser]
public class Utf8JsonWriteBenchmarks
{
    private LabJsonContext _context = null!;
    private DataRow[] _input = [];

    [Params(false, true)]
    public bool Unicode { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _context = JsonDataWorkload.CreateUnicodeContext();
        _input = DataFixture.CreateRows(256, Unicode);
        SerializationEvidence.Payload("StringThenEncode", StringThenEncode().Length);
        SerializationEvidence.Payload("SerializeToUtf8", SerializeToUtf8().Length);
        SerializationEvidence.Payload("Writer", Writer().Length);
    }

    [Benchmark(Baseline = true)]
    public byte[] StringThenEncode() => Encoding.UTF8.GetBytes(JsonSerializer.Serialize(_input, _context.DataRowArray));

    [Benchmark]
    public byte[] SerializeToUtf8() => JsonSerializer.SerializeToUtf8Bytes(_input, _context.DataRowArray);

    [Benchmark]
    public byte[] Writer() => JsonDataWorkload.WriteUtf8(_input, _context);
}
