namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

[MemoryDiagnoser]
public class Utf8JsonReadBenchmarks
{
    private LabJsonContext _context = null!;
    private string _text = string.Empty;
    private byte[] _bytes = [];

    [Params(false, true)]
    public bool Unicode { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _context = JsonDataWorkload.CreateUnicodeContext();
        _text = JsonSerializer.Serialize(DataFixture.CreateRows(256, Unicode), _context.DataRowArray);
        _bytes = Encoding.UTF8.GetBytes(_text);
        SerializationEvidence.Payload("CommonJson", _bytes.Length);
    }

    [Benchmark(Baseline = true)]
    public DataSummary StringJson() => JsonDataWorkload.ReadText(_text, _context);

    [Benchmark]
    public DataSummary Utf8Json() => JsonDataWorkload.ReadBytes(_bytes, _context);

    [Benchmark]
    public DataSummary EncodeThenRead() => JsonDataWorkload.ReadBytes(Encoding.UTF8.GetBytes(_text), _context);

    [Benchmark]
    public DataSummary Reader() => JsonDataWorkload.ReadUtf8(_bytes, _context);
}
