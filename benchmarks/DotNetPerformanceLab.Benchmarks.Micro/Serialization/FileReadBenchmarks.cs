namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

[MemoryDiagnoser]
public class FileReadBenchmarks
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
    public void CleanUp() => _fixture?.Dispose();

    [Benchmark(Baseline = true)]
    public FileDigest ReadAllBytes() => FileProcessingWorkload.ReadAllBytes(_fixture.InputPath);

    [Benchmark]
    public FileDigest ReadAllText() => FileProcessingWorkload.ReadAllText(_fixture.InputPath);

    [Benchmark]
    public FileDigest FileStream() => FileProcessingWorkload.ReadFileStream(_fixture.InputPath, BufferBytes);

    [Benchmark]
    public FileDigest BufferedStream() => FileProcessingWorkload.ReadBufferedStream(_fixture.InputPath, BufferBytes);

    [Benchmark]
    public FileDigest StreamReader() => FileProcessingWorkload.ReadTextStream(_fixture.InputPath, BufferBytes);

    [Benchmark]
    public ValueTask<FileDigest> FileStreamAsync() => FileProcessingWorkload.ReadFileStreamAsync(_fixture.InputPath, BufferBytes);
}
