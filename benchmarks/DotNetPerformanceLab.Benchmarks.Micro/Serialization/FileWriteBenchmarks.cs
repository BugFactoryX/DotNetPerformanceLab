namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

[MemoryDiagnoser]
public class FileWriteBenchmarks
{
    private FileFixture _fixture = null!;

    [Params(4096, FileFixture.MaximumBytes)]
    public int FileBytes { get; set; }

    [Params(4096, 65536)]
    public int BufferBytes { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        _fixture = new FileFixture(FileBytes);
        SerializationEvidence.Payload("AsciiFile", FileBytes);
    }

    [GlobalCleanup]
    public void CleanUp()
    {
        if (_fixture is null)
        {
            return;
        }

        try
        {
            if (!File.ReadAllBytes(_fixture.OutputPath).AsSpan().SequenceEqual(_fixture.Payload))
            {
                throw new InvalidDataException("A write benchmark changed the payload.");
            }
        }
        finally
        {
            _fixture.Dispose();
        }
    }

    [Benchmark(Baseline = true)]
    public void WriteAllBytes() => FileProcessingWorkload.WriteAllBytes(_fixture.OutputPath, _fixture.Payload);

    [Benchmark]
    public void FileStream() => FileProcessingWorkload.WriteFileStream(_fixture.OutputPath, _fixture.Payload, BufferBytes);

    [Benchmark]
    public void BufferedStream() => FileProcessingWorkload.WriteBufferedStream(_fixture.OutputPath, _fixture.Payload, BufferBytes);

    [Benchmark]
    public ValueTask FileStreamAsync() => FileProcessingWorkload.WriteFileStreamAsync(_fixture.OutputPath, _fixture.Payload, BufferBytes);
}
