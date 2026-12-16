namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

[MemoryDiagnoser]
public class JsonStreamingBenchmarks
{
    private byte[] _input = [];

    [Params(16, DataFixture.MaximumRows)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _input = JsonSerializer.SerializeToUtf8Bytes(DataFixture.CreateRows(Size), LabJsonContext.Default.DataRowArray);
        SerializationEvidence.Payload("CommonJson", _input.Length);
    }

    [Benchmark(Baseline = true)]
    public DataSummary Buffered() => JsonDataWorkload.ReadBuffered(_input);

    [Benchmark]
    public DataSummary Document() => JsonDataWorkload.ReadDocument(_input);

    [Benchmark]
    public DataSummary Stream()
    {
        using var stream = new MemoryStream(_input, writable: false);
        return JsonDataWorkload.ReadStream(stream);
    }

    [Benchmark]
    public async ValueTask<DataSummary> AsyncEnumerable()
    {
        using var stream = new MemoryStream(_input, writable: false);
        return await JsonDataWorkload.ReadAsyncEnumerable(stream).ConfigureAwait(false);
    }

    [Benchmark]
    public DataSummary Reader() => JsonDataWorkload.ReadUtf8(_input, LabJsonContext.Default);
}
